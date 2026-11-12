using Microsoft.EntityFrameworkCore;
using Portfolio.Api.Models;

namespace Portfolio.Api.Data
{
    public class AppDbContext : DbContext
    {
            public AppDbContext(DbContextOptions options) : base(options)
            {
            }
            public DbSet<Turma> Turma { get; set; }
            public DbSet<Aluno> Aluno { get; set; }
            public DbSet<Projeto> Projeto { get; set; }

        }
    }
