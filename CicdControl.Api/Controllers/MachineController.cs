using CicdControl.Api.Models;
using CicdControl.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CicdControl.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MachineController : ControllerBase
{
    private readonly IMachineRegistrationService _machineRegistrationService;

    public MachineController(IMachineRegistrationService machineRegistrationService)
    {
        _machineRegistrationService = machineRegistrationService;
    }

    [HttpPost("check-registration")]
    public ActionResult<MachineRegistrationResponse> CheckRegistration([FromBody] MachineRegistrationRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.MachineName))
        {
            return BadRequest(new MachineRegistrationResponse
            {
                MachineName = string.Empty,
                IsRegistered = false,
                Message = "El nombre de la máquina es obligatorio."
            });
        }

        var machineName = request.MachineName.Trim();
        var isRegistered = _machineRegistrationService.IsMachineRegistered(machineName);

        return Ok(new MachineRegistrationResponse
        {
            MachineName = machineName,
            IsRegistered = isRegistered,
            Message = isRegistered
                ? $"La PC {machineName} ya está registrada en el sistema de CICD."
                : $"La PC {machineName} no está registrada en el sistema de CICD."
        });
    }
}
