using Azure.Core;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Suppliers.API.ApiResponses.Bill;
using Suppliers.API.ApiResponses.Check;
using Suppliers.API.ApiResponses.PurchaseOrder;
using Suppliers.API.ApiResponses.Vendor;
using Suppliers.API.Common.Responses;
using Suppliers.API.Data;
using Suppliers.API.Features.Licenses.Commands.AddLicense;
using Suppliers.API.Features.Licenses.Commands.DeleteLicenses;
using Suppliers.API.Features.Licenses.Commands.UpdateLicense;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Licenses.Queries.GetLicenseByOwner;
using Suppliers.API.Features.Licenses.Queries.GetLicenses;
using Suppliers.API.Features.Users.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Services;
using System.Numerics;

namespace Suppliers.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LicensesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LicensesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ProducesResponseType(typeof(OperationResult<CreateLicenseResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<CreateLicenseResponseDto>> CreateLicense([FromBody]CreateLicenseCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("update")]
        [ProducesResponseType(typeof(OperationResult<UpdateLicenseResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<UpdateLicenseResponseDto>> UpdateLicense([FromBody] UpdateLicenseCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("delete")]
        [ProducesResponseType(typeof(OperationResult<bool>), StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> DeleteLicense([FromBody] DeleteLicenseRequestDto request)
        {
            var command = new DeleteLicensesCommand { OwnerUserIds = request.Ids };
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("GetByOwner")]
        [ProducesResponseType(typeof(OperationResult<GetLicenseResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<GetLicenseResponseDto>> GetLicenseByOwnerId([FromQuery] string ownerUserId)
        { 
            var query = new GetLicenseByOwnerQuery { OwnerUserId = ownerUserId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("get")]
        [ProducesResponseType(typeof(OperationResult<IEnumerable<GetLicenseResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GetLicenseResponseDto>>> GetLicenses()
        {
            var query = new GetLicensesQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
