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
using Suppliers.API.Features.Settings.Commands.AddSetting;
using Suppliers.API.Features.Settings.Commands.DeleteSettings;
using Suppliers.API.Features.Settings.Commands.UpdateSetting;
using Suppliers.API.Features.Settings.Dtos;
using Suppliers.API.Features.Settings.Queries.GetSettings;

namespace Suppliers.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SettingsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SettingsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ProducesResponseType(typeof(OperationResult<CreateSettingResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<CreateSettingResponseDto>> CreateSetting([FromBody] CreateSettingCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("update")]
        [ProducesResponseType(typeof(OperationResult<UpdateSettingResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<UpdateSettingResponseDto>> UpdateSetting([FromBody] UpdateSettingCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("get")]
        [ProducesResponseType(typeof(OperationResult<IEnumerable<GetSettingResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GetSettingResponseDto>>> GetSettings()
        {
            var query = new GetSettingsQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("delete")]
        [ProducesResponseType(typeof(OperationResult<bool>), StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> DeleteSetting([FromBody] DeleteSettingRequestDto request)
        {
            var command = new DeleteSettingsCommand {  SettingIds = request.Ids };
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
