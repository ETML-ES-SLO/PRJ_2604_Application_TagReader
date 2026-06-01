# Read Me du projet 2604 Application Tag reader
## But du projet
Le but de ce projet est de porter le logiciel du TP d’ELCO de RFID pour la lecture et écriture de carte RFID.
Le développement consistera à analyser le comportement de l'application existante sur machine virtuelle et à vérifier certains points avec le code originel en Visual Basic.
Pour en extraire les spécifications fonctionnelles et de protocoles et les implémenter intégralement en C# .NET pour de l’utilisation sur du Windows 10 voire 11.

## Version de Visual Studio
L'écriture de ce projet va être faite sur Visual Studio 2022, avec ces paramètres :
<img width="1086" height="717" alt="image" src="https://github.com/user-attachments/assets/5955ecdf-9b83-44c1-9cf1-77b81f82e781" />
Ajout de paquet NuGet : RealTaiizor pour l'affichage

## Concept scenario
<img width="1151" height="718" alt="Diagramme sans nom drawio (2)" src="https://github.com/user-attachments/assets/3c5f4149-3822-4fe8-9348-e88e004798eb" />


## Explication du code:
### ComPort.cs:
#### Classes:
    //----------------------------------------------------------------------------------//
    //-- nom Classe : PortConfig
    //-- Visibilité : public 
    //-- Type       : class
    //-- Héritage   : -
    //-- description : Class utilisé pour l'initialisation du port COM
    //----------------------------------------------------------------------------------//
	//----------------------------------------------------------------------------------//
    //-- nom Classe : ComPorts
    //-- Visibilité : public 
    //-- Type       : class
    //-- Héritage   : -
    //-- description : Gestionnaire de communication série. Gère l'ouverture, la fermeture
    //--               du port matériel, l'envoi de données et la notification des abonnés.
    //----------------------------------------------------------------------------------//
    
##### Fonctions de la class ComPorts:
        //----------------------------------------------------------------------------------//
        //-- nom Methode : Connect  
        //-- paramètre entrée : Class PortConfig - Configue
        //-- paramètre sortie : Public bool
        //-- description : Se connect au port com voulue grace aux info de la class PortConfig
        //----------------------------------------------------------------------------------//
		//----------------------------------------------------------------------------------//
		//-- nom Methode : Disconnect  
		//-- paramètre entrée : 
		//-- paramètre sortie : Public void
		//-- description : Se deconnect au port com voulue
		//----------------------------------------------------------------------------------//
		//----------------------------------------------------------------------------------//
		//-- nom Methode : Send  
		//-- paramètre entrée : string message
		//-- paramètre sortie : Public bool
		//-- description : envoi le charactère voulu
		//----------------------------------------------------------------------------------//
		//----------------------------------------------------------------------------------//
		//-- nom Methode : SendBytes  
		//-- paramètre entrée : byte[] data
		//-- paramètre sortie : Public bool
		//-- description : envoi toute les data contenu dans le tableau
		//----------------------------------------------------------------------------------// 
		//----------------------------------------------------------------------------------//
        //-- nom Methode : OnDataReceived  
        //-- paramètre entrée : object sender, SerialDataReceivedEventArgs e
        //-- paramètre sortie : Private void
        //-- description : Intercepte les octets bruts arrivant sur le port COM, les convertit
        //--               en chaîne hexadécimale et déclenche l'événement DataReceived.
        //----------------------------------------------------------------------------------//

### V4050Reader.cs:
#### Classes:
 	//----------------------------------------------------------------------------------//
	//Nom de la class	: V4050Reader 
 	//Description		: Class public pour le type de lecture V4050			: 
 	//----------------------------------------------------------------------------------//

##### Fonctions de la class V4050Reader:

		//----------------------------------------------------------------------------------//
		//-- nom Methode : ReadData  
		//-- paramètre entrée : int startAddress, int endAddress
		//-- paramètre sortie : public async Task<byte[]>
		//-- description : Lit une plage de blocs de données du tag V4050
		//----------------------------------------------------------------------------------// 
		//----------------------------------------------------------------------------------//
		//-- nom Methode : WriteData  
		//-- paramètre entrée : int startAddress, int endAddress, byte[] data
		//-- paramètre sortie : public async Task<bool>
		//-- description : Écrit des données dans une plage de blocs spécifiée sur le tag V4050.
		//----------------------------------------------------------------------------------// 
		//----------------------------------------------------------------------------------//
        //-- nom Methode : WaitForResponse 
        //-- paramètre entrée : int startAddress, int endAddress, byte[] data
        //-- paramètre sortie : public async Task<bool>
        //-- description : Écrit des données dans une plage de blocs spécifiée sur le tag V4050.
        //----------------------------------------------------------------------------------// 
		//----------------------------------------------------------------------------------//
        //-- nom Methode : CalculateChecksum 
        //-- paramètre entrée : byte[] buffer, int length
        //-- paramètre sortie : private byte 
        //-- description : Calcul le checksum
        //----------------------------------------------------------------------------------// 
		//----------------------------------------------------------------------------------//
        //-- nom Methode : ConvertHexStringToByteArray 
        //-- paramètre entrée : string hex
        //-- paramètre sortie : public byte 
        //-- description : convertis les valeus hexa en bytes
        //----------------------------------------------------------------------------------// 

