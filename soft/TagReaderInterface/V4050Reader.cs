using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TagReaderInterface
{
    //----------------------------------------------------------------------------------//
    //Nom de la class	: V4050Reader 
    //Description		: Class public pour le type de lecture V4050			: 
    //----------------------------------------------------------------------------------//
    public class V4050Reader
    {
        // Octets de commande typiques pour le protocole V4050
        private const byte CMD_LOGIN = 0x01;
        private const byte CMD_READ = 0x02;
        private const byte CMD_WRITE = 0x03;

        // Référence vers votre gestionnaire de port COM
        private readonly ComPorts _comPorts;

        // Buffer temporaire pour accumuler les données reçues textuelles (Hex)
        private string _receivedDataBuffer = "";
        private readonly object _lock = new object();

        // Constructeur mis à jour pour injecter ComPorts
        public V4050Reader(ComPorts comPorts)
        {
            _comPorts = comPorts ?? throw new ArgumentNullException(nameof(comPorts));
        }

        //----------------------------------------------------------------------------------//
        //-- nom fct : ReadData 
        //-- paramètre entrée : int startAddress, int endAddress
        //-- paramètre sortie : public async Task<byte[]>
        //-- description : Lit une plage de blocs de données du tag V4050
        //----------------------------------------------------------------------------------// 
        public async Task<byte[]> ReadData(int startAddress, int endAddress)
        {
            try
            {
                // Validations initiales des arguments et de l'état du port
                if (startAddress > endAddress)
                    throw new ArgumentException("L'adresse de départ doit être inférieure à l'adresse de fin.");
                // Validation de l'état de la connexion
                if (!_comPorts.IsConnected)
                    throw new InvalidOperationException("Le port série n'est pas ouvert.");

                // Calcul du nombre de blocs à lire (Logique spécifique à la grille : 2 blocs par ligne, 4 octets par bloc)
                // (Ecart d'adresse / 2 + 1) donne le nombre de lignes de la grille.
                // Chaque ligne contient 2 blocs (Colonne 1 + Colonne 2).
                int numBlocks = ((endAddress - startAddress) / 2 + 1) * 2;

                int expectedDataLength = numBlocks * 4; // Volume de données utiles attendu (4 par bloc)
                int expectedRxLength = 1 + expectedDataLength + 1; // Taille totale de la trame retour : [STATUT] [DONNEES] [CHKSUM]

                // Construction de la trame de requête : [CMD_READ] [ADDR_DEBUT] [NB_BLOCS] [CHKSUM]
                byte[] txBuffer = new byte[4];
                txBuffer[0] = CMD_READ;
                txBuffer[1] = (byte)startAddress;
                txBuffer[2] = (byte)numBlocks;
                txBuffer[3] = CalculateChecksum(txBuffer, 3);

                // Préparation de la réception (Abonnement temporaire à l'événement de lecture)
                lock (_lock) { _receivedDataBuffer = ""; }
                Action<string> dataHandler = (hexData) => {
                    lock (_lock) { _receivedDataBuffer += hexData + " "; }
                };

                _comPorts.DataReceived += dataHandler;

                // Envoi de la requête de lecture
                _comPorts.SendBytes(txBuffer);

                // Attente des données reçues avec un timeout de 2000ms
                byte[] rxBuffer = await WaitForResponse(expectedRxLength, 2000);

                // Désabonnement
                _comPorts.DataReceived -= dataHandler;

                // Extraction et traitement des données en cas de réponse valide (Statut 0x00 = OK)
                if (rxBuffer != null && rxBuffer[0] == 0x00) 
                {
                    byte[] data = new byte[expectedDataLength];
                    // Copie des données utiles en excluant l'octet de statut initial
                    Array.Copy(rxBuffer, 1, data, 0, expectedDataLength);
                    return data;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Erreur de lecture : " + ex.Message);
            }
            // Retourne null si la lecture a échoué ou si le statut reçu n'est pas OK
            return null;
        }

        //----------------------------------------------------------------------------------//
        //-- nom fct : WriteData 
        //-- paramètre entrée : int startAddress, int endAddress, byte[] data
        //-- paramètre sortie : public async Task<bool>
        //-- description : Écrit des données dans une plage de blocs spécifiée sur le tag V4050.
        //----------------------------------------------------------------------------------// 
        public async Task<bool> WriteData(int startAddress, int endAddress, byte[] data)
        {
            try
            {
                // Validations initiales des arguments et de l'état du port
                if (startAddress > endAddress)
                    throw new ArgumentException("L'adresse de départ doit être inférieure à l'adresse de fin.");
                // Validation de l'état de la connexion
                if (!_comPorts.IsConnected)
                    throw new InvalidOperationException("Le port série n'est pas ouvert.");

                // Calcul et validation des dimensions des données (4 octets par bloc)
                int numBlocks = (endAddress - startAddress) + 1;
                int expectedLength = numBlocks * 4;

                if (data.Length < expectedLength)
                    throw new ArgumentException($"Données insuffisantes. Attendu : {expectedLength} octets.");

                // 3. Construction de la trame : [CMD_WRITE] [ADDR_DEBUT] [NB_BLOCS] [DONNEES...] [CHKSUM]
                // Taille totale = 3 octets d'en-tête + les données utiles + 1 octet de Checksum
                byte[] txBuffer = new byte[3 + expectedLength + 1];
                txBuffer[0] = CMD_WRITE;
                txBuffer[1] = (byte)startAddress;
                txBuffer[2] = (byte)numBlocks;
                // Copie des données utiles dans le buffer d'émission après l'en-tête
                Array.Copy(data, 0, txBuffer, 3, expectedLength);
                // Calcul et injection du Checksum à la fin du buffer
                txBuffer[txBuffer.Length - 1] = CalculateChecksum(txBuffer, txBuffer.Length - 1);

                // Préparation de la réception (Abonnement temporaire à l'événement de lecture)
                lock (_lock) { _receivedDataBuffer = ""; }
                Action<string> dataHandler = (hexData) => {
                    lock (_lock) { _receivedDataBuffer += hexData + " "; }
                };
                _comPorts.DataReceived += dataHandler;

                // Transmission des données sur le port série
                _comPorts.SendBytes(txBuffer);

                // Attente de la réponse (Réponse attendue : [STATUT] [CHKSUM] -> 2 octets, Timeout : 2s)
                byte[] rxBuffer = await WaitForResponse(2, 2000);

                // Nettoyage : Désabonnement immédiat de l'événement pour éviter les fuites de mémoire
                _comPorts.DataReceived -= dataHandler;
                // Vérification du statut de retour (0x00 indique généralement un succès)
                return rxBuffer != null && rxBuffer[0] == 0x00;
            }
            catch (Exception ex)
            {
                // Log de l'erreur en mode Debug sans bloquer l'application
                System.Diagnostics.Debug.WriteLine("Erreur d'écriture : " + ex.Message);
                return false;
            }
        }


        //----------------------------------------------------------------------------------//
        //-- nom Methode : WaitForResponse 
        //-- paramètre entrée : int expectedLength, int timeoutMs
        //-- paramètre sortie : public async Task<byte[]>
        //-- description : Écrit des données dans une plage de blocs spécifiée sur le tag V4050.
        //----------------------------------------------------------------------------------// 
        private async Task<byte[]> WaitForResponse(int expectedLength, int timeoutMs)
        {
            int elapsed = 0;
            int sleepTime = 20;

            // Boucle de  active tant que le timeout n'est pas atteint
            while (elapsed < timeoutMs)
            {
                string currentRaw = "";
                // Extraction sécurisée (Thread-safe) de la chaîne de caractères brute accumulée
                lock (_lock) { currentRaw = _receivedDataBuffer; }
                // Conversion du flux hexadécimal textuel en tableau d'octets exploitables
                byte[] currentBytes = ConvertHexStringToByteArray(currentRaw);

                // Vérification si le volume de données reçues est suffisant
                if (currentBytes.Length >= expectedLength)
                {
                    // Extraction stricte du nombre d'octets attendus (tronque le surplus éventuel)
                    byte[] result = currentBytes.Take(expectedLength).ToArray();

                    // Validation de l'intégrité : Comparaison du checksum reçu (dernier octet) avec le calculé
                    byte calculatedCs = CalculateChecksum(result, expectedLength - 1);
                    if (result[expectedLength - 1] != calculatedCs)
                    {
                        throw new FormatException("Erreur de validation de trame : Checksum invalide.");
                    }
                    return result;
                }
                // Pause pour libérer le thread principal avant la prochaine vérification
                await Task.Delay(sleepTime);
                elapsed += sleepTime;
            }
            // Sortie de boucle sans données suffisantes après expiration du délai
            throw new TimeoutException("Délai d'attente dépassé lors de la réception des données du V4050.");
        }
        //----------------------------------------------------------------------------------//
        //-- nom Methode : CalculateChecksum 
        //-- paramètre entrée : byte[] buffer, int length
        //-- paramètre sortie : private byte 
        //-- description : Calcul le checksum
        //----------------------------------------------------------------------------------// 
        private byte CalculateChecksum(byte[] buffer, int length)
        {
            byte checksum = 0;
            for (int i = 0; i < length; i++)
            {
                checksum ^= buffer[i]; // XOR cumulé
            }
            return checksum;
        }
        //----------------------------------------------------------------------------------//
        //-- nom Methode : ConvertHexStringToByteArray 
        //-- paramètre entrée : string hex
        //-- paramètre sortie : public byte 
        //-- description : convertis les valeus hexa en bytes
        //----------------------------------------------------------------------------------// 
        public byte[] ConvertHexStringToByteArray(string hex)
        {
            if (string.IsNullOrWhiteSpace(hex)) return new byte[0];

            // Nettoie tous les espaces et tirets
            hex = hex.Replace(" ", "").Replace("-", "").Trim();

            // Sécurité si le nombre de caractères est impair
            if (hex.Length % 2 != 0) return new byte[0];

            byte[] bytes = new byte[hex.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return bytes;
        }
    }
}