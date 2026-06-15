namespace LolVPN.Server.Dtos
{
    public class ServiceResult<T>
    {
        public T? Result { get; }

        public int StatusCode { get; }

        public string Message { get; }


        public ServiceResult(int statusCode, T? result, string message = "")
        {
            Result = result;
            StatusCode = statusCode;
            Message = message;
        }
    }
}
