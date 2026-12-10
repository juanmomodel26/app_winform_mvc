using borne_vente_b2.Data;
using borne_vente_b2.Models;
using borne_vente_b2.Views;
using MySqlConnector;
using System.Data;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace MyApp.Models
{
	public class Produitliste
	{

		public List<Produit> GetAll()
		{
			var list = new List<Produit>();
			db db = new db();

			DataTable dt = db.BDD(
				"SELECT Id_produit, nom_produit, prix_produit, img FROM produit");

            foreach (DataRow row in dt.Rows)
            {
				list.Add(new Produit
				{
                    Id_produit = Convert.ToInt32(row["Id_produit"]),
                    nom = row["nom_produit"].ToString(),
                    prix = Convert.ToSingle(row["prix_produit"]),
                    img = row["img"] == DBNull.Value ? "" : row["img"].ToString()
                });
			}
			return list;
		}

        public List<ProduitCard> CreateCards()
        {
            var cards = new List<ProduitCard>();

            foreach (Produit p in GetAll())
            {
                var card = new ProduitCard();
                card.Bind(p);
                card.Margin = new Padding(8);
                cards.Add(card);
            }
            return cards;
        }

        public void FillPanel(FlowLayoutPanel panel)
        {
            panel.SuspendLayout();

            foreach (Control c in panel.Controls) c.Dispose();
            panel.Controls.Clear();

            panel.Controls.AddRange(CreateCards().ToArray());

            panel.ResumeLayout();
        }

    }
}