using System.ComponentModel.DataAnnotations;
using Moq;
using MyBarber.Core.Auth;

namespace MyBarber.Tests;

[TestClass]
public sealed class RegistrationTests
{
    [TestMethod]
    public void RegisterRequest_RejectsWhitespaceRequiredFields()
    {
        var request = new RegisterRequest
        {
            FullName = "   ",
            Email = "person@example.com",
            Phone = "   ",
            Password = "123456"
        };

        var errors = Validate(request);

        Assert.IsTrue(errors.Any(error => error.MemberNames.Contains(nameof(RegisterRequest.FullName))));
        Assert.IsTrue(errors.Any(error => error.MemberNames.Contains(nameof(RegisterRequest.Phone))));
    }

    [TestMethod]
    public void RegisterRequest_RejectsInvalidEmailAndPasswordShorterThanFrontendMinimum()
    {
        var request = new RegisterRequest
        {
            FullName = "Example Person",
            Email = "not-an-email",
            Phone = "+212600000000",
            Password = "12345"
        };

        var errors = Validate(request);

        Assert.IsTrue(errors.Any(error => error.MemberNames.Contains(nameof(RegisterRequest.Email))));
        Assert.IsTrue(errors.Any(error => error.MemberNames.Contains(nameof(RegisterRequest.Password))));
    }

    [TestMethod]
    public void RegisterRequest_AcceptsCurrentFrontendRegistrationFields()
    {
        var request = new RegisterRequest
        {
            FullName = "Example Person",
            Email = "person@example.com",
            Phone = "+212600000000",
            Password = "123456"
        };

        var errors = Validate(request);

        Assert.IsEmpty(errors);
    }

    [TestMethod]
    public async Task RegisterUserHandler_DelegatesRegistrationAndReturnsServiceResult()
    {
        var request = new RegisterRequest
        {
            FullName = "Example Person",
            Email = "person@example.com",
            Phone = "+212600000000",
            Password = "123456"
        };
        var expected = RegistrationResult.Succeeded();
        using var cancellationSource = new CancellationTokenSource();
        var registrationService = new Mock<IRegistrationService>();
        registrationService
            .Setup(service => service.RegisterAsync(request, cancellationSource.Token))
            .ReturnsAsync(expected);
        var handler = new RegisterUserHandler(registrationService.Object);

        var actual = await handler.HandleAsync(request, cancellationSource.Token);

        Assert.AreSame(expected, actual);
        registrationService.Verify(
            service => service.RegisterAsync(request, cancellationSource.Token),
            Times.Once);
    }

    private static List<ValidationResult> Validate(RegisterRequest request)
    {
        var errors = new List<ValidationResult>();
        Validator.TryValidateObject(request, new ValidationContext(request), errors, validateAllProperties: true);
        return errors;
    }
}
