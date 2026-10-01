namespace MechanicShop.Domain.Results;

public readonly record struct Error(ErrorType ErrorType, string ErrorCode, string Message,
        Dictionary<string, object>? Metadata = default)
{
        public static Error Empty(string className, string errorCode, string propertyName, string? message = default)
        => new(ErrorType.Validation,
                $"{className}.{errorCode}.Empty",
                string.IsNullOrEmpty(message) ? $"{propertyName} cannot be empty." : message);

        public static Error Empty(string className, string errorCode, string propertyName)
        => new(ErrorType.Validation,
                $"{className}.{errorCode}.Empty",
                $"{propertyName} cannot be empty");


        public static Error NotFound(string className, string errorCode, string entityName)
        => new(ErrorType.NotFound,
                $"{className}.{errorCode}.NotFound",
                $"{entityName} not Found.");

        public static Error NotFoundWM(string className, string errorCode, string message, Dictionary<string,object> metadata)
        => new(ErrorType.NotFound,
                $"{className}.{errorCode}.NotFound",
                message,
                metadata);


        // TooLong //
        public static Error TooLong(string className, string errorCode, int maxLength, string propertyName)
        => new(ErrorType.Validation,
                $"{className}.{errorCode}.TooLong",
                $"{propertyName} is too long.",
                new() { { "MaxLength", maxLength } });

        public static Error TooLongWM(string className, string errorCode, int maxLength, string message)
        => new(ErrorType.Validation,
                $"{className}.{errorCode}.TooLong",
                message,
                new() { { "MaxLength", maxLength } });


        // Already Exist //
        public static Error AlreadyExist(string className, string errorCode, string propertyName)
        => new(ErrorType.AlreadyExists,
                $"{className}.{errorCode}.Exist",
                $"{propertyName} is already exist.");

        public static Error AlreadyExist(string className, string errorCode, string propertyName, Dictionary<string,object> metadata)
        => new(ErrorType.AlreadyExists,
                $"{className}.{errorCode}.Exist",
                $"{propertyName} is already exist.",
                metadata);   


        public static Error AlreadyExist(string errorCode, string propertyName, Dictionary<string,object> metadata)
        => new(ErrorType.AlreadyExists,
                errorCode,
                $"{propertyName} is already exist.",
                metadata);   

        
        public static Error AlreadyExistWM(string className, string errorCode, string message, Dictionary<string,object> metadata)
        => new(ErrorType.AlreadyExists,
                $"{className}.{errorCode}.Exist",
                message,
                metadata);                

        public static Error Invalid(string className, string errorCode, string propertyName)
        => new(ErrorType.Validation,
                $"{className}.{errorCode}.Invalid",
                $"{propertyName} is invalid.");

        public static Error InvalidWM(string errorCode, string className, string message)
        => new(ErrorType.Validation,
                $"{className}.{errorCode}.Invalid",
                message);

        /// ////////////////////////////////


        public static Error TooShort(string className, string errorCode, int minLength, string propertyName)
        => new(ErrorType.Validation,
                $"{className}.{errorCode}.TooShort",
                $"{propertyName} is too short.",
                new() { { "MinLength", minLength } });
}





