namespace Portfolio.Api.Models
{
    public class Projeto
    {
        public int Id { get; set; }
        public int AlunoId { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string URL { get; set; }
    }
}
