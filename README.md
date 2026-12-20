# RepairIT


Application de gestion d'un prestataire de **ventes et réparations d'ordinateurs**, développée en
**microservices ASP.NET Core** avec un front **Blazor WebAssembly**.
Projet du module *Environnement .NET et C# (ALTN71)*, EFREI 2026-2027.

> **Version actuelle : V3, gestion commerciale.**
> Enregistrement et historique filtrable des ventes, tableau de bord (chiffre d'affaires mensuel, top des produits,
> statistiques) calculé en LINQ et async/await, exports CSV, tests unitaires mis à jour (203 tests, 97 % de couverture).
> Versions précédentes : V1 (catalogue, utilisateurs), V2 (clients, réparations, PostgreSQL).

## Membres du groupe

| Nom | Prénom |
|-----|--------|
| LAI | Ivan |
| HABYALIMANA | Clayton |

---

## Sommaire

1. [Démarrage rapide](#démarrage-rapide)
2. [Architecture](#architecture)
3. [Modèles de données](#modèles-de-données)
4. [API REST](#api-rest)
5. [Front Blazor](#front-blazor)
6. [Tests et couverture](#tests-et-couverture)
7. [Choix techniques](#choix-techniques)
8. [Feuille de route](#feuille-de-route)

---

## Démarrage rapide

**Prérequis :** SDK .NET 10 (`dotnet --list-sdks`) et **Docker Desktop démarré** (pour PostgreSQL).

| Script        | Rôle                                                                                   |
|---------------|----------------------------------------------------------------------------------------|
| `lancer.bat`  | Compile la solution, démarre PostgreSQL (Docker), les 6 APIs et le front (une fenêtre par projet), ouvre le navigateur |
| `arreter.bat` | Arrête tous les projets et le conteneur PostgreSQL (les données sont conservées)         |
| `tests.bat`   | Lance tous les tests avec couverture et génère un rapport HTML                         |

Une fois lancé :

| Application                | URL                                         |
|----------------------------|---------------------------------------------|
| Front (gestionnaire)       | http://localhost:5000                       |
| Front (administration)     | http://localhost:5000/admin                 |
| API Catalogue              | http://localhost:5101/api/ordinateurs       |
| API Utilisateurs           | http://localhost:5102/api/utilisateurs      |
| API Réparations            | http://localhost:5103/api/reparations       |
| API Ventes                 | http://localhost:5104/api/ventes            |
| API Tableau de bord        | http://localhost:5104/api/statistiques      |
| API Clients                | http://localhost:5106/api/clients           |
| Swagger Catalogue          | http://localhost:5101/swagger               |
| Swagger Utilisateurs       | http://localhost:5102/swagger               |
| Swagger Réparations / Ventes / Authentification | http://localhost:5103/swagger · :5104/swagger · :5105/swagger |
| Swagger Clients            | http://localhost:5106/swagger               |
| PostgreSQL                 | `localhost:5432` (utilisateur `repairit`, mot de passe `repairit`) |

### Base de données PostgreSQL

PostgreSQL tourne dans un conteneur Docker décrit par `docker-compose.yml` (image `postgres:17-alpine`,
port **5432**, données conservées dans le volume `repairit-donnees`). `lancer.bat` le démarre
automatiquement ; on peut aussi le gérer à la main :

```bash
docker compose up -d      # démarrer PostgreSQL
docker compose down       # l'arrêter (données conservées)
docker compose down -v    # l'arrêter et effacer toutes les données (repartir de zéro)
```

Un seul serveur PostgreSQL, mais **une base par microservice** : `repairit_catalogue`,
`repairit_utilisateurs`, `repairit_clients`, `repairit_reparations`, `repairit_ventes`. Chaque base est **créée et remplie
automatiquement** au premier démarrage de son service. Les chaînes de connexion sont dans le
`appsettings.json` de chaque service (`ConnectionStrings`).

---

## Architecture

```
RepairIT/
├── RepairIT.sln
├── docker-compose.yml                     PostgreSQL :5432
├── lancer.bat · arreter.bat · tests.bat
├── src/
│   ├── RepairIT.Client                   Front Blazor WebAssembly           :5000
│   ├── RepairIT.CatalogService           API catalogue d'ordinateurs        :5101  ✅ V1
│   ├── RepairIT.UserService              API gestion des utilisateurs       :5102  ✅ V1
│   ├── RepairIT.RepairService            API réparations                    :5103  ✅ V2
│   ├── RepairIT.SalesService             API ventes et tableau de bord      :5104  ✅ V3
│   ├── RepairIT.AuthentificationService  API authentification / Keycloak    :5105  (squelette, V5)
│   ├── RepairIT.CustomerService          API gestion des clients            :5106  ✅ V2
│   └── RepairIT.Shared                   Modèles (entités), DTO, énumérations, export CSV, options communes
└── tests/
    ├── RepairIT.CatalogService.Tests
    ├── RepairIT.UserService.Tests
    ├── RepairIT.CustomerService.Tests
    ├── RepairIT.RepairService.Tests
    ├── RepairIT.SalesService.Tests
    └── RepairIT.Shared.Tests
```

```mermaid
flowchart LR
    Client["RepairIT.Client<br/>Blazor WASM :5000"]
    Catalog["CatalogService :5101"]
    Users["UserService :5102"]
    Repair["RepairService :5103"]
    Sales["SalesService :5104"]
    Auth["AuthentificationService :5105"]
    Customers["CustomerService :5106"]
    subgraph PG["PostgreSQL :5432 (Docker)"]
        DB1[("repairit_catalogue")]
        DB2[("repairit_utilisateurs")]
        DB3[("repairit_clients")]
        DB4[("repairit_reparations")]
        DB5[("repairit_ventes")]
    end
    Shared["RepairIT.Shared"]

    Client -- HTTP/JSON --> Catalog
    Client -- HTTP/JSON --> Users
    Catalog --> DB1
    Users --> DB2
    Customers --> DB3
    Repair --> DB4
    Sales --> DB5
    Shared -. référencé par .-> Client & Catalog & Users & Repair & Sales & Auth & Customers
```

### Découpage d'un microservice

Chaque microservice implémenté suit la même organisation en couches :

```
Controllers/     → expose l'API REST, traduit les résultats en codes HTTP (200, 201, 204, 404, 409)
Services/        → règles métier, logging, conversion entité ↔ DTO (Mapper)
Repositories/    → accès aux données via EF Core, derrière une interface
Data/            → DbContext (configuration du modèle) + DbInitializer (création et données de démo)
Configuration/   → classes d'options liées à appsettings.json
```

Les **entités** (`Ordinateur`, `Utilisateur`) ne sont pas dans les microservices mais dans
`RepairIT.Shared/Models`, à côté des DTO et des énumérations. Elles restent de simples classes C# :
toute la configuration EF Core (tables, longueurs, index, conversions) est faite en *Fluent API* dans
le `DbContext` de chaque service, si bien que `RepairIT.Shared` ne dépend pas d'EF Core.

Le contrôleur ne connaît que l'interface du service, et le service que l'interface du repository.
Toutes les dépendances sont injectées : chaque couche peut donc être testée isolément avec Moq.

---

## Modèles de données

Chaque microservice possède sa propre base. Les entités correspondantes sont définies dans `RepairIT.Shared/Models` (`Ordinateur.cs`, `Utilisateur.cs`, `Client.cs`).

```mermaid
erDiagram
    ORDINATEURS {
        int Id PK
        string Marque "max 50, requis"
        string Modele "max 100, requis"
        string Processeur "max 100, requis"
        int MemoireRamGo
        int StockageGo
        decimal Prix "precision 10,2"
        int QuantiteEnStock
        string Etat "Neuf | Reconditionne | Occasion"
        string Description "max 500, optionnel"
        datetime DateAjout
    }

    UTILISATEURS {
        int Id PK
        string UserKeycloak "NON_SYNCHRONISE en V1"
        string Nom "max 50, requis"
        string Prenom "max 50, requis"
        string Email "max 100, unique"
        string Role "Gestionnaire | Administrateur"
        bool EstActif
        datetime DateCreation
    }

    CLIENTS {
        int Id PK
        string Nom "max 50, requis"
        string Prenom "max 50, requis"
        string Telephone "max 20, requis"
        string AdressePostale "max 200, requis"
        string Email "max 100, unique"
        datetime DateCreation
    }
```

- **Aucun mot de passe** n'est stocké : l'authentification sera entièrement déléguée à Keycloak (V5).
  En V1, le champ `UserKeycloak` reçoit la valeur par défaut `NON_SYNCHRONISE`, comme demandé.
- Les énumérations (`Etat`, `Role`) sont stockées **en texte** pour rester lisibles en base.
- L'email (utilisateurs et clients) est normalisé (minuscules, sans espaces) et protégé par un **index unique**.

### Réparations (`repairit_reparations`)

Entité `RepairIT.Shared/Models/Reparation.cs`, énumérations `StatutReparation` et `TypeReparation` dans `RepairIT.Shared/Enums`.

```mermaid
erDiagram
    REPARATIONS {
        int Id PK
        datetime DateDepot "fixée à l'enregistrement"
        datetime DateCloture "null tant que non clôturée"
        string Statut "EnAttente | Diagnostic | EnCours | Termine | Livre | Annule"
        string TypeReparation "9 types, voir ci-dessous"
        decimal Montant "estimé au dépôt, définitif à la clôture"
        string Description "max 500, optionnel"
        bool EstArchivee
        int ClientId "id du CustomerService"
        int OrdinateurId "id du CatalogService"
        int UtilisateurId "id du UserService"
    }
```

- **Types de réparation** : `Diagnostic`, `ReinstallationWindows`, `NettoyageComplet`, `ChangementEcran`,
  `ChangementSsd`, `ChangementRam`, `ChangementBatterie`, `SuppressionVirus`, `RecuperationDonnees`.
- `ClientId`, `OrdinateurId` et `UtilisateurId` sont de **simples identifiants, sans clé étrangère** :
  le client, l'ordinateur et l'utilisateur vivent dans les bases d'autres microservices.
- **Données de démo** : 6 réparations, une par statut, rattachées aux clients 1 à 3 et aux ordinateurs de démo.

#### Cycle de vie et règles métier

```mermaid
stateDiagram-v2
    [*] --> EnAttente : enregistrement
    EnAttente --> Diagnostic
    Diagnostic --> EnCours
    EnAttente --> Annule
    Diagnostic --> Annule
    EnCours --> Annule
    EnCours --> Termine : clôture (date + montant final)
    Termine --> Livre
    Termine --> Archivee : archivage
    Livre --> Archivee : archivage
    Annule --> Archivee : archivage
```

Les règles sont centralisées dans `ReglesReparation` (RepairService) et renvoient **409 Conflict** avec le motif :

| Action | Refusée si… |
|--------|-------------|
| Changer le statut | réparation archivée ou annulée ; nouveau statut `Termine` (passer par la clôture) ; `Livre` alors qu'elle n'est pas terminée ; retour en arrière ou annulation après clôture |
| Clôturer | réparation annulée, déjà clôturée ou archivée |
| Archiver | réparation ni clôturée ni annulée, ou déjà archivée |

### Ventes (`repairit_ventes`)

Entité `RepairIT.Shared/Models/Vente.cs`, utilisée à la fois par l'historique des ventes et par le tableau de bord.

```mermaid
erDiagram
    VENTES {
        int Id PK
        datetime DateVente "indexée"
        int ClientId "id du CustomerService"
        int UtilisateurId "id du UserService (vendeur)"
        int OrdinateurId "id du CatalogService"
        string Marque "max 50, copiée au moment de la vente"
        string Modele "max 100, copié au moment de la vente"
        int Quantite
        decimal PrixUnitaire "precision 10,2"
        decimal Montant "Quantite x PrixUnitaire, precision 12,2"
    }
```

- Comme pour les réparations, `ClientId`, `OrdinateurId` et `UtilisateurId` sont de **simples identifiants, sans clé étrangère**.
- **La marque, le modèle et le prix sont recopiés dans la vente** : l'historique reste exact même si l'ordinateur
  est modifié ou supprimé du catalogue, et le top des produits se calcule sans appeler le CatalogService.
- Le repository commun (`IVenteRepository`) reste minimal (lister, trouver, ajouter) : les filtres de l'historique
  et les regroupements du tableau de bord sont écrits en **LINQ** dans les services.

### Données de démonstration

| Base             | Contenu initial                                                         |
|------------------|-------------------------------------------------------------------------|
| `repairit_catalogue`    | 6 ordinateurs (Dell, Apple, Lenovo, HP, Asus, Acer), dont 3 en stock faible |
| `repairit_utilisateurs` | 1 administrateur + 4 gestionnaires (correspond aux comptes Keycloak prévus en V5) |
| `repairit_clients`      | 5 clients (Paris, Lyon, Nice, Toulouse, Lille) |
| `repairit_ventes`       | 24 ventes réparties sur les 6 derniers mois, rattachées aux clients, ordinateurs et gestionnaires de démo |

L'initialisation se règle dans `appsettings.json` :

```json
"BaseDeDonnees": {
  "CreerAuDemarrage": true,
  "InjecterDonneesDeDemo": true
}
```

---

## API REST

### Tester les API avec Swagger

Chaque API intègre **Swagger** (package `Swashbuckle.AspNetCore`), activé en environnement de développement.
Après `lancer.bat`, ouvrir par exemple http://localhost:5102/swagger :

1. déplier une route (ex. `POST /api/utilisateurs`) ;
2. cliquer sur **Try it out**, compléter le corps JSON proposé ;
3. cliquer sur **Execute** : la requête, le code HTTP et la réponse s'affichent.

La description OpenAPI brute est disponible sur `/swagger/v1/swagger.json`.

### CatalogService : `/api/ordinateurs`

| Verbe    | Route                          | Description                                   | Réponses       |
|----------|--------------------------------|-----------------------------------------------|----------------|
| `GET`    | `/api/ordinateurs?recherche=x` | Liste (recherche marque/modèle/processeur)    | 200            |
| `GET`    | `/api/ordinateurs/{id}`        | Détail                                        | 200, 404       |
| `POST`   | `/api/ordinateurs`             | Ajout                                         | 201, 400       |
| `PUT`    | `/api/ordinateurs/{id}`        | Modification                                  | 200, 400, 404  |
| `DELETE` | `/api/ordinateurs/{id}`        | Suppression                                   | 204, 404       |
| `GET`    | `/api/ordinateurs/stock`       | État du stock (totaux, valeur, stock faible)  | 200            |
| `GET`    | `/api/ordinateurs/export`      | Export CSV du catalogue                       | 200 (text/csv) |

### UserService : `/api/utilisateurs`

| Verbe  | Route                              | Description                         | Réponses      |
|--------|------------------------------------|-------------------------------------|---------------|
| `GET`  | `/api/utilisateurs`                | Liste                               | 200           |
| `GET`  | `/api/utilisateurs/{id}`           | Détail                              | 200, 404      |
| `POST` | `/api/utilisateurs`                | Création                            | 201, 400, 409 (email déjà utilisé) |
| `PUT`  | `/api/utilisateurs/{id}/role`      | Attribution d'un rôle               | 200, 404      |
| `PUT`  | `/api/utilisateurs/{id}/activer`   | Activation du compte                | 200, 404      |
| `PUT`  | `/api/utilisateurs/{id}/desactiver`| Désactivation du compte             | 200, 404      |
| `GET`  | `/api/utilisateurs/export`         | Export CSV des utilisateurs         | 200 (text/csv) |

### CustomerService : `/api/clients`

| Verbe  | Route                  | Description              | Réponses                                |
|--------|------------------------|--------------------------|-----------------------------------------|
| `GET`  | `/api/clients`         | Liste (triée par nom)    | 200                                     |
| `GET`  | `/api/clients/{id}`    | Détail                   | 200, 404                                |
| `POST` | `/api/clients`         | Ajout                    | 201, 400, 409 (email déjà utilisé)      |
| `PUT`  | `/api/clients/{id}`    | Modification             | 200, 400, 404, 409 (email d'un autre client) |
| `GET`  | `/api/clients/export`  | Export CSV des clients   | 200 (text/csv)                          |

Règles métier : la saisie est nettoyée (espaces superflus retirés, email en minuscules), le téléphone
doit contenir 10 à 20 caractères (chiffres, espaces, points, tirets, `+` initial) et deux clients ne
peuvent pas partager le même email. La modification conserve l'identifiant et la date de création.

### RepairService : `/api/reparations`

| Verbe  | Route                                         | Description                                              | Réponses           |
|--------|-----------------------------------------------|----------------------------------------------------------|--------------------|
| `GET`  | `/api/reparations?statut=EnCours&archivees=false` | Liste (filtre par statut ; archivées exclues par défaut) | 200            |
| `GET`  | `/api/reparations/{id}`                       | Détail                                                   | 200, 404           |
| `POST` | `/api/reparations`                            | Enregistrement (statut `EnAttente`, date de dépôt = maintenant) | 201, 400    |
| `PUT`  | `/api/reparations/{id}/statut`                | Changement de statut `{ "statut": "Diagnostic" }`        | 200, 404, 409      |
| `PUT`  | `/api/reparations/{id}/cloturer`              | Clôture `{ "montantFinal": 129.90 }` : statut `Termine` + date de clôture | 200, 400, 404, 409 |
| `PUT`  | `/api/reparations/{id}/archiver`              | Archivage                                                | 200, 404, 409      |
| `GET`  | `/api/reparations/export`                     | Export CSV de toutes les réparations (archivées comprises) | 200 (text/csv)   |

### SalesService : `/api/ventes`

| Verbe  | Route                | Description                                                        | Réponses       |
|--------|----------------------|--------------------------------------------------------------------|----------------|
| `GET`  | `/api/ventes`        | Historique, de la plus récente à la plus ancienne (filtres ci-dessous) | 200, 400   |
| `GET`  | `/api/ventes/{id}`   | Détail                                                             | 200, 404       |
| `POST` | `/api/ventes`        | Enregistrement d'une vente (date et montant calculés par le service) | 201, 400     |
| `GET`  | `/api/ventes/export` | Export CSV de l'historique, avec les mêmes filtres que la liste    | 200 (text/csv), 400 |

Filtres facultatifs, combinables : `?debut=2026-12-01&fin=2026-12-31&clientId=1&utilisateurId=2&ordinateurId=4`
(bornes de dates incluses ; 400 si `debut` est après `fin`).

Exemple de corps pour `POST /api/ventes` :

```json
{
  "clientId": 1,
  "utilisateurId": 2,
  "ordinateurId": 4,
  "marque": "HP",
  "modele": "EliteBook 840 G8",
  "quantite": 2,
  "prixUnitaire": 549
}
```

Règles métier :

- la **date de vente** est fixée par le service (heure UTC du serveur, via `TimeProvider`) ;
- le **montant** est calculé par le service : quantité × prix unitaire, arrondi au centime (il n'est jamais saisi) ;
- la quantité est limitée par la configuration (`Ventes:QuantiteMaximaleParVente`, 10 par défaut) : au-delà, la vente
  est refusée (400 avec le motif) ;
- les filtres de l'historique sont appliqués en **LINQ** dans `VenteService` (`Where` successifs, un critère absent
  ne filtre pas).

En V3, la marque, le modèle et le prix sont transmis par l'appelant (le front les reprend de la fiche de l'ordinateur).
La vérification auprès du CatalogService et la mise à jour du stock relèvent de l'intégration entre microservices (V4).

### Tableau de bord : `/api/statistiques` (SalesService)

| Verbe | Route                                         | Description                                                          | Réponses            |
|-------|-----------------------------------------------|----------------------------------------------------------------------|---------------------|
| `GET` | `/api/statistiques`                           | Indicateurs généraux (voir ci-dessous)                               | 200                 |
| `GET` | `/api/statistiques/chiffre-affaires?debut=&fin=` | Chiffre d'affaires total et détail par mois (bornes facultatives et incluses) | 200, 400  |
| `GET` | `/api/statistiques/chiffre-affaires/export`   | Export CSV du chiffre d'affaires mensuel (mêmes paramètres)          | 200 (text/csv), 400 |
| `GET` | `/api/statistiques/top-produits?nombre=5`     | Classement des produits les plus vendus (`nombre` entre 1 et 50, 5 par défaut) | 200, 400  |
| `GET` | `/api/statistiques/top-produits/export`       | Export CSV du classement                                             | 200 (text/csv), 400 |

**Indicateurs généraux** (`StatistiquesVentesDto`) : nombre de ventes, unités vendues, chiffre d'affaires total,
panier moyen, chiffre d'affaires du mois en cours et du mois précédent, évolution en %, meilleur vendeur
(plus gros CA) et produit le plus vendu.

Tout est calculé en **LINQ** dans `StatistiquesService`, après un unique chargement asynchrone des ventes
(`await repository.ListerAsync()`) :

| Calcul | Opérateurs LINQ |
|--------|-----------------|
| CA par mois | `GroupBy(année, mois)` → `Sum(Montant)`, `Count()` → `OrderBy` / `ThenBy` |
| Top produits | `GroupBy(OrdinateurId)` → `Sum(Quantite)`, `Sum(Montant)` → `OrderByDescending(quantité)`, `ThenByDescending(CA)` → `Take(nombre)` ; le rang vient de `Select((p, index) => …)` |
| Meilleur vendeur | `GroupBy(UtilisateurId)` → `Sum(Montant)` → `OrderByDescending` → `FirstOrDefault` |
| Mois en cours / précédent | `Where` sur la date (début de mois calculé avec `TimeProvider`) → `Sum` |

Règles de calcul :

- top produits : classés par **quantité vendue**, puis par chiffre d'affaires en cas d'égalité ; le libellé affiché est
  celui de la **vente la plus récente** du produit (la marque et le modèle sont copiés dans chaque vente) ;
- panier moyen = CA total / nombre de ventes, arrondi au centime (0 s'il n'y a aucune vente) ;
- évolution mensuelle = (mois en cours − mois précédent) / mois précédent × 100, arrondie à 0,1 % ; `null` si le mois
  précédent est à 0 (division impossible).

### Services squelettes

`AuthentificationService` expose pour l'instant `GET /api/statut`, ce qui permet de vérifier qu'il démarre correctement.

La validation des saisies repose sur les **DataAnnotations** des DTO partagés : la même règle
s'applique côté API (réponse 400 automatique grâce à `[ApiController]`) et côté formulaire Blazor.

---

## Front Blazor

Application Blazor WebAssembly sur le **port 5000**, avec un design personnalisé (pas de Bootstrap ni
du thème Blazor par défaut) : barre latérale, cartes d'indicateurs, tableaux, fenêtres modales et notifications.

| Page                       | Contenu                                                                    |
|----------------------------|----------------------------------------------------------------------------|
| **Accueil** `/`            | Indicateurs (références, unités, valeur du stock, utilisateurs actifs) et alertes de stock faible |
| **Ordinateurs** `/ordinateurs` | Catalogue avec recherche instantanée, ajout, modification, suppression avec confirmation, export CSV |
| **Administration** `/admin`| Utilisateurs : création, changement de rôle, activation/désactivation, export CSV |
| Réparations, Ventes, Tableau de bord, Connexion | Pages d'attente : les APIs correspondantes sont prêtes (V2, V3), leur intégration au front est prévue en V4 (Connexion en V5) |

Points techniques :

- **HttpClientFactory** et clients typés (`CatalogueApiClient`, `UtilisateursApiClient`) ; les URLs des
  APIs viennent de `wwwroot/appsettings.json`.
- **Événements C#** : `NotificationService` expose un `event Action<Notification>` auquel s'abonne le
  composant `Toasts`. Les composants communiquent via des `EventCallback` (`Modale`, `FormulaireOrdinateur`…).
- **Interop JavaScript** : `wwwroot/js/repairit.js` déclenche le téléchargement des exports CSV.
- Les réponses arrivées en retard lors d'une recherche rapide sont ignorées, pour ne jamais afficher un résultat périmé.

---

## Tests et couverture

Outils : **xUnit**, **Moq**, **EF Core InMemory**, **coverlet**, **ReportGenerator**.

```bash
tests.bat
# ou
dotnet test --collect:"XPlat Code Coverage"
```

| Projet de tests                 | Ce qui est testé                                                                    |
|---------------------------------|-------------------------------------------------------------------------------------|
| `RepairIT.CatalogService.Tests` | Service (repository mocké avec Moq), repository (EF InMemory), contrôleur (service mocké), initialisation de la base |
| `RepairIT.UserService.Tests`    | Mêmes couches, y compris le refus d'un email en double (409)                         |
| `RepairIT.CustomerService.Tests` | Service (nettoyage de la saisie, email unique à l'ajout et à la modification), repository, contrôleur (404, 409), initialisation de la base |
| `RepairIT.RepairService.Tests`  | Règles métier du cycle de vie (`ReglesReparation`), service, repository, contrôleur (409 sur règle enfreinte), initialisation de la base |
| `RepairIT.SalesService.Tests`   | Ventes : filtres de l'historique, calcul du montant, quantité maximale configurable, contrôleur (400, 404), repository, initialisation de la base. Statistiques : CA total et mensuel, période, top produits (tri et égalités), panier moyen, évolution mensuelle, meilleur vendeur, cas sans vente, exports |
| `RepairIT.Shared.Tests`         | Export CSV (échappement, formats, BOM UTF-8)                                       |

**Résultat V3 : 203 tests, 97 % de couverture des lignes** du code métier (objectif du sujet : 50 %).
Le code généré automatiquement (`obj/**`) et les `Program.cs` de démarrage sont
exclus de la mesure (`tests/coverage.runsettings`). Comme le demande le sujet, le front n'est pas testé.

L'heure courante est injectée via `TimeProvider`, ce qui rend les dates déterministes dans les tests.

---

## Choix techniques

| Choix | Justification |
|-------|---------------|
| **.NET 10** | Dernière version LTS |
| **PostgreSQL dans Docker** | Imposé par la V2 ; le conteneur évite toute installation locale et prépare la dockerisation complète (V5) |
| **Une base par microservice** | Les services restent indépendants (un seul serveur PostgreSQL, une base par service) |
| **Pattern Repository + Service** | Sépare l'accès aux données des règles métier, et permet de tester chaque couche avec Moq |
| **Modèles et DTO dans `RepairIT.Shared`** | Les entités et les contrats d'échange sont centralisés dans une seule bibliothèque ; les APIs n'exposent que les DTO |
| **Configuration EF Core en Fluent API** | Les entités de `RepairIT.Shared` restent indépendantes d'EF Core |
| **Swagger (Swashbuckle)** | Interface de test et de documentation de chaque API, sans outil externe |
| **Options typées** (`IOptions<T>`) | `CatalogueOptions` (seuil de stock faible), `VentesOptions` (quantité maximale par vente), `BaseDeDonneesOptions` (initialisation) |
| **LINQ + async/await pour les ventes** | Les ventes sont chargées en une requête asynchrone (`await repository.ListerAsync()`), puis filtrées et agrégées en LINQ (`Where`, `GroupBy`, `Sum`, `OrderByDescending`, `Take`) dans les services ; le repository commun reste minimal |
| **Marque et modèle copiés dans la vente** | L'historique et le top des produits restent justes même si l'ordinateur est modifié ou supprimé du catalogue, sans appel au CatalogService |
| **`ILogger<T>` partout** | Journalisation structurée des créations, modifications, suppressions et erreurs métier |
| **`EnsureCreated` + DbInitializer** | Chaque service crée sa base PostgreSQL et ses tables au démarrage, puis insère les données de démo. Simple et sans étape manuelle ; les migrations EF Core deviendront utiles quand le schéma devra évoluer sur des données réelles |
| **Enums sérialisées en texte** | JSON lisible (`"etat": "Neuf"`) grâce à `JsonStringEnumConverter` sur les enums partagées |
| **CORS configurable** | Seule l'origine du front (`http://localhost:5000`) est autorisée, via `appsettings.json` |
| **Export CSV `;` + BOM UTF-8** | S'ouvre directement dans Excel en français, accents compris |

---

## Feuille de route

| Version | Contenu | Échéance | Statut |
|---------|---------|----------|--------|
| **V1** | Catalogue, utilisateurs, EF Core SQLite, tests | 20/11/2026 | ✅ |
| **V2** | Clients, réparations, PostgreSQL (port 5432) | 06/12/2026 | ✅ |
| **V3** | Ventes, chiffre d'affaires, top produits (LINQ, async) | 20/12/2026 | ✅ |
| V4 | Gateway, intégration complète du front, tableau de bord | 10/01/2027 | ⏳ |
| V5 | Keycloak (OAuth2/OIDC, JWT, rôles), Docker Compose | 24/01/2027 | ⏳ |


