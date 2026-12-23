using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace eCommerce2.Models
{
    public class ecomContext: DbContext
    {
        public ecomContext() : base("name = eComDB") { }

        public DbSet<Produit> Produits { get; set; }
    }
}