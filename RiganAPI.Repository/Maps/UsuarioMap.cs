using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiganAPI.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace RiganAPI.Repository.Maps
{
    public class UsuarioMap : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            //configurar nome da tabela
            builder.ToTable("USUARIO");

            //configurar chave primária
            builder.HasKey(x => x.ID);

            // configurar colunas
            builder.Property(x => x.ID).HasColumnName("ID_USUARIO")
                                        .ValueGeneratedOnAdd()
                                        .IsRequired();
            builder.Property(x => x.User).HasColumnName("USER").IsRequired();
            builder.Property(x => x.SenhaHash).HasColumnName("SENHA").IsRequired();
            builder.Property(x => x.Nome).HasColumnName("NOME").IsRequired();
            builder.Property(x => x.CPF).HasColumnName("CPF").IsRequired();
            builder.Property(x => x.Email).HasColumnName("EMAIL").IsRequired();
            builder.Property(x => x.DataNascimento).HasColumnName("DATA_NASC").IsRequired();
            builder.Property(x => x.ChaveSecreta).HasColumnName("CHAVE_SECRETA").IsRequired();
            //builder.Property(x => x.CargoId).HasColumnName("ID_CARGO").IsRequired();

            builder.HasOne(x => x.Empresa)
                .WithMany(x => x.Usuarios)
                .HasForeignKey(x => x.EmpresaId).IsRequired().OnDelete(DeleteBehavior.SetNull); ;

            //builder.HasMany(x => x.UsuarioMaquinas)
            //    .WithOne(x => x.Usuario)
            //    .HasForeignKey(x => x.UsuarioId);

            builder.Property(x => x.Cargo)
                .HasColumnName("CARGO")
                .IsRequired();
        }
    }
}

