namespace CicdControl.Api.Services;

public interface IMachineRegistrationService
{
    bool IsMachineRegistered(string machineName);
}
