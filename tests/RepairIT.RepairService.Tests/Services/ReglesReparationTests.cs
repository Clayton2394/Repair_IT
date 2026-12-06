using RepairIT.RepairService.Services;
using RepairIT.Shared.Enums;
using static RepairIT.RepairService.Tests.ReparationFabrique;

namespace RepairIT.RepairService.Tests.Services;

public class ReglesReparationTests
{
    // ---------- Changement de statut ----------

    [Theory]
    [InlineData(StatutReparation.EnAttente, StatutReparation.Diagnostic)]
    [InlineData(StatutReparation.Diagnostic, StatutReparation.EnCours)]
    [InlineData(StatutReparation.EnCours, StatutReparation.Annule)]
    [InlineData(StatutReparation.EnCours, StatutReparation.EnAttente)]
    public void ChangementStatut_AvantCloture_EstAutorise(StatutReparation actuel, StatutReparation nouveau)
    {
        var exception = Record.Exception(() => ReglesReparation.VerifierChangementStatut(Reparation(statut: actuel), nouveau));

        Assert.Null(exception);
    }

    [Fact]
    public void ChangementStatut_LivraisonDUneReparationTerminee_EstAutorisee()
    {
        var exception = Record.Exception(() => ReglesReparation.VerifierChangementStatut(Terminee(), StatutReparation.Livre));

        Assert.Null(exception);
    }

    [Fact]
    public void ChangementStatut_VersTermine_EstRefuse()
    {
        Assert.Throws<RegleMetierException>(() =>
            ReglesReparation.VerifierChangementStatut(Reparation(statut: StatutReparation.EnCours), StatutReparation.Termine));
    }

    [Fact]
    public void ChangementStatut_LivraisonNonTerminee_EstRefusee()
    {
        Assert.Throws<RegleMetierException>(() =>
            ReglesReparation.VerifierChangementStatut(Reparation(statut: StatutReparation.EnCours), StatutReparation.Livre));
    }

    [Fact]
    public void ChangementStatut_ReparationAnnulee_EstRefuse()
    {
        Assert.Throws<RegleMetierException>(() =>
            ReglesReparation.VerifierChangementStatut(Reparation(statut: StatutReparation.Annule), StatutReparation.EnCours));
    }

    [Theory]
    [InlineData(StatutReparation.EnCours)]
    [InlineData(StatutReparation.Annule)]
    public void ChangementStatut_ReparationCloturee_NePeutPasRevenirEnArriereNiEtreAnnulee(StatutReparation nouveau)
    {
        Assert.Throws<RegleMetierException>(() => ReglesReparation.VerifierChangementStatut(Terminee(), nouveau));
    }

    [Fact]
    public void ChangementStatut_ReparationArchivee_EstRefuse()
    {
        var archivee = Reparation(statut: StatutReparation.Annule, archivee: true);

        Assert.Throws<RegleMetierException>(() => ReglesReparation.VerifierChangementStatut(archivee, StatutReparation.EnCours));
    }

    // ---------- Clôture ----------

    [Theory]
    [InlineData(StatutReparation.EnAttente)]
    [InlineData(StatutReparation.EnCours)]
    public void Cloture_ReparationOuverte_EstAutorisee(StatutReparation statut)
    {
        Assert.Null(Record.Exception(() => ReglesReparation.VerifierCloture(Reparation(statut: statut))));
    }

    [Fact]
    public void Cloture_ReparationAnnulee_EstRefusee()
    {
        var exception = Assert.Throws<RegleMetierException>(() =>
            ReglesReparation.VerifierCloture(Reparation(statut: StatutReparation.Annule)));

        Assert.Contains("annulée", exception.Message);
    }

    [Fact]
    public void Cloture_ReparationDejaCloturee_EstRefusee()
    {
        var exception = Assert.Throws<RegleMetierException>(() => ReglesReparation.VerifierCloture(Terminee()));

        Assert.Contains("déjà clôturée", exception.Message);
    }

    [Fact]
    public void Cloture_ReparationArchivee_EstRefusee()
    {
        Assert.Throws<RegleMetierException>(() =>
            ReglesReparation.VerifierCloture(Reparation(statut: StatutReparation.Termine, cloturee: true, archivee: true)));
    }

    // ---------- Archivage ----------

    [Fact]
    public void Archivage_ReparationCloturee_EstAutorise()
    {
        Assert.Null(Record.Exception(() => ReglesReparation.VerifierArchivage(Terminee())));
    }

    [Fact]
    public void Archivage_ReparationAnnulee_EstAutorise()
    {
        Assert.Null(Record.Exception(() => ReglesReparation.VerifierArchivage(Reparation(statut: StatutReparation.Annule))));
    }

    [Theory]
    [InlineData(StatutReparation.EnAttente)]
    [InlineData(StatutReparation.EnCours)]
    public void Archivage_ReparationNonCloturee_EstRefuse(StatutReparation statut)
    {
        Assert.Throws<RegleMetierException>(() => ReglesReparation.VerifierArchivage(Reparation(statut: statut)));
    }

    [Fact]
    public void Archivage_ReparationDejaArchivee_EstRefuse()
    {
        Assert.Throws<RegleMetierException>(() =>
            ReglesReparation.VerifierArchivage(Reparation(statut: StatutReparation.Termine, cloturee: true, archivee: true)));
    }
}
