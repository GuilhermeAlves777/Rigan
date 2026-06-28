using System;
using System.Collections.Generic;
using System.Text;

namespace RiganAPI.Model
{
    public class FuncaoOperacional
    {
        public int Id { get; set; }
        public string Chave { get; set; }
        public string Descricao { get; set; }
        public ICollection<CargoPermissao> Cargo {  get; set; }
        
    }
}
