using Microsoft.EntityFrameworkCore;
using Proyecto2.Api.Models;

namespace Proyecto2.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Estado> Estados => Set<Estado>();
    public DbSet<Prioridad> Prioridades => Set<Prioridad>();
    public DbSet<Proyecto> Proyectos => Set<Proyecto>();
    public DbSet<Tarea> Tareas => Set<Tarea>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Rol>(e =>
        {
            e.ToTable("Roles");
            e.HasKey(x => x.Id);
            e.Property(x => x.Nombre).HasMaxLength(50).IsRequired();
            e.Property(x => x.Descripcion).HasMaxLength(200);
        });

        modelBuilder.Entity<Usuario>(e =>
        {
            e.ToTable("Usuarios");
            e.HasKey(x => x.Id);
            e.Property(x => x.Nombre).HasMaxLength(120).IsRequired();
            e.Property(x => x.Email).HasMaxLength(150).IsRequired();
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.ContrasenaHash).IsRequired();
            e.HasOne(x => x.Rol)
                .WithMany(r => r.Usuarios)
                .HasForeignKey(x => x.IdRol)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Estado>(e =>
        {
            e.ToTable("Estados");
            e.HasKey(x => x.Id);
            e.Property(x => x.Nombre).HasMaxLength(50).IsRequired();
            e.Property(x => x.EntidadAplicacion).HasMaxLength(30).IsRequired();
        });

        modelBuilder.Entity<Prioridad>(e =>
        {
            e.ToTable("Prioridades");
            e.HasKey(x => x.Id);
            e.Property(x => x.Nombre).HasMaxLength(30).IsRequired();
        });

        modelBuilder.Entity<Proyecto>(e =>
        {
            e.ToTable("Proyectos");
            e.HasKey(x => x.Id);
            e.Property(x => x.Nombre).HasMaxLength(150).IsRequired();
            e.Property(x => x.Descripcion).HasMaxLength(1000);
            e.HasOne(x => x.Estado)
                .WithMany(s => s.Proyectos)
                .HasForeignKey(x => x.IdEstado)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Responsable)
                .WithMany(u => u.ProyectosResponsable)
                .HasForeignKey(x => x.IdResponsable)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Tarea>(e =>
        {
            e.ToTable("Tareas");
            e.HasKey(x => x.Id);
            e.Property(x => x.Titulo).HasMaxLength(200).IsRequired();
            e.Property(x => x.Descripcion).HasMaxLength(1000);
            e.HasOne(x => x.Proyecto)
                .WithMany(p => p.Tareas)
                .HasForeignKey(x => x.IdProyecto)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Asignado)
                .WithMany(u => u.TareasAsignadas)
                .HasForeignKey(x => x.IdAsignado)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Estado)
                .WithMany(s => s.Tareas)
                .HasForeignKey(x => x.IdEstado)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Prioridad)
                .WithMany(p => p.Tareas)
                .HasForeignKey(x => x.IdPrioridad)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
