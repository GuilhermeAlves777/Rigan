using Microsoft.AspNetCore.Mvc;
using RiganAPI.Model;
using RiganAPI.Service;

namespace RiganAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaquinaController : ControllerBase
    {
        private readonly MaquinaService _maquinaService;

        public MaquinaController(MaquinaService maquinaService)
        {
            _maquinaService = maquinaService;
        }

        [HttpPost("Criar")]

        public IActionResult CadastrarMaquina(string nome, string cod, int emp)
        {
            var result = _maquinaService.CadastrarMaquina(nome, cod, emp);
            if (result)
                return Ok("Máquina cadastrada com sucesso");
            else
                return BadRequest("Erro ao cadastrar a máquina");
        }

        [HttpGet("ObterTodos")]
        public IActionResult ObterMaquinas()
        {
            var listaMaquinas = _maquinaService.ObterTodosComEmpresa();
            return Ok(listaMaquinas);
        }

        [HttpGet("ObterPorId")]
        public IActionResult ObterEmpresaPorID(int id)
        {
            var maq = _maquinaService.ObterPorId(id);
            return Ok(maq);
        }

        [HttpPut("Atualizar")]

        public IActionResult AtualizarMaquina(int id, string nome, string codigo)
        {
            var result = _maquinaService.AtualizarMaquina(id, nome, codigo);
            if (result)
                return Ok("Máquina atualizada com sucesso");
            else
                return BadRequest("Erro ao atualizar a máquina");

        }

        [HttpDelete("Deletar")]
        public IActionResult ExcluirMaquina(int id)
        {
            var maquina = _maquinaService.ExcluirMaquina(id);
            return Ok("Máquina excluida com sucesso");
        }

    }
}
