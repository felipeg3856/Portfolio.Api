namespace Portfolio.Api.Models
{
    public class Aluno
    {
        public int Id { get; set; }
        public int TurmaId { get; set; }
        public string AreasDExperiencia { get; set; }
        public string TecnologiasConhecidas { get; set; }
        public string Habilidades { get; set; }
        public Turma? Turma { get; set; }
    }
}
