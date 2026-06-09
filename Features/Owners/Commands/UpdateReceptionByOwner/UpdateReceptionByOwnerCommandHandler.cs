using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Data;
using Suppliers.API.Enums;
using Suppliers.API.Exceptions;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Owners.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Features.Users.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.License;
using Suppliers.API.Repositories.Reception;
using Suppliers.API.Repositories.Setting;
using Suppliers.API.Repositories.User;
using Suppliers.API.Services;
using Suppliers.API.Xmls.Cfdi;
using System;
using System.ComponentModel;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace Suppliers.API.Features.Owners.Commands.UpdateReceptionByOwner
{
    public class UpdateReceptionByOwnerCommandHandler : IRequestHandler<UpdateReceptionByOwnerCommand, OperationResult<UpdateReceptionByOwnerResponseDto>>
    {
        private readonly IReceptionRepository _receptionRepository;
        private readonly IUserRepository _userRepository;
        private readonly IXmlCfdiParsingService _xmlParsingService;
        private readonly ICfdiValidationService _cfdiValidationService;
        private readonly ISatValidationService _satValidationService;
        private readonly ISettingRepository _settingRepository;

        public UpdateReceptionByOwnerCommandHandler(IReceptionRepository receptionRepository, IXmlCfdiParsingService xmlParsingService, ICfdiValidationService cfdiValidationService, IUserRepository userRepository, ISatValidationService satValidationService, ISettingRepository settingRepository)
        {
            _receptionRepository = receptionRepository;
            _xmlParsingService = xmlParsingService;
            _cfdiValidationService = cfdiValidationService;
            _userRepository = userRepository;
            _satValidationService = satValidationService;
            _satValidationService = satValidationService;
            _settingRepository = settingRepository;
        }

        public async Task<OperationResult<UpdateReceptionByOwnerResponseDto>> Handle(UpdateReceptionByOwnerCommand request, CancellationToken cancellationToken)
        {
            var receptionIdGuid = Guid.Parse(request.ReceptionId);

            var reception = await _receptionRepository.GetByIdAsync(receptionIdGuid);

            if (reception == null)
            {
                throw new NotFoundException("The Reception was not found.");
            }

            // Check if the file has an .xml extension
            if (!request.File.FileName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
            {
                throw new XmlUploadException($"Error uploading xml: The uploaded file is not an XML file.");
            }

            // Attempt to parse the file as XML to ensure it is well-formed and read its content
            string xmlContent;
            try
            {
                //using (var stream = request.File.OpenReadStream())
                //{
                //    var xDocument = XDocument.Load(stream);
                //    xmlContent = xDocument.ToString();
                //}

                using (var stream = request.File.OpenReadStream())
                {
                    var xDocument = XDocument.Load(stream);

                    // Detect encoding from the XML declaration
                    var detectedEncoding = Encoding.UTF8; // Default to UTF-8 if no encoding is specified
                    if (xDocument.Declaration != null && !string.IsNullOrEmpty(xDocument.Declaration.Encoding))
                    {
                        detectedEncoding = Encoding.GetEncoding(xDocument.Declaration.Encoding);
                    }

                    // Use MemoryStream and StreamReader to save the XML with the detected encoding
                    using (var memoryStream = new MemoryStream())
                    {
                        var xmlWriterSettings = new XmlWriterSettings
                        {
                            Encoding = detectedEncoding, // Use the detected encoding
                            Indent = true, // Optional: Pretty-print the XML
                            OmitXmlDeclaration = false // Ensure the XML declaration is included
                        };

                        using (var xmlWriter = XmlWriter.Create(memoryStream, xmlWriterSettings))
                        {
                            xDocument.Save(xmlWriter);
                        }

                        memoryStream.Position = 0; // Reset the stream position
                        using (var reader = new StreamReader(memoryStream, detectedEncoding))
                        {
                            xmlContent = reader.ReadToEnd();
                        }
                    }
                }

                // Trim any extra characters
                xmlContent = xmlContent.Trim();

                // Validate the XML before parsing
                //XDocument doc = XDocument.Parse(xmlContent);
            }
            catch (Exception ex)
            {
                throw new XmlUploadException($"Error uploading xml: The uploaded file is not a well-formed XML file.");
            }

            //Xml processing

            // Parse the XML response
            CfdiComprobante cfdiComp = _xmlParsingService.ParseXml(xmlContent);

            //var owner = await _userRepository.GetOwnerBySupplierId(reception.SupplierUserId);
            var owner = await _userRepository.GetOwnerUserById(request.OwnerUserId);

            // Validate the CfdiComprobante
            _cfdiValidationService.Validate(cfdiComp, reception, owner?.Rfc!);

            //SAT validation
            var setting = (await _settingRepository.GetSettingsAsync()).FirstOrDefault();

            if (setting == null)
            {
                throw new NotFoundException("No settings found.");
            }

            //var endpoint = "http://65.99.252.135/api/satmod/Metadatos";
            var endpoint = setting.SatUuidValidationUrl;
            bool isSatValid;
            try
            {
                isSatValid = await _satValidationService.ValidateSatAsync(cfdiComp?.Complemento?.UUID!, endpoint!);
            }
            catch (Exception ex)
            {
                throw new SatXmlValidationException($"SAT xml validation failed: {ex.Message}");
            }

            if (!isSatValid)
            {
                throw new XmlValidationException("SAT xml validation failed: The UUID is not valid.");
            }

            //TODO: Send to Acumatica

            // Update the reception details
            reception.UploadedFromPortal = true;
            reception.UploadedResult = "Success";
            reception.XmlContent = xmlContent;
            reception.FileName = request.File.FileName;
            reception.UpdatedAt = DateTime.UtcNow;


            try
            {
                await _receptionRepository.UpdateAsync(reception);
            }
            catch (Exception ex)
            {
                throw new DatabaseException(ex.Message);
            }

            var updateReceptionByOwnerResponseDto = new UpdateReceptionByOwnerResponseDto
            {              
                ReceptionId = reception.ReceptionId.ToString(),
                CreatedAt = reception.CreatedAt,
                UpdatedAt = reception.UpdatedAt,
                Note = reception.Note,
                CurrencyID = reception.CurrencyID,
                OrderTotal = reception.OrderTotal,
                DocDate = reception.DocDate,
                DocType = reception.DocType,
                InvoiceNbr = reception.InvoiceNbr,
                OrderNbr = reception.OrderNbr,
                ReceiptDate = reception.ReceiptDate,
                ReceiptNbr = reception.ReceiptNbr,
                RefNbr = reception.RefNbr,
                UnbilledQty = reception.UnbilledQty,
                VendorID = reception.VendorID,
                Custom = reception.Custom,
                FileName = reception.FileName,
                //XmlContent = reception.XmlContent,
                UploadedFromPortal = reception.UploadedFromPortal,
                UploadedResult = reception.UploadedResult
            };

            return OperationResult<UpdateReceptionByOwnerResponseDto>.SuccessResult(updateReceptionByOwnerResponseDto, "License updated successfully.");
        }
    }
}
