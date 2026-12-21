namespace vrsss.Application.Interfaces.External;

public interface IPasswordService
{
    string Hash(string password);
    bool Verify(string hash, string password);
}
