namespace borne_vente_b2.Views
{
    partial class ProduitCard
    {
        /// <summary> 
        /// Variable nécessaire au concepteur.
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
            this.lblNom = new System.Windows.Forms.Label();
            this.lblPrix = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblNom
            this.lblNom.AutoSize = true;
            this.lblNom.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblNom.Location = new System.Drawing.Point(10, 10);
            this.lblNom.Name = "lblNom";
            this.lblNom.Text = "Nom";

            // lblPrix
            this.lblPrix.AutoSize = true;
            this.lblPrix.Location = new System.Drawing.Point(10, 45);
            this.lblPrix.Name = "lblPrix";
            this.lblPrix.Text = "Prix";

            // ProduitCard
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.lblNom);
            this.Controls.Add(this.lblPrix);
            this.Name = "ProduitCard";
            this.Size = new System.Drawing.Size(170, 90);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.Label lblPrix;
        #endregion
    }
}
