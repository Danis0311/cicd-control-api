namespace CicdControl.Api.Models;

public class MachineRegistrationRequest
{
    private string _machineName = string.Empty;

    public string MachineName
    {
        get => _machineName;
        set => _machineName = value?.Trim() ?? string.Empty;
    }
}
