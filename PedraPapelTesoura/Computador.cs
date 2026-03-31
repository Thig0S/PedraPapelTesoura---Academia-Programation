using System.Security.Cryptography;

namespace PedraPapelTesoura;

class Computador
{
    public static string DefinirOpcao()
    {
        string s = Convert.ToString(RandomNumberGenerator.GetInt32(0, 3) + 1);
        s = Program.DefinirArma(s);
        return s;
    }
}
