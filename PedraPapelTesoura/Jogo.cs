namespace PedraPapelTesoura;

class Jogo
{
    public static void VerificarQuemGanhou(string opcaoJogador, string opcaoComputador)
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
        Program.ENTER();
    }
}
