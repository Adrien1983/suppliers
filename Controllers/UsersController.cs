using Suppliers.API.Data;
using Suppliers.API.Enums;
using Suppliers.API.Models;
using Suppliers.API.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Suppliers.API.Repositories.User;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using MediatR;
using Suppliers.API.Features.Licenses.Commands;
using Azure.Core;
using Microsoft.AspNetCore.Components.Forms;
using System;
using Suppliers.API.Features.Users.Dtos;
using Suppliers.API.Features.Users.Commands.RegisterUser;
using Suppliers.API.Features.Users.Queries.GetToken;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Licenses.Queries.GetLicenses;
using Suppliers.API.Features.Users.Queries.GetOwners;
using Suppliers.API.Features.Licenses.Commands.DeleteLicenses;
using Suppliers.API.Features.Users.Commands.DeleteUser;
using Suppliers.API.Features.Users.Commands.UpdateUser;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Features.Suppliers.Queries.GetDetails;
using System.Security.Claims;
using Suppliers.API.Features.Users.Queries.GetAdminProfile;
using Suppliers.API.Features.Users.Queries.GetSupplierProfile;
using Suppliers.API.Features.Users.Commands.ChangePassword;
using Suppliers.API.Features.Users.Queries.GetOwnerProfileBySupplier;
using Suppliers.API.Features.Users.Queries.GetOwnerLicenseBySupplier;
using Suppliers.API.Features.Users.Queries.GetOwnerLicense;
using Suppliers.API.Features.Users.Queries.GetAdmin;
using Suppliers.API.Features.Users.Queries.GetOwnerProfile;

namespace Suppliers.API.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [Route("register")]
    [ProducesResponseType(typeof(OperationResult<RegisterUserResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<RegisterUserResponseDto>> Register([FromBody] RegisterUserCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPost]
    [Route("login")]
    [ProducesResponseType(typeof(OperationResult<GetTokenResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<GetTokenResponseDto>> Authenticate([FromBody] GetTokenQuery query)
    {
        var response = await _mediator.Send(query);
        return Ok(response);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("GetOwners")]
    [ProducesResponseType(typeof(OperationResult<IEnumerable<GetOwnerResponseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<GetOwnerResponseDto>>> GetOwners()
    {
        var query = new GetOwnersQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("DeleteUser")]
    [ProducesResponseType(typeof(OperationResult<bool>), StatusCodes.Status200OK)]
    public async Task<ActionResult<bool>> DeleteUser([FromQuery] string userId)
    {
        var command = new DeleteUserCommand { UserId = userId };
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [Authorize(Roles = "Admin,Supplier,Owner")]
    [HttpPut]
    [Route("UpdateUser")]
    [ProducesResponseType(typeof(OperationResult<UpdateUserResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<UpdateUserResponseDto>> UpdateUser([FromBody] UpdateUserCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [Authorize(Roles = "Admin,Supplier,Owner")]
    [HttpPut]
    [Route("ChangePassword")]
    [ProducesResponseType(typeof(OperationResult<bool>), StatusCodes.Status200OK)]
    public async Task<ActionResult<bool>> ChangePassword([FromBody] ChangePasswordCommand command)
    {
        command.User.Id = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)!.Value;
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("GetAdminProfile")]
    [ProducesResponseType(typeof(OperationResult<GetAdminProfileResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<GetAdminProfileResponseDto>> GetAdminProfile()
    {
        // Extract the user ID from the token
        var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

        var query = new GetAdminProfileQuery { AdminId = userIdClaim!.Value };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [Authorize(Roles = "Owner")]
    [HttpGet("GetOwnerProfile")]
    [ProducesResponseType(typeof(OperationResult<GetOwnerProfileResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<GetOwnerProfileResponseDto>> GetOwnerProfile()
    {
        // Extract the user ID from the token
        var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

        var query = new GetOwnerProfileQuery { OwnerId = userIdClaim!.Value };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [Authorize(Roles = "Owner")]
    [HttpGet("GetAdmin")]
    [ProducesResponseType(typeof(OperationResult<GetAdminResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<GetAdminResponseDto>> GetAdmin()
    {
        // Extract the user ID from the token
        //var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

        var query = new GetAdminQuery { };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [Authorize(Roles = "Supplier")]
    [HttpGet("GetSupplierProfile")]
    [ProducesResponseType(typeof(OperationResult<GetSupplierProfileResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<GetSupplierProfileResponseDto>> GetSupplierProfile()
    {
        // Extract the user ID from the token
        var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

        var query = new GetSupplierProfileQuery { SupplierId = userIdClaim!.Value };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [Authorize(Roles = "Supplier")]
    [HttpGet("GetOwnerProfileBySupplier")]
    [ProducesResponseType(typeof(OperationResult<GetOwnerProfileBySupplierResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<GetOwnerProfileBySupplierResponseDto>> GetOwnerProfileBySupplier()
    {
        // Extract the user ID from the token
        var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

        var query = new GetOwnerProfileBySupplierQuery { SupplierId = userIdClaim!.Value };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [Authorize(Roles = "Supplier")]
    [HttpGet("GetOwnerLicenseBySupplier")]
    [ProducesResponseType(typeof(OperationResult<GetOwnerLicenseResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<GetOwnerLicenseResponseDto>> GetOwnerLicenseBySupplier()
    {
        // Extract the user ID from the token
        var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

        var query = new GetOwnerLicenseBySupplierQuery { SupplierId = userIdClaim!.Value };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [Authorize(Roles = "Owner")]
    [HttpGet("GetOwnerLicense")]
    [ProducesResponseType(typeof(OperationResult<GetOwnerLicenseResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<GetOwnerLicenseResponseDto>> GetOwnerLicense()
    {
        // Extract the user ID from the token
        var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

        var query = new GetOwnerLicenseQuery { OwnerId = userIdClaim!.Value };
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}