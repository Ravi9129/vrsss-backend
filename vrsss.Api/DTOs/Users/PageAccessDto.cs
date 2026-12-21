namespace vrsss.Api.DTOs.Users;

public class PageAccessDto
{
    public string Page { get; set; } = "";
    public bool Read { get; set; }
    public bool Write { get; set; }
    public bool Delete { get; set; }
}
