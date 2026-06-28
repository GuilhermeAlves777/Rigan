using System;
using System.Collections.Generic;
using System.Text;

namespace RiganAPI.Repository.DTOs
{
    public class EmpresaDto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public List<UsuarioEmpresaDto> Usuarios { get; set; }
    }
}
