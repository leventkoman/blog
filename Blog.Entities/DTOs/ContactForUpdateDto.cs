namespace Blog.Entities.DTOs;

public class ContactForUpdateDto: BaseDto
{
    public string Address { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string MapLocation { get; set; }
}