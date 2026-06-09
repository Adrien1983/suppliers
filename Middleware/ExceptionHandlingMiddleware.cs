using Suppliers.API.Common.Responses;
using Suppliers.API.Exceptions;
using System.Net;
using Newtonsoft.Json;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Http.HttpResults;
using System.ComponentModel.DataAnnotations;


namespace Suppliers.API.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger) 
        { 
            _next = next;
            _logger = logger; 
        }

        public async Task InvokeAsync(HttpContext context) 
        { 
            try 
            { 
                await _next(context); 
            }
            catch (Exception ex) 
            { 
                _logger.LogError(ex, "An unexpected error occurred."); 
                await HandleExceptionAsync(context, ex); 
            } 
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception) 
        { 
            var response = context.Response;
            response.ContentType = "application/json";
            OperationResult<string> operationResult; int statusCode;
            switch (exception) 
            { 
                case FluentValidation.ValidationException validationEx:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    //var validationErrors = validationEx.Errors.Select(e => e.ErrorMessage).ToList();
                    var validationErrors = validationEx.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(e => e.ErrorMessage).ToList()
                        );
                    operationResult = OperationResult<string>.FailureResult(validationErrors, "Validation error.");
                    break; 
                
                case NotFoundException notFoundEx: 
                    statusCode = (int)HttpStatusCode.NotFound;
                    var notFoundErrors = new Dictionary<string, List<string>>
                    {
                        { "NotFound", new List<string> { notFoundEx.Message } }
                    };
                    operationResult = OperationResult<string>.FailureResult(notFoundErrors, "Resource not found.");
                    break;

                case InvalidUserTypeException invalidUserTypeEx:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    var invalidUserTypeErrors = new Dictionary<string, List<string>>
                    {
                        { "InvalidUserType", new List<string> { invalidUserTypeEx.Message } }
                    };
                    operationResult = OperationResult<string>.FailureResult(invalidUserTypeErrors, "Invalid user type.");
                    break;

                case BadCredentialsException badCredentialsEx:
                    //statusCode = (int)HttpStatusCode.Unauthorized;
                    statusCode = (int)HttpStatusCode.BadRequest;
                    var badCredentialsErrors = new Dictionary<string, List<string>>
                    {
                        { "BadCredentials", new List<string> { badCredentialsEx.Message } }
                    };
                    operationResult = OperationResult<string>.FailureResult(badCredentialsErrors, "Bad credentials.");
                    break;

                case DatabaseException dbEx:
                    statusCode = (int)HttpStatusCode.InternalServerError;
                    var databaseErrors = new Dictionary<string, List<string>>
                    {
                        { "Database", new List<string> { dbEx.Message } }
                    };
                    operationResult = OperationResult<string>.FailureResult(databaseErrors, "Database error.");
                    break;

                case TokenCreationException tokenCreationEx: 
                    statusCode = (int)HttpStatusCode.InternalServerError;
                    var tokenCreationErrors = new Dictionary<string, List<string>>
                    {
                        { "TokenCreation", new List<string> { tokenCreationEx.Message } }
                    };
                    operationResult = OperationResult<string>.FailureResult(tokenCreationErrors, "Token creation error.");
                    break;

                case ExpiredLicenseException expiredLicenseEx:
                    statusCode = (int)HttpStatusCode.Forbidden;
                    var expiredLicenseErrors = new Dictionary<string, List<string>>
                    {
                        { "ExpiredLicense", new List<string> { expiredLicenseEx.Message } }
                    };
                    operationResult = OperationResult<string>.FailureResult(expiredLicenseErrors, "Expired licence.");
                    break;

                case AcumaticaLoginException acumaticaLoginEx:
                    statusCode = (int)HttpStatusCode.InternalServerError;
                    var acumaticaLoginErrors = new Dictionary<string, List<string>>
                    {
                        { "AcumaticaLogin", new List<string> { acumaticaLoginEx.Message } }
                    };
                    operationResult = OperationResult<string>.FailureResult(acumaticaLoginErrors, "Acumatica login error.");
                    break;

                case AcumaticaFetchException acumaticaFetchEx:
                    statusCode = (int)HttpStatusCode.InternalServerError;
                    var acumaticaFetchErrors = new Dictionary<string, List<string>>
                    {
                        { "AcumaticaFetch", new List<string> { acumaticaFetchEx.Message } }
                    };
                    operationResult = OperationResult<string>.FailureResult(acumaticaFetchErrors, "Acumatica fetch error.");
                    break;

                case AcumaticaSyncException acumaticaSyncEx:
                    statusCode = (int)HttpStatusCode.InternalServerError;
                    var acumaticaSyncErrors = new Dictionary<string, List<string>>
                    {
                        { "AcumaticaSync", new List<string> { acumaticaSyncEx.Message } }
                    };
                    operationResult = OperationResult<string>.FailureResult(acumaticaSyncErrors, "Acumatica synchronization error.");
                    break;

                case XmlUploadException xmlUploadEx:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    var xmlUploadErrors = new Dictionary<string, List<string>>
                    {
                        { "XmlUpload", new List<string> { xmlUploadEx.Message } }
                    };
                    operationResult = OperationResult<string>.FailureResult(xmlUploadErrors, "Xml upload error.");
                    break;

                case XmlValidationException xmlValidationEx:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    var xmlValidationErrors = new Dictionary<string, List<string>>
                    {
                        { "XmlValidation", new List<string> { xmlValidationEx.Message } }
                    };
                    operationResult = OperationResult<string>.FailureResult(xmlValidationErrors, "Xml validation error.");
                    break;

                case SatXmlValidationException satXmlValidationEx:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    var satXmlValidationErrors = new Dictionary<string, List<string>>
                    {
                        { "SatXmlValidation", new List<string> { satXmlValidationEx.Message } }
                    };
                    operationResult = OperationResult<string>.FailureResult(satXmlValidationErrors, "Sat xml validation error.");
                    break;

                case AcumaticaSettingException acumaticaSettingEx:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    var acumaticaSettingErrors = new Dictionary<string, List<string>>
                    {
                        { "AcumaticaSetting", new List<string> { acumaticaSettingEx.Message } }
                    };
                    operationResult = OperationResult<string>.FailureResult(acumaticaSettingErrors, "Acumatica setting error.");
                    break;

                case SqlException sqlEx:
                     statusCode = (int)HttpStatusCode.InternalServerError;
                     var sqlErrors = new Dictionary<string, List<string>>
                     {
                        { "Sql", new List<string> { sqlEx.Message } }
                     };
                     operationResult = OperationResult<string>.FailureResult(sqlErrors, "Database error.");
                     break;

                case CustomException customEx:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    var customlErrors = new Dictionary<string, List<string>>
                     {
                        { "Custom", new List<string> { customEx.Message } }
                     };
                    operationResult = OperationResult<string>.FailureResult(customlErrors, "Custom error.");
                    break;

                default: 
                    statusCode = (int)HttpStatusCode.InternalServerError;
                    operationResult = OperationResult<string>.ExceptionResult(exception, "An unexpected error occurred.");
                    break;
            } 
            
            response.StatusCode = statusCode;
            var result = JsonConvert.SerializeObject(operationResult);
            return response.WriteAsync(result); 
        }
    }
}
