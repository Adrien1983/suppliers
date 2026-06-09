namespace Suppliers.API.Common.Responses
{
    public class OperationResult<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }

        public Dictionary<string, List<string>> Errors { get; set; }

        //public List<string> Errors { get; set; }
        //public Exception Exception { get; set; }

        public OperationResult() 
        {
            //Errors = new List<string>();
            Dictionary<string, List<string>> errors = new Dictionary<string, List<string>>();
        }

        public static OperationResult<T> SuccessResult(T data, string message = null)
        { 
            return new OperationResult<T> 
            { 
                Success = true,
                Message = message,
                Data = data 
            }; 
        }

        //public static OperationResult<T> FailureResult(List<string> errors, string message = null)
        //{ 
        //    return new OperationResult<T> 
        //    { 
        //        Success = false, 
        //        Message = message, 
        //        Errors = errors 
        //    }; 
        //}

        public static OperationResult<T> FailureResult(Dictionary<string, List<string>> errors, string message = null)
        {
            return new OperationResult<T>
            {
                Success = false,
                Message = message,
                Errors = errors
            };
        }


        public static OperationResult<T> ExceptionResult(Exception ex, string message = null)
        {
            return new OperationResult<T>
            {
                Success = false,
                Message = message ?? ex.Message,
                Errors = new Dictionary<string, List<string>> 
                { 
                    { "General", new List<string> { ex.Message } } 
                }
                //Exception = ex,
                //Errors = new List<string> { ex.Message }
            };
        }
    }
}
