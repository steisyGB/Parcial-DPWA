using DPWA_P1.Models;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Rol> Roles { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }

    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Destinatario> Destinatarios { get; set; }

    public DbSet<Departamento> Departamentos { get; set; }
    public DbSet<Sucursal> Sucursales { get; set; }

    public DbSet<EstadoEnvio> EstadosEnvio { get; set; }
    public DbSet<Envio> Envios { get; set; }
    public DbSet<Paquete> Paquetes { get; set; }

    public DbSet<MetodoPago> MetodosPago { get; set; }
    public DbSet<Pago> Pagos { get; set; }

    public DbSet<HistorialEstadoEnvio> HistorialEstadosEnvio { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Envio>().Property(x => x.Costo).HasColumnType("decimal(10,2)");
        modelBuilder.Entity<Pago>().Property(x => x.Monto).HasColumnType("decimal(10,2)");
        modelBuilder.Entity<Pago>().Property(x => x.ComisionAgencia).HasColumnType("decimal(10,2)");
        modelBuilder.Entity<Paquete>().Property(x => x.Peso).HasColumnType("decimal(10,2)");
        modelBuilder.Entity<Paquete>().Property(x => x.Alto).HasColumnType("decimal(10,2)");
        modelBuilder.Entity<Paquete>().Property(x => x.Ancho).HasColumnType("decimal(10,2)");
        modelBuilder.Entity<Paquete>().Property(x => x.Largo).HasColumnType("decimal(10,2)");
        modelBuilder.Entity<Paquete>().Property(x => x.ValorDeclarado).HasColumnType("decimal(10,2)");


        modelBuilder.Entity<Cliente>()
            .HasOne(c => c.Usuario)
            .WithMany()
            .HasForeignKey(c => c.UsuarioId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Destinatario>()
            .HasOne(d => d.Cliente)
            .WithMany(c => c.Destinatarios)
            .HasForeignKey(d => d.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Envio>()
            .HasOne(e => e.SucursalOrigen)
            .WithMany(s => s.EnviosOrigen)
            .HasForeignKey(e => e.SucursalOrigenId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Envio>()
            .HasOne(e => e.SucursalDestino)
            .WithMany(s => s.EnviosDestino)
            .HasForeignKey(e => e.SucursalDestinoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Envio>()
            .HasOne(e => e.EstadoEnvio)
            .WithMany(es => es.Envios)
            .HasForeignKey(e => e.EstadoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Paquete>()
            .HasOne(p => p.Envio)
            .WithMany(e => e.Paquetes)
            .HasForeignKey(p => p.EnvioId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Pago>()
            .HasOne(p => p.Envio)
            .WithMany(e => e.Pagos)
            .HasForeignKey(p => p.EnvioId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Pago>()
            .HasOne(p => p.MetodoPago)
            .WithMany(mp => mp.Pagos)
            .HasForeignKey(p => p.MetodoPagoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Pago>()
            .HasOne(p => p.Sucursal)
            .WithMany(s => s.PagosRegistrados)
            .HasForeignKey(p => p.SucursalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<HistorialEstadoEnvio>()
            .HasOne(h => h.Envio)
            .WithMany(e => e.HistorialEstados)
            .HasForeignKey(h => h.EnvioId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<HistorialEstadoEnvio>()
            .HasOne(h => h.EstadoEnvio)
            .WithMany(es => es.Historiales)
            .HasForeignKey(h => h.EstadoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<HistorialEstadoEnvio>()
            .HasOne(h => h.Usuario)
            .WithMany()
            .HasForeignKey(h => h.UsuarioId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Sucursal>()
            .HasOne(s => s.Departamento)
            .WithMany(d => d.Sucursales)
            .HasForeignKey(s => s.DepartamentoId)
            .OnDelete(DeleteBehavior.Restrict);


        modelBuilder.Entity<Envio>();

        modelBuilder.Entity<Rol>().HasData(
            new Rol { RolId = 1, Nombre = "Administrador" },
            new Rol { RolId = 2, Nombre = "Cliente" }
        );

        modelBuilder.Entity<EstadoEnvio>().HasData(
            new EstadoEnvio { EstadoId = 1, NombreEstado = "Creado", Descripcion = "Orden creada por el cliente" },
            new EstadoEnvio { EstadoId = 2, NombreEstado = "En Recolección", Descripcion = "Pendiente de recolección" },
            new EstadoEnvio { EstadoId = 3, NombreEstado = "En Ruta", Descripcion = "En traslado a destino" },
            new EstadoEnvio { EstadoId = 4, NombreEstado = "Entregado", Descripcion = "Entregado al destinatario" },
            new EstadoEnvio { EstadoId = 5, NombreEstado = "Cancelado", Descripcion = "Cancelado antes de recolección" }
        );

        modelBuilder.Entity<MetodoPago>().HasData(
            new MetodoPago { MetodoPagoId = 1, Nombre = "Efectivo" },
            new MetodoPago { MetodoPagoId = 2, Nombre = "Tarjeta" },
            new MetodoPago { MetodoPagoId = 3, Nombre = "Transferencia" }
        );
    }
}