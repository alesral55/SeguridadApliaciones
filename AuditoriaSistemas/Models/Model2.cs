using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace AuditoriaSistemas.Models
{
    public partial class Model2 : DbContext
    {
        public Model2()
            : base("name=Model2")
        {
        }

        public virtual DbSet<AuditoriaConfig> AuditoriaConfig { get; set; }
        public virtual DbSet<Detalle> Detalle { get; set; }
        //public virtual DbSet<ErrorLog> ErrorLog { get; set; }
        public virtual DbSet<Grupos> Grupos { get; set; }
        public virtual DbSet<Maestra> Maestra { get; set; }
       // public virtual DbSet<OperacionesSistema> OperacionesSistema { get; set; }
        public virtual DbSet<TpOperacion> TpOperacion { get; set; }
        public virtual DbSet<Usuarios> Usuarios { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Detalle>()
                .Property(e => e.NombreColumna)
                .IsUnicode(false);

            modelBuilder.Entity<Detalle>()
                .Property(e => e.DatoAnterior)
                .IsUnicode(false);

            modelBuilder.Entity<Detalle>()
                .Property(e => e.DatoNuevo)
                .IsUnicode(false);

            modelBuilder.Entity<Grupos>()
                .Property(e => e.NombreGrupo)
                .IsUnicode(false);

            modelBuilder.Entity<Grupos>()
                .Property(e => e.DescripcionGrupo)
                .IsUnicode(false);

            modelBuilder.Entity<Grupos>()
                .HasMany(e => e.Usuarios)
                .WithRequired(e => e.Grupos)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Maestra>()
                .Property(e => e.NameTabla)
                .IsUnicode(false);

            modelBuilder.Entity<Maestra>()
                .Property(e => e.LlaveFila)
                .IsUnicode(false);

            modelBuilder.Entity<Maestra>()
                .Property(e => e.UsuarioBDD)
                .IsUnicode(false);

            modelBuilder.Entity<Maestra>()
                .Property(e => e.IpCrea)
                .IsUnicode(false);

            modelBuilder.Entity<Maestra>()
                .Property(e => e.MacAdress)
                .IsUnicode(false);


            modelBuilder.Entity<TpOperacion>()
                .Property(e => e.TipoOperacion)
                .IsUnicode(false);


            modelBuilder.Entity<Usuarios>()
                .Property(e => e.NombreUsuario)
                .IsUnicode(false);

            modelBuilder.Entity<Usuarios>()
                .Property(e => e.Estado)
                .IsFixedLength()
                .IsUnicode(false);

        }
    }
}
