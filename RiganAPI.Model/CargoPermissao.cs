using System;
using System.Collections.Generic;
using System.Text;

namespace RiganAPI.Model
{
    public class CargoPermissao
    {
        public int CargoId { get; set; }
        public Cargo Cargo { get; set; }
        public int FuncaoOperacionalId { get; set; }
        public FuncaoOperacional FuncaoOperacional { get; set; }

    }
}
