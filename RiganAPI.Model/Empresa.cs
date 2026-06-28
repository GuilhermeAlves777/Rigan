using System;
using System.Collections.Generic;
using System.Text;

namespace RiganAPI.Model
{
    public class Empresa
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public ICollection<Usuario> Usuarios { get; set; }
        public ICollection<Maquina> Maquinas { get; set; }
        public ICollection<Cargo> Cargos { get; set; }

    }
}
