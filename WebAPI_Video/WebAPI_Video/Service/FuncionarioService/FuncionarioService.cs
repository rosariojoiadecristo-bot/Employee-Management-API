using Employee_Management_API.Dtos;
using Microsoft.EntityFrameworkCore;
using WebAPI_Video.DataContext;
using WebAPI_Video.Models;

namespace WebAPI_Video.Service.FuncionarioService
{
    public class FuncionarioService : IFuncionarioInterface
    {
        private readonly ApplicationDbContext context;
        private readonly ILogger<FuncionarioService> logger;

        public FuncionarioService(ApplicationDbContext context, ILogger<FuncionarioService> logger)
        {      
            this.context = context;
            this.logger = logger;
        }

        public async Task<ServiceResponse<FuncionarioResponseDto>> CreateFuncionario(CreateFuncionarioDto dto)
        {
            var response = new ServiceResponse<FuncionarioResponseDto>();

            try
            {
                var novoFuncionario = new FuncionarioModel
                {
                    Nome = dto.Nome.Trim(),
                    Sobrenome = dto.Sobrenome.Trim(),
                    Departamento = dto.Departamento,
                    Turno = dto.Turno,
                    Ativo = true,
                    DataDeCriacao = DateTime.UtcNow
                };

                this.context.Funcionarios.Add(novoFuncionario);
                await this.context.SaveChangesAsync();

                response.Dados = MapToDto(novoFuncionario);
                response.Mensagem = "Funcionário criado com sucesso.";
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "Erro ao criar funcionário.");
                response.Sucesso = false;
                response.Mensagem = "Erro interno ao criar funcionário.";
            }

            return response;
        }

        public async Task<ServiceResponse<bool>> DeleteFuncionario(int id)
        {
            var response = new ServiceResponse<bool>();

            try
            {
                var funcionario = await this.context.Funcionarios.FirstOrDefaultAsync(x => x.Id == id);
                if (funcionario is null)
                {
                    response.Sucesso = false;
                    response.Mensagem = "Funcionário não localizado.";
                    return response;
                }

                this.context.Funcionarios.Remove(funcionario);
                await this.context.SaveChangesAsync();

                response.Dados = true;
                response.Mensagem = "Funcionário removido com sucesso.";
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "Erro ao remover funcionário {Id}.", id);
                response.Sucesso = false;
                response.Mensagem = "Erro interno ao remover funcionário.";
            }

            return response;
        }

        public async Task<ServiceResponse<FuncionarioResponseDto>> GetFuncionarioById(int id)
        {
            var response = new ServiceResponse<FuncionarioResponseDto>();

            try
            {
                var funcionario = await this.context.Funcionarios
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (funcionario is null)
                {
                    response.Sucesso = false;
                    response.Mensagem = "Funcionário não localizado.";
                    return response;
                }

                response.Dados = MapToDto(funcionario);
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "Erro ao buscar funcionário {Id}.", id);
                response.Sucesso = false;
                response.Mensagem = "Erro interno ao buscar funcionário.";
            }

            return response;
        }

        public async Task<ServiceResponse<List<FuncionarioResponseDto>>> GetFuncionarios(int page = 1, int pageSize = 20)
        {
            var response = new ServiceResponse<List<FuncionarioResponseDto>>();

            try
            {
                page = Math.Max(1, page);
                pageSize = Math.Clamp(pageSize, 1, 100);

                var funcionarios = await this.context.Funcionarios
                    .AsNoTracking()
                    .OrderBy(x => x.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                response.Dados = funcionarios.Select(MapToDto).ToList();
                if (response.Dados.Count == 0)
                    response.Mensagem = "Nenhum dado encontrado.";
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "Erro ao listar funcionários.");
                response.Sucesso = false;
                response.Mensagem = "Erro interno ao listar funcionários.";
            }

            return response;
        }

        public async Task<ServiceResponse<FuncionarioResponseDto>> InativaFuncionario(int id)
        {
            var response = new ServiceResponse<FuncionarioResponseDto>();

            try
            {
                var funcionario = await this.context.Funcionarios.FirstOrDefaultAsync(x => x.Id == id);
                if (funcionario is null)
                {
                    response.Sucesso = false;
                    response.Mensagem = "Funcionário não localizado.";
                    return response;
                }

                funcionario.Ativo = false;
                funcionario.DataDeAlteracao = DateTime.UtcNow;

                await this.context.SaveChangesAsync();

                response.Dados = MapToDto(funcionario);
                response.Mensagem = "Funcionário inativado com sucesso.";
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "Erro ao inativar funcionário {Id}.", id);
                response.Sucesso = false;
                response.Mensagem = "Erro interno ao inativar funcionário.";
            }

            return response;
        }

        public async Task<ServiceResponse<FuncionarioResponseDto>> UpdateFuncionario(int id, UpdateFuncionarioDto dto)
        {
            var response = new ServiceResponse<FuncionarioResponseDto>();

            try
            {
                var funcionario = await this.context.Funcionarios.FirstOrDefaultAsync(x => x.Id == id);
                if (funcionario is null)
                {
                    response.Sucesso = false;
                    response.Mensagem = "Funcionário não localizado.";
                    return response;
                }

                funcionario.Nome = dto.Nome.Trim();
                funcionario.Sobrenome = dto.Sobrenome.Trim();
                funcionario.Departamento = dto.Departamento;
                funcionario.Turno = dto.Turno;
                funcionario.Ativo = dto.Ativo;
                funcionario.DataDeAlteracao = DateTime.UtcNow;

                await this.context.SaveChangesAsync();

                response.Dados = MapToDto(funcionario);
                response.Mensagem = "Funcionário atualizado com sucesso.";
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "Erro ao atualizar funcionário {Id}.", id);
                response.Sucesso = false;
                response.Mensagem = "Erro interno ao atualizar funcionário.";
            }

            return response;
        }

        private static FuncionarioResponseDto MapToDto(FuncionarioModel f) => new(f.Id, f.Nome, f.Sobrenome, f.Departamento, f.Turno, f.Ativo, f.DataDeCriacao, f.DataDeAlteracao);
    }
}
