using Backend.Application.Common.Models;

namespace Backend.Application.Common.Interfaces;

public interface IEmailQueue
{
    ValueTask EnqueueAsync(EmailMessage message, CancellationToken cancellationToken = default);
}