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
            btnAjout.Click += BtnAjouter_Click;
        }
        public int ProduitId { get; private set; }


        public void Bind(Produit p)
        {
            _produit = p;
            ProduitId = p.Id_produit;
            lblNom.Text = p.nom;
            lblPrix.Text = p.prix.ToString("F2") + " €";

            picProduit.Image?.Dispose();
            picProduit.Image = null;

            if (string.IsNullOrWhiteSpace(p.img)) return;

            string path = Path.Combine(AppContext.BaseDirectory, "img", p.img ?? "");

            try
            {
                using var fs = new FileStream(path, FileMode.Open, FileAccess.Read);
                //using var temp = Image.FromStream(fs);
                //picProduit.Image = new Bitmap(temp);
                picProduit.Image = Image.FromFile(path);

                //MessageBox.Show($"Loaded {picProduit.Image.Width}x{picProduit.Image.Height}\n" +
                //                $"Box: {picProduit.Bounds}  Card: {Size}  Visible: {picProduit.Visible}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public event EventHandler<Produit> AjouterClicked;
        private Produit _produit;


        private void BtnAjouter_Click(object sender, EventArgs e)
        {
            AjouterClicked?.Invoke(this, _produit);
        }
    }
}

