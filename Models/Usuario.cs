namespace copiaSTEAM.Models
{
    /// <summary>
    /// Representa um usuário do sistema de biblioteca de jogos.
    /// </summary>
    public class Usuario
    {
        public int Id { get; set; }

        public string Email { get; set; } = string.Empty;

        public string Senha { get; set; } = string.Empty;

        // Relacionamento: usuário possui vários jogos na biblioteca.
        public ICollection<Biblioteca> Bibliotecas { get; set; } = new List<Biblioteca>();

        // Relacionamento: usuário pode avaliar vários jogos.
        public ICollection<Avaliacao> Avaliacoes { get; set; } = new List<Avaliacao>();
    }
}
