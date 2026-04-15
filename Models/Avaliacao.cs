namespace copiaSTEAM.Models
{
    /// <summary>
    /// Representa uma avaliação de um jogo feita por um usuário.
    /// </summary>
    public class Avaliacao
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = null!;

        public int JogoId { get; set; }
        public Jogo Jogo { get; set; } = null!;

        public int Nota { get; set; }
    }
}
