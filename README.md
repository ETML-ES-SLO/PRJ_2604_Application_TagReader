# Read Me du projet 2604 Application Tag reader
## But du projet
Le but de ce projet est de porter le logiciel du TP d’ELCO de RFID pour la lecture et écriture de carte RFID.
Le développement consistera à analyser le comportement de l'application existante sur machine virtuelle et à vérifier certains points avec le code originel en Visual Basic.
Pour en extraire les spécifications fonctionnelles et de protocoles et les implémenter intégralement en C# .NET pour de l’utilisation sur du Windows 10 voire 11.

## Version de Visual Studio
L'écriture de ce projet va être faite sur Visual Studio 2022, avec ces paramètres :
<img width="1086" height="717" alt="image" src="https://github.com/user-attachments/assets/5955ecdf-9b83-44c1-9cf1-77b81f82e781" />


## Concept scenario
<img width="1151" height="718" alt="Diagramme sans nom drawio (2)" src="https://github.com/user-attachments/assets/3c5f4149-3822-4fe8-9348-e88e004798eb" />


## Explication du code:
### ComPort.cs:
#### Classes:
    //----------------------------------------------------------------------------------//
	//Nom de la class	: PortConfig 
	//Entrée				  : 
	//Sortie				  : 
	//Description			: Classe utilisé pour ramener les information inscrite dans la fenetre pour configurer le Port Com
	//Remarque				: 
	//----------------------------------------------------------------------------------//

    //----------------------------------------------------------------------------------//
    //Nom de la class		: ComPorts 
    //Entrée				: 
    //Sortie				: 
    //Description			: Gestionnaire de communication série.
    //Remarque				: 
    //----------------------------------------------------------------------------------//
    
##### Fonctions de la class ComPorts:
        //----------------------------------------------------------------------------------//
        //-- nom fct : Connect  
        //-- paramètre entrée : Class PortConfig - Configue
        //-- paramètre sortie : Public bool
        //-- description : Se connect au port com voulue grace aux info de la class PortConfig
        //----------------------------------------------------------------------------------//

		//----------------------------------------------------------------------------------//
		//-- nom fct : Disconnect  
		//-- paramètre entrée : 
		//-- paramètre sortie : Public void
		//-- description : Se deconnect au port com voulue
		//----------------------------------------------------------------------------------//

		//----------------------------------------------------------------------------------//
		//-- nom fct : Send  
		//-- paramètre entrée : string message
		//-- paramètre sortie : Public bool
		//-- description : envoi le charactère voulu
		//----------------------------------------------------------------------------------//

		//----------------------------------------------------------------------------------//
		//-- nom fct : SendBytes  
		//-- paramètre entrée : byte[] data
		//-- paramètre sortie : Public bool
		//-- description : envoi toute les data contenu dans le tableau
		//----------------------------------------------------------------------------------// 

		//----------------------------------------------------------------------------------//
		//-- nom fct : OnDataReceived  
		//-- paramètre entrée : object sender, SerialDataReceivedEventArgs e
		//-- paramètre sortie : Private void
		//-- description : recoi toute les datas
		//----------------------------------------------------------------------------------//


### V4050Reader.cs:
#### Classes:
 	//----------------------------------------------------------------------------------//
	//Nom de la class	: V4050Reader 
 	//Description		: Class public pour le type de lecture V4050			: 
 	//----------------------------------------------------------------------------------//

##### Fonctions de la class V4050Reader:

		//----------------------------------------------------------------------------------//
		//-- nom fct : ReadData  
		//-- paramètre entrée : int startAddress, int endAddress
		//-- paramètre sortie : public async Task<byte[]>
		//-- description : Lit une plage de blocs de données du tag V4050
		//----------------------------------------------------------------------------------// 

		//----------------------------------------------------------------------------------//
		//-- nom fct : WriteData  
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






