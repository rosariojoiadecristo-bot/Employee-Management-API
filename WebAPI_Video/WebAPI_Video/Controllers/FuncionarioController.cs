using Employee_Management_API.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI_Video.Models;
using WebAPI_Video.Service.FuncionarioService;

namespace WebAPI_Video.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FuncionarioController : ControllerBase
    {
        private readonly IFuncionarioInterface funcionarioInterface;
        public FuncionarioController(IFuncionarioInterface funcionarioInterface)
        {
            this.funcionarioInterface = funcionarioInterface;     
        }

        [HttpGet("ListarTodosFuncionarios")]
        public async Task<ActionResult<ServiceResponse<List<FuncionarioResponseDto>>>> GetFuncionarios()
        {
            var result = await this.funcionarioInterface.GetFuncionarios();
            return result.Sucesso ? Ok(result) : StatusCode(StatusCodes.Status500InternalServerError, result);
        }

        [HttpGet("{id:int}/ConsultarFuncionario")]
        public async Task<ActionResult<ServiceResponse<FuncionarioResponseDto>>> GetFuncionarioById(int id)
        {
            var result = await this.funcionarioInterface.GetFuncionarioById(id);
            return result.Sucesso ? Ok(result) : NotFound(result);
        }

        [HttpPost("CadastrarFuncionario")]
        public async Task<ActionResult<ServiceResponse<FuncionarioResponseDto>>> CreateFuncionario(CreateFuncionarioDto dto)
        {
            var result = await this.funcionarioInterface.CreateFuncionario(dto);
            if (!result.Sucesso || result.Dados is null)
                return BadRequest(result);

            return CreatedAtAction(nameof(GetFuncionarioById), new { id = result.Dados.Id }, result);
        }

        [HttpPut("{id:int}/AtualizarFuncionario")]
        public async Task<ActionResult<ServiceResponse<FuncionarioResponseDto>>> UpdateFuncionario(int id, UpdateFuncionarioDto dto)
        {
            var result = await this.funcionarioInterface.UpdateFuncionario(id, dto);
            return result.Sucesso ? Ok(result) : NotFound(result);
        }

        [HttpPatch("{id:int}/DesativarFuncionario")]
        public async Task<ActionResult<ServiceResponse<FuncionarioResponseDto>>> InativaFuncionario(int id)
        {
            var result = await this.funcionarioInterface.InativaFuncionario(id);
            return result.Sucesso ? Ok(result) : NotFound(result);
        }

        [HttpDelete("{id:int}/EliminarFuncionario")]
        public async Task<ActionResult<ServiceResponse<bool>>> DeleteFuncionario(int id)
        {
            var result = await this.funcionarioInterface.DeleteFuncionario(id);
            return result.Sucesso ? Ok(result) : NotFound(result);
        }
    }
}
