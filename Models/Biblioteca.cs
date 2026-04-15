namespace copiaSTEAM.Models
{
    /// <summary>
    /// Representa a associação entre usuário e jogo na biblioteca.
    /// </summary>
    public class Biblioteca
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = null!;

        public int JogoId { get; set; }
        public Jogo Jogo { get; set; } = null!;
    }
}
