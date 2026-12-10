using borne_vente_b2.Data;
using borne_vente_b2.Models;
using MyApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Forms;

namespace borne_vente_b2.Views
{
    public partial class accueil : Form
    {
        db db = new db();
        public ListView lv_commande = new ListView();
        private FlowLayoutPanel flowProduits;
        Button btn_commande = new Button();


        public accueil()
        {
            InitializeComponent();

            flowProduits = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight,
            };



            btn_commande = new Button
            {
                Dock = DockStyle.Bottom,
                Height = 30,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Text = "Passer commande",

            };

            flowProduits.BackColor = Color.LightGray;
            flowProduits.Dock = DockStyle.Left;
            lv_commande.Width = ClientSize.Width / 3;
            Resize += (s, e) => ResizeFlow();
            Resize += (s, e) => Resizelistview();

            lv_commande.View = View.Details;


            lv_commande.Columns.Add("Produit");
            lv_commande.Columns.Add("Qté");
            lv_commande.Columns.Add("Prix");
            lv_commande.Dock = DockStyle.Right;

            Controls.Add(flowProduits);
            Controls.Add(lv_commande);

            Controls.Add(btn_commande);
        }
        private void Resizelistview()
        {
            lv_commande.Width = ClientSize.Width / 3;
        }
        private void ResizeFlow()
        {
            flowProduits.Width = 2 * ClientSize.Width / 3;
        }

        private void accueil_Load(object sender, EventArgs e)
        {
            new Produitliste().FillPanel(flowProduits);
            ResizeFlow();
            foreach (ProduitCard card in flowProduits.Controls.OfType<ProduitCard>())
                card.AjouterClicked += OnAjouterClicked;
        }
        private void OnAjouterClicked(object sender, Produit p)
        {
            foreach (ListViewItem it in lv_commande.Items)
            {
                if (it.Tag is Produit existing && existing.Id_produit == p.Id_produit)
                {

                    int qte = int.Parse(it.SubItems[1].Text) + 1;
                    if (qte > 30)
                    {
                        MessageBox.Show("vous ne pouvez pas en commander plus");
                        return;
                    }
                    else
                    {
                        it.SubItems[1].Text = qte.ToString();
                        it.SubItems[2].Text = (p.prix * qte).ToString("F2") + " €";
                        UpdateTotal();
                        return;
                    }
                }
            }

            var item = new ListViewItem(p.nom);
            item.SubItems.Add("1");
            item.SubItems.Add(p.prix.ToString("F2") + " €");
            item.Tag = p;
            lv_commande.Items.Add(item);
            UpdateTotal();
        }
        private ListViewItem _totalItem;
        private void UpdateTotal()
        {
            decimal total = 0;
            foreach (ListViewItem it in lv_commande.Items)
            {
                if (it.Tag is Produit p)
                {
                    int qte = int.Parse(it.SubItems[1].Text);
                    total += (decimal)p.prix * qte;
                }
            }
            if (_totalItem == null)
            {
                _totalItem = new ListViewItem("TOTAL") { Font = new Font(lv_commande.Font, FontStyle.Bold) };
                _totalItem.SubItems.Add("");
                _totalItem.SubItems.Add("");
            }

            lv_commande.Items.Remove(_totalItem);
            lv_commande.Items.Add(_totalItem);
            _totalItem.SubItems[2].Text = total.ToString("F2") + " €";
        }
    }
}
