using NET_API.Models.Nug;
using System.ComponentModel.DataAnnotations;

namespace NET_API.Dtos.Nug;


public class CreateUserDto
{
    [Required]
    public required string Id { get; set; }
    [Required]
    public required string Name { get; set; }
    [Required]
    public required string Password { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
}
public class UpdateUserDto
{
    public Guid UUID { get; set; }
    public string? Id { get; set; }
    public string? Name { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// 使用者
/// </summary>
public class UserDto
{
    public Guid UUID { get; set; }
    public string? Id { get; set; }
    public string? Name { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; }

    public UserDto(NugUser user)
    {
        UUID = user.UUID;
        Id = user.Id;
        Name = user.Name;
        Phone = user.Phone;
        Address = user.Address;
        IsActive = user.IsActive;
    }
}
