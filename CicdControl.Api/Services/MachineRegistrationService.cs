namespace CicdControl.Api.Services;

public class MachineRegistrationService : IMachineRegistrationService
{
    private readonly HashSet<string> _registeredMachines;

    public MachineRegistrationService(IEnumerable<string>? registeredMachines = null)
    {
        _registeredMachines = new HashSet<string>(
            (registeredMachines ?? Enumerable.Empty<string>())
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name.Trim()),
            StringComparer.OrdinalIgnoreCase);
    }

    public bool IsMachineRegistered(string machineName)
    {
        if (string.IsNullOrWhiteSpace(machineName))
        {
            return false;
        }

        return _registeredMachines.Contains(machineName.Trim());
    }
}
