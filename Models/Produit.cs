using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace eCommerce2.Models
{
    public class Produit
    {
        [Key]
        public int IdProduit { get; set; }
        [Required(ErrorMessage ="Veuillez saisir un nom")]
        public string NomProduit { get; set; }
        public int Quantite { get; set; }
        [DataType(DataType.MultilineText)]
        public string Description { get; set; }
        public int Prix { get; set; }
    }
}