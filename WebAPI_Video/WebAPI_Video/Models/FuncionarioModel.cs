using System.ComponentModel.DataAnnotations;
using WebAPI_Video.Enums;

namespace WebAPI_Video.Models
{
    public class FuncionarioModel
    {
        [Key]
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Sobrenome { get; set; }
        public DepartamentoEnum Departamento { get; set; }
        public bool Ativo { get; set; }
        public TurnoEnum Turno { get; set; }
        public DateTime DataDeCriacao { get; set; } = DateTime.UtcNow;
        public DateTime? DataDeAlteracao { get; set; } = DateTime.UtcNow;

    }
}
