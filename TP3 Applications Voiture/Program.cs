using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TP3_Applications_Voiture;
using static TP3_Applications_Voiture.Admin;

namespace TP3_Applications_Voiture
{
    public interface ICreationCompte
    {
        bool CreerCompte(string nom, string password);
    }

    public class InscriptionUtilisateur : ICreationCompte
    {
        private GestionComptes gestionComptes;

        public InscriptionUtilisateur(GestionComptes gestionComptes)
        {
            this.gestionComptes = gestionComptes;
        }

        public bool CreerCompte(string nom, string password)
        {
            // new Utilisateur met automatiquement la sécurité à 0 !
            return gestionComptes.CreerEtEnregistrer(nom, password, typeof(Utilisateur));
        }
    }

    public abstract class Compte
    {
        private string nom;
        private string password;
        readonly int securite;

        // ========================================================================
        // PROPRIÉTÉ NOM - LECTURE SEULE
        // ========================================================================
        public string Nom
        {
            get
            {
                return nom;
            }

            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Le nom du d'utilisateur ne peut pas être vide");
                }
                nom = value;
            }
        }


        // ========================================================================
        // PROPRIÉTÉ PASSWORD
        // ========================================================================
        public string Password
        {
            get
            {
                return password;
            }

            set 
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Le mot de passe ne peut pas être vide");
                }
                password = value;
            }
        }


        // ========================================================================
        // PROPRIÉTÉ NiveauSecurite
        // ========================================================================
        public int Securite
        {
            get
            {
                return securite;
            }
        }

        // ========================================================================
        // CONSTRUCTEUR
        // ========================================================================
        protected Compte(string nom, string password, int securite)
        {
            Nom = nom;
            Password = password;
            this.securite = securite;
        }
    }


    // ============================================================================
    // SOUS-CLASSE : Utilisateur
    // ============================================================================
    public class Utilisateur : Compte
    {
        public Utilisateur(
            string nom,
            string password
        )
            : base(nom, password, 0)
        {

        }  
        
        //public void Acheter()  
        //{
        //}

        //pas eu le temp d'incorporer les fonctions de cette façon la


        //public void Ajouter()
        //{
        //}

    }


    // ============================================================================
    // SOUS-CLASSE : Admin
    // ============================================================================
    public class Admin : Compte
    {
        public Admin(
            string nom,
            string password
        )
            : base(nom, password, 1)
        {

        }

        //public void ApprouverVoiture() pas eu le temp de l'incorporer de cette façon
        //{

        //}

        //public void ModifierPrixVoiture()  pas eu le temp de le faire
        //{ 
        //}

        //public void EffacerVoiture() pas eu le temp de le faire
        //{
        //}
    }


    // ============================================================================
    // SOUS-CLASSE : GerantAdmin
    // ============================================================================
    public class GerantAdmin : Compte, ICreationCompte
    {
        private GestionComptes gestionComptes;

        public GerantAdmin(
            string nom,
            string password,
            GestionComptes gestionComptes
        )
            : base(nom, password, 2)
        {
            this.gestionComptes = gestionComptes;
        }

        public bool CreerCompte(string nom, string password)
        {
            return gestionComptes.CreerEtEnregistrer(nom, password, typeof(Admin));
        }

        public bool SupprimerCompte(string nom)
        {
            return gestionComptes.SupprimerCompte(nom);
        }
    }


    public class GestionComptes
    {
        // ========================================================================
        // LIST - Pour parcourir
        // ========================================================================
        private List<Compte> comptes = new List<Compte>();

        public List<Compte> Comptes
        {
            get { return comptes; }
        }
        // ========================================================================
        // DICTIONARY - Chercher pour login
        // ========================================================================
        private Dictionary<string, Compte> comptesParNom = new Dictionary<string, Compte>();


        // ========================================================================
        // HASHSET - Empecher les doublons pour creation
        // ========================================================================
        private HashSet<string> nomsUtilises = new HashSet<string>();


        // ========================================================================
        // Creer Compte
        // ========================================================================
        public bool CreerEtEnregistrer(string nom, string password, Type typeCompte)
        {
            Compte nouveauCompte;

            if (typeCompte == typeof(Admin))
                nouveauCompte = new Admin(nom, password);
            else
                nouveauCompte = new Utilisateur(nom, password);

            return AjouterCompte(nouveauCompte);
        }


        // ========================================================================
        // AJOUTER ET TRIER DANS LA BONNE LISTE
        // ========================================================================
        public bool AjouterCompte(Compte compte)
        {
            bool nomNouveau = nomsUtilises.Add(compte.Nom);
            if (!nomNouveau)
            {
                return false; // Le nom existe deja, on arrete tout
            }

            comptes.Add(compte);
            comptesParNom.Add(compte.Nom, compte);
            return true; // Ajoute avec succes
        }


        // ========================================================================
        // SUPPRIMER UN COMPTE (Synchronisé sur les 3 collections)
        // ========================================================================
        public bool SupprimerCompte(string nom)
        {
            if (comptesParNom.ContainsKey(nom))
            {
                Compte compteASupprimer = comptesParNom[nom];

                // Empêcher la suppression du GerantAdmin (sécurité 2) par accident
                if (compteASupprimer.Securite == 2)
                {
                    return false;
                }

                comptes.Remove(compteASupprimer);
                comptesParNom.Remove(nom);
                nomsUtilises.Remove(nom);
                return true;
            }
            return false; // Compte introuvable
        }


        // ========================================================================
        // RECHERCHE POUR LA CONNEXION
        // ========================================================================
        public Compte Connexion(string nom, string password)
        {
            if (comptesParNom.ContainsKey(nom))
            {
                Compte compteTrouve = comptesParNom[nom];

                if (compteTrouve.Password == password)
                {
                    return compteTrouve;
                }
            }
            return null;
        }
    }

    public enum StatutPublication
    {
        EnAttente,
        Approuvee,
        Refusee
    }

    public class Voiture
    {
        private string marque;
        private string model;
        private int annee;
        private int kilometrage;
        private float prix;
        private string itemcode;
        private StatutPublication statut;

        public string Marque
        {
            get
            {
                return marque;
            }

            private set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("Le nom ne peut pas être vide.");
                marque = value;
            }
        }

        public string Model
        {
            get
            {
                return model;
            }
            private set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("Le nom ne peut pas être vide.");
                model = value;
            }
        }

        public int Annee
        {
            get
            {
                return annee;
            }

            private set
            {
                if (value < 1800)
                    throw new ArgumentException("L'annee ne peut pas etre inferieur a 1800.");

                annee = value;
            }
        }

        public int Kilometrage
        {
            get
            {
                return kilometrage;
            }

            private set
            {
                if (value < 0)
                    throw new ArgumentException("Le kilometrage ne peut pas etre negatif.");

                kilometrage = value;
            }
        }

        public float Prix
        {
            get
            {
                return prix;
            }

            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Valeur ne peux pas être négatif");
                }
                prix = value;
            }
        }

        public string Itemcode
        {
            get
            {
                return itemcode;
            }

            private set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("L'itemcode ne peut pas être vide.");
                itemcode = value;
            }
        }

        public StatutPublication Statut
        {
            get 
            {
                return statut; 
            }
            set
            {
                statut = value;
            }
        }

        public Voiture(string marque, string model, int annee, int kilometrage, float prix, string itemcode)
        {
            Marque = marque;
            Model = model;
            Annee = annee;
            Kilometrage = kilometrage;
            Prix = prix;
            Itemcode = itemcode;
        }

        public float CalculerCoutLocation(int nombreJours)
        {
            if (nombreJours <= 0)
                throw new ArgumentException("Le nombre de jours doit être supérieur à 0.");
            return Prix * nombreJours;
        }
    }


    public class Catalogue : IEnumerable<Voiture>
    {
        private List<Voiture> voitures;

        public Catalogue()
        {
            voitures = new List<Voiture>();
        }

        public void AjouterVoiture(Voiture voiture)
        {
            foreach (Voiture e in voitures)
            {
                if (voiture.Itemcode == e.Itemcode)
                {
                    throw new ArgumentException("Le code existe déjà.");
                }
            }
            voitures.Add(voiture);
        }
        public Voiture this[int index]
        {
            get
            {
                return voitures[index];
            }
        }
        public Voiture this[string code]
        {
            get
            {
                foreach (Voiture e in voitures)
                {
                    if (e.Itemcode == code)
                    {
                        return e;
                    }
                }

                throw new KeyNotFoundException("Aucun équipement ne possède ce code.");
            }
        }

        public IEnumerator<Voiture> GetEnumerator()
        {
            return voitures.GetEnumerator();
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public Voiture Voiture
        {
            get => default;
            set
            {
            }
        }

        public void SupprimerVoiture(string code)
        {
            Voiture voitureASupprimer = this[code];
            voitures.Remove(voitureASupprimer);
        }
    }


    internal class Program
    {
        public static void AjouterEtAfficherResultat(GestionComptes gestion, Compte compte)
        {
            bool ajoute = gestion.AjouterCompte(compte);

            if (ajoute)
            {
                Console.WriteLine($"Ajouté : {compte.Nom} (Niveau de sécurité : {compte.Securite})");
            }
            else
            {
                Console.WriteLine($"Refusé : le nom '{compte.Nom}' existe déjà.");
            }
        }

        static void Main(string[] args)
        {
            GestionComptes gestionComptes = new GestionComptes();
            ICreationCompte inscription = new InscriptionUtilisateur(gestionComptes);

            Catalogue catalogue = new Catalogue();


            //voiture ajouter de base pour les test
            catalogue.AjouterVoiture(new Voiture("Toyota", "Corolla", 2022, 15000, 45.0f, "V001") { Statut = StatutPublication.Approuvee });
            catalogue.AjouterVoiture(new Voiture("Honda", "Civic", 2021, 28000, 50.0f, "V002") { Statut = StatutPublication.Approuvee });
            catalogue.AjouterVoiture(new Voiture("Tesla", "Model 3", 2023, 5000, 85.0f, "V003") { Statut = StatutPublication.Approuvee });
            catalogue.AjouterVoiture(new Voiture("Toyota", "Corolla", 2010, 1000, 45.0f, "V004") { Statut = StatutPublication.Approuvee });
            catalogue.AjouterVoiture(new Voiture("Honda", "Civic", 2011, 2800, 50.0f, "V005") { Statut = StatutPublication.Approuvee });
            catalogue.AjouterVoiture(new Voiture("Tesla", "Model 3", 2003, 50000, 85.0f, "V006"));


            // ====================================================================
            // COMPTE GERANTADMIN PAR DÉFAUT
            // ====================================================================
            GerantAdmin gerantParDefaut = new GerantAdmin("Gerant", "Admin123", gestionComptes);
            gestionComptes.AjouterCompte(gerantParDefaut);

            bool quitter = false;

            while (!quitter)
            {
                Console.WriteLine("\n=== MENU PRINCIPAL ===");
                Console.WriteLine("1. Se connecter");
                Console.WriteLine("2. Créer un compte Utilisateur");
                Console.WriteLine("3. Quitter");
                Console.Write("Votre choix : ");
                string choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        SeConnecter(gestionComptes, catalogue);
                        break;

                    case "2":
                        DemanderCreationCompte(inscription);
                        break;

                    case "3":
                        quitter = true;
                        break;

                    default:
                        Console.WriteLine("Choix invalide.");
                        break;
                }
            }
        }

        // ========================================================================
        // CONNEXION ET REDIRECTION SELON LE NUMÉRO DE SÉCURITÉ
        // ========================================================================
        static void SeConnecter(GestionComptes gestionComptes, Catalogue catalogue)
        {
            Console.Write("Nom d'utilisateur : ");
            string nom = Console.ReadLine();

            Console.Write("Mot de passe : ");
            string password = Console.ReadLine();

            Compte compteConnecte = gestionComptes.Connexion(nom, password);

            if (compteConnecte == null)
            {
                Console.WriteLine("Nom d'utilisateur ou mot de passe incorrect.");
                return;
            }

            Console.WriteLine($"\nBienvenue {compteConnecte.Nom}!");

            // Redirection basée sur le numéro de sécurité (0, 1 ou 2)
            bool deconnecte = false;
            string rep;
            switch (compteConnecte.Securite)
            {
                //==================================================================
                // Utilisateur
                //==================================================================
                case 0:
                    deconnecte = false;

                    Console.WriteLine("Accès au menu Utilisateur...");
                    do
                    {
                        Console.WriteLine("                  MENU\n");
                        Console.WriteLine("        1)Afficher les voitures a louer");
                        Console.WriteLine("        2)Louer une voiture");
                        Console.WriteLine("        3)Mettre a louer une voiture");
                        Console.WriteLine("        4)Se déconnecter");

                        Console.Write("Fournir votre choix (1-4) : ");
                        rep = Console.ReadLine();

                        switch (rep)
                        {
                            case "1":
                                {
                                    foreach (Voiture voiture in catalogue)            // Le foreach parcours les equipement dans le catalogue
                                    {
                                        if (voiture.Statut == StatutPublication.Approuvee)
                                        {
                                            Console.WriteLine("\n");
                                            Console.WriteLine("Code - " + voiture.Itemcode);
                                            Console.WriteLine("Marque - " + voiture.Marque);
                                            Console.WriteLine("Model - " + voiture.Model);
                                            Console.WriteLine("Annee - " + voiture.Annee);
                                            Console.WriteLine("Kilometrage - " + voiture.Kilometrage);
                                            Console.WriteLine("Prix - " + voiture.Prix + "$");
                                            Console.WriteLine("\n------------------------------------------------------------------------------------------------------");
                                        }
                                    }
                                    Console.ReadKey();
                                    break;
                                }
                            case "2":
                                {
                                    Console.Write("Entrez le code du produit que vous souhaitez louer : ");
                                    string itemcode = Console.ReadLine();
                                    Voiture voiture = catalogue[itemcode];
                                    Console.Write("Combien de jours souhaitez-vous louer l'équipement ? ");
                                    int nombreJours = int.Parse(Console.ReadLine());
                                    float cout = voiture.CalculerCoutLocation(nombreJours);
                                    Console.WriteLine("Le cout de location est de : " + cout + "$");
                                    catalogue.SupprimerVoiture(itemcode);
                                    Console.WriteLine("Voiture loué avec succès !");
                                    Console.ReadKey();
                                    break;
                                }

                            case "3":
                                {
                                    Console.Write("Entrez l'itemcode : ");
                                    string itemcode = Console.ReadLine();
                                    Console.Write("Entrez la marque : ");
                                    string marque = Console.ReadLine();
                                    Console.Write("Entrez le model : ");
                                    string model = Console.ReadLine();
                                    Console.Write("Entrez le prix par jour : ");
                                    float prix = float.Parse(Console.ReadLine());
                                    Console.Write("Entrez l'annee : ");
                                    int annee = int.Parse(Console.ReadLine());
                                    Console.Write("Entrez le kilometrage : ");
                                    int kilometrage = int.Parse(Console.ReadLine());

                                    Voiture voiture = new Voiture(
                                        marque,
                                        model,
                                        annee,
                                        kilometrage,
                                        prix,
                                        itemcode
                                    );
                                    catalogue.AjouterVoiture(voiture);
                                    Console.WriteLine("Voiture ajouté avec succès !");
                                    Console.ReadKey();
                                    break;
                                }

                            case "4":
                                {
                                    deconnecte = true;
                                    break;
                                }
                        }
                    }
                    while (!deconnecte);
                    break;


                //==================================================================
                // Admin
                //==================================================================
                case 1:
                    deconnecte = false;

                    Console.WriteLine("Accès au menu Admin...");
                    do
                    {
                        Console.WriteLine("                  MENU\n");
                        Console.WriteLine("        1)Afficher les voitures a louer");
                        Console.WriteLine("        2)Supprimer une voiture");
                        Console.WriteLine("        3)Accepter les demandes des clients");
                        Console.WriteLine("        4)Se déconnecter");

                        Console.Write("Fournir votre choix (1-4) : ");
                        rep = Console.ReadLine();

                        switch (rep)
                        {
                            case "1":
                                {
                                    foreach (Voiture voiture in catalogue)            // Le foreach parcours les equipement dans le catalogue
                                    {
                                        if (voiture.Statut == StatutPublication.Approuvee)
                                        {
                                            Console.WriteLine("\n");
                                            Console.WriteLine("Code - " + voiture.Itemcode);
                                            Console.WriteLine("Marque - " + voiture.Marque);
                                            Console.WriteLine("Model - " + voiture.Model);
                                            Console.WriteLine("Annee - " + voiture.Annee);
                                            Console.WriteLine("Kilometrage - " + voiture.Kilometrage);
                                            Console.WriteLine("Prix - " + voiture.Prix + "$");
                                            Console.WriteLine("\n------------------------------------------------------------------------------------------------------");
                                        }
                                    }
                                    Console.ReadKey();
                                    break;
                                }
                            case "2":
                                {
                                    Console.Write("Entrez le code du produit que vous souhaitez supprimer : ");
                                    string itemcode = Console.ReadLine();
                                    Voiture voiture = catalogue[itemcode];
                                    catalogue.SupprimerVoiture(itemcode);
                                    Console.WriteLine("Voiture supprimer avec succès !");
                                    Console.ReadKey();
                                    break;
                                }

                            case "3":
                                {
                                    var enAttente = catalogue.Where(v => v.Statut == StatutPublication.EnAttente).ToList();

                                    if (enAttente.Count == 0)
                                    {
                                        Console.WriteLine("Aucune voiture en attente d'approbation.");
                                    }
                                    else
                                    {
                                        foreach (Voiture voiture in enAttente)
                                        {
                                            Console.WriteLine("\n==================================================================================================================");
                                            Console.WriteLine($"{voiture.Marque} {voiture.Model} {voiture.Annee} {voiture.Kilometrage} Km {voiture.Prix}$");
                                            Console.Write("Approuver ? (O/N) : ");
                                            string choix = Console.ReadLine();

                                            if (choix?.ToUpper() == "O")
                                            {
                                                voiture.Statut = StatutPublication.Approuvee;
                                            }
                                            else
                                            {
                                                voiture.Statut = StatutPublication.Refusee;
                                            }
                                        }
                                    }

                                    Console.WriteLine("\nVoitures publiées :");
                                    foreach (Voiture voiture in catalogue)
                                    {
                                        if (voiture.Statut == StatutPublication.Approuvee)
                                        {
                                            Console.WriteLine($"{voiture.Marque} {voiture.Model}");
                                        }
                                    }
                                    Console.ReadKey();
                                    break;
                                }

                            case "4":
                                {
                                    deconnecte = true;
                                    break;
                                }
                        }
                    }
                    while (!deconnecte);              
                    break;


                //==================================================================
                // GerantAdmin
                //==================================================================
                case 2:
                    MenuGerantAdmin((GerantAdmin)compteConnecte, gestionComptes, deconnecte);
                    break;

                default:
                    Console.WriteLine("Niveau de sécurité inconnu.");
                    break;
            }
        }

        // ========================================================================
        // MENU DU GERANTADMIN (Sécurité 2)
        // ========================================================================
        static void MenuGerantAdmin(GerantAdmin gerant, GestionComptes gestionComptes, bool deconnecte)
        {
            deconnecte = false;
            do
            {
                Console.WriteLine("\n--- MENU GÉRANT ADMIN (Niveau 2) ---");
                Console.WriteLine("1. Créer un compte Admin");
                Console.WriteLine("2. Supprimer un compte");
                Console.WriteLine("3. Afficher tous les comptes");
                Console.WriteLine("4. Se déconnecter");
                Console.Write("Votre choix : ");
                string choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        DemanderCreationCompte(gerant);
                        break;

                    case "2":
                        DemanderSuppressionCompte(gerant, gestionComptes);
                        break;

                    case "3":
                        foreach (Compte c in gestionComptes.Comptes)
                        {
                            Console.WriteLine($"- {c.Nom} (Sécurité : {c.Securite})");
                        }
                        break;

                    case "4":
                        deconnecte = true;
                        break;

                    default:
                        Console.WriteLine("Choix invalide.");
                        break;
                }
            }
            while (!deconnecte);
        }

        // ========================================================================
        // CRÉATION ET SUPPRESSION
        // ========================================================================
        static void DemanderCreationCompte(ICreationCompte createur)
        {
            Console.Write("Nom d'utilisateur : ");
            string nom = Console.ReadLine();

            Console.Write("Mot de passe : ");
            string password = Console.ReadLine();

            try
            {
                bool ajoute = createur.CreerCompte(nom, password);

                if (ajoute)
                {
                    Console.WriteLine($"Ajouté : {nom}");
                }
                else
                {
                    Console.WriteLine($"Refusé : le nom '{nom}' existe déjà.");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Erreur de saisie : {ex.Message}");
            }
        }

        static void DemanderSuppressionCompte(GerantAdmin gerant, GestionComptes gestion)
        {
            Console.Write("Entrez le nom du compte à supprimer : ");
            string nom = Console.ReadLine();

            if (gerant.SupprimerCompte(nom))
            {
                Console.WriteLine($"Le compte '{nom}' a été supprimé.");
            }
            else
            {
                Console.WriteLine($"Impossible de supprimer '{nom}' (introuvable ou protégé).");
            }
        }
    }
}
