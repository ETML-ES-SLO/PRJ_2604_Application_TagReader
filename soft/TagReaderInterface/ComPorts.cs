using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO.Ports;
using System.Linq;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Windows.Forms;
namespace TagReaderInterface
{

    //----------------------------------------------------------------------------------//
    //-- nom Classe : PortConfig
    //-- Visibilité : public 
    //-- Type       : class
    //-- Héritage   : -
    //-- description : Class utilisé pour l'initialisation du port COM
    //----------------------------------------------------------------------------------//
    public class PortConfig 
    {
        ComPorts _comPorts = new ComPorts();
        public string PortName { get; set; } = "COM1";
        public int BaudRate { get; set; } = 115200;
        public Parity Parity { get; set; } = Parity.None;
        public int DataBits { get; set; } = 8;
        public StopBits StopBits { get; set; } = StopBits.One;
    }

    //----------------------------------------------------------------------------------//
    //-- nom Classe : ComPorts
    //-- Visibilité : public 
    //-- Type       : class
    //-- Héritage   : -
    //-- description : Gestionnaire de communication série. Gère l'ouverture, la fermeture
    //--               du port matériel, l'envoi de données et la notification des abonnés.
    //----------------------------------------------------------------------------------//
    public class ComPorts
    {
        private SerialPort _port;

        // Événements auxquels n'importe qui peut s'abonner
        public event Action<string> DataReceived;       // tout ceux qui sont abonné à lui recevrons l'information si voulu
        public event Action<string> ErrorOccurred;
        public event Action<bool> ConnectionChanged;

        public static string[] GetAvailablePorts() => SerialPort.GetPortNames();

        // Propriété

        public bool IsConnected => _port != null && _port.IsOpen;

        public string PortName => _port?.PortName;


        //----------------------------------------------------------------------------------//
        //-- nom Methode : Connect  
        //-- paramètre entrée : Class PortConfig - Configue
        //-- paramètre sortie : Public bool
        //-- description : Se connect au port com voulue grace aux info de la class PortConfig
        //----------------------------------------------------------------------------------//
        public bool Connect(PortConfig Configue)
        {
            Form1 form1 = new Form1();
            if (IsConnected)
            {
                Disconnect(); // déconnecte proprement avant de reconnecter car ne devrait pas etre connecté
            }

            try
            {
                _port = new SerialPort(Configue.PortName, Configue.BaudRate, Configue.Parity, Configue.DataBits, Configue.StopBits)
                {
                    ReadTimeout = 500,  // Timeout lecture si rien reçu après 500ms
                    WriteTimeout = 500, // Timeout écriture si envoi bloqué après 500ms
                    Encoding = Encoding.UTF8 // Encodage des chaînes : UTF-8
                };
                
                
                _port.Open();                           // Ouverture physique du port série
                _port.DataReceived += OnDataReceived;   // Abonnement à l'événement interne de réception de données
                MessageBox.Show("Connected");
                ConnectionChanged?.Invoke(true);        // Notifie les abonnés que la connexion est établie
                
                //form1.dummy();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Not Connected. Erreur : {ex.Message}");
                ErrorOccurred?.Invoke($"Connexion échouée : {ex.Message}"); // Notifie les abonnés de l'erreur survenue
                
                //form1.dummy();
                return false;
            }
        }
        //----------------------------------------------------------------------------------//
        //-- nom Methode : Disconnect  
        //-- paramètre entrée : 
        //-- paramètre sortie : Public void
        //-- description : Se deconnect au port com voulue
        //----------------------------------------------------------------------------------//
        public void Disconnect()
        {
            if (_port == null)
            {
                return;              // Rien faire si le port n'est pas connecté
            }

            _port.DataReceived -= OnDataReceived;

            if (_port.IsOpen)
            {

            }
            _port.Close();        // Fermeture du port seulement s'il est encore ouvert
            _port.Dispose();      // Libération des ressources non managées
            _port = null;
            MessageBox.Show("Not Connected");
            ConnectionChanged?.Invoke(false);
        }

        //----------------------------------------------------------------------------------//
        //-- nom Methode : Send  
        //-- paramètre entrée : string message
        //-- paramètre sortie : Public bool
        //-- description : envoi le charactère voulu
        //----------------------------------------------------------------------------------// 

        public bool Send(string message)
        {
            if (!IsConnected)
            {
                ErrorOccurred?.Invoke("Pas connecté.");
                return false;
            }

            try
            {
                _port.WriteLine(message);
                return true;
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke($"Envoi échoué : {ex.Message}");
                return false;
            }
        }
        //----------------------------------------------------------------------------------//
        //-- nom Methode : SendBytes  
        //-- paramètre entrée : byte[] data
        //-- paramètre sortie : Public bool
        //-- description : envoi toute les data contenu dans le tableau
        //----------------------------------------------------------------------------------// 
        public bool SendBytes(byte[] data)
        {
            if (!IsConnected)
            {
                ErrorOccurred?.Invoke("Pas connecté.");
                return false;
            }

            try
            {
                _port.Write(data, 0, data.Length);
                return true;
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke($"Envoi bytes échoué : {ex.Message}");
                return false;
            }
        }
        //----------------------------------------------------------------------------------//
        //-- nom Methode : OnDataReceived  
        //-- paramètre entrée : object sender, SerialDataReceivedEventArgs e
        //-- paramètre sortie : Private void
        //-- description : Intercepte les octets bruts arrivant sur le port COM, les convertit
        //--               en chaîne hexadécimale et déclenche l'événement DataReceived.
        //----------------------------------------------------------------------------------//
        private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                int bytesToRead = _port.BytesToRead;
                if (bytesToRead <= 0) return;

                byte[] buffer = new byte[bytesToRead];
                int bytesRead = _port.Read(buffer, 0, bytesToRead);

                if (bytesRead > 0)
                {
                    // Convertit le buffer en chaîne hexadécimale (ex: "00 12 AB")
                    string hexString = BitConverter.ToString(buffer, 0, bytesRead).Replace("-", " ");

                    // LIGNE DE DIAGNOSTIC VISUEL :
                    System.Diagnostics.Debug.WriteLine($"[MATÉRIEL] Données capturées sur le port COM : {hexString}");

                    // C'est cet appel qui va remplir le buffer du V4050Reader !
                    DataReceived?.Invoke(hexString);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur réception port COM : {ex.Message}");
            }
        }

    }
}
