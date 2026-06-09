using Azure.Core;
using MediatR;
using Microsoft.AspNetCore.Authorization;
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
using Suppliers.API.Features.Owners.Commands.UpdateReceptionByOwner;
using Suppliers.API.Features.Owners.Dtos;
using Suppliers.API.Features.Owners.Queries.GetBillDetailsByOwner;
using Suppliers.API.Features.Owners.Queries.GetBillsByOwner;
using Suppliers.API.Features.Owners.Queries.GetBillsForCalendarByOwner;
using Suppliers.API.Features.Owners.Queries.GetBillsStatisticByOwner;
using Suppliers.API.Features.Owners.Queries.GetPaymentsByOwner;
using Suppliers.API.Features.Owners.Queries.GetPaymentsForCalendarByOwner;
using Suppliers.API.Features.Owners.Queries.GetPaymentsStatisticByOwner;
using Suppliers.API.Features.Owners.Queries.GetPurchaseOrderDetailsByOwner;
using Suppliers.API.Features.Owners.Queries.GetPurchaseOrdersByOwner;
using Suppliers.API.Features.Owners.Queries.GetPurchaseOrdersForCalendarByOwner;
using Suppliers.API.Features.Owners.Queries.GetPurchaseOrdersStatisticByOwner;
using Suppliers.API.Features.Owners.Queries.GetReceptionsByOwner;
using Suppliers.API.Features.Owners.Queries.GetVendorsByOwner;
using Suppliers.API.Features.Owners.Queries.GetXmlByReceptionByOwner;
using Suppliers.API.Features.Suppliers.Commands.UpdateReceptionBySupplier;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Features.Suppliers.Queries.GetBillsBySupplier;
using Suppliers.API.Features.Suppliers.Queries.GetBillsStatisticBySupplier;
using Suppliers.API.Features.Suppliers.Queries.GetDetails;
using Suppliers.API.Features.Suppliers.Queries.GetPaymentsBySupplier;
using Suppliers.API.Features.Suppliers.Queries.GetPaymentsStatisticBySupplier;
using Suppliers.API.Features.Suppliers.Queries.GetPurchaseOrdersBySupplier;
using Suppliers.API.Features.Suppliers.Queries.GetPurchaseOrdersStatisticBySupplier;
using Suppliers.API.Features.Suppliers.Queries.GetReceptionsBySupplier;
using Suppliers.API.Features.Suppliers.Queries.GetXmlByReceptionBySupplier;
using Suppliers.API.Features.Users.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Services;
using System.Numerics;
using System.Security.Claims;

