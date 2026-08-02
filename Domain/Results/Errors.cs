// namespace MechanicShop.Domain.Results;

// public static class Errors
// {
//     public static Error Empty(string className, string errorCode, string propertyName, string? message = default)
//     => new(ErrorType.Validation,
//             $"{className}.{errorCode}.Empty",
//             string.IsNullOrEmpty(message) ? $"{propertyName} cannot be empty." : message);


//     public static Error TooLong(string className, string errorCode, int maxLength, string propertyName)
//     => new(ErrorType.Validation,
//                $"{className}.{errorCode}.TooLong",
//                $"{propertyName} is too long.",
//                new() { { "MaxLength", maxLength } });

//     public static Error TooLongWM(string className, string errorCode, int maxLength, string message)
//     => new(ErrorType.Validation,
//                $"{className}.{errorCode}.TooLong",
//                message,
//                new() { { "MaxLength", maxLength } });


//     public static Error Invalid(string className, string errorCode, string propertyName)
//     => new(ErrorType.Validation,
//               $"{className}.{errorCode}.Invalid",
//               $"{propertyName} is invalid.");

//     public static Error InvalidWM(string errorCode, string className, string message)
//     => new(ErrorType.Validation,
//               $"{className}.{errorCode}.Invalid",
//                message);


//     public static Error TooShort(string className, string errorCode, int minLength, string propertyName)
//     => new(ErrorType.Validation,
//                $"{className}.{errorCode}.TooShort",
//                $"{propertyName} is too short.",
//                new() { { "MinLength", minLength } });
// }
