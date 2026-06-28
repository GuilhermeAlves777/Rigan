using RiganAPI.Model;
using RiganAPI.Repository.Repositorys;
using RiganAPI.Repository.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace RiganAPI.Service
{
    public class EmpresaService
    {
        public readonly EmpresaRepository _empresaRepository;

        public EmpresaService( EmpresaRepository repository)
        {
           _empresaRepository = repository;
        }

        public List<EmpresaDto> ObterTodos()
        {
            var listaEmpresa = _empresaRepository.ObterTodosComUsuario();
            return listaEmpresa;
        }

        public bool CadastrarEmpresa(string nome)
        {
            var emp = new Empresa()
            {
                Nome = nome
            };

            var result = _empresaRepository.Cadastrar(emp);
            return result;
        }

        public bool AtualizarEmpresa(int id, string nome)
        {
            var emp = _empresaRepository.ObterPorId(id);

            if (emp == null)
                throw new Exception("A empresa não existe dentro do sistema");

            emp.Nome = nome;

            var result = _empresaRepository.Atualizar();
            return result;
        }

        public Empresa? ObterPorId(int id)
        {
            var result = _empresaRepository.ObterPorId(id);
            return result;
        }

        public bool ExcluirEmpresa(int id)
        {
            var empresa = _empresaRepository.ObterTodosComUsuario();

            var emp = empresa.FirstOrDefault(x => x.Id == id);

            if (emp?.Usuarios.Count() > 0) {    
                throw new Exception ("Essa empresa possui funcionários cadastrados");
            }

            var result = _empresaRepository.Excluir(id);
            return result;
        }
    }
}
