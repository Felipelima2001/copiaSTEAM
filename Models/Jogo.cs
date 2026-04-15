using copiaSTEAM.Enums;

namespace copiaSTEAM.Models
{
    /// <summary>
    /// Representa um jogo disponível no catálogo da plataforma.
    /// </summary>
    public class Jogo
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public decimal Preco { get; set; }

        public Categoria Categoria { get; set; }

        // Relacionamento: jogo pode estar em várias bibliotecas de usuários.
        public ICollection<Biblioteca> Bibliotecas { get; set; } = new List<Biblioteca>();

        // Relacionamento: jogo pode ter várias avaliações.
        public ICollection<Avaliacao> Avaliacoes { get; set; } = new List<Avaliacao>();
    }
}
