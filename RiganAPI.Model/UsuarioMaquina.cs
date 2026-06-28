using System;
using System.Collections.Generic;
using System.Text;

namespace RiganAPI.Model
{
    public class UsuarioMaquina
    {
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
        public int? MaquinaId { get; set; }
        public Maquina Maquina { get; set; }

    }
}
