// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using MechanicShop.Application.Common.Interfaces;
// using MechanicShop.Domain.Results;
// using Mediator;

// namespace MechanicShop.Application.Common.Behaviors;

// public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> 
// where TRequest : IMessage 
// where TResponse:IValidationResult<TResponse>
// {
//     private readonly IEnumerable<IValidator<TRequest>> _validators;

//     public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
//     {
//         _validators = validators;
//     }

//     public async ValueTask<TResponse> Handle(TRequest message, MessageHandlerDelegate<TRequest, TResponse> next, CancellationToken cancellationToken)
//     {
//         if (!_validators.Any())
//             return await next(message, cancellationToken);

//         var errors = new List<Error>();

//         foreach (var validator in _validators)
//         {
//             var validationErrors = validator.Validate(message);

//             errors.AddRange(validationErrors);
//         }

//         if (errors.Count > 0)
//             return TResponse.Failure(errors);
        
//         else
//         return await next(message, cancellationToken);
//     }
// }

