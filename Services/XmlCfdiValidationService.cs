using Suppliers.API.Exceptions;
using Suppliers.API.Models;
using Suppliers.API.Xmls.Cfdi;
namespace Suppliers.API.Services
{
    public class CfdiValidationService : ICfdiValidationService
    {
        public bool Validate(CfdiComprobante cfdiComprobante, Reception reception, string ownerRfc)
        {
            //TipoDeComprobante
            if (string.IsNullOrEmpty(cfdiComprobante.TipoDeComprobante))
            {
                throw new XmlValidationException("TipoDeComprobante is required.");
            }

            if (cfdiComprobante.TipoDeComprobante != "I")
            {
                throw new XmlValidationException("TipoDeComprobante must be 'I'.");
            }

            // Rfc
            if (cfdiComprobante.Receptor == null || string.IsNullOrEmpty(cfdiComprobante.Receptor.Rfc))
            {
                throw new XmlValidationException("Receptor Rfc is required.");
            }

            if (cfdiComprobante.Receptor.Rfc.Trim().ToUpper() != ownerRfc.Trim().ToUpper())
            {
                throw new XmlValidationException("Rfc does not match Owner Rfc.");
            }

            //UUID
            if (cfdiComprobante.Complemento == null || string.IsNullOrEmpty(cfdiComprobante.Complemento.UUID))
            {
                throw new XmlValidationException("Complemento UUID is required.");
            }

            //Cantidad
            //if (cfdiComprobante.Conceptos == null || !cfdiComprobante.Conceptos.Any())
            //{
            //    throw new XmlValidationException("At least one Concepto is required.");
            //}

            //foreach (var concepto in cfdiComprobante.Conceptos)
            //{
            //    if (string.IsNullOrEmpty(concepto.Cantidad))
            //    {
            //        throw new XmlValidationException("Concepto Cantidad is required.");
            //    }
            //}

            //if (!decimal.TryParse(reception.UnbilledQty.ToString(), out var unbilledQty))
            //{
            //    throw new XmlValidationException("UnbilledQty is not a valid decimal.");
            //}

            //var totalCantidad = cfdiComprobante.Conceptos.Sum(c => decimal.Parse(c.Cantidad));

            //if (unbilledQty != totalCantidad)
            //{
            //    throw new XmlValidationException("UnbilledQty does not match Cantidad.");
            //}

            //SubTotal
            //if (string.IsNullOrEmpty(cfdiComprobante.SubTotal))
            //{
            //    throw new XmlValidationException("SubTotal is required.");
            //}

            //if (!decimal.TryParse(cfdiComprobante.SubTotal, out var subTotal))
            //{
            //    throw new XmlValidationException("SubTotal is not a valid decimal.");
            //}

            //if (reception.OrderTotal == null || Math.Round(reception.OrderTotal.Value, 2) != Math.Round(subTotal, 2))
            //{
            //    throw new XmlValidationException("OrderTotal does not match SubTotal.");
            //}

            // Add more validation logic as needed

            return true;
        }
    }
}
