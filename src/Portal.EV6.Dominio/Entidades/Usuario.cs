namespace Portal.EV6.Dominio.Entidades
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public string Perfil { get; set; } = string.Empty;
        public DateTime DataCriacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public Usuario()
        {
            DataCriacao = DateTime.Now;
        }

        public void AtualizarDataAtualizacao()
        {
            DataAtualizacao = DateTime.Now;
        }
    }
}
