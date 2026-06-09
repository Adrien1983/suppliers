using MediatR;
using Suppliers.API.Common.Responses;

namespace Suppliers.API.Features.AcumaticaSync.Commands
{
    public class AcumaticaSyncCommand : IRequest<OperationResult<bool>>
    {
        //public int ExecutionCount { get; set; }
    }
}
