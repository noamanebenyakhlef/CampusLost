# CampusLost — Gestion des Objets Perdus et Trouvés

Application web **ASP.NET Core MVC (.NET 8)** connectée à **SQL Server** via **Entity Framework Core (Code First)** permettant de déclarer, consulter, filtrer (LINQ) et gérer les objets perdus et trouvés sur le campus.

## Fonctionnalités
- **CRUD complet** sur l'entité `ObjetSignale` (`Index`, `Create`, `Details`, `Edit`, `Delete`)
- **Action métier rapide** : marquer un objet comme *Restitué*
- **Statistiques d'accueil** calculées via **LINQ** (`ViewBag`)
- **Recherche multicritères et tri dynamique** avec **LINQ** (`motCle`, `type`, `categorie`, `enAttenteUniquement`, `tri`)
- **Routage par attributs** (`/Objets/Detail/{id}`)
- **Validation** côté client et serveur (`DataAnnotations` + `ModelState.IsValid`)
- **Notifications** via `TempData`

## Lancer le projet
1. Cloner le dépôt :
   ```bash
   git clone https://github.com/noamanebenyakhlef/CampusLost.git
   cd CampusLost
   ```
2. Ouvrir `CampusLost.sln` dans **Visual Studio** (ou rester dans le terminal).
3. Vérifier la chaîne de connexion `DefaultConnection` dans `appsettings.json` (configurée par défaut sur SQL Server LocalDB).
4. Générer et appliquer la base de données :
   * **Visual Studio (Package Manager Console)** :
     ```powershell
     Add-Migration InitialCreate
     Update-Database
     ```
   * **Terminal (.NET CLI)** :
     ```powershell
     dotnet ef migrations add InitialCreate
     dotnet ef database update
     ```
5. Lancer l'application (`F5` dans Visual Studio ou `dotnet run` dans le terminal).
