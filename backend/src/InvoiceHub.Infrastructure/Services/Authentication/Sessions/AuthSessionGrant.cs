using InvoiceHub.Application.Models.Authentication;
using InvoiceHub.Domain.Entities.Identity;

namespace InvoiceHub.Infrastructure.Services.Authentication.Sessions;

public sealed record AuthSessionGrant(AuthSession Session, AuthSessionRecord Record);
