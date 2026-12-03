using System.Text.Json.Serialization;

namespace Portfolio.Api.Models
{
    public class Turma
    {
        public int Id { get; set; }
        public string NomeTurma { get; set; }
        public string Professor { get; set; }

        [JsonIgnore]
        public ICollection<Aluno> Alunos { get; set; } = new List<Aluno>();

    }
}
