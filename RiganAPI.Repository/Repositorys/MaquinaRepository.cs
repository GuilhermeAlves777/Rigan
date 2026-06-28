using RiganAPI.Model;
using RiganAPI.Repository.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace RiganAPI.Repository.Repositorys
{
    public class MaquinaRepository
    {
        private readonly RiganContext _context;

        public MaquinaRepository(RiganContext context)
        {
            _context = context;
        }

        public bool Cadastrar(Maquina m)
        {
            //inserir a base de dados
            _context.Maquina.Add(m);
            return _context.SaveChanges() > 0;
        }

        public List<Maquina> ObterTodos()
        {
            return _context.Maquina.ToList();
        }

        public List<MaquinaDto> ObterTodosComEmpresa()
        {
            return _context.Maquina.Select(
               m => new MaquinaDto {  
                   Id = m.Id,
                   Nome = m.Nome,
                   Codigo = m.Codigo,
                   Empresa = new EmpresaMaquinaDto
                   {
                       Id = m.Empresa.Id,
                       Nome = m.Empresa.Nome
                   }
               }).ToList();
        }

        public MaquinaDto ObterPorIdComEmpresa(int id)
        {
            return _context.Maquina
                .Where(x => x.Id == id)
                .Select(m => new MaquinaDto
                {
                    Id = m.Id,
                    Nome = m.Nome,
                    Codigo = m.Codigo,

                    Empresa = m.Empresa == null
                        ? null
                        : new EmpresaMaquinaDto
                        {
                            Id = m.Empresa.Id,
                            Nome = m.Empresa.Nome
                        }
                })
                .FirstOrDefault();
        }

        public Maquina ObterPorId(int id)
        {
            var maq = _context.Maquina.Where(x => x.Id == id).FirstOrDefault();
            return maq;
        }

        public bool Atualizar()
        {
            return _context.SaveChanges() > 0;
        }

        public bool Excluir(int id)
        {
            var maq = _context.Maquina.Where(x => x.Id == id).FirstOrDefault();

            _context.Maquina.Remove(maq);
            return _context.SaveChanges() > 0;
        }
    }
}
