namespace PedraPapelTesoura;

class Jogador
{
    public static string DefinirOpcao()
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
        opcaoJogador = Program.DefinirArma(opcaoJogador);
        return opcaoJogador;
    }
}
