using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using MyBarber.Api.Controllers;
using MyBarber.Core.Auth;

namespace MyBarber.Tests;

[TestClass]
public sealed class AuthControllerTests
{
    [TestMethod]
    public async Task Register_ReturnsCreatedResponseWhenAccountIsCreated()
    {
        var request = new RegisterRequest
        {
            FullName = "Example Person",
            Email = "person@example.com",
            Phone = "+212600000000",
            Password = "123456"
        };
        var service = new Mock<IAuthService>();
        service.Setup(item => item.RegisterAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(RegistrationResult.Succeeded());
        var controller = new AuthController(new RegisterUserHandler(service.Object), service.Object);

        var result = await controller.Register(request, CancellationToken.None);

        var created = result as ObjectResult;
        Assert.IsNotNull(created);
        Assert.AreEqual(StatusCodes.Status201Created, created.StatusCode);
        Assert.IsInstanceOfType<AuthMessageResponse>(created.Value);
    }

    [TestMethod]
    public async Task Register_ReturnsConflictWhenEmailAlreadyExists()
    {
        var request = ValidRequest();
        var service = new Mock<IAuthService>();
        service.Setup(item => item.RegisterAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(RegistrationResult.EmailAlreadyExists());
        var controller = new AuthController(new RegisterUserHandler(service.Object), service.Object);

        var result = await controller.Register(request, CancellationToken.None);

        var conflict = result as ConflictObjectResult;
        Assert.IsNotNull(conflict);
        Assert.AreEqual(StatusCodes.Status409Conflict, conflict.StatusCode);
    }

    [TestMethod]
    public async Task Register_ReturnsValidationProblemForIdentityValidationErrors()
    {
        var request = ValidRequest();
        var service = new Mock<IAuthService>();
        service.Setup(item => item.RegisterAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(RegistrationResult.ValidationFailed(
                new Dictionary<string, string[]> { ["password"] = ["Password is invalid."] }));
        var controller = new AuthController(new RegisterUserHandler(service.Object), service.Object);

        var result = await controller.Register(request, CancellationToken.None);

        var badRequest = result as BadRequestObjectResult;
        Assert.IsNotNull(badRequest);
        Assert.IsInstanceOfType<ValidationProblemDetails>(badRequest.Value);
    }

    private static RegisterRequest ValidRequest() =>
        new()
        {
            FullName = "Example Person",
            Email = "person@example.com",
            Phone = "+212600000000",
            Password = "123456"
        };
}
