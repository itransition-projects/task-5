namespace Backend.Application.Common.Interfaces;

public interface IVerificationUrlProvider
{
    string BuildVerificationLink(string token);
}
