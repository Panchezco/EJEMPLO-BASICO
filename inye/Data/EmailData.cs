using Microsoft.EntityFrameworkCore;
using inye.Models;

namespace inye.Data
{
    public class ApiContext : DbContext
    {

        public DbSet<Emails> Email{ get; set; }

        public ApiContext(DbContextOptions<ApiContext> options)
            : base(options)
        {


        }


    }
}
