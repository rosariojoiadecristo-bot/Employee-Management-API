using WebAPI_Video.Enums;

namespace Employee_Management_API.Dtos
{
    public record CreateFuncionarioDto(string Nome, string Sobrenome, DepartamentoEnum Departamento, TurnoEnum Turno);
    public record UpdateFuncionarioDto(string Nome, string Sobrenome, DepartamentoEnum Departamento, TurnoEnum Turno, bool Ativo);
    public record FuncionarioResponseDto(int Id, string Nome, string Sobrenome, DepartamentoEnum Departamento, TurnoEnum Turno, bool Ativo, DateTime DataDeCriacao, DateTime? DataDeAlteracao);
}
