using RiganAPI.Model;
using RiganAPI.Model.Enums;
using Microsoft.AspNetCore.Identity;
using RiganAPI.Repository.Repositorys;
using RiganAPI.Repository.DTOs;

namespace RiganAPI.Service
{
    public class UsuarioService
    {
        private readonly UsuarioRepository _usuarioRepository;
        private readonly EmpresaRepository _empresaRepository;

        public UsuarioService(UsuarioRepository repository, EmpresaRepository empresaRepository)
        {
            _usuarioRepository = repository;
            _empresaRepository = empresaRepository;
        }

        public List<UsuarioDto> ObterTodos()
        {
            var listaUsuario = _usuarioRepository.ObterTodosComEmpresa();
            return listaUsuario;
        }

        public bool CadastrarUsuario (string nome, string user, string senha, string email, int empresaId, string cpf, DateTime Dn)
        {
            var empresa = _empresaRepository.ObterPorId(empresaId);

            if (empresa == null)
                throw new Exception("Empresa não existe no sistema");

            var hasher = new PasswordHasher<Usuario>();

            var usu = new Usuario()
            {
                Nome = nome,
                User = user,
                CPF = cpf,
                Email = email,
                DataNascimento = Dn,
                EmpresaId = empresaId,
            };

            usu.SenhaHash = hasher.HashPassword(usu, senha);

            var listaUsuario = _usuarioRepository.ObterTodos();
            var existe = listaUsuario.Any(u => u.CPF == usu.CPF || u.User == usu.User);

            if (existe)
                throw new Exception("Esse CPF já está registrado dentro do sistema");
       
            var result = _usuarioRepository.Cadastrar(usu);
            return result;
            
        }

        public bool AtualizarUsuario(long id, string nome, string user, string email, int empresaId, string cpf, DateTime Dn)
        {
            var usuario = _usuarioRepository.ObterPorId(id);

            if (usuario == null)
                throw new Exception("Usuário não existe");

            var empresa = _empresaRepository.ObterPorId(empresaId);

            if (empresa == null)
                throw new Exception("Empresa não existe no sistema");

            usuario.Nome = nome;
            usuario.User = user;
            usuario.Email = email;
            usuario.CPF = cpf;
            usuario.DataNascimento = Dn;
            usuario.EmpresaId = empresaId;

            var listaUsuario = _usuarioRepository.ObterTodos();
            var existe = listaUsuario.Any(u => u.CPF == usuario.CPF || u.User == usuario.User);

            if (existe)
                throw new Exception("Existem dados duplicados");
            
            var result = _usuarioRepository.Atualizar();
            return result;
        }

        public bool DefinirCargo(long id, CargoEnum cargo)
        {
            var usuario = _usuarioRepository.ObterPorId(id);

            if (usuario == null)
                throw new Exception("Usuário não existe");

            if (!Enum.IsDefined(typeof(CargoEnum), cargo))
            {
                throw new Exception("Cargo inválido");
            }

            usuario.Cargo = cargo;

            return _usuarioRepository.Atualizar();
        }
        public UsuarioDto? ObterPorId (long id)
        {
            var result = _usuarioRepository.ObterPorId(id);
            return result;
        }
        public Usuario? ObterPorUser (string user)
        {
            var result = _usuarioRepository.ObterPorUser(user);
            return result;
        }

        public bool LoginUsuario(string user, string senha)
        {
            var usuarios = _usuarioRepository.ObterTodos();

            var usuario = usuarios.FirstOrDefault(u => u.User == user);

            if (usuario == null)
                return false;

            var hasher = new PasswordHasher<Usuario>();

            var resultado = hasher.VerifyHashedPassword(
                usuario,
                usuario.SenhaHash,
                senha
            );

            if (resultado == PasswordVerificationResult.Success)
                return true;

            return false;
        }

        public bool ExcluirUsuario(long id)
        {
            var usu = _usuarioRepository.ObterPorId(id);

            if(usu == null)
                throw new Exception("Usuário não existe");

            var result = _usuarioRepository.Excluir(id);
            return result;
        }
    }
}
