using Microsoft.EntityFrameworkCore;
using RiganAPI.Model;
using RiganAPI.Repository.Maps;
using System;
using System.Collections.Generic;
using System.Text;

namespace RiganAPI.Repository
{
    public class RiganContext : DbContext
    {
        public RiganContext(DbContextOptions<RiganContext> options) : base(options)
        {

        }

        //modelos

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Empresa> Empresa { get; set; }
        public DbSet<Maquina> Maquina { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //configurar o mapeamento
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new UsuarioMap());
            modelBuilder.ApplyConfiguration(new EmpresaMap());
            modelBuilder.ApplyConfiguration(new MaquinaMap());
            modelBuilder.Ignore<CargoPermissao>();
            modelBuilder.Ignore<UsuarioMaquina>();
            modelBuilder.Ignore<Cargo>();
            modelBuilder.Ignore<FuncaoOperacional>();

        }
    }
}
