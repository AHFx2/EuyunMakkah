namespace EuyunMakkah.Domain.Shared.ErrorComponents
{
    public record AppError(string Code, string Message)
    {
        public record Common
        {
            public static AppError NullValue => new("Common.NullValue", "Null Value");
            public static AppError NotFound => new("Common.NotFound", "Not Found Data");
            public static AppError None => new("Common.None", "");
            public static AppError Failure => new("Common.Failure", "General Failure");
            public static AppError Invalid => new("Common.Invalid", "Invalid Data");
            public static AppError Unauthorized => new("Common.Unauthorized", "Unauthorized Access");
            public static AppError Conflict => new("Common.Conflict", "Conflict Occurred");
            public static AppError OperationCancelled => new("Common.OperationCancelled", "Operation Cancelled");
            public static AppError BusinessRule => new("Common.BusinessRule", "Business Rule Violation");
        }


        public record EfCore
        {
            public static AppError NoChanges => new("EfCore.NoChanges", "No Changes In the Server");
            public static AppError CanNotSaveChanges => new("EfCore.CanNotSaveChanges", "Can't Save Changes In The Database");
            //public static EfCore FailedTransaction => new(EfCoreErrorCodes.FailedTransaction);
            //public static EfCore ConcurrencyConflict => new(EfCoreErrorCodes.ConcurrencyConflict);
            //public static EfCore ConstraintViolation => new(EfCoreErrorCodes.ConstraintViolation);
        }
    }
}
