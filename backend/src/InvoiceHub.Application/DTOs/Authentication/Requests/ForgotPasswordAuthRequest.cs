using System.ComponentModel.DataAnnotations;

public sealed record ForgotPasswordAuthRequest(
    [property: Required, EmailAddress, StringLength(254)] string Email);

