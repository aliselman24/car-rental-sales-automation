namespace vtys_proje
{
    partial class MusteriEkleForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtAd = new TextBox();
            txtTelefon = new TextBox();
            txtEmail = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnKaydet = new Button();
            txtEhliyet = new TextBox();
            label4 = new Label();
            SuspendLayout();
            // 
            // txtAd
            // 
            txtAd.Location = new Point(94, 86);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(150, 31);
            txtAd.TabIndex = 0;
            txtAd.KeyPress += txtAd_KeyPress;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(94, 202);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(150, 31);
            txtTelefon.TabIndex = 1;
            txtTelefon.KeyPress += txtTelefon_KeyPress;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(305, 86);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(150, 31);
            txtEmail.TabIndex = 3;
            txtEmail.KeyPress += txtEmail_KeyPress;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(94, 34);
            label1.Name = "label1";
            label1.Size = new Size(90, 25);
            label1.TabIndex = 4;
            label1.Text = "Ad Soyad";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(94, 153);
            label2.Name = "label2";
            label2.Size = new Size(68, 25);
            label2.TabIndex = 5;
            label2.Text = "Telefon";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(305, 34);
            label3.Name = "label3";
            label3.Size = new Size(54, 25);
            label3.TabIndex = 6;
            label3.Text = "Email";
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(598, 110);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(112, 34);
            btnKaydet.TabIndex = 7;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // txtEhliyet
            // 
            txtEhliyet.Location = new Point(305, 202);
            txtEhliyet.Name = "txtEhliyet";
            txtEhliyet.Size = new Size(150, 31);
            txtEhliyet.TabIndex = 8;
            txtEhliyet.KeyPress += txtEhliyet_KeyPress;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(305, 153);
            label4.Name = "label4";
            label4.Size = new Size(91, 25);
            label4.TabIndex = 9;
            label4.Text = "ehliyet_no";
            // 
            // MusteriEkleForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(txtEhliyet);
            Controls.Add(btnKaydet);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtEmail);
            Controls.Add(txtTelefon);
            Controls.Add(txtAd);
            Name = "MusteriEkleForm";
            Text = "Müşteri Ekle Form";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAd;
        private TextBox txtTelefon;
        private TextBox txtEmail;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnKaydet;
        private TextBox txtEhliyet;
        private Label label4;
    }
}