using System.ComponentModel.DataAnnotations;

namespace NET_API.Dtos.Nug;

public class LoginRequestDto
{
    [Required]
    public required string Id { get; set; }
    [Required]
    public required string Password { get; set; }
}


public class LoginResponseDto
{
    public string? Token { get; set; }
    public NugUserInfo? User { get; set; }
    public LoginResponseDto(string? token, NugUserInfo? user)
    {
        Token = token;
        User = user;
    }
}

public class NugUserInfo
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public bool IsActive { get; set; }
}