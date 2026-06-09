namespace Suppliers.API.Exceptions
{
    public class CustomException : Exception 
    { 
        public CustomException(string message) : base(message) { }
        public CustomException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class ValidationException : CustomException
    {
        public ValidationException(string message) : base(message) { }
        public ValidationException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class NotFoundException : CustomException 
    { 
        public NotFoundException(string message) : base(message) { }
        public NotFoundException(string message, Exception innerException) : base(message, innerException) { } 
    }

    public class DatabaseException : CustomException 
    { 
        public DatabaseException(string message) : base(message) { } 
        public DatabaseException(string message, Exception innerException) : base(message, innerException) { } 
    }

    public class InvalidUserTypeException : CustomException
    {
        public InvalidUserTypeException(string message) : base(message) { }
        public InvalidUserTypeException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class BadCredentialsException : CustomException
    {
        public BadCredentialsException(string message) : base(message) { }
        public BadCredentialsException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class TokenCreationException : CustomException
    {
        public TokenCreationException(string message) : base(message) { }
        public TokenCreationException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class ExpiredLicenseException : CustomException
    {
        public ExpiredLicenseException(string message) : base(message) { }
        public ExpiredLicenseException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class AcumaticaLoginException : CustomException
    {
        public AcumaticaLoginException(string message) : base(message) { }
        public AcumaticaLoginException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class AcumaticaFetchException : CustomException
    {
        public AcumaticaFetchException(string message) : base(message) { }
        public AcumaticaFetchException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class AcumaticaSyncException : CustomException
    {
        public AcumaticaSyncException(string message) : base(message) { }
        public AcumaticaSyncException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class XmlUploadException : CustomException
    {
        public XmlUploadException(string message) : base(message) { }
        public XmlUploadException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class XmlValidationException : CustomException
    {
        public XmlValidationException(string message) : base(message) { }
        public XmlValidationException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class SatXmlValidationException : CustomException
    {
        public SatXmlValidationException(string message) : base(message) { }
        public SatXmlValidationException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class AcumaticaSettingException : CustomException
    {
        public AcumaticaSettingException(string message) : base(message) { }
        public AcumaticaSettingException(string message, Exception innerException) : base(message, innerException) { }
    }
}
