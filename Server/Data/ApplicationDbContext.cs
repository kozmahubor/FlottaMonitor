using FlottaMonitor.Shared;
using FlottaMonitor.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace FlottaMonitor.Server.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Gepjarmu> Gepjarmuvek { get; set; }
}