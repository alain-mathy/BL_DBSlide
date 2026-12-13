## BL_DBSlide

Application web développée avec Blazor Interactive Auto (.NET) permettant d'explorer et d'analyser les données de la base pédagogique DBSlide (Sections, Étudiants, Professeurs, Cours et Grades).

## Architecture de la solution

Le projet repose sur le pattern Service Abstraction afin de partager les contrats et modèles de transfert entre le serveur (Entity Framework Core) et le client WebAssembly (HttpClient) :

1. BL_DBSlide.Shared : 

    Contient les DTOs (StudentDto, StudentDetailDto, SectionSummaryDto, ProfessorDto, CourseDto, GradeSummaryDto) et l'interface commune IDBSlideService.

2. BL_DBSlide (Server) :

    Contient le AppDbContext, les entités EF Core, l'implémentation serveur ServerDBSlideService et les contrôleurs REST (DBSlideController).
    
3. BL_DBSlide.Client (WebAssembly) : 

    Contient l'implémentation cliente ClientDBSlideService, le menu de navigation et les pages interactives (InteractiveAuto).

## Fonctionnalités principales

1. Dashboard (/dbslide)

    • Synthèse par section : Cartes interactives affichant le nombre d'étudiants, la moyenne générale et le délégué de chaque section.

    • Liste des étudiants (QuickGrid) : Tableau triable et paginé (3, 5, 10 ou tous les étudiants) avec filtrage par section et recherche instantanée par nom, login ou grade.

2. Fiche détail d'un étudiant (/dbslide/student/{id})

    • Accessible au clic sur le nom d'un étudiant depuis le Dashboard.

    • Affiche les informations personnelles, le statut de délégué, la note annuelle avec badge de grade, ainsi que les informations complètes du cours suivi (intitulé, crédits ECTS, professeur titulaire et e-mail).

3. Professeurs & Cours (/dbslide/professors)

    • Indicateurs clés (nombre de professeurs, total des cours dispensés, salaire moyen).

    • Filtrage par section et recherche par professeur ou cours.
    
    • Tableau listant le bureau, l'ancienneté calculée, le salaire et les badges des cours attribués.

4. Catalogue des Cours (/dbslide/courses)

    • Indicateurs globaux (nombre de cours, total des crédits ECTS, total des inscriptions).
    
    • Filtrage par professeur titulaire et recherche par code, intitulé ou section.
    
    • Affichage du nombre d'étudiants inscrits et de la moyenne obtenue par cours.

5. Barème & Grades (/dbslide/grades)

    • Présentation des tranches de notation (Lower_bound à Upper_bound).
    
    • Répartition visuelle en pourcentage (barres de progression) et liste des étudiants par tranche.

## Endpoints API exposés (DBSlideController)

| Méthode | Route | Description |
| :--- | :--- | :--- |
| `GET` | `/api/dbslide/sections` | Liste des sections avec statistiques et délégué |
| `GET` | `/api/dbslide/students` | Liste filtrable des étudiants (`?sectionId=&search=`) |
| `GET` | `/api/dbslide/students/{id}` | Fiche détaillée d'un étudiant avec cours et titulaire |
| `GET` | `/api/dbslide/professors` | Liste des professeurs avec ancienneté et cours |
| `GET` | `/api/dbslide/courses` | Catalogue des cours avec inscrits et moyennes |
| `GET` | `/api/dbslide/grades` | Barème des grades et répartition des étudiants |


## Prérequis

- [.NET SDK](https://microsoft.com) (.NET 10)
- SQL Server
Configuration de la base de données :
    ```json
    {
        "ConnectionStrings": {
            "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BL_DBSlide_Db;Trusted_Connection=True;TrustServerCertificate=True"
        },
    }
    ```

## Démarrage

1. **Clone the repository:**
   ```bash
   git clone <ton-repository-url>
   cd BL_DBSlide
   ```
2. **Générer et appliquer les migrations Entity Framework Core depuis la Console du Gestionnaire de package (en ciblant le projet serveur BL_DBSlide) :**

    - **Via .NET CLI**

            ```bash
            dotnet ef migrations add InitialCreate --project BL_DBSlide
            dotnet ef database update --project BL_DBSlide
            ```

    - **Ou Via la Console du Gestionnaire de package**
        
            ```powershell
            Add-Migration InitialCreate
            Update-Database
            ```

3. **Lancement :**
    ```bash
    dotnet run --project BL_DBSlide
    ```