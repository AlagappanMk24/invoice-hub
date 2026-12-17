public sealed record LoginChallenge(
    string ChallengeToken, DateTime ExpiresAtUtc, DateTime ResendAvailableAtUtc, string MaskedEmail);