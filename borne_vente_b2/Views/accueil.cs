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
        private FlowLayoutPanel flowProduits;
        public accueil()
        {
            InitializeComponent();

            flowProduits = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight
            };
            Controls.Add(flowProduits);
        }

        private void accueil_Load(object sender, EventArgs e)
        {

            new Produitliste().FillPanel(flowProduits);

            foreach (var card in new Produitliste().CreateCards())
                Controls.Add(card);
        }
    }
}
