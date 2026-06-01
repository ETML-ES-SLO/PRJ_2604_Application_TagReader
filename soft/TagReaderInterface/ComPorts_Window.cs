using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO.Ports;

namespace TagReaderInterface
{
    

    //----------------------------------------------------------------------------------//
    //-- nom Classe : ComPorts_Window
    //-- Visibilité : public 
    //-- Type       : partial class
    //-- Héritage   : Form
    //-- description : Fenêtre d'interface utilisateur permettant de configurer et 
    //--               d'initialiser les paramètres du port COM.
    //----------------------------------------------------------------------------------//
    public partial class ComPorts_Window : Form
    {
        PortConfig config = new PortConfig();
        ComPorts Connection;

        bool Connect_DontConnect = false;

        //----------------------------------------------------------------------------------//
        //-- nom Constructeur : ComPorts_Window
        //-- Heritage : Form
        //-- paramètre entrée : -
        //-- Visibilité : public 
        //-- paramètre sortie : -
        //-- description : Initialize le ComPorts_Window
        //----------------------------------------------------------------------------------// 
        public ComPorts_Window(ComPorts originalConnection)
        {
            InitializeComponent();
            Connection = originalConnection;
            string[] portsDisponibles = SerialPort.GetPortNames();
            PortComInit();
            PortCom_CB.Items.AddRange(portsDisponibles);
        }
        //----------------------------------------------------------------------------------//
        //-- nom fonction : PortComInit
        //-- Heritage : Form
        //-- paramètre entrée : -
        //-- Visibilité : private 
        //-- paramètre sortie : void
        //-- description : Initialize le port com avec des valeurs de base
        //----------------------------------------------------------------------------------// 
        private void PortComInit()
        {
            BaudeRateCB.Text = "115200";
            DataBitsTB.Text = "8";
            ParityCB.Text = "None";
            StopBitTB.Text = "1";
        }

        //----------------------------------------------------------------------------------//
        //-- nom fonction : OK_Button_Click
        //-- Heritage : Form
        //-- paramètre entrée : object sender, EventArgs e
        //-- Visibilité : private 
        //-- paramètre sortie : void
        //-- description : Lorsque le bouton ok est appuyé le port com est initialisé
        //----------------------------------------------------------------------------------//
        private void OK_Button_Click(object sender, EventArgs e)
        {
            if (Connect_DontConnect)
            {
                OK_Button.Text = "Connect";
                Connect_DontConnect = false;
                PortCom_CB.Enabled = true;
                Connection.Disconnect();
                return;
            }
            else
            {
                OK_Button.Text = "Disconnect";
                Connect_DontConnect = true;
                PortCom_CB.Enabled = false;
                
            }

            // 2. Remplir l'objet avec les choix de l'utilisateur
            config.PortName = PortCom_CB.SelectedItem?.ToString() ?? "COM14";    // a changer le com1
            config.BaudRate = int.Parse(BaudeRateCB.Text);
            config.DataBits = int.Parse(DataBitsTB.Text);
            config.Parity = (Parity)Enum.Parse(typeof(Parity), ParityCB.Text);
            // Attention : Si ton texte est "1", il faut le mapper correctement à StopBits.One
            string stopValue = StopBitTB.Text;
            if (stopValue == "1") config.StopBits = StopBits.One;
            else if (stopValue == "2") config.StopBits = StopBits.Two;
            else config.StopBits = (StopBits)Enum.Parse(typeof(StopBits), stopValue);

            Connection.Connect(config);
            

        }
        //----------------------------------------------------------------------------------//
        //-- nom fonction : Close_Button_Click
        //-- Heritage : Form
        //-- paramètre entrée : object sender, EventArgs e
        //-- Visibilité : private 
        //-- paramètre sortie : void
        //-- description : Lorsque le bouton close est appuyé la fenetre se ferme
        //----------------------------------------------------------------------------------//
        private void Close_Button_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //----------------------------------------------------------------------------------//
        //-- nom fonction : PortCom_CB_DD
        //-- Heritage : Form
        //-- paramètre entrée : object sender, EventArgs e
        //-- Visibilité : private 
        //-- paramètre sortie : void
        //-- description : Lorsque le combo box se deploy lis tout les ports com disponible
        //----------------------------------------------------------------------------------//
        private void PortCom_CB_DD(object sender, EventArgs e)
        {
            // clear la liste à chaque "drop down"
            PortCom_CB.Items.Clear();
            // add une nouvelle liste de port com
            string[] portsDisponibles = SerialPort.GetPortNames();
            PortCom_CB.Items.AddRange(portsDisponibles);
        }
    }
}
