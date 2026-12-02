

using System.Security.Cryptography;
using System.Text;
using Personal.Application.Service.Interface;

namespace Personal.Application.Service;

public class AdminHelperService(
    IConfiguration configuration
) : IAdminHelperService
{
    
    private readonly string adminKey = configuration["ADMIN_KEY"]
            ?? throw new InvalidOperationException("ADMIN_KEY is not configured.");
    // todo: make this into a generic global tag that checks a header.
    
    public bool IsAdmin(string? key)
    {
        if (string.IsNullOrEmpty(key)) return false;

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(key),
            Encoding.UTF8.GetBytes(adminKey)
        );
    }
}