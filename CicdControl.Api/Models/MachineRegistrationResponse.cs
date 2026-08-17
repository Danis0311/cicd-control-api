namespace CicdControl.Api.Models;

public class MachineRegistrationResponse
{
    public string MachineName { get; set; } = string.Empty;
    public bool IsRegistered { get; set; }
    public string Message { get; set; } = string.Empty;
}
