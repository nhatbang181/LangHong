using System;

namespace LangHong.Foundation.DomainPrimitives
{
    public readonly struct Result<T>
    {
        private readonly T value;

        private Result(T value, string errorCode, bool isSuccess)
        {
            this.value = value;
            ErrorCode = errorCode;
            IsSuccess = isSuccess;
        }

        public bool IsSuccess { get; }

        public bool IsFailure => !IsSuccess;

        public string ErrorCode { get; }

        public T Value
        {
            get
            {
                if (IsFailure)
                {
                    throw new InvalidOperationException("A failed result has no value.");
                }

                return value;
            }
        }

        public static Result<T> Success(T value)
        {
            return new Result<T>(value, string.Empty, true);
        }

        public static Result<T> Failure(string errorCode)
        {
            if (string.IsNullOrWhiteSpace(errorCode))
            {
                throw new ArgumentException("Failure requires a stable error code.", nameof(errorCode));
            }

            return new Result<T>(default, errorCode, false);
        }
    }
}
