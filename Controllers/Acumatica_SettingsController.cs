using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.AcumaticaSettings.Commands.AddAcumaticaSetting;
using Suppliers.API.Features.AcumaticaSettings.Commands.DeleteAcumaticaSettings;
using Suppliers.API.Features.AcumaticaSettings.Commands.UpdateAcumaticaSetting;
using Suppliers.API.Features.AcumaticaSettings.Dtos;
using Suppliers.API.Features.AcumaticaSettings.Queries.GetAcumaticaSetting;
using Suppliers.API.Features.AcumaticaSettings.Queries.GetAcumaticaSettingByOwner;
using Suppliers.API.Features.Licenses.Dtos;

namespace Suppliers.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Acumatica_SettingsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public Acumatica_SettingsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ProducesResponseType(typeof(OperationResult<CreateAcumaticaSettingResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<CreateAcumaticaSettingResponseDto>> CreateAcumaticaSetting([FromBody] CreateAcumaticaSettingCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("update")]
        [ProducesResponseType(typeof(OperationResult<UpdateAcumaticaSettingResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<UpdateAcumaticaSettingResponseDto>> UpdateAcumaticaSetting([FromBody] UpdateAcumaticaSettingCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("GetByOwner")]
        [ProducesResponseType(typeof(OperationResult<GetAcumaticaSettingResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<GetAcumaticaSettingResponseDto>> GetAcumaticaSettingByOwnerId([FromQuery] string ownerUserId)
        {
            var query = new GetAcumaticaSettingByOwnerQuery { OwnerUserId = ownerUserId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("get")]
        [ProducesResponseType(typeof(OperationResult<IEnumerable<GetAcumaticaSettingResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GetAcumaticaSettingResponseDto>>> GetAcumaticaSettings()
        {
            var query = new GetAcumaticaSettingsQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("delete")]
        [ProducesResponseType(typeof(OperationResult<bool>), StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> DeleteAcumaticaSetting([FromBody] DeleteAcumaticaSettingRequestDto request)
        {
            var command = new DeleteAcumaticaSettingsCommand { OwnerUserIds = request.Ids };
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
