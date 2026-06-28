using System;
using System.Collections.Generic;
using System.Text;

namespace RiganAPI.Model
{
    public class Maquina
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Codigo { get; set; }
        public int EmpresaId { get; set; }
        public Empresa Empresa { get; set; }
        public ICollection<UsuarioMaquina> UsuarioMaquinas { get; set; }

    }
}
