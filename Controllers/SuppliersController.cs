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
using Suppliers.API.Features.Suppliers.Commands.UpdateReceptionBySupplier;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Features.Suppliers.Queries.GetBillDetailsBySupplier;
using Suppliers.API.Features.Suppliers.Queries.GetBillsBySupplier;
using Suppliers.API.Features.Suppliers.Queries.GetBillsStatisticBySupplier;
using Suppliers.API.Features.Suppliers.Queries.GetDetails;
using Suppliers.API.Features.Suppliers.Queries.GetPaymentsBySupplier;
using Suppliers.API.Features.Suppliers.Queries.GetPaymentsStatisticBySupplier;
using Suppliers.API.Features.Suppliers.Queries.GetPurchaseOrderDetailsBySupplier;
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
    public class SuppliersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SuppliersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = "Supplier")]
        [HttpGet("GetPurchaseOrders")]
        [ProducesResponseType(typeof(OperationResult<IEnumerable<GetPurchaseOrdersBySupplierResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GetPurchaseOrdersBySupplierResponseDto>>> GetPurchaseOrdersBySupplier()
        {
            // Extract the user ID from the token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            var query = new GetPurchaseOrdersBySupplierQuery { SupplierUserId = userIdClaim!.Value };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Supplier")]
        [HttpGet("GetPurchaseOrderDetails")]
        [ProducesResponseType(typeof(OperationResult<IEnumerable<GetPurchaseOrderDetailsBySupplierResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GetPurchaseOrderDetailsBySupplierResponseDto>>> GetPurchaseOrderDetails([FromQuery] string purchaseOrderId)
        {
            var query = new GetPurchaseOrderDetailsBySupplierQuery {  PurchaseOrderId = purchaseOrderId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Supplier")]
        [HttpGet("GetBills")]
        [ProducesResponseType(typeof(OperationResult<IEnumerable<GetBillsBySupplierResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GetBillsBySupplierResponseDto>>> GetBillsBySupplier()
        {
            // Extract the user ID from the token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            var query = new GetBillsBySupplierQuery { SupplierUserId = userIdClaim!.Value };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Supplier")]
        [HttpGet("GetBillDetails")]
        [ProducesResponseType(typeof(OperationResult<IEnumerable<GetBillDetailsBySupplierResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GetBillDetailsBySupplierResponseDto>>> GetBillDetails([FromQuery] string billId)
        {
            var query = new GetBillDetailsBySupplierQuery { BillId = billId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Supplier")]
        [HttpGet("GetPayments")]
        [ProducesResponseType(typeof(OperationResult<IEnumerable<GetPaymentsBySupplierResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GetPaymentsBySupplierResponseDto>>> GetPaymentsBySupplier()
        {
            // Extract the user ID from the token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            var query = new GetPaymentsBySupplierQuery { SupplierUserId = userIdClaim!.Value };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Supplier")]
        [HttpGet("GetPaymentsStatistic")]
        [ProducesResponseType(typeof(OperationResult<GetPaymentsStatisticBySupplierResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<GetPaymentsStatisticBySupplierResponseDto>> GetPaymentsStatisticBySupplier()
        {
            // Extract the user ID from the token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            var query = new GetPaymentsStatisticBySupplierQuery { SupplierUserId = userIdClaim!.Value };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Supplier")]
        [HttpGet("GetPurchaseOrdersStatistic")]
        [ProducesResponseType(typeof(OperationResult<GetPurchaseOrdersStatisticBySupplierResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<GetPurchaseOrdersStatisticBySupplierResponseDto>> GetPurchaseOrdersStatisticBySupplier()
        {
            // Extract the user ID from the token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            var query = new GetPurchaseOrdersStatisticBySupplierQuery { SupplierUserId = userIdClaim!.Value };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Supplier")]
        [HttpGet("GetBillsStatistic")]
        [ProducesResponseType(typeof(OperationResult<GetBillsStatisticBySupplierResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<GetBillsStatisticBySupplierResponseDto>> GetBillsStatisticBySupplier()
        {
            // Extract the user ID from the token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            var query = new GetBillsStatisticBySupplierQuery { SupplierUserId = userIdClaim!.Value };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Supplier")]
        [HttpGet("GetDetails")]
        [ProducesResponseType(typeof(OperationResult<IEnumerable<GetDetailsResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GetDetailsResponseDto>>> GetDetails()
        {
            // Extract the user ID from the token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            var query = new GetDetailsQuery { SupplierUserId = userIdClaim!.Value };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Supplier")]
        [HttpPut("receptions/update")]
        [ProducesResponseType(typeof(OperationResult<UpdateReceptionBySupplierResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<UpdateReceptionBySupplierResponseDto>> UpdateReceptionBySupplier(IFormFile file, [FromForm] string receptionId)
        {
            // Extract the user ID from the token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            var command = new UpdateReceptionBySupplierCommand
            {
                File = file,
                SupplierUserId = userIdClaim!.Value,
                ReceptionId = receptionId
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [Authorize(Roles = "Supplier")]
        [HttpGet("receptions/get")]
        [ProducesResponseType(typeof(OperationResult<IEnumerable<GetReceptionsBySupplierResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GetReceptionsBySupplierResponseDto>>> GetReceptionsBySupplier()
        {
            // Extract the user ID from the token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            var query = new GetReceptionsBySupplierQuery { SupplierUserId = userIdClaim!.Value };

            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Supplier")]
        [HttpGet("receptions/GetReceptionXml")]
        [ProducesResponseType(typeof(OperationResult<GetXmlByReceptionBySupplierResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<GetXmlByReceptionBySupplierResponseDto>> GetXmlByReceptionIdBySupplier([FromQuery] string receptionId)
        {
            var query = new GetXmlByReceptionBySupplierQuery { ReceptionId = receptionId };

            var result = await _mediator.Send(query);
            return Ok(result);
        }

    }
}
