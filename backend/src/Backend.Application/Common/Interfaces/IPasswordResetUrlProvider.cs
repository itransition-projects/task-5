namespace Backend.Application.Common.Interfaces;

public interface IPasswordResetUrlProvider
{
    string BuildPasswordResetLink(string token);
}