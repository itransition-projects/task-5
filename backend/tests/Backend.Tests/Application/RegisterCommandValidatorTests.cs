using Backend.Application.Features.Auth.Register;

namespace Backend.Tests.Application;

public sealed class RegisterCommandValidatorTests
{
    private readonly RegisterCommandValidator _validator = new();

    [Fact]
    public void Validate_AllowsSingleCharacterPassword()
    {
        var result = _validator.Validate(new RegisterCommand("Alice", "alice@example.com", "1"));

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_RejectsEmptyPassword(string password)
    {
        var result = _validator.Validate(new RegisterCommand("Alice", "alice@example.com", password));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(RegisterCommand.Password));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not-an-email")]
    public void Validate_RejectsInvalidEmail(string email)
    {
        var result = _validator.Validate(new RegisterCommand("Alice", email, "1"));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(RegisterCommand.Email));
    }

    [Fact]
    public void Validate_RejectsTooLongEmail()
    {
        string email = $"{new string('a', 315)}@x.com";

        var result = _validator.Validate(new RegisterCommand("Alice", email, "1"));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(RegisterCommand.Email));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_RejectsEmptyName(string name)
    {
        var result = _validator.Validate(new RegisterCommand(name, "alice@example.com", "1"));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(RegisterCommand.Name));
    }

    [Fact]
    public void Validate_RejectsTooLongName()
    {
        string name = new('a', 256);

        var result = _validator.Validate(new RegisterCommand(name, "alice@example.com", "1"));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(RegisterCommand.Name));
    }
}
