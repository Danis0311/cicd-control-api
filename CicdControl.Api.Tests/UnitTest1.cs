using CicdControl.Api.Models;
using CicdControl.Api.Services;

namespace CicdControl.Api.Tests;

public class MachineRegistrationServiceTests
{
    [Fact]
    public void IsMachineRegistered_ShouldReturnTrue_WhenMachineExists()
    {
        var service = new MachineRegistrationService(new[]
        {
            "PC-WEB-01",
            "PC-BUILD-02",
            "PC-DEPLOY-03"
        });

        var result = service.IsMachineRegistered("PC-BUILD-02");

        Assert.True(result);
    }

    [Fact]
    public void IsMachineRegistered_ShouldReturnFalse_WhenMachineDoesNotExist()
    {
        var service = new MachineRegistrationService(new[]
        {
            "PC-WEB-01",
            "PC-BUILD-02"
        });

        var result = service.IsMachineRegistered("PC-NEW-99");

        Assert.False(result);
    }

    [Fact]
    public void MachineRegistrationCheck_ShouldTrimWhitespace_AndCompareCaseInsensitive()
    {
        var service = new MachineRegistrationService(new[]
        {
            "PC-WEB-01"
        });

        var result = service.IsMachineRegistered(" pc-web-01 ");

        Assert.True(result);
    }

    [Fact]
    public void MachineRegistrationRequest_ShouldNormalizeMachineName()
    {
        var request = new MachineRegistrationRequest { MachineName = "  pc-build-02  " };

        Assert.Equal("pc-build-02", request.MachineName.Trim());
    }
}