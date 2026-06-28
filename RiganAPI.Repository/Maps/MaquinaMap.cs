using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiganAPI.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace RiganAPI.Repository.Maps
{
    public class MaquinaMap : IEntityTypeConfiguration<Maquina>
    {
        public void Configure(EntityTypeBuilder<Maquina> builder)
        {
            builder.ToTable("MAQUINA");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnName("ID_MAQUINA")
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Codigo).HasColumnName("CODIGO_DA_MAQUINA");

            builder.HasOne(x => x.Empresa)
               .WithMany(x => x.Maquinas)
               .HasForeignKey(x => x.EmpresaId).IsRequired().OnDelete(DeleteBehavior.SetNull); ;

            //builder.HasMany(x => x.UsuarioMaquinas)
            //    .WithOne(x => x.Maquina)
            //    .HasForeignKey(x => x.MaquinaId).OnDelete(DeleteBehavior.SetNull); 


        }
    }
}
