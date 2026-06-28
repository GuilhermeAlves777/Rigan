using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiganAPI.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace RiganAPI.Repository.Maps
{
    public class EmpresaMap : IEntityTypeConfiguration<Empresa>
    {
        public void Configure(EntityTypeBuilder<Empresa> builder)
        {
            builder.ToTable("EMPRESA");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnName("ID_EMPRESA")
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Nome)
                .HasColumnName("NOME")
                .IsRequired();

            builder.HasMany(x => x.Usuarios)
                .WithOne(x => x.Empresa)
                .HasForeignKey(x => x.EmpresaId).OnDelete(DeleteBehavior.SetNull); ;

            //builder.HasMany(x => x.Maquinas)
            //    .WithOne(x => x.Empresa)
            //    .HasForeignKey(x => x.EmpresaId);

            //builder.HasMany(x => x.Cargos)
            //    .WithOne(x => x.Empresa)
            //    .HasForeignKey(x => x.EmpresaId);
        }
    }
}
