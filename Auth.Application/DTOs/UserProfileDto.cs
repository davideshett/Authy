namespace Auth.Application.DTOs;

public record UserProfileDto(
    Guid UserId,
    string Email,
    string FirstName,
    string LastName);