### Form1.cs:
#### Classes:
 	//----------------------------------------------------------------------------------//
    //-- nom Classe : Form1 : Form 
    //-- paramètre entrée : -
    //-- paramètre sortie : public partial class
    //-- description : Classe pour le Form1.cs
    //----------------------------------------------------------------------------------// 

##### Fonctions de la class Form1:
		//----------------------------------------------------------------------------------//
        //-- nom Methode : comPort_MSI_Click 
        //-- paramètre entrée : object sender, EventArgs e
        //-- paramètre sortie : private void
        //-- description : Lorsque le bouton Comport dans le menu strip est appuyé la fenetre 
        //--               d'initialisation du Comport s'ouvre
        //----------------------------------------------------------------------------------// 
		//----------------------------------------------------------------------------------//
        //-- nom Methode : v4050P4150_Click 
        //-- paramètre entrée : object sender, EventArgs e
        //-- paramètre sortie : private void
        //-- description : Lorsque le bouton v4050P4150 dans le menu strip est appuyé le
        //--               groupe box V4050_GB se met visible et la grillle est reinitialisé
        //----------------------------------------------------------------------------------// 
		//----------------------------------------------------------------------------------//
        //-- nom Methode : h400xH410_Click 
        //-- paramètre entrée : object sender, EventArgs e
        //-- Visibilité : private 
        //-- paramètre sortie : void
        //-- description : Lorsque le bouton h400xH410 dans le menu strip est appuyé le
        //--               groupe box H400xH410x se met visible et la grillle est reinitialisé
        //----------------------------------------------------------------------------------// 
		//----------------------------------------------------------------------------------//
        //-- nom Methode : GenererGrilleV4050 
        //-- paramètre entrée : -
        //-- Visibilité : private 
        //-- paramètre sortie : void
        //-- description : Initialise la grille pour le V4050
        //----------------------------------------------------------------------------------// 
		//----------------------------------------------------------------------------------//
        //-- nom Methode : Read_Button_Click 
        //-- paramètre entrée : object sender, EventArgs e
        //-- Visibilité : private 
        //-- paramètre sortie : async void
        //-- description : lorsque le bouton est appuyé gere tout la partie lecture de 
        //--               la carte RFID et le met sur la grille
        //----------------------------------------------------------------------------------// 
		//----------------------------------------------------------------------------------//
        //-- nom Methode : AutoReadButton_Click 
        //-- paramètre entrée : object sender, EventArgs e
        //-- Visibilité : private 
        //-- paramètre sortie : async void
        //-- description : lorsque le bouton est appuyé gere tout la partie lecture de la carte
        //--                RFID et le met sur la grille en continue jusqu'a l'appuie du bouton
        //----------------------------------------------------------------------------------// 
		//----------------------------------------------------------------------------------//
        //-- nom Methode : V4050GridView_ECS 
        //-- paramètre entrée : object sender, DataGridViewEditingControlShowingEventArgs e
        //-- Visibilité : private 
        //-- paramètre sortie : void
        //-- description : permet de cliquer sur un des chiffres de la grille sans tout selectioner
        //----------------------------------------------------------------------------------// 
		//----------------------------------------------------------------------------------//
        //-- nom Methode : Cellule_KeyPress 
        //-- paramètre entrée : object sender, KeyPressEventArgs e
        //-- Visibilité : private 
        //-- paramètre sortie : void
        //-- description : Permet de remplacer le caractère sous le curseur lors d'une frappe clavier
        //----------------------------------------------------------------------------------// 
		//----------------------------------------------------------------------------------//
        //-- nom Methode : ResetButton_Click 
        //-- paramètre entrée : object sender, EventArgs e
        //-- Visibilité : private 
        //-- paramètre sortie : void
        //-- description : Reset la grille V4050
        //----------------------------------------------------------------------------------// 
		//----------------------------------------------------------------------------------//
        //-- nom Methode : WriteButton_Click 
        //-- paramètre entrée : object sender, EventArgs e
        //-- Visibilité : private 
        //-- paramètre sortie : async void
        //-- description : Permet d'écrire les valeurs de la grille vers la carte RFID
        //----------------------------------------------------------------------------------// 
		
