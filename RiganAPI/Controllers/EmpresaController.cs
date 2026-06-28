using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RiganAPI.Repository.Repositorys;
using RiganAPI.Service;

namespace RiganAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpresaController : ControllerBase
    {
        private readonly EmpresaService _empresaService;

        public EmpresaController(EmpresaService repository)
        {
            _empresaService = repository;
        }

        [HttpGet("ObterTodos")]
        public IActionResult ObterEmpresas()
        {
            var listaEmpresas = _empresaService.ObterTodos();
            return Ok(listaEmpresas);
        }

        [HttpGet("ObterPorId")]
        public IActionResult ObterEmpresaPorID(int id)
        {
            var emp = _empresaService.ObterPorId(id);
            return Ok(emp);
        }

        [HttpPost("Criar")]
        public IActionResult CadastrarEmpresas(string nome)
        {
            var result = _empresaService.CadastrarEmpresa(nome);
            if (result)
                return Ok("Empresa cadastrada com sucesso");
            else
                return BadRequest("Erro ao cadastrar a empresa");
        }

        [HttpPut("Atualizar")]

        public IActionResult AtualizarEmpresa(int id, string nome)
        {
            var result = _empresaService.AtualizarEmpresa(id, nome);
            if (result)
                return Ok("Empresa atualizada com sucesso");
            else
                return BadRequest("Erro ao atualizar a empresa");

        }

        [HttpDelete("Deletar")]

        public IActionResult ExcluirEmpresa(int id)
        {
            var empresa = _empresaService.ExcluirEmpresa(id);
            return Ok("Empresa excluida com sucesso");
        }

    }
}
