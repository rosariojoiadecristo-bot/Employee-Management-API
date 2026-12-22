using Employee_Management_API.Dtos;
using WebAPI_Video.Models;

namespace WebAPI_Video.Service.FuncionarioService
{
    public interface IFuncionarioInterface
    {
        Task<ServiceResponse<List<FuncionarioResponseDto>>> GetFuncionarios(int page = 1, int pageSize = 20);
        Task<ServiceResponse<FuncionarioResponseDto>> CreateFuncionario(CreateFuncionarioDto dto);
        Task<ServiceResponse<FuncionarioResponseDto>> GetFuncionarioById(int id);
        Task<ServiceResponse<FuncionarioResponseDto>> UpdateFuncionario(int id, UpdateFuncionarioDto dto);
        Task<ServiceResponse<bool>> DeleteFuncionario(int id);
        Task<ServiceResponse<FuncionarioResponseDto>> InativaFuncionario(int id);
    }
}