### ComPorts_Window.cs:
#### Classes:
	//----------------------------------------------------------------------------------//
    //-- nom Classe : ComPorts_Window
    //-- Visibilité : public 
    //-- Type       : partial class
    //-- Héritage   : Form
    //-- description : Fenêtre d'interface utilisateur permettant de configurer et 
    //--               d'initialiser les paramètres du port COM.
    //----------------------------------------------------------------------------------//

##### Fonctions de la class Form1:
		//----------------------------------------------------------------------------------//
        //-- nom Constructeur : ComPorts_Window
        //-- Heritage : Form
        //-- paramètre entrée : -
        //-- Visibilité : public 
        //-- paramètre sortie : -
        //-- description : Initialize le ComPorts_Window
        //----------------------------------------------------------------------------------// 
		//----------------------------------------------------------------------------------//
        //-- nom fonction : PortComInit
        //-- Heritage : Form
        //-- paramètre entrée : -
        //-- Visibilité : public 
        //-- paramètre sortie : void
        //-- description : Initialize le port com avec des valeurs de base
        //----------------------------------------------------------------------------------//
		//----------------------------------------------------------------------------------//
        //-- nom fonction : OK_Button_Click
        //-- Heritage : Form
        //-- paramètre entrée : object sender, EventArgs e
        //-- Visibilité : private 
        //-- paramètre sortie : void
        //-- description : Lorsque le bouton ok est appuyé le port com est initialisé
        //----------------------------------------------------------------------------------//
		//----------------------------------------------------------------------------------//
        //-- nom fonction : Close_Button_Click
        //-- Heritage : Form
        //-- paramètre entrée : object sender, EventArgs e
        //-- Visibilité : private 
        //-- paramètre sortie : void
        //-- description : Lorsque le bouton close est appuyé la fenetre se ferme
        //----------------------------------------------------------------------------------//
		//----------------------------------------------------------------------------------//
        //-- nom fonction : PortCom_CB_DD
        //-- Heritage : Form
        //-- paramètre entrée : object sender, EventArgs e
        //-- Visibilité : private 
        //-- paramètre sortie : void
        //-- description : Lorsque le combo box se deploy lis tout les ports com disponible
        //----------------------------------------------------------------------------------//

## État d'avancement du développement :

Le code n'est pas fonctionnel dans sa totalité. Voici le détail des éléments opérationnels et des points bloquants :

 * Interface et Port COM (Fonctionnels) :

	- L'ouverture/fermeture de la page ainsi que la connexion/déconnexion au port COM fonctionnent correctement.
	- L’affichage de la page du port COM est complet.
	- L’affichage pour le V4050 est entièrement finalisé.
	- Le Menu Strip est implémenté : les boutons pour le type de tag sont fonctionnels (par exemple, un clic sur V4050 masque le GroupBox du H4100, affiche celui du V4050 et réinitialise la Grid). Il ne reste qu'à coder 	  l'action Exit (fermeture de l'application).

* Interface (En cours / À implémenter) :

	- Le GroupBox pour le H4100 a été mis en place graphiquement, il ne reste plus qu'à le coder.
	- La TextBox indiquant les commandes ou l'état de la connexion au port COM a été créée, mais elle n'est pas encore implémentée (en attente de la résolution des fonctions de lecture/écriture).

* Lecture (Non fonctionnelle) :

	- Le code pour les lectures Single et Auto a été écrit mais ne fonctionne pas (rien n'est reçu).
	- Pistes de résolution : Le problème provient très probablement de la fonction ReadData dans V4050Reader.cs. De plus, dans la méthode WaitForResponse, currentBytes.Length reste toujours à null. Le problème pourrait 		  donc également venir de la méthode ConvertHexStringToByteArray (à vérifier).

* Écriture (Non fonctionnelle) :

	- Le code pour le Write a été écrit mais n'a pas pu être testé en profondeur.
	- Erreurs constatées :
		- Tentative d'écriture en hexadécimal (ex: 1C) Message d'erreur : "Le format de la chaîne d'entrée est incorrect".
		- Saisie de valeurs numériques de 3 à 18 Message d'erreur : "Les caractères supplémentaires ne pouvant pas être analysés sont à la fin de la chaîne".
			
