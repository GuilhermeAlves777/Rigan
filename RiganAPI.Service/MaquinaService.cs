using RiganAPI.Model;
using RiganAPI.Repository.DTOs;
using RiganAPI.Repository.Repositorys;
using System;
using System.Collections.Generic;
using System.Text;

namespace RiganAPI.Service
{
    public class MaquinaService
    {
        private readonly MaquinaRepository _maquinaRepository;
        private readonly EmpresaRepository _empresaRepository;

        public MaquinaService(MaquinaRepository repository, EmpresaRepository empresaRepository)
        {
            _maquinaRepository = repository;
            _empresaRepository = empresaRepository;
        }

        public bool CadastrarMaquina(string nome, string cod, int emp)
        {
            var empresa = _empresaRepository.ObterPorId(emp);

            if (empresa == null)
                throw new Exception("Empresa não existe no sistema");

            var maq = _maquinaRepository.ObterTodos();
            var codigoExiste = maq.Any(x => x.Codigo == cod && x.EmpresaId == emp);

            if (codigoExiste)
                throw new Exception("Já existe uma máquina com esse código nessa empresa");

            var maquina = new Maquina()
            {
               Nome = nome,
               Codigo = cod,
               EmpresaId = emp
            };

            var result = _maquinaRepository.Cadastrar(maquina);
            return result;
        }

        public List<Maquina> ObterTodos()
        {
            var listaMaquina = _maquinaRepository.ObterTodos();
            return listaMaquina;
        }

        public List<MaquinaDto> ObterTodosComEmpresa()
        {
            var listaMaquina = _maquinaRepository.ObterTodosComEmpresa();
            return listaMaquina;
        }

        public MaquinaDto? ObterPorId(int id)
        {
            var result = _maquinaRepository.ObterPorIdComEmpresa(id);

            if (result == null)
                throw new Exception("Essa maquina não existe dentro do sistema");
            
            return result;
        }

        public bool AtualizarMaquina(int id, string nome, string cod)
        {
            var maq = _maquinaRepository.ObterPorId(id);

            if (maq == null)
                throw new Exception("A máquina não existe dentro do sistema");

            maq.Nome = nome;
            maq.Codigo = cod;

            var result = _maquinaRepository.Atualizar();
            return result;
        }

        public bool ExcluirMaquina(int id)
        {
            var maquina = _maquinaRepository.ObterTodos();

            var maq = maquina.FirstOrDefault(x => x.Id == id);

            if (maq == null )
                throw new Exception("Essa máquina não existe no sistema");
            
            var result = _maquinaRepository.Excluir(id);
            return result;
        }

    }
}
