namespace ZdrowiTest
{
    partial class Form1
    {
        /// <summary>
        /// Wymagana zmienna projektanta.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Wyczyść wszystkie używane zasoby.
        /// </summary>
        /// <param name="disposing">prawda, jeżeli zarządzane zasoby powinny zostać zlikwidowane; Fałsz w przeciwnym wypadku.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kod generowany przez Projektanta formularzy systemu Windows

        /// <summary>
        /// Metoda wymagana do obsługi projektanta — nie należy modyfikować
        /// jej zawartości w edytorze kodu.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblImie = new System.Windows.Forms.Label();
            this.lblNazwisko = new System.Windows.Forms.Label();
            this.lblPlec = new System.Windows.Forms.Label();
            this.lblWzrost = new System.Windows.Forms.Label();
            this.txtImie = new System.Windows.Forms.TextBox();
            this.txtNazwisko = new System.Windows.Forms.TextBox();
            this.txtWzrost = new System.Windows.Forms.TextBox();
            this.cmbPlec = new System.Windows.Forms.ComboBox();
            this.lblWyniki = new System.Windows.Forms.Label();
            this.btnOblicz = new System.Windows.Forms.Button();
            this.lblAktywnosc = new System.Windows.Forms.Label();
            this.cmbAktywnosc = new System.Windows.Forms.ComboBox();
            this.lblWaga = new System.Windows.Forms.Label();
            this.txtWaga = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtWiek = new System.Windows.Forms.TextBox();
            this.cmbDania = new System.Windows.Forms.ComboBox();
            this.lblDania = new System.Windows.Forms.Label();
            this.lblProdukty = new System.Windows.Forms.Label();
            this.cmbProdukty = new System.Windows.Forms.ComboBox();
            this.lblProduktInfo = new System.Windows.Forms.Label();
            this.lblPodsumowanie = new System.Windows.Forms.Label();
            this.btnDodajDanie = new System.Windows.Forms.Button();
            this.btnDodajProdukt = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnUsun = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Univers Condensed", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblTitle.Location = new System.Drawing.Point(45, 38);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(167, 43);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "ZdrowiTest";
            // 
            // lblImie
            // 
            this.lblImie.AutoSize = true;
            this.lblImie.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblImie.Location = new System.Drawing.Point(27, 53);
            this.lblImie.Name = "lblImie";
            this.lblImie.Size = new System.Drawing.Size(43, 20);
            this.lblImie.TabIndex = 1;
            this.lblImie.Text = "Imie:";
            // 
            // lblNazwisko
            // 
            this.lblNazwisko.AutoSize = true;
            this.lblNazwisko.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblNazwisko.Location = new System.Drawing.Point(27, 79);
            this.lblNazwisko.Name = "lblNazwisko";
            this.lblNazwisko.Size = new System.Drawing.Size(80, 20);
            this.lblNazwisko.TabIndex = 2;
            this.lblNazwisko.Text = "Nazwisko:";
            // 
            // lblPlec
            // 
            this.lblPlec.AutoSize = true;
            this.lblPlec.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblPlec.Location = new System.Drawing.Point(27, 106);
            this.lblPlec.Name = "lblPlec";
            this.lblPlec.Size = new System.Drawing.Size(44, 20);
            this.lblPlec.TabIndex = 3;
            this.lblPlec.Text = "Płeć:";
            // 
            // lblWzrost
            // 
            this.lblWzrost.AutoSize = true;
            this.lblWzrost.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblWzrost.Location = new System.Drawing.Point(27, 168);
            this.lblWzrost.Name = "lblWzrost";
            this.lblWzrost.Size = new System.Drawing.Size(98, 20);
            this.lblWzrost.TabIndex = 4;
            this.lblWzrost.Text = "Wzrost (cm):";
            // 
            // txtImie
            // 
            this.txtImie.Location = new System.Drawing.Point(122, 53);
            this.txtImie.Name = "txtImie";
            this.txtImie.Size = new System.Drawing.Size(100, 20);
            this.txtImie.TabIndex = 7;
            // 
            // txtNazwisko
            // 
            this.txtNazwisko.Location = new System.Drawing.Point(122, 79);
            this.txtNazwisko.Name = "txtNazwisko";
            this.txtNazwisko.Size = new System.Drawing.Size(100, 20);
            this.txtNazwisko.TabIndex = 8;
            // 
            // txtWzrost
            // 
            this.txtWzrost.Location = new System.Drawing.Point(122, 170);
            this.txtWzrost.Name = "txtWzrost";
            this.txtWzrost.Size = new System.Drawing.Size(100, 20);
            this.txtWzrost.TabIndex = 9;
            // 
            // cmbPlec
            // 
            this.cmbPlec.FormattingEnabled = true;
            this.cmbPlec.Location = new System.Drawing.Point(122, 108);
            this.cmbPlec.Name = "cmbPlec";
            this.cmbPlec.Size = new System.Drawing.Size(121, 21);
            this.cmbPlec.TabIndex = 10;
            // 
            // lblWyniki
            // 
            this.lblWyniki.AutoSize = true;
            this.lblWyniki.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblWyniki.Location = new System.Drawing.Point(6, 16);
            this.lblWyniki.Name = "lblWyniki";
            this.lblWyniki.Size = new System.Drawing.Size(0, 20);
            this.lblWyniki.TabIndex = 13;
            this.lblWyniki.Click += new System.EventHandler(this.lblWyniki_Click);
            // 
            // btnOblicz
            // 
            this.btnOblicz.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnOblicz.Location = new System.Drawing.Point(28, 273);
            this.btnOblicz.Name = "btnOblicz";
            this.btnOblicz.Size = new System.Drawing.Size(135, 37);
            this.btnOblicz.TabIndex = 14;
            this.btnOblicz.Text = "POKAŻ WYNIKI";
            this.btnOblicz.UseVisualStyleBackColor = true;
            this.btnOblicz.Click += new System.EventHandler(this.btnOblicz_Click);
            // 
            // lblAktywnosc
            // 
            this.lblAktywnosc.AutoSize = true;
            this.lblAktywnosc.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblAktywnosc.Location = new System.Drawing.Point(24, 230);
            this.lblAktywnosc.Name = "lblAktywnosc";
            this.lblAktywnosc.Size = new System.Drawing.Size(89, 20);
            this.lblAktywnosc.TabIndex = 15;
            this.lblAktywnosc.Text = "Aktywność:";
            // 
            // cmbAktywnosc
            // 
            this.cmbAktywnosc.FormattingEnabled = true;
            this.cmbAktywnosc.Location = new System.Drawing.Point(122, 232);
            this.cmbAktywnosc.Name = "cmbAktywnosc";
            this.cmbAktywnosc.Size = new System.Drawing.Size(121, 21);
            this.cmbAktywnosc.TabIndex = 16;
            // 
            // lblWaga
            // 
            this.lblWaga.AutoSize = true;
            this.lblWaga.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblWaga.Location = new System.Drawing.Point(27, 201);
            this.lblWaga.Name = "lblWaga";
            this.lblWaga.Size = new System.Drawing.Size(86, 20);
            this.lblWaga.TabIndex = 17;
            this.lblWaga.Text = "Waga (kg):";
            // 
            // txtWaga
            // 
            this.txtWaga.Location = new System.Drawing.Point(122, 201);
            this.txtWaga.Name = "txtWaga";
            this.txtWaga.Size = new System.Drawing.Size(100, 20);
            this.txtWaga.TabIndex = 18;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label1.Location = new System.Drawing.Point(27, 135);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 20);
            this.label1.TabIndex = 19;
            this.label1.Text = "Wiek:";
            // 
            // txtWiek
            // 
            this.txtWiek.Location = new System.Drawing.Point(122, 137);
            this.txtWiek.Name = "txtWiek";
            this.txtWiek.Size = new System.Drawing.Size(100, 20);
            this.txtWiek.TabIndex = 20;
            // 
            // cmbDania
            // 
            this.cmbDania.FormattingEnabled = true;
            this.cmbDania.Location = new System.Drawing.Point(133, 35);
            this.cmbDania.Name = "cmbDania";
            this.cmbDania.Size = new System.Drawing.Size(121, 21);
            this.cmbDania.TabIndex = 21;
            this.cmbDania.SelectedIndexChanged += new System.EventHandler(this.cmbDania_SelectedIndexChanged);
            // 
            // lblDania
            // 
            this.lblDania.AutoSize = true;
            this.lblDania.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblDania.Location = new System.Drawing.Point(6, 35);
            this.lblDania.Name = "lblDania";
            this.lblDania.Size = new System.Drawing.Size(112, 20);
            this.lblDania.TabIndex = 22;
            this.lblDania.Text = "Wybierz danie:";
            this.lblDania.Click += new System.EventHandler(this.lblDania_Click);
            // 
            // lblProdukty
            // 
            this.lblProdukty.AutoSize = true;
            this.lblProdukty.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblProdukty.Location = new System.Drawing.Point(6, 78);
            this.lblProdukty.Name = "lblProdukty";
            this.lblProdukty.Size = new System.Drawing.Size(127, 20);
            this.lblProdukty.TabIndex = 24;
            this.lblProdukty.Text = "Wybierz produkt:";
            this.lblProdukty.Click += new System.EventHandler(this.lblProdukty_Click);
            // 
            // cmbProdukty
            // 
            this.cmbProdukty.FormattingEnabled = true;
            this.cmbProdukty.Location = new System.Drawing.Point(133, 78);
            this.cmbProdukty.Name = "cmbProdukty";
            this.cmbProdukty.Size = new System.Drawing.Size(121, 21);
            this.cmbProdukty.TabIndex = 23;
            this.cmbProdukty.SelectedIndexChanged += new System.EventHandler(this.cmbProdukty_SelectedIndexChanged);
            // 
            // lblProduktInfo
            // 
            this.lblProduktInfo.AutoSize = true;
            this.lblProduktInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblProduktInfo.Location = new System.Drawing.Point(6, 16);
            this.lblProduktInfo.Name = "lblProduktInfo";
            this.lblProduktInfo.Size = new System.Drawing.Size(0, 20);
            this.lblProduktInfo.TabIndex = 26;
            // 
            // lblPodsumowanie
            // 
            this.lblPodsumowanie.AutoSize = true;
            this.lblPodsumowanie.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblPodsumowanie.Location = new System.Drawing.Point(6, 16);
            this.lblPodsumowanie.Name = "lblPodsumowanie";
            this.lblPodsumowanie.Size = new System.Drawing.Size(0, 20);
            this.lblPodsumowanie.TabIndex = 27;
            // 
            // btnDodajDanie
            // 
            this.btnDodajDanie.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnDodajDanie.Location = new System.Drawing.Point(260, 29);
            this.btnDodajDanie.Name = "btnDodajDanie";
            this.btnDodajDanie.Size = new System.Drawing.Size(135, 29);
            this.btnDodajDanie.TabIndex = 28;
            this.btnDodajDanie.Text = "DODAJ DANIE";
            this.btnDodajDanie.UseVisualStyleBackColor = true;
            this.btnDodajDanie.Click += new System.EventHandler(this.btnDodajDanie_Click);
            // 
            // btnDodajProdukt
            // 
            this.btnDodajProdukt.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnDodajProdukt.Location = new System.Drawing.Point(260, 73);
            this.btnDodajProdukt.Name = "btnDodajProdukt";
            this.btnDodajProdukt.Size = new System.Drawing.Size(135, 31);
            this.btnDodajProdukt.TabIndex = 29;
            this.btnDodajProdukt.Text = "DODAJ PRODUKT";
            this.btnDodajProdukt.UseVisualStyleBackColor = true;
            this.btnDodajProdukt.Click += new System.EventHandler(this.btnDodajProdukt_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtImie);
            this.groupBox1.Controls.Add(this.lblImie);
            this.groupBox1.Controls.Add(this.lblNazwisko);
            this.groupBox1.Controls.Add(this.lblPlec);
            this.groupBox1.Controls.Add(this.lblWzrost);
            this.groupBox1.Controls.Add(this.txtNazwisko);
            this.groupBox1.Controls.Add(this.txtWzrost);
            this.groupBox1.Controls.Add(this.cmbPlec);
            this.groupBox1.Controls.Add(this.btnOblicz);
            this.groupBox1.Controls.Add(this.txtWiek);
            this.groupBox1.Controls.Add(this.lblAktywnosc);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.cmbAktywnosc);
            this.groupBox1.Controls.Add(this.txtWaga);
            this.groupBox1.Controls.Add(this.lblWaga);
            this.groupBox1.Location = new System.Drawing.Point(53, 99);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(333, 323);
            this.groupBox1.TabIndex = 30;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Podaj swoje dane";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblWyniki);
            this.groupBox2.Location = new System.Drawing.Point(53, 441);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(333, 306);
            this.groupBox2.TabIndex = 31;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Dane użytkownika";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnUsun);
            this.groupBox3.Controls.Add(this.lblDania);
            this.groupBox3.Controls.Add(this.cmbDania);
            this.groupBox3.Controls.Add(this.cmbProdukty);
            this.groupBox3.Controls.Add(this.btnDodajProdukt);
            this.groupBox3.Controls.Add(this.lblProdukty);
            this.groupBox3.Controls.Add(this.btnDodajDanie);
            this.groupBox3.Location = new System.Drawing.Point(416, 100);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(435, 178);
            this.groupBox3.TabIndex = 32;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Produkty";
            // 
            // btnUsun
            // 
            this.btnUsun.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnUsun.Location = new System.Drawing.Point(22, 128);
            this.btnUsun.Name = "btnUsun";
            this.btnUsun.Size = new System.Drawing.Size(190, 32);
            this.btnUsun.TabIndex = 30;
            this.btnUsun.Text = "USUŃ DANIE/PRODUKT";
            this.btnUsun.UseVisualStyleBackColor = true;
            this.btnUsun.Click += new System.EventHandler(this.btnUsun_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.lblProduktInfo);
            this.groupBox4.Location = new System.Drawing.Point(416, 284);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(435, 324);
            this.groupBox4.TabIndex = 33;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Wybrane produkty";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.lblPodsumowanie);
            this.groupBox5.Location = new System.Drawing.Point(416, 614);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(435, 133);
            this.groupBox5.TabIndex = 34;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Podsumowanie";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 823);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblImie;
        private System.Windows.Forms.Label lblNazwisko;
        private System.Windows.Forms.Label lblPlec;
        private System.Windows.Forms.Label lblWzrost;
        private System.Windows.Forms.TextBox txtImie;
        private System.Windows.Forms.TextBox txtNazwisko;
        private System.Windows.Forms.TextBox txtWzrost;
        private System.Windows.Forms.ComboBox cmbPlec;
        private System.Windows.Forms.Label lblWyniki;
        private System.Windows.Forms.Button btnOblicz;
        private System.Windows.Forms.Label lblAktywnosc;
        private System.Windows.Forms.ComboBox cmbAktywnosc;
        private System.Windows.Forms.Label lblWaga;
        private System.Windows.Forms.TextBox txtWaga;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtWiek;
        private System.Windows.Forms.ComboBox cmbDania;
        private System.Windows.Forms.Label lblDania;
        private System.Windows.Forms.Label lblProdukty;
        private System.Windows.Forms.ComboBox cmbProdukty;
        private System.Windows.Forms.Label lblProduktInfo;
        private System.Windows.Forms.Label lblPodsumowanie;
        private System.Windows.Forms.Button btnDodajDanie;
        private System.Windows.Forms.Button btnDodajProdukt;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button btnUsun;
    }
}

