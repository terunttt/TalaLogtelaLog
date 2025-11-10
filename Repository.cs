using System;
using Microsoft.EntityFrameworkCore;

namespace TalaLogtelaLog
{
    public class Repository : DbContext
    {
        private static readonly String _connectionParams = @"server=127.0.0.1;port=3307;uid=root;pwd=;database=ivem";
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Credencial> Credenciais { get; set; }

        public DbSet<Produto> Produtos { get; set; }
        //  public Repository() => Database.EnsureCreated();
        private void AdicionarAdministradorPadrao()
        {
            if (!Usuarios.Any())
            {
                var credencialPadrao = new Credencial
                {
                    Id = 1,
                    Nome = "admin",
                    Senha = "123",
                    Gerente = true,
                    Vendedor = true,
                    Operador = true
                };

                var usuarioPadrao = new Usuario()
                {
                    Id = 1,
                    Nome = "Admin",
                    Email = "admin@gmail.com",
                    Telefone = "000000000",
                    Credencial = credencialPadrao
                };

                // Adicionar o usuário e a credencial no banco
                Usuarios.Add(usuarioPadrao);
                SaveChanges();
            }
        }
        public Repository()
        {
            // Garante que o banco de dados foi criado
            Database.EnsureCreated();

            // Verifica se já existe algum usuário cadastrado
            if (!Usuarios.Any())
            {
                AdicionarAdministradorPadrao();
            }
        }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseMySQL(_connectionParams);
        }
    }
}
