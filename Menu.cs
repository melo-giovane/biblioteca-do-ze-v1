public class Menu
{
    List<string> opcoes = ["Leitor", "Livros", "Sair"];
    List<string> opcoesLeitor = ["Adicionar", "Listar todos", "Exibir Leitor", "Editar leitor", "Excluir leitor", "Incluir livro", "Editar livro", "Doar", "Remover livro", "Procurar livro", "Voltar"];
    List<string> opcoesLivro = ["Adicionar", "Listar", "Editar", "Remover", "Voltar"];

    private short ExibirMenu(List<string> opcoes)
    {
        while (true)
        {
            Console.WriteLine("\n--- MENU ---");
            for (int i = 0; i < opcoes.Count; i++)
            {
                if (i == opcoes.Count - 1)
                    Console.WriteLine($"0 - {opcoes[i]}");
                else
                    Console.WriteLine($"{i + 1} - {opcoes[i]}");
            }

            Console.Write("Escolha uma opção: ");
            if (short.TryParse(Console.ReadLine(), out short opcaoEscolhida))
            {
                if (opcaoEscolhida >= 0 && opcaoEscolhida < opcoes.Count)
                    return opcaoEscolhida;
            }
            Console.WriteLine("Opção inválida!");
        }
    }

    public short MenuPrincipal() => ExibirMenu(opcoes);
    public short MenuLeitor() => ExibirMenu(opcoesLeitor);
    public short MenuLivro() => ExibirMenu(opcoesLivro);
}