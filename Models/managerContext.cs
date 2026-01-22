using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace APIjan21.Models
{
    public class managerContext : DbContext

    {
        public DbSet<manager> managers { get; set; }
    }
}