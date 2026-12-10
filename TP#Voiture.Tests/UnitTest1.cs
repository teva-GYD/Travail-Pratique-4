using System;
using Xunit;
using TP3_Applications_Voiture;

namespace TP3Voiture.Tests
{
    // ----------------------------------------------------------- PARTIE B — TESTS UNITAIRES (TU-01 à TU-06) --------------------------------------------------------------------------
    public class TestsUnitaires
    {
        [Theory]
        [InlineData(45.0f, 3, 135.0f)]   
        [InlineData(85.0f, 7, 595.0f)]   
        [InlineData(50.0f, 1, 50.0f)]    
        public void CalculerCoutLocation_DureeValide_RetourneCoutTotal(float prixJournalier, int nombreJours, float coutAttendu)
        {
            Voiture voiture = new Voiture("Toyota", "Corolla", 2022, 15000, prixJournalier, "V001");

            float resultat = voiture.CalculerCoutLocation(nombreJours);

            Assert.Equal(coutAttendu, resultat);
        }

        [Fact]
        public void CreerVoiture_ValeursLimitesMinimales_CreeVoitureValide()
        {
            int anneeMinimale = 1800;
            int kilometrageNul = 0;

            Voiture voiture = new Voiture("Ford", "Model T", anneeMinimale, kilometrageNul, 100.0f, "V100");

            Assert.Equal(1800, voiture.Annee);
            Assert.Equal(0, voiture.Kilometrage);
        }

        [Fact]
        public void CalculerCoutLocation_NombreJoursZero_LeveArgumentException()
        {
            Voiture voiture = new Voiture("Honda", "Civic", 2021, 28000, 50.0f, "V002");

            Assert.Throws<ArgumentException>(() => voiture.CalculerCoutLocation(0));
        }

        [Fact]
        public void CreerUtilisateur_NomVide_LeveArgumentException()
        {
            string nomInvalide = "   ";
            string motDePasseValide = "Secret123";

            Assert.Throws<ArgumentException>(() => new Utilisateur(nomInvalide, motDePasseValide));
        }
    }

    // ----------------------------------------------------------- PARTIE C — TESTS D'INTÉGRATION (TI-01 à TI-03) --------------------------------------------------------------------------
    public class TestsIntegration
    {
        [Fact]
        public void InscriptionEtConnexion_NouvelUtilisateurValide_EnregistreEtAuthentifieCompte()
        {
            GestionComptes gestionComptes = new GestionComptes();
            InscriptionUtilisateur inscription = new InscriptionUtilisateur(gestionComptes);

            bool estCree = inscription.CreerCompte("alex", "Pass123");
            Compte compteConnecte = gestionComptes.Connexion("alex", "Pass123");

            Assert.True(estCree);
            Assert.Single(gestionComptes.Comptes);
            Assert.NotNull(compteConnecte);
            Assert.Equal("alex", compteConnecte.Nom);
            Assert.Equal(0, compteConnecte.Securite);
        }

        [Fact]
        public void AjouterVoiture_CodeDejaExistantDansCatalogue_RefuseAjoutEtConserveEtatInitial()
        {
            Catalogue catalogue = new Catalogue();
            Voiture voiture1 = new Voiture("Toyota", "Corolla", 2022, 15000, 45.0f, "V001");
            Voiture voitureDoublon = new Voiture("Honda", "Civic", 2023, 5000, 55.0f, "V001");
            catalogue.AjouterVoiture(voiture1);

            Assert.Throws<ArgumentException>(() => catalogue.AjouterVoiture(voitureDoublon));
            Assert.Single(catalogue);
            Assert.Equal("Toyota", catalogue["V001"].Marque);
        }

        [Fact]
        public void GerantAdmin_CreerPuisSupprimerCompteAdmin_MetAJourGestionComptes()
        {
            GestionComptes gestionComptes = new GestionComptes();
            GerantAdmin gerant = new GerantAdmin("Gerant", "Admin123", gestionComptes);
            gestionComptes.AjouterCompte(gerant);

            bool adminCree = gerant.CreerCompte("adminTest", "AdminPass");
            bool adminSupprime = gerant.SupprimerCompte("adminTest");
            Compte rechercheApresSuppression = gestionComptes.Connexion("adminTest", "AdminPass");

            Assert.True(adminCree);
            Assert.True(adminSupprime);
            Assert.Single(gestionComptes.Comptes);
            Assert.Null(rechercheApresSuppression);
        }
    }
}