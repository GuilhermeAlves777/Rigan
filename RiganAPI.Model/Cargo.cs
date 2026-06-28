using System;
using System.Collections.Generic;
using System.Text;

namespace RiganAPI.Model
{
    public class Cargo
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int EmpresaId { get; set; }
        public Empresa Empresa { get; set; }
        public ICollection<CargoPermissao> Permissoes { get; set; }
        public ICollection<Usuario> Usuario { get; set; }


    }
}
