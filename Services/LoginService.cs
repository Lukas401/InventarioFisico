using System.Security.Cryptography;
using System.Text;

namespace NovoControle.Services;

public class LoginService
{
    private readonly IConfiguration _configuration;

    public LoginService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public bool Validar(string usuario, string senha)
    {
        var usuarioConfigurado =
            _configuration["LoginAdmin:Usuario"];

        var hashConfigurado =
            _configuration["LoginAdmin:SenhaHash"];

        if (string.IsNullOrWhiteSpace(usuarioConfigurado) ||
            string.IsNullOrWhiteSpace(hashConfigurado))
            return false;

        byte[] hashEsperado;

        try
        {
            hashEsperado = Convert.FromHexString(hashConfigurado);
        }
        catch (FormatException)
        {
            return false;
        }

        var hashInformado = SHA256.HashData(
            Encoding.UTF8.GetBytes(senha));

        return usuario == usuarioConfigurado &&
               hashEsperado.Length == hashInformado.Length &&
               CryptographicOperations.FixedTimeEquals(
                   hashEsperado, hashInformado);
    }
}