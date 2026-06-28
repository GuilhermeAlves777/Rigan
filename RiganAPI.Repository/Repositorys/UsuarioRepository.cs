using Microsoft.EntityFrameworkCore.Diagnostics;
using RiganAPI.Model;
using RiganAPI.Repository.DTOs;
using System.Reflection.Metadata.Ecma335;

namespace RiganAPI.Repository.Repositorys
{
    public class UsuarioRepository
    {
        private readonly RiganContext _context;

        public UsuarioRepository(RiganContext context)
        {
              _context = context;
        }

        public bool Cadastrar(Usuario c)
        {
            //inserir a base de dados
            _context.Usuarios.Add(c);
            return _context.SaveChanges() > 0;
        }

         public List<Usuario> ObterTodos()
         {
            return _context.Usuarios.ToList();
         }

         public List<UsuarioDto> ObterTodosComEmpresa()
         {
             return _context.Usuarios
                 .Select(u => new UsuarioDto
                 {
                     ID = u.ID,
                     Nome = u.Nome,
                     CPF = u.CPF,
                     Email = u.Email,
                     User = u.User,
                     SenhaHash = u.SenhaHash,
                     Cargo = u.Cargo,
                     Empresa = new EmpresaUsuarioDto
                     {
                         Id = u.Empresa.Id,
                         Nome = u.Empresa.Nome
                     }

                 }).ToList();
         }

        public UsuarioDto ObterPorId(long id)
        {
            return _context.Usuarios
                .Where(x => x.ID == id)
                .Select(u => new UsuarioDto
                {
                    ID = u.ID,
                    Nome = u.Nome,
                    CPF = u.CPF,
                    Email = u.Email,
                    User = u.User,
                    SenhaHash = u.SenhaHash,
                    Cargo = u.Cargo,
                    Empresa = new EmpresaUsuarioDto
                    {
                        Id = u.Empresa.Id,
                        Nome = u.Empresa.Nome
                    }
                })
                .FirstOrDefault();
        }
        public Usuario ObterPorUser(string user)
        {
            var usuario = _context.Usuarios.Where(x => x.User == user).FirstOrDefault();
            return usuario;
        }

        public bool Excluir(long id)
        {
            var usuario = _context.Usuarios.Where(x => x.ID == id).FirstOrDefault();

            _context.Usuarios.Remove(usuario);
            return _context.SaveChanges() > 0; 
        }

        public bool Atualizar ()
        {
            return _context.SaveChanges() > 0;
        }
    }
}
