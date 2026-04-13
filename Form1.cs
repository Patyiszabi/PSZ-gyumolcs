using System;
using System.Data;
using System.Windows.Forms;
using MySqlConnector;

namespace PSZ_gyumolcs
{
    public partial class Form1 : Form
    {
        private string connectionString = "Server=localhost;Database=gyümölcs;Uid=root;Pwd=mysql;";

        public Form1()
        {
            InitializeComponent();
        }

        private void ExecuteQuery(string query)
        {
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    using (var adapter = new MySqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvAdatok.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba: {ex.Message}", "Adatbázis hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 4. feladat: 1Magyar - Most már az Alma, Körte és Szőlő is meg fog jelenni
        private void btnMagyar_Click(object sender, EventArgs e) =>
            ExecuteQuery("SELECT TNév, Ar FROM adatok WHERE Magyar = 1");

        // 5. feladat: 2olcsó
        private void btnOlcso_Click(object sender, EventArgs e) =>
            ExecuteQuery("SELECT TNév, ÉrkIdő FROM adatok WHERE Ar <= 200");

        // 6. feladat: 3mennyiség
        private void btnMennyiseg_Click(object sender, EventArgs e) =>
            ExecuteQuery("SELECT TNév, Mennyiség FROM adatok WHERE Mennyiség BETWEEN 8 AND 15");

        // 7. feladat: 4lejárt
        private void btnLejart_Click(object sender, EventArgs e) =>
            ExecuteQuery("SELECT * FROM adatok WHERE DATE_ADD(ÉrkIdő, INTERVAL Szavatosság DAY) < CURDATE()");

        // 8. feladat: 5bevétel
        private void btnBevetel_Click(object sender, EventArgs e) =>
            ExecuteQuery("SELECT TNév, (Ar * Mennyiség) AS Összérték FROM adatok");
    }
}