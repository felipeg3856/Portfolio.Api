using System.Text.Json.Serialization;

namespace Portfolio.Api.Models
{
    public class Aluno
    {
        public int Id { get; set; }
        public int TurmaId { get; set; }
        public string Nome { get; set; }
        public string AreasDExperiencia { get; set; }
        public string TecnologiasConhecidas { get; set; }
        public string Habilidades { get; set; }


        [JsonIgnore]
        public Turma? Turma { get; set; }

        [JsonIgnore]
        public ICollection<Projeto> Projetos{ get; set; } = new List<Projeto>();
    }
}
