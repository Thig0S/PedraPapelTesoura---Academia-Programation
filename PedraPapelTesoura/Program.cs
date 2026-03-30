using System.Security.Cryptography;

namespace PedraPapelTesoura;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            ExibirMenu();

            string? opcaoJogador = DefinirOpcaoJogador(); //arma jogador
            string opcaoComputador = Convert.ToString(RandomNumberGenerator.GetInt32(0, 3) + 1); //arma computador

            opcaoJogador = DefinirArma(opcaoJogador);
            opcaoComputador = DefinirArma(opcaoComputador);

            Console.Clear();

            VerificarQuemGanhou(opcaoJogador, opcaoComputador);

            if (!DesejaEncerrarPrograma())
            {
                System.Console.WriteLine("Obrigado por jogar!");
                break;
            }
        }
    }

    static void ExibirMenu()
    {
        Console.WriteLine("-------------------------");
        Console.WriteLine("---Pedra Papel Tesoura---");
        Console.WriteLine("-------------------------");
    }
    static string DefinirOpcaoJogador()
    {
        string? opcaoJogador;
        while (true)
        {
            System.Console.WriteLine("Digite uma das opções abaixo: ");
            System.Console.WriteLine("1 - Pedra");
            System.Console.WriteLine("2 - Tesoura");
            System.Console.WriteLine("3 - Papel");
            System.Console.Write("Opção: ");
            opcaoJogador = Console.ReadLine(); //cara pode n digitar nd

            if (opcaoJogador == "1" || opcaoJogador == "2" || opcaoJogador == "3")
                break;

            System.Console.WriteLine("Digite uma opção valida");
            System.Console.WriteLine("");
        }
        return opcaoJogador;
    }
    static void VerificarQuemGanhou(string opcaoJogador, string opcaoComputador)
    {
        if (opcaoJogador == "PEDRA" && opcaoComputador == "TESOURA" || opcaoJogador == "TESOURA" && opcaoComputador == "PAPEL" || opcaoJogador == "PAPEL" && opcaoComputador == "PEDRA")
        {
            System.Console.WriteLine("-----------------");
            System.Console.WriteLine("O jogador ganhou!");
            System.Console.WriteLine($"Voce escolheu: {opcaoJogador} e o computador escolheu: {opcaoComputador}");
            System.Console.WriteLine("-----------------");
        }
        else if (opcaoComputador == "PEDRA" && opcaoJogador == "TESOURA" || opcaoComputador == "TESOURA" && opcaoJogador == "PAPEL" || opcaoComputador == "PAPEL" && opcaoJogador == "PEDRA")
        {
            System.Console.WriteLine("-----------------");
            System.Console.WriteLine("Computador Venceu!");
            System.Console.WriteLine($"Voce escolheu: {opcaoJogador} e o computador escolheu: {opcaoComputador}");
            System.Console.WriteLine("-----------------");

        }
        else
        {
            System.Console.WriteLine("-----------------");
            System.Console.WriteLine("O jogo deu um empate");
            System.Console.WriteLine($"Voce escolheu: {opcaoJogador} e o computador escolheu: {opcaoComputador}");
            System.Console.WriteLine("-----------------");
        }
        ENTER();
    }
    static void ENTER()
    {
        System.Console.WriteLine("Pressione ENTER para continuar!");
        Console.ReadLine();
        Console.Clear();
    }
    static string DefinirArma(string s)
    {
        string arma;

        switch (s)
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
