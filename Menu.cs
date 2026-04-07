public class Menu
{
    public List<string> opcoes { get; set; } = ["Leitor", "Livros", "Encerrar programa"];
    public List<string> opcoesLeitor { get; set; } = ["Adicionar", "Listar todos", "Exibir Leitor", "Editar leitor", "Excluir leitor", "Incluir livro", "Editar livro", "Doar", "Remover livro", "Procurar livro"];
    public List<string> opcoesLivro { get; set; } = ["Adicionar", "Listar", "Editar", "Remover"];

    public List<string> MenuPrincipal()
    {
        return opcoes;
    }

    public List<string> MenuLeitor()
    {
        return opcoesLeitor;
    }

    public List<string> MenuLivro()
    {
        return opcoesLivro;
    }
}