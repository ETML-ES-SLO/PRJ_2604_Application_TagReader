using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TagReaderInterface
{
    //----------------------------------------------------------------------------------//
    //-- nom Classe : Form1 : Form 
    //-- paramètre entrée : -
    //-- paramètre sortie : public partial class
    //-- description : Classe pour le Form1.cs
    //----------------------------------------------------------------------------------// 
    public partial class Form1 : Form
    {
        private ComPorts _comPorts;
        bool v_WhileV4050 = false;
        int Start_Bit, Stop_Bit;
        bool isAutoReadActive = false;

        //----------------------------------------------------------------------------------//
        //-- nom constructeur : Form1
        //-- paramètre entrée : -
        //-- Visibilité : public 
        //-- paramètre sortie : -
        //-- description : Constructeur de la classe Form1
        //----------------------------------------------------------------------------------// 
        public Form1()
        {
            InitializeComponent();
            _comPorts = new ComPorts();
            GenererGrilleV4050();

        }
        /*************************************************
         *************************************************
         *          Initialisation Port Com
         *************************************************
         ************************************************/

        //----------------------------------------------------------------------------------//
        //-- nom Methode : comPort_MSI_Click 
        //-- paramètre entrée : object sender, EventArgs e
        //-- Visibilité : private 
        //-- paramètre sortie : void
        //-- description : Lorsque le bouton Comport dans le menu strip est appuyé la fenetre 
        //--               d'initialisation du Comport s'ouvre
        //----------------------------------------------------------------------------------// 
        private void comPort_MSI_Click(object sender, EventArgs e)
        {
            ComPorts_Window comPorts_Window = new ComPorts_Window(_comPorts);
            comPorts_Window.Show();
        }

        /*************************************************
         *************************************************
         *          Choix de la carte RFID
         *************************************************
         ************************************************/

        //----------------------------------------------------------------------------------//
        //-- nom Methode : v4050P4150_Click 
        //-- paramètre entrée : object sender, EventArgs e
        //-- Visibilité : private 
        //-- paramètre sortie : void
        //-- description : Lorsque le bouton v4050P4150 dans le menu strip est appuyé le
        //--               groupe box V4050_GB se met visible et la grillle est reinitialisé
        //----------------------------------------------------------------------------------// 
        private void v4050P4150_Click(object sender, EventArgs e)
        {
            V4050GridView.Rows.Clear();
            V4050_GB.Visible = true;
            H400xH410x.Visible = false;
            GenererGrilleV4050();

        }
        //----------------------------------------------------------------------------------//
        //-- nom Methode : h400xH410_Click 
        //-- paramètre entrée : object sender, EventArgs e
        //-- Visibilité : private 
        //-- paramètre sortie : void
        //-- description : Lorsque le bouton h400xH410 dans le menu strip est appuyé le
        //--               groupe box H400xH410x se met visible et la grillle est reinitialisé
        //----------------------------------------------------------------------------------// 
        private void h400xH410_Click(object sender, EventArgs e)
        {
            H400xH410x.Visible = true;
            V4050_GB.Visible = false;
            //GenererGrilleV4050();
        }

        /*************************************************
         *************************************************
         *          V4050 Ecriture et Lecture
         *************************************************
         ************************************************/

        /*************************************************
         *          Initialisation V4050
         ************************************************/

        //----------------------------------------------------------------------------------//
        //-- nom Methode : GenererGrilleV4050 
        //-- paramètre entrée : -
        //-- Visibilité : private 
        //-- paramètre sortie : void
        //-- description : Initialise la grille pour le V4050
        //----------------------------------------------------------------------------------// 

        private void GenererGrilleV4050()
        {
            // On nettoie les anciennes lignes si besoin
            V4050GridView.ScrollBars = ScrollBars.None; // Supprime les barres de défilement
            V4050GridView.RowTemplate.Height = 22;      // Hauteur de ligne plus compacte
            V4050GridView.AllowUserToResizeRows = false;
            V4050GridView.AllowUserToResizeColumns = false;
            V4050GridView.ColumnHeadersVisible = false; // Cache les entêtes si vous n'en avez pas besoin
            V4050GridView.RowHeadersVisible = false;    // Cache la colonne grise de gauche inutile

            V4050GridView.EditMode = DataGridViewEditMode.EditOnEnter;
            V4050GridView.EditingControlShowing -= V4050GridView_ECS;
            V4050GridView.EditingControlShowing += V4050GridView_ECS;
            // ajout des bordures pour definir les cases
            V4050GridView.CellBorderStyle = DataGridViewCellBorderStyle.Raised;
            V4050GridView.GridColor = Color.Gray;


            // Boucle de 0x0000 à 0x0020 en avançant de 2 à chaque fois
            for (int i = 0; i <= 0x20; i += 2)
            {
                // Formate le chiffre en Hexadécimal sur 4 caractères (ex: 000A) + deux points
                string adresse = i.ToString("X4") + ":";

                // Ajoute la ligne dans le tableau
                V4050GridView.Rows.Add(adresse, "00000000", "00000000");
            }

            int totalHeight = V4050GridView.Rows.GetRowsHeight(DataGridViewElementStates.Visible);
            V4050GridView.Height = totalHeight;
        }

        //----------------------------------------------------------------------------------//
        //-- nom Methode : ResetButton_Click 
        //-- paramètre entrée : object sender, EventArgs e
        //-- Visibilité : private 
        //-- paramètre sortie : void
        //-- description : Reset la grille V4050
        //----------------------------------------------------------------------------------// 
        private void ResetButton_Click(object sender, EventArgs e)
        {
            V4050GridView.Rows.Clear();
            GenererGrilleV4050();
        }
        /*************************************************
         *          Partie Lecture V4050
         ************************************************/

        //----------------------------------------------------------------------------------//
        //-- nom Methode : Read_Button_Click 
        //-- paramètre entrée : object sender, EventArgs e
        //-- Visibilité : private 
        //-- paramètre sortie : async void
        //-- description : lorsque le bouton est appuyé gere tout la partie lecture de 
        //--               la carte RFID et le met sur la grille
        //----------------------------------------------------------------------------------// 
        private async void Read_Button_Click(object sender, EventArgs e)
        {

            if (!_comPorts.IsConnected)
            {
                MessageBox.Show("Veuillez d'abord ouvrir le port COM.", "Action impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                // Initialisation du V4050Reader avec le port COM connecté
                V4050Reader v4050_Read = new V4050Reader(_comPorts);

                // Récupération des adresses en hexa (pour garder la meme structure que l'ancien code)
                int startAddress = Convert.ToInt32(Start_TB.Text, 16);
                int endAddress = Convert.ToInt32(End_TB.Text, 16);

                // Désactiver le bouton pendant la lecture pour éviter le spam
                Read_Button.Enabled = false;

                // Appel pour récupérer les octets du Tag
                byte[] byteReceivedV4050 = await v4050_Read.ReadData(startAddress, endAddress);

                if (byteReceivedV4050 != null)
                {
                    MessageBox.Show($"Lecture réussie ! {byteReceivedV4050.Length} octets récupérés.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    int byteOffset = 0;

                    // Parcourir la grille pour appliquer les données lues aux bonnes adresses
                    foreach (DataGridViewRow row in V4050GridView.Rows)
                    {
                        if (row.Cells[0].Value == null) continue;

                        // Récupérer l'adresse de la ligne actuelle (ex: "0002:" -> 2)
                        string strAdresse = row.Cells[0].Value.ToString().Replace(":", "");
                        int rowAddress = Convert.ToInt32(strAdresse, 16);

                        // Si cette ligne correspond à la zone qu'on vient de lire
                        if (rowAddress >= startAddress && rowAddress <= endAddress && byteOffset < byteReceivedV4050.Length)
                        {
                            // Séparer les 8 octets du bloc : 4 octets pour la colonne 1, 4 pour la colonne 2
                            byte[] col1Bytes = new byte[4];
                            byte[] col2Bytes = new byte[4];

                            Array.Copy(byteReceivedV4050, byteOffset, col1Bytes, 0, 4);
                            Array.Copy(byteReceivedV4050, byteOffset + 4, col2Bytes, 0, 4);

                            // Convertir les octets en chaînes Hexadécimales (ex: "A1B2C3D4")
                            string hexCol1 = BitConverter.ToString(col1Bytes).Replace("-", "");
                            string hexCol2 = BitConverter.ToString(col2Bytes).Replace("-", "");

                            // Écrire directement dans les cellules de l'IHM
                            row.Cells[1].Value = hexCol1;
                            row.Cells[2].Value = hexCol2;

                            byteOffset += 8; // Passer au bloc de 8 octets suivant
                        }
                    }


                }
                else
                {
                    MessageBox.Show("Impossible de lire le tag ou réponse invalide.", "Échec", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du traitement : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Réactiver le bouton à la fin
                Read_Button.Enabled = true;
            }

        }

        //----------------------------------------------------------------------------------//
        //-- nom Methode : AutoReadButton_Click 
        //-- paramètre entrée : object sender, EventArgs e
        //-- Visibilité : private 
        //-- paramètre sortie : async void
        //-- description : lorsque le bouton est appuyé gere tout la partie lecture de la carte
        //--                RFID et le met sur la grille en continue jusqu'a l'appuie du bouton
        //----------------------------------------------------------------------------------// 
        private async void AutoReadButton_Click(object sender, EventArgs e)
        {
            if (!_comPorts.IsConnected)
            {
                MessageBox.Show("Veuillez d'abord ouvrir le port COM.", "Action impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (isAutoReadActive)
            {
                isAutoReadActive = false;
                AutoReadButton.Text = "AutoRd";
                AutoReadButton.BackColor = SystemColors.Control; // Remet la couleur normale
                return;
            }
            else
            {
                isAutoReadActive = true;
                AutoReadButton.Text = "Stop";
                AutoReadButton.BackColor = SystemColors.Control; // Remet la couleur normale
                
            }

            try
            {
                V4050Reader v4050AutoRd = new V4050Reader(_comPorts);
                int startAddress = Convert.ToInt32(Start_TB.Text, 16);
                int endAddress = Convert.ToInt32(End_TB.Text, 16);

                // LA BOUCLE AUTOMATIQUE : Tant que le bouton n'a pas mis le booléen à false
                while (isAutoReadActive)
                {
                    // Lancer la lecture sur le badge
                    byte[] byteReceivedV4050 = await v4050AutoRd.ReadData(startAddress, endAddress);

                    // Si on a reçu des données, on met à jour la grille (IHM)
                    if (byteReceivedV4050 != null)
                    {
                        int byteOffset = 0;
                        foreach (DataGridViewRow row in V4050GridView.Rows)
                        {
                            // Ignore la ligne si la cellule d'adresse est vide
                            if (row.Cells[0].Value == null) continue;

                            // Extraction et nettoyage de l'adresse en hexadécimal (ex: "0xA0:" devient "0xA0")
                            string strAdresse = row.Cells[0].Value.ToString().Replace(":", "");
                            // Conversion de l'adresse textuelle hexadécimale en entier (Base 16)
                            int rowAddress = Convert.ToInt32(strAdresse, 16);
                            
                            // Vérification si la ligne courante est dans la plage d'adresses demandée
                            // et s'il reste assez d'octets à traiter dans le buffer
                            if (rowAddress >= startAddress && rowAddress <= endAddress && byteOffset < byteReceivedV4050.Length)
                            {
                                // Initialisation des buffers temporaires (4 octets par colonne / bloc)
                                byte[] col1Bytes = new byte[4];
                                byte[] col2Bytes = new byte[4];

                                // Extraction des 4 octets destinés à la Colonne 1
                                Array.Copy(byteReceivedV4050, byteOffset, col1Bytes, 0, 4);

                                // Extraction des 4 octets suivants (décalage de +4) destinés à la Colonne 2
                                Array.Copy(byteReceivedV4050, byteOffset + 4, col2Bytes, 0, 4);
                                
                                // Conversion des tableaux d'octets en chaînes Hexa (ex: "A1B2C3D4") et mise à jour de l'IHM
                                row.Cells[1].Value = BitConverter.ToString(col1Bytes).Replace("-", "");
                                row.Cells[2].Value = BitConverter.ToString(col2Bytes).Replace("-", "");

                                byteOffset += 8;
                            }
                        }
                    }

                    // PAUSE OBLIGATOIRE avant la prochaine lecture
                    // pour éviter de harceler le port COM et laisse respirer le processeur
                    await Task.Delay(500);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur AutoRead : {ex.Message}");
                isAutoReadActive = false;
                AutoReadButton.Text = "AutoRd";
                AutoReadButton.BackColor = SystemColors.Control;
            }


        }


        /*************************************************
         *          Partie Ecriture V4050
         ************************************************/

        //----------------------------------------------------------------------------------//
        //-- nom Methode : V4050GridView_ECS 
        //-- paramètre entrée : object sender, DataGridViewEditingControlShowingEventArgs e
        //-- Visibilité : private 
        //-- paramètre sortie : void
        //-- description : permet de cliquer sur un des chiffres de la grille sans tout selectioner
        //----------------------------------------------------------------------------------// 
        private void V4050GridView_ECS(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is TextBox textBox)
            {
                textBox.KeyPress -= Cellule_KeyPress;
                textBox.KeyPress += Cellule_KeyPress;
                this.BeginInvoke(new Action(() =>
                {
                    // Récupère la position locale de la souris par rapport à la zone de texte
                    Point positionSouris = textBox.PointToClient(Cursor.Position);

                    // Trouve l'index du caractère (le 0 exact) situé sous la souris
                    int indexCaractere = textBox.GetCharIndexFromPosition(positionSouris);

                    // Annule la sélection bleue et positionne le curseur clignotant
                    textBox.SelectionLength = 0;
                    textBox.SelectionStart = indexCaractere;
                }));
            }
        }

        //----------------------------------------------------------------------------------//
        //-- nom Methode : Cellule_KeyPress 
        //-- paramètre entrée : object sender, KeyPressEventArgs e
        //-- Visibilité : private 
        //-- paramètre sortie : void
        //-- description : Permet de remplacer le caractère sous le curseur lors d'une frappe clavier
        //----------------------------------------------------------------------------------// 
        private void Cellule_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                if (char.IsControl(e.KeyChar)) return;

                int positionCurseur = textBox.SelectionStart;

                if (positionCurseur >= textBox.Text.Length)
                {
                    e.Handled = true;
                    return;
                }

                // Remplace le caractère visuellement dans la cellule
                string debut = textBox.Text.Substring(0, positionCurseur);
                string fin = textBox.Text.Substring(positionCurseur + 1);

                textBox.Text = debut + e.KeyChar + fin;
                textBox.SelectionStart = positionCurseur + 1;

                e.Handled = true;
            }
        }

        //----------------------------------------------------------------------------------//
        //-- nom Methode : WriteButton_Click 
        //-- paramètre entrée : object sender, EventArgs e
        //-- Visibilité : private 
        //-- paramètre sortie : async void
        //-- description : Permet d'écrire les valeurs de la grille vers la carte RFID
        //----------------------------------------------------------------------------------// 
        private async void WriteButton_Click(object sender, EventArgs e)
        {
            if (!_comPorts.IsConnected)
            {
                MessageBox.Show("Veuillez d'abord ouvrir le port COM.", "Action impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                V4050Reader v4050Write = new V4050Reader(_comPorts);
                // Récupération des adresses
                int startAddress = Convert.ToUInt16(Start_TB.Text);
                int endAddress = Convert.ToUInt16(End_TB.Text);

                // pour calculer la taille requise
                int numBlocks = (endAddress - startAddress) + 1;
                // donc Nb de bloc * 8 octets
                byte[] byteToWriteV405 = new byte[numBlocks * 8];

                int i = 0;
                foreach (DataGridViewRow row in V4050GridView.Rows)
                {
                    if (row.Cells[0].Value == null) continue;

                    // On extrait l'adresse écrite dans la première colonne (ex: "0002:" -> 2)
                    string strAdresse = row.Cells[0].Value.ToString().Replace(":", "");
                    int rowAddress = Convert.ToInt32(strAdresse, 16);

                    // Si la ligne correspond à notre plage d'adresses
                    if (rowAddress >= startAddress && rowAddress <= endAddress)
                    {
                        // On récupère les chaînes Hexa des deux colonnes de données
                        string col1 = row.Cells[1].Value?.ToString() ?? "00000000";
                        string col2 = row.Cells[2].Value?.ToString() ?? "00000000";
                        string fullHex = col1 + col2; // Fusionne pour avoir les 8 octets (16 caractères hexa)

                        // Conversion de la chaîne de la ligne en tableau temporaire de 8 octets
                        byte[] rowBytes = v4050Write.ConvertHexStringToByteArray(fullHex);

                        // Copie de ces 8 octets dans notre tableau principal
                        Array.Copy(rowBytes, 0, byteToWriteV405, i, 8);
                        i += 8;
                    }
                }

                // Envoyer les datas à écrire (avec le mot-clé await !)
                // Note: Pensez à ajouter "async" à la signature de votre méthode courante
                bool reussite = await v4050Write.WriteData(startAddress, endAddress, byteToWriteV405);

            }
            catch (Exception ex) {
                MessageBox.Show($"Erreur d'envoi : {ex.Message}", "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        /*************************************************
         *************************************************
         *          H400x Lecture seule
         *************************************************
         ************************************************/
        private void ReadButtonH400x_Click(object sender, EventArgs e)
        {

        }

        private void Reset_H400x_Click(object sender, EventArgs e)
        {

        }

        private void AutoRdButtonH400x_Click(object sender, EventArgs e)
        {

        }

    }
}
