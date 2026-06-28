using System;
using System.Collections.Generic;
using System.Text;

namespace RiganAPI.Repository.DTOs
{
    public class MaquinaDto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Codigo { get; set; }
        public EmpresaMaquinaDto Empresa {  get; set; }
    }
}
