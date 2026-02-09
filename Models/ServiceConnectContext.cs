using Microsoft.EntityFrameworkCore;

namespace ServiceConnect.Models
{
    public class ServiceConnectContext : DbContext
    {
        public ServiceConnectContext()
        {
        }

        public ServiceConnectContext(DbContextOptions<ServiceConnectContext> options)
            : base(options)
        {
        }

        public virtual DbSet<TbServices> TbServicescs { get; set; }
        public virtual DbSet<TbProvides> TbProvides { get; set; }
        public virtual DbSet<TbServiesProviders> TbServiesProviders { get; set; }
        public virtual DbSet<TbCustomers> TbCustomers { get; set; }
        public virtual DbSet<TbRequests> TbRequests { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if(!optionsBuilder.IsConfigured)
            {

            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TbServiesProviders>(entity =>
            {
                entity.HasOne(a => a.tbServices).WithMany(a => a.TbServiesProviders).HasForeignKey(
                    a=>a.ServiesId);


                entity.HasOne(a => a.tbProvides).WithMany(a => a.TbServiesProviders).HasForeignKey(
                    a => a.ProvideId);

            });

            modelBuilder.Entity<TbRequests>(entity =>
            {
                entity.HasOne(a => a.tbServices).WithMany(a => a.tbRequests).HasForeignKey(a=>a.ServiesId);
                entity.HasOne(a => a.tbProvides).WithMany(a => a.tbRequests).HasForeignKey(a => a.ProvideId);
                entity.HasOne(a => a.tbCustomers).WithMany(a => a.tbRequests).HasForeignKey(a => a.CustomerId);

            });
        }
    }
}
