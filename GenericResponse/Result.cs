using System;

namespace GenericResponse
{
    public class Result<T>
    {
        public T? Data { get; set; }
        public string? Message { get; set; }
        public bool Status { get; set; } = false;

        public int Code { get; set; }
        public static Result<T> Success(T? data, string message = "", int code = 400)
        {
            return new Result<T>
            {
                Data = data,
                Message = message,
                Status = true,
                Code = code
            };
        }
        public static Result<T> Failure( string message, int code = 200)
        {
            return new Result<T>
            {
                Data = default,
                Message = message,
                Status = false,
                Code = code
            };
        }
    }
}