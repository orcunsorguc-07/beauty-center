using Microsoft.EntityFrameworkCore;
using OS.BeautyCenterWebUI.Models.Entities;
using OS.BeautyCenterWebUI.Models.UserContext;

namespace OS.BeautyCenterWebUI.Models
{
    public class BeautyCenterDbContext : DbContext
    {
        private readonly IConfiguration _configuration;
        private readonly ICurrentUser _currentUser;

        public BeautyCenterDbContext() : base() 
        {
            
        }

        public BeautyCenterDbContext(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public BeautyCenterDbContext(IConfiguration configuration , ICurrentUser currentUser)
        {
            _configuration = configuration;
            _currentUser = currentUser;
        }

        public BeautyCenterDbContext(IConfiguration configuration , ICurrentUser currentUser , DbContextOptions options) : base(options) 
        {
            _currentUser = currentUser;
            _configuration = configuration;
        }


        public virtual DbSet<Appointment> Appointments { get; set; }
        public virtual DbSet<Blog> Blogs { get; set; }
        public virtual DbSet<MainPage> MainPages { get; set; }
        public virtual DbSet<Service> Services { get; set; }
        public virtual DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured) 
                optionsBuilder.UseSqlServer("Server=127.0.0.1;Database=BeautyCenterDb;User Id=admin;Password=1234;Encrypt=False;");

            base.OnConfiguring(optionsBuilder);
        }
    }
}
