using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace eCommerce2.Models
{
    public class ecomInitializer : DropCreateDatabaseIfModelChanges<ecomContext>
    {
        protected override void Seed(ecomContext context)
        {
            base.Seed(context);
            var productList = new List<Produit>
            {
                new Produit
                {
                    NomProduit = "Iphone 12",
                    Quantite = 10,
                    Description = "C'est un iphone 12",
                    Prix = 1200
                },
                new Produit
                {
                    NomProduit = "Imprimante",
                    Quantite = 17,
                    Description = "C'est une imprimante",
                    Prix = 77000
                },
                new Produit
                {
                    NomProduit = "Ordinateur",
                    Quantite = 50,
                    Description = "C'est un ordinateur",
                    Prix = 37000
                }
            };
            productList.ForEach(p => context.Produits.Add(p));
            context.SaveChanges();
        }
    }
}