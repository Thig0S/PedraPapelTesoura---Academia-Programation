namespace PedraPapelTesoura;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            ExibirMenu();

            string? opcaoJogador = Jogador.DefinirOpcao(); //arma jogador
            string opcaoComputador = Computador.DefinirOpcao(); //arma computador

            Console.Clear();

            Jogo.VerificarQuemGanhou(opcaoJogador, opcaoComputador);

            if (!DesejaEncerrarPrograma())
            {
                System.Console.WriteLine("Obrigado por jogar!");
                break;
            }
            Console.Clear();
        }
    }
    static void ExibirMenu()
    {
        Console.ForegroundColor = ConsoleColor.DarkBlue;

        Console.WriteLine("-------------------------");
        Console.WriteLine("---Pedra Papel Tesoura---");
        Console.WriteLine("-------------------------");

    }
    public static void ENTER()
    {
        System.Console.WriteLine("Pressione ENTER para continuar!");
        Console.ReadLine();
        Console.Clear();
    }
    public static string DefinirArma(string opcao)
    {
        string arma;

        switch (opcao)
        {
            case "1":
                arma = "PEDRA";
                break;
            case "2":
                arma = "TESOURA";
                break;
            case "3":
                arma = "PAPEL";
                break;
            default:
                arma = "";
                break;
        }
        return arma;
    }
    static bool DesejaEncerrarPrograma()
    {
        System.Console.Write("Deseja jogar novamente? (s/n)");
        string? opcao = Console.ReadLine();

        if (opcao?.ToUpper() != "S")
        {
            return false;
        }
        return true;
    }
}