namespace Suppliers.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OwnersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OwnersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = "Owner")]
        [HttpGet("GetPurchaseOrders")]
        [ProducesResponseType(typeof(OperationResult<IEnumerable<GetPurchaseOrdersByOwnerResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GetPurchaseOrdersByOwnerResponseDto>>> GetPurchaseOrdersByOwner()
        {
            // Extract the user ID from the token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            var query = new GetPurchaseOrdersByOwnerQuery { OwnerUserId = userIdClaim!.Value };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Owner")]
        [HttpGet("GetPurchaseOrderDetails")]
        [ProducesResponseType(typeof(OperationResult<IEnumerable<GetPurchaseOrderDetailsByOwnerResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GetPurchaseOrderDetailsByOwnerResponseDto>>> GetPurchaseOrderDetails([FromQuery] string purchaseOrderId)
        {
            var query = new GetPurchaseOrderDetailsByOwnerQuery { PurchaseOrderId = purchaseOrderId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Owner")]
        [HttpGet("GetBills")]
        [ProducesResponseType(typeof(OperationResult<IEnumerable<GetBillsByOwnerResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GetBillsByOwnerResponseDto>>> GetBillsByOwner()
        {
            // Extract the user ID from the token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            var query = new GetBillsByOwnerQuery { OwnerUserId = userIdClaim!.Value };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Owner")]
        [HttpGet("GetBillDetails")]
        [ProducesResponseType(typeof(OperationResult<IEnumerable<GetBillDetailsByOwnerResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GetBillDetailsByOwnerResponseDto>>> GetBillDetails([FromQuery] string billId)
        {
            var query = new GetBillDetailsByOwnerQuery { BillId = billId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Owner")]
        [HttpGet("GetPayments")]
        [ProducesResponseType(typeof(OperationResult<IEnumerable<GetPaymentsByOwnerResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GetPaymentsByOwnerResponseDto>>> GetPaymentsByOwner()
        {
            // Extract the user ID from the token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            var query = new GetPaymentsByOwnerQuery { OwnerUserId = userIdClaim!.Value };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Owner")]
        [HttpGet("GetPaymentsStatistic")]
        [ProducesResponseType(typeof(OperationResult<GetPaymentsStatisticByOwnerResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<GetPaymentsStatisticByOwnerResponseDto>> GetPaymentsStatisticByOwner()
        {
            // Extract the user ID from the token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            var query = new GetPaymentsStatisticByOwnerQuery { OwnerUserId = userIdClaim!.Value };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Owner")]
        [HttpGet("GetPaymentsForCalendar")]
        [ProducesResponseType(typeof(OperationResult<IEnumerable<GetPaymentsForCalendarByOwnerResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GetPaymentsForCalendarByOwnerResponseDto>>> GetPaymentsForCalendar()
        {
            // Extract the user ID from the token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            var query = new GetPaymentsForCalendarByOwnerQuery { OwnerUserId = userIdClaim!.Value };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Owner")]
        [HttpGet("GetPurchaseOrdersStatistic")]
        [ProducesResponseType(typeof(OperationResult<GetPurchaseOrdersStatisticByOwnerResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<GetPurchaseOrdersStatisticByOwnerResponseDto>> GetPurchaseOrdersStatisticByOwner()
        {
            // Extract the user ID from the token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            var query = new GetPurchaseOrdersStatisticByOwnerQuery { OwnerUserId = userIdClaim!.Value };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Owner")]
        [HttpGet("GetPurchaseOrdersForCalendar")]
        [ProducesResponseType(typeof(OperationResult<IEnumerable<GetPurchaseOrdersForCalendarByOwnerResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GetPurchaseOrdersForCalendarByOwnerResponseDto>>> GetPurchaseOrdersForCalendar()
        {
            // Extract the user ID from the token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            var query = new GetPurchaseOrdersForCalendarByOwnerQuery { OwnerUserId = userIdClaim!.Value };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Owner")]
        [HttpGet("GetBillsStatistic")]
        [ProducesResponseType(typeof(OperationResult<GetBillsStatisticByOwnerResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<GetBillsStatisticByOwnerResponseDto>> GetBillsStatisticByOwner()
        {
            // Extract the user ID from the token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            var query = new GetBillsStatisticByOwnerQuery { OwnerUserId = userIdClaim!.Value };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Owner")]
        [HttpGet("GetBillsForCalendar")]
        [ProducesResponseType(typeof(OperationResult<IEnumerable<GetBillsForCalendarByOwnerResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GetBillsForCalendarByOwnerResponseDto>>> GetBillsForCalendar()
        {
            // Extract the user ID from the token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            var query = new GetBillsForCalendarByOwnerQuery { OwnerUserId = userIdClaim!.Value };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Owner")]
        [HttpGet("GetVendors")]
        [ProducesResponseType(typeof(OperationResult<IEnumerable<GetVendorsByOwnerResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GetVendorsByOwnerResponseDto>>> GetVendorsByOwner()
        {
            // Extract the user ID from the token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            var query = new GetVendorsByOwnerQuery { OwnerUserId = userIdClaim!.Value };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Owner")]
        [HttpPut("receptions/update")]
        [ProducesResponseType(typeof(OperationResult<UpdateReceptionByOwnerResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<UpdateReceptionByOwnerResponseDto>> UpdateReceptionByOwner(IFormFile file, [FromForm] string receptionId)
        {
            // Extract the user ID from the token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            var command = new UpdateReceptionByOwnerCommand
            {
                File = file,
                OwnerUserId = userIdClaim!.Value,
                ReceptionId = receptionId
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [Authorize(Roles = "Owner")]
        [HttpGet("receptions/get")]
        [ProducesResponseType(typeof(OperationResult<IEnumerable<GetReceptionsByOwnerResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GetReceptionsByOwnerResponseDto>>> GetReceptionsByOwner()
        {
            // Extract the user ID from the token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            var query = new GetReceptionsByOwnerQuery { OwnerUserId = userIdClaim!.Value };

            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Owner")]
        [HttpGet("receptions/GetReceptionXml")]
        [ProducesResponseType(typeof(OperationResult<GetXmlByReceptionByOwnerResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<GetXmlByReceptionByOwnerResponseDto>> GetXmlByReceptionIdByOwner([FromQuery] string receptionId)
        {
            var query = new GetXmlByReceptionByOwnerQuery { ReceptionId = receptionId };

            var result = await _mediator.Send(query);
            return Ok(result);
        }

    }
}
