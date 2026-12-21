namespace vrsss.Api.Interfaces.Forms;

/// <summary>A public form with a hidden field. People never see it, so a value means a bot filled the form.</summary>
public interface IBotCheckedForm
{
    string? BotCheck { get; }
}
