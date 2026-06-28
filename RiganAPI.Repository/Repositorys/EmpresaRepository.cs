using Microsoft.EntityFrameworkCore;
using RiganAPI.Model;
using RiganAPI.Repository.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace RiganAPI.Repository.Repositorys
{
    public class EmpresaRepository
    {
        private readonly RiganContext _context;

        public EmpresaRepository(RiganContext context)
        {
            _context = context;
        }

        public EmpresaUsuarioDto ObterEmpresaDoUsuario(int usuarioId)
        {
            return _context.Usuarios
                .Where(u => u.ID == usuarioId)
                .Select(u => new EmpresaUsuarioDto
                {
                    Id = u.Empresa.Id,
                    Nome = u.Empresa.Nome
                })
                .FirstOrDefault();
        }

        public List<Empresa> ObterTodos()
        {
            return _context.Empresa.ToList();
        }

        public Empresa ObterPorId(int id)
        {
            var emp = _context.Empresa.Where(x => x.Id == id).FirstOrDefault();
            return emp;
        }

        public List<EmpresaDto> ObterTodosComUsuario()
        {
            return _context.Empresa
                .Select(e => new EmpresaDto
                {
                    Id = e.Id,
                    Nome = e.Nome,
                    Usuarios = e.Usuarios.Select(u => new UsuarioEmpresaDto
                    {
                        ID= u.ID, 
                        Nome = u.Nome
                    }).ToList()
                })
                .ToList();
        }

        public bool Cadastrar(Empresa empresa) {
            _context.Empresa.Add(empresa);
            return _context.SaveChanges() > 0;
        }

        public bool Atualizar()
        {
            return _context.SaveChanges() > 0;
        }

        public bool Excluir(int id)
        {
            var emp = _context.Empresa.Where(x => x.Id == id).FirstOrDefault();

            _context.Empresa.Remove(emp);
            return _context.SaveChanges() > 0;
        }

    }
}
