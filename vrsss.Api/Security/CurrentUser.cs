using vrsss.Api.Entities;

namespace vrsss.Api.Security;

/// <summary>The team member behind this request, filled in by AccessFilter. The activity log reads it.</summary>
public class CurrentUser
{
    public int UserId { get; private set; }
    public string FullName { get; private set; } = "";
    public bool IsKnown => UserId > 0;

    public void Set(User user)
    {
        UserId = user.UserId;
        FullName = user.FullName;
    }
}
