namespace borne_vente_b2.Views
{
    partial class ProduitCard
    {
        /// <summary> 
        /// Variable nécessaire au concepteur.
        /// 
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur de composants

        /// <summary> 
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas 
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {

            this.btnAjout = new System.Windows.Forms.Button();
            this.lblNom = new System.Windows.Forms.Label();
            this.lblPrix = new System.Windows.Forms.Label();
            this.picProduit = new System.Windows.Forms.PictureBox();   // must exist
            ((System.ComponentModel.ISupportInitialize)(this.picProduit)).BeginInit();
            
            this.SuspendLayout();

            // picProduit: right edge
            this.picProduit.Dock = System.Windows.Forms.DockStyle.Right;
            this.picProduit.Name = "picProduit";
            this.picProduit.Size = new System.Drawing.Size(80, 85);
            this.picProduit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProduit.BackColor = System.Drawing.Color.LightGray;   // temporary
            this.picProduit.TabStop = false;

            //btnAjout
            this.btnAjout.AutoSize = true;
            this.btnAjout.Location = new System.Drawing.Point(5, 55);
            this.btnAjout.Name = "btnAjout";
            this.btnAjout.Text = "Ajouter";
            

            // lblNom
            this.lblNom.AutoSize = true;
            this.lblNom.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblNom.Location = new System.Drawing.Point(10, 5);
            this.lblNom.Name = "lblNom";
            this.lblNom.Text = "Nom";

            // lblPrix
            this.lblPrix.AutoSize = true;
            this.lblPrix.Location = new System.Drawing.Point(10, 35);
            this.lblPrix.Name = "lblPrix";
            this.lblPrix.Text = "Prix";

            // ProduitCard
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Name = "ProduitCard";
            this.Size = new System.Drawing.Size(200, 82);
            this.ResumeLayout(false);
            this.PerformLayout();
            this.BackColor = Color.White;
            this.Controls.Add(this.lblNom);
            this.Controls.Add(this.lblPrix);
            this.Controls.Add(this.btnAjout);
            this.Controls.Add(this.picProduit);
        }
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.Label lblPrix;
        private System.Windows.Forms.PictureBox picProduit;
        private System.Windows.Forms.Button btnAjout;
        #endregion

    }
}
