using RiganAPI.Model.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace RiganAPI.Repository.DTOs
{
    public class UsuarioDto
    {
        public long ID { get; set; }
        public string Nome { get; set; }
        public string CPF { get; set; }
        public string Email { get; set; }
        public string User { get; set; }

        [JsonIgnore]
        public string SenhaHash { get; set; }
        public DateTime DataNascimento { get; set; }
        
        [JsonIgnore]
        public int EmpresaId { get; set; }
        public EmpresaUsuarioDto Empresa { get; set; }
        public CargoEnum Cargo { get; set; }
    }
}
