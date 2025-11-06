using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Drawing.Drawing2D;

namespace ZdrowiTest
{
    public partial class Form1 : Form
    {

        private double sumaKalorie = 0;
        private double sumaBialko = 0;
        private double sumaWegle = 0;
        private double sumaTluszcze = 0;
        private List<(string nazwa, double kalorie, double bialko, double wegle, double tluszcze)> historia =
            new List<(string nazwa, double kalorie, double bialko, double wegle, double tluszcze)>();


        public Form1()
        {
            InitializeComponent();
            StylizujFormularz();
            WczytajProdukty();
            WczytajDania();

            cmbPlec.Items.Add("Kobieta");
            cmbPlec.Items.Add("Mężczyzna");

            cmbAktywnosc.Items.Add("Brak aktywności");
            cmbAktywnosc.Items.Add("Niska aktywność");
            cmbAktywnosc.Items.Add("Umiarkowana aktywność");
            cmbAktywnosc.Items.Add("Wysoka aktywność");

        }
        private void WczytajProdukty()
        {
            string connStr = ConfigurationManager.ConnectionStrings["ZdrowTestConnectionString"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Products", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbProdukty.DataSource = dt;
                cmbProdukty.DisplayMember = "Nazwa";
                cmbProdukty.ValueMember = "Id";
                cmbProdukty.SelectedIndex = -1;
            }
        }
        private void WczytajDania()
        {
            string connStr = ConfigurationManager.ConnectionStrings["ZdrowTestConnectionString"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Dishes", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbDania.DataSource = dt;
                cmbDania.DisplayMember = "Nazwa";
                cmbDania.ValueMember = "Id";
                cmbDania.SelectedIndex = -1;
            }
        }
        private void btnOblicz_Click(object sender, EventArgs e)
        {
            try
            {
                // Pobranie danych z pól
                string imie = txtImie.Text;
                string nazwisko = txtNazwisko.Text;
                string plec = cmbPlec.SelectedItem?.ToString();
                string aktywnosc = cmbAktywnosc.SelectedItem?.ToString();

                if (plec == null || aktywnosc == null)
                {
                    MessageBox.Show("Wybierz płeć i poziom aktywności!", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double wzrost = double.Parse(txtWzrost.Text); // cm
                double waga = double.Parse(txtWaga.Text);     // kg
                int wiek = int.Parse(txtWiek.Text);

                // --- BMI ---
                double bmi = waga / Math.Pow(wzrost / 100, 2);
                string interpretacjaBMI = InterpretujBMI(bmi);

                // --- BMR (podstawowa przemiana materii) ---
                double bmr;
                if (plec == "Mężczyzna")
                    bmr = 66.47 + (13.75 * waga) + (5.003 * wzrost) - (6.755 * wiek);
                else
                    bmr = 655.1 + (9.563 * waga) + (1.850 * wzrost) - (4.676 * wiek);

                // --- współczynnik aktywności ---
                double wspAktywnosci = AktywnoscNaWspolczynnik(aktywnosc);

                // --- TDEE (całkowite zapotrzebowanie energetyczne) ---
                double tdee = bmr * wspAktywnosci;

                // --- Wynik ---
                lblWyniki.Text =
                    $"{imie} {nazwisko}\n" +
                    $"Płeć: {plec}\n" +
                    $"Wiek: {wiek} lat\n" +
                    $"Wzrost: {wzrost} cm\n" +
                    $"Waga: {waga} kg\n" +
                    $"Aktywność: {aktywnosc}\n" +
                    $"BMI: {bmi:F1} ({interpretacjaBMI})\n" +
                    $"BMR: {bmr:F0} kcal\n" +
                    $"Zapotrzebowanie kaloryczne: {tdee:F0} kcal\n";

                lblWyniki.Text =
                    $"{imie} {nazwisko}\n" +
                    $"Płeć: {plec}\n" +
                    $"Wiek: {wiek} lat\n" +
                    $"Wzrost: {wzrost} cm\n" +
                    $"Waga: {waga} kg\n" +
                    $"Aktywność: {aktywnosc}\n" +
                    $"BMI: {bmi:F1} ({interpretacjaBMI})\n" +
                    $"BMR: {bmr:F0} kcal\n" +
                    $"Zapotrzebowanie kaloryczne: {tdee:F0} kcal\n";

                try
                {
                    string connectionString = System.Configuration.ConfigurationManager
                        .ConnectionStrings["ZdrowTestConnectionString"].ConnectionString;

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = "INSERT INTO Users (Imie, Nazwisko, [Płeć], Wiek, Wzrost, Waga, [Aktywność], BMI, BMR, Zapotrzebowanie) " +
                        "VALUES (@Imie, @Nazwisko, @Plec, @Wiek, @Wzrost, @Waga, @Aktywnosc, @BMI, @BMR, @Zapotrzebowanie)";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@Imie", imie);
                            cmd.Parameters.AddWithValue("@Nazwisko", nazwisko);
                            cmd.Parameters.AddWithValue("@Plec", plec);
                            cmd.Parameters.AddWithValue("@Wiek", wiek);
                            cmd.Parameters.AddWithValue("@Wzrost", wzrost);
                            cmd.Parameters.AddWithValue("@Waga", waga);
                            cmd.Parameters.AddWithValue("@Aktywnosc", aktywnosc);
                            cmd.Parameters.AddWithValue("@BMI", Math.Round(bmi, 2));
                            cmd.Parameters.AddWithValue("@BMR", Math.Round(bmr, 0));
                            cmd.Parameters.AddWithValue("@Zapotrzebowanie", Math.Round(tdee, 0));


                            conn.Open();
                            cmd.ExecuteNonQuery();
                            conn.Close();
                        }
                    }

                    MessageBox.Show("✅ Dane użytkownika zostały zapisane do bazy!", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("❌ Błąd zapisu do bazy: " + ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


            }
            catch (FormatException)
            {
                MessageBox.Show("Upewnij się, że wprowadziłeś poprawne liczby (waga, wzrost, wiek).", "Błąd danych", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private string InterpretujBMI(double bmi)
        {
            if (bmi < 18.5)
                return "niedowaga";
            else if (bmi < 25)
                return "waga prawidłowa";
            else if (bmi < 30)
                return "nadwaga";
            else
                return "otyłość";
        }
        private double AktywnoscNaWspolczynnik(string aktywnosc)
        {
            switch (aktywnosc)
            {
                case "Brak aktywności": return 1.2;
                case "Niska aktywność": return 1.375;
                case "Umiarkowana aktywność": return 1.55;
                case "Wysoka aktywność": return 1.725;
                case "Bardzo wysoka aktywność": return 1.9;
                default: return 1.2;
            }
        }
        private void lblWyniki_Click(object sender, EventArgs e)
        {

        }
        private void btnDodajDanie_Click(object sender, EventArgs e)
        {
            DodajElementDoPodsumowania("Dishes", cmbDania);
        }
        private void btnDodajProdukt_Click(object sender, EventArgs e)
        {
            DodajElementDoPodsumowania("Products", cmbProdukty);
        }
        private void DodajElementDoPodsumowania(string tabela, ComboBox combo)
        {
            string connectionString = System.Configuration.ConfigurationManager
                .ConnectionStrings["ZdrowTestConnectionString"].ConnectionString;

            if (combo.SelectedItem == null)
            {
                MessageBox.Show($"Wybierz pozycję z listy ({tabela})!", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string nazwa = combo.Text;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = $"SELECT Kalorie, Białko, Węglowodany, Tłuszcze FROM {tabela} WHERE Nazwa = @Nazwa";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nazwa", nazwa);
                    conn.Open();

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        double kalorie = Convert.ToDouble(reader["Kalorie"]);
                        double bialko = Convert.ToDouble(reader["Białko"]);
                        double wegle = Convert.ToDouble(reader["Węglowodany"]);
                        double tluszcze = Convert.ToDouble(reader["Tłuszcze"]);

                        // Dodaj do sum globalnych
                        sumaKalorie += kalorie;
                        sumaBialko += bialko;
                        sumaWegle += wegle;
                        sumaTluszcze += tluszcze;
                        historia.Add((nazwa, kalorie, bialko, wegle, tluszcze));

                        // Wyświetl dodany element
                        lblProduktInfo.Text += $"{nazwa}\n";

                        // Zaktualizuj podsumowanie
                        lblPodsumowanie.Text =
                            $"Kalorie: {sumaKalorie:F0} kcal\n" +
                            $"Białko: {sumaBialko:F1} g\n" +
                            $"Węglowodany: {sumaWegle:F1} g\n" +
                            $"Tłuszcze: {sumaTluszcze:F1} g";
                    }
                    else
                    {
                        MessageBox.Show($"Nie znaleziono '{nazwa}' w tabeli {tabela}.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    conn.Close();
                }
            }
        }

        private void lblProdukty_Click(object sender, EventArgs e)
        {

        }

        private void cmbProdukty_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblDania_Click(object sender, EventArgs e)
        {

        }

        private void cmbDania_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnUsun_Click(object sender, EventArgs e)
        {
            if (historia.Count == 0)
            {
                MessageBox.Show("Nie ma czego usuwać!", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Pobierz ostatni element
            var ostatni = historia.Last();

            // Odejmij wartości od sum
            sumaKalorie -= ostatni.kalorie;
            sumaBialko -= ostatni.bialko;
            sumaWegle -= ostatni.wegle;
            sumaTluszcze -= ostatni.tluszcze;

            // Usuń z historii
            historia.RemoveAt(historia.Count - 1);

            // Odśwież etykiety
            lblPodsumowanie.Text =
                $"Kalorie: {sumaKalorie:F0} kcal\n" +
                $"Białko: {sumaBialko:F1} g\n" +
                $"Węglowodany: {sumaWegle:F1} g\n" +
                $"Tłuszcze: {sumaTluszcze:F1} g";

            // Zaktualizuj listę produktów w labelu
            lblProduktInfo.Text = string.Join("\n", historia.Select(h => h.nazwa));
        }
        //STYLE FORMULARZA
    [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
    private static extern IntPtr CreateRoundRectRgn(
    int nLeftRect, int nTopRect, int nRightRect, int nBottomRect,
    int nWidthEllipse, int nHeightEllipse);

    private void StylizujFormularz()
    {
        this.BackColor = Color.Honeydew;
        this.Font = new Font("Segoe UI", 10, FontStyle.Regular);
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;

        if (lblTitle != null)
        {
            lblTitle.Font = new Font("Canadra", 28, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(20, 100, 40);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.AutoSize = false;
            lblTitle.Width = this.Width;
            lblTitle.Height = 80;
            lblTitle.Location = new Point(0, 10);
        }

        foreach (var gb in this.Controls.OfType<GroupBox>())
        {
            gb.BackColor = Color.FromArgb(235, 250, 240);
            gb.ForeColor = Color.Black;
            gb.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            gb.Padding = new Padding(8);
            gb.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, gb.Width, gb.Height, 20, 20));

            gb.Paint += (s, e) =>
            {
                GroupBox g = s as GroupBox;
                using (Pen p = new Pen(Color.FromArgb(140, 200, 140), 2))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    Rectangle rect = new Rectangle(1, 1, g.Width - 3, g.Height - 1);
                    GraphicsPath path = new GraphicsPath();
                    int r = 15;
                    path.AddArc(rect.Left, rect.Top, r, r, 180, 90);
                    path.AddArc(rect.Right - r, rect.Top, r, r, 270, 90);
                    path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90);
                    path.AddArc(rect.Left, rect.Bottom - r, r, r, 90, 90);
                    path.CloseAllFigures();
                    e.Graphics.DrawPath(p, path);
                }
            };

            foreach (Control c in gb.Controls)
            {
                if (c is TextBox tb)
                {
                    tb.BackColor = Color.White;
                    tb.BorderStyle = BorderStyle.FixedSingle;
                    tb.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                }
                else if (c is ComboBox cb)
                {
                    cb.FlatStyle = FlatStyle.Flat;
                    cb.BackColor = Color.White;
                    cb.ForeColor = Color.Black;
                    cb.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                }
                else if (c is Button btn)
                {
                    StylizujPrzycisk(btn);
                }
                else if (c is Label lbl)
                {
                    lbl.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                    lbl.ForeColor = Color.Black;
                }
                else if (c is RadioButton rb)
                {
                    rb.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                    rb.ForeColor = Color.Black;
                    rb.BackColor = Color.Transparent;
                }
            }
        }

        foreach (var btn in this.Controls.OfType<Button>())
            StylizujPrzycisk(btn);

        foreach (var cb in this.Controls.OfType<ComboBox>())
        {
            cb.FlatStyle = FlatStyle.Flat;
            cb.BackColor = Color.White;
            cb.ForeColor = Color.Black;
            cb.Font = new Font("Segoe UI", 10, FontStyle.Regular);
        }

        foreach (var tb in this.Controls.OfType<TextBox>())
        {
            tb.BackColor = Color.White;
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.Font = new Font("Segoe UI", 10, FontStyle.Regular);
        }

        if (lblProduktInfo != null)
        {
            lblProduktInfo.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblProduktInfo.ForeColor = Color.DimGray;
        }

        if (lblWyniki != null)
        {
            lblWyniki.Font = new Font("Segoe UI", 10, FontStyle.Italic);
            lblWyniki.ForeColor = Color.DarkSlateGray;
        }
    }

    private void StylizujPrzycisk(Button btn)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.BackColor = Color.FromArgb(90, 180, 100);
        btn.ForeColor = Color.White;
        btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        btn.FlatAppearance.BorderSize = 1;
        btn.FlatAppearance.BorderColor = Color.FromArgb(60, 120, 60);
        btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(70, 160, 80);
        btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(50, 130, 60);
        btn.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, btn.Width, btn.Height, 10, 10));
    }
}
}
