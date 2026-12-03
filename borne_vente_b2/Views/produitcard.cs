using borne_vente_b2.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace borne_vente_b2.Views
{
    public partial class ProduitCard : UserControl
    {
        public ProduitCard()
        {
            InitializeComponent();
        }
        public int ProduitId { get; private set; }


        public void Bind(Produit p)
        {
            ProduitId = p.Id_produit;
            lblNom.Text = p.nom;
            lblPrix.Text = p.prix.ToString("F2") + " €";
        }
    }
}
