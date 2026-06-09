using FluentValidation;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Suppliers.API.Common.Responses;

namespace Suppliers.API.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> 
        where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators) 
        { 
            _validators = validators; 
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var context = new ValidationContext<TRequest>(request);

            var failures = _validators
                .Select(v => v.Validate(context))
                .SelectMany(result => result.Errors)
                .Where(f => f != null)
                .ToList();

            if (failures.Any())
            {
                var validationErrors = failures.Select(f => f.ErrorMessage).ToList();
                var operationResultType = typeof(OperationResult<>).MakeGenericType(typeof(TResponse).GenericTypeArguments[0]);
                var operationResultInstance = Activator.CreateInstance(operationResultType);

                operationResultType.GetProperty(nameof(OperationResult<object>.Success)).SetValue(operationResultInstance, false);
                operationResultType.GetProperty(nameof(OperationResult<object>.Message)).SetValue(operationResultInstance, "Validation error.");
                operationResultType.GetProperty(nameof(OperationResult <object>.Errors)).SetValue(operationResultInstance, validationErrors);

                return (TResponse)operationResultInstance;
            }

            return await next();
        }

    }
}
