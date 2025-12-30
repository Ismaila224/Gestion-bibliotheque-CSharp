using System.Text.Json;

namespace Gestion_bibliotheque
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cbbAffichage.Items.Add("Voir tous");
            cbbAffichage.Items.Add("Livres disponibles");
            cbbAffichage.Items.Add("Livres empruntés ");
            cbbAffichage.SelectedIndex = 0;
            ChargerLivres();
        }
        List<Livre> listeLivres = new List<Livre>();
        List<Emprunt> listeEmprunts = new List<Emprunt>();
        private void ChargerLivres()
        {
            if (File.Exists("livres.json"))
            {
                string json = File.ReadAllText("livres.json");
                if (!string.IsNullOrWhiteSpace(json))
                {
                    listeLivres = JsonSerializer.Deserialize<List<Livre>>(json);
                }
            }

            dgvListe.DataSource = null;
            dgvListe.DataSource = listeLivres;
        }
        private void SauvegarderLivres()
        {
            string json = JsonSerializer.Serialize(listeLivres);
            File.WriteAllText("livres.json", json);
        }
        private void ChargerEmprunt()
        {
            if (File.Exists("emprunt.json"))
            {
                string json = File.ReadAllText("emprunt.json");
                if (!string.IsNullOrWhiteSpace(json))
                {
                    listeEmprunts = JsonSerializer.Deserialize<List<Emprunt>>(json);
                }
            }

            dgvListe.DataSource = null;
            dgvListe.DataSource = listeEmprunts;
        }
        private void SauvegarderEmprunt()
        {
            string json = JsonSerializer.Serialize(listeEmprunts);
            File.WriteAllText("emprunt.json", json);
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (txtAuteur.Text != "" && txtTitre.Text != "")
            {
                Livre livre = new Livre();
                livre.titre = txtTitre.Text;
                livre.auteur = txtAuteur.Text;
                livre.disponible = true;
                livre.ISBN = listeLivres.Count + 1;
                listeLivres.Add(livre);
                SauvegarderLivres();
                dgvListe.DataSource = null;
                dgvListe.DataSource = listeLivres;
                txtAuteur.Text = "";
                txtTitre.Text = "";
                cbbAffichage.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("Veuillez remplir tous les champs.");
            }
        }

        private void btnSelectionner_Click(object sender, EventArgs e)
        {
            if (dgvListe.CurrentRow != null)
            {
                Livre l = dgvListe.CurrentRow.DataBoundItem as Livre;
                if (l != null)
                {
                    txtAuteur.Text = l.auteur;
                    txtTitre.Text = l.titre;
                }
                else
                {
                    MessageBox.Show("Veuillez sélectionner un livre valide.");
                }
            }
            else
            {
                MessageBox.Show("Aucune ligne sélectionnée.");
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgvListe.CurrentRow != null)
            {
                Livre l = dgvListe.CurrentRow.DataBoundItem as Livre;
                if (l != null)
                {
                    if (txtAuteur.Text != "" && txtTitre.Text != "")
                    {
                        l.auteur = txtAuteur.Text;
                        l.titre = txtTitre.Text;
                        SauvegarderLivres();
                        dgvListe.DataSource = null;
                        dgvListe.DataSource = listeLivres;
                        cbbAffichage.SelectedIndex = 0;
                        txtAuteur.Text = "";
                        txtTitre.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("Veuillez remplir tous les champs.");
                    }
                }
                else
                {
                    MessageBox.Show("Veuillez sélectionner un livre valide.");
                }
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgvListe.CurrentRow != null)
            {
                Livre l = dgvListe.CurrentRow.DataBoundItem as Livre;
                if(l.disponible == true)
                {
                    listeLivres.Remove(l);
                    SauvegarderLivres();
                    dgvListe.DataSource = null;
                    dgvListe.DataSource = listeLivres;
                    txtAuteur.Text = "";
                    txtTitre.Text = "";
                    cbbAffichage.SelectedIndex = 0;
                }
                else
                {
                    MessageBox.Show("Impossible de supprimer un livre emprunté.");
                }
            }
            else
            {
                MessageBox.Show("Aucune ligne sélectionnée.");
            }
        }

        private void btnRendre_Click(object sender, EventArgs e)
        {
            if (dgvListe.CurrentRow != null)
            {
                Livre l = dgvListe.CurrentRow.DataBoundItem as Livre;
                if (l.disponible == false)
                {
                    l.disponible = true;
                    SauvegarderLivres();
                    listeEmprunts.RemoveAll(e => e.livreEmprunte.ISBN == l.ISBN);
                    SauvegarderEmprunt();
                    dgvListe.DataSource = null;
                    dgvListe.DataSource = listeLivres;
                    cbbAffichage.SelectedIndex = 0;
                }
                else
                {
                    MessageBox.Show("Le livre est déjà disponible.");
                }
            }
            else
            {
                MessageBox.Show("Aucune ligne sélectionnée.");
            }
        }

        private void btnEmprunter_Click(object sender, EventArgs e)
        {
            if (dgvListe.CurrentRow != null)
            {
                Livre l = dgvListe.CurrentRow.DataBoundItem as Livre;
                if (l.disponible == true)
                {
                    if (txtNomEmprunteur.Text != "")
                    {
                        Emprunt emprunt = new Emprunt();
                        emprunt.nomEmprunteur = txtNomEmprunteur.Text;
                        emprunt.dateEmprunt = DateTime.Now;
                        emprunt.livreEmprunte = l;
                        listeEmprunts.Add(emprunt);
                        l.disponible = false;
                        SauvegarderLivres();
                        SauvegarderEmprunt();
                        dgvListe.DataSource = null;
                        dgvListe.DataSource = listeLivres;
                        cbbAffichage.SelectedIndex = 0;

                    }
                    else
                    {
                        MessageBox.Show("Veuillez entrer le nom de l'emprunteur.");
                    }
                }
                else
                {
                    MessageBox.Show("Le livre est déjà emprunté.");
                }
            }
            else
            {
                MessageBox.Show("Aucune ligne sélectionnée.");
            }
        }

        private void cbbAffichage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbAffichage.SelectedIndex == 0)
            {
                dgvListe.DataSource = null;
                dgvListe.DataSource = listeLivres;
            }
            else if (cbbAffichage.SelectedIndex == 1)
            {
                var disponibles = listeLivres.Where(l => l.disponible).ToList();
                dgvListe.DataSource = null;
                dgvListe.DataSource = disponibles;
            }
            else if (cbbAffichage.SelectedIndex == 2)
            {
                ChargerEmprunt();
            }
        }
    }
}
