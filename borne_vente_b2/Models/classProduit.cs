using System;
using System.Collections.Generic;
using System.Text;

namespace borne_vente_b2.Models
{
    public class Produit
    {
        public int Id_produit { get; set; }
        public String nom { get; set; }
        public float prix { get; set; }
        public String img { get; set; }
    }
}
