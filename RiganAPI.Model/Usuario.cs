using RiganAPI.Model.Enums;

namespace RiganAPI.Model
{
    public class Usuario
    {
        public long ID { get; set; }
        public string User { get; set; }
        public string SenhaHash { get; set; }
        public string Nome { get; set; }
        public string CPF { get; set; }
        public string Email { get; set; }
        public int EmpresaId { get; set; }
        public Empresa Empresa { get; set; }
        public DateTime DataNascimento { get; set; }
        public int ChaveSecreta { get; set; }

        //Cargo
        //public int CargoId {  get; set; }
        //public Cargo Cargo { get; set; }
        public CargoEnum Cargo { get; set; }

        //Admin
        public bool IsSystemAdmin { get; set; }
        public ICollection<UsuarioMaquina> UsuarioMaquinas { get; set; }
    }
}
