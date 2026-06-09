using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Suppliers.API.ApiResponses.Bill;
using Suppliers.API.ApiResponses.Check;
using Suppliers.API.ApiResponses.PurchaseOrder;
using Suppliers.API.ApiResponses.Vendor;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.AcumaticaSync.Commands;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Services;

namespace Suppliers.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Acumatica_SyncController : ControllerBase
    {
        //private readonly IMediator _mediator;
        //public Acumatica_SyncController(IMediator mediator)
        //{
        //    _mediator = mediator;
        //}

        //[Authorize(Roles = "Admin")]
        //[HttpGet]
        //[ProducesResponseType(typeof(OperationResult<bool>), StatusCodes.Status200OK)]
        //public async Task<ActionResult<bool>> Synchronize() 
        //{ 
        //    var request = new AcumaticaSyncCommand();
        //    var response = await _mediator.Send(request);
        //    return Ok(response); 
        //}
    }
}
