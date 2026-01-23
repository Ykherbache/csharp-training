# 🚀 Guide Complet : Créer une API C# .NET & Maîtriser le Flux de Données

## PARTIE 1 : Le Flux de Données Expliqué Simplement

### 📊 Comment circulent les informations dans une API ?

```
CLIENT (Postman, navigateur, application)
    ↓ (envoie une requête HTTP)
    ↓
API .NET (reçoit la requête)
    ↓ (route vers le bon contrôleur)
    ↓
CONTRÔLEUR (traite la demande)
    ↓ (appelle le service)
    ↓
SERVICE (logique métier)
    ↓ (appelle la base de données)
    ↓
BASE DE DONNÉES (stocke/récupère les données)
    ↓ (retourne le résultat)
    ↓
SERVICE (formate la réponse)
    ↓
CONTRÔLEUR (retourne au client)
    ↓
CLIENT (affiche le résultat)
```


**Analogie simple :** Un restaurant
- CLIENT = Vous qui commandez
- CONTRÔLEUR = Le serveur qui prend la commande
- SERVICE = Le chef qui prépare le plat
- BASE DE DONNÉES = Les ingrédients en stock
- API = Tout le restaurant ensemble

---

## PARTIE 2 : Architecture d'une API C# .NET Simple

### Structure des Dossiers
```
MonAPI/
├── Controllers/           # Les contrôleurs (reçoivent les requêtes)
│   └── EmployesController.cs
├── Models/               # Les modèles de données
│   └── Employe.cs
├── Services/            # La logique métier
│   └── EmployeService.cs
├── Data/               # Accès à la base de données
│   └── ApplicationDbContext.cs
├── Program.cs          # Configuration de l'API
└── appsettings.json    # Paramètres (connexion DB, etc)
```

---

## PARTIE 3 : Exemple Complet : API Gestion Employés

### 1️⃣ LE MODÈLE (Models/Employe.cs)
C'est la structure de nos données.

```csharp
// Models/Employe.cs
public class Employe
{
    public int Id { get; set; }                    // Identifiant unique
    public string Nom { get; set; }               // Nom de l'employé
    public string Email { get; set; }             // Email
    public decimal Salaire { get; set; }          // Salaire
    public string Departement { get; set; }       // Département (IT, RH, etc)
    public DateTime DateEmbauche { get; set; }    // Quand il a été embauché
}
```

**Explication :**
- `public` = accessible de partout
- `get; set;` = propriété avec getter/setter
- Les types : `int`, `string`, `decimal`, `DateTime` doivent correspondre à la BD

---

### 2️⃣ LA BASE DE DONNÉES (Data/ApplicationDbContext.cs)
C'est le lien entre l'API et SQL.

```csharp
// Data/ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext
{
    // Constructeur
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options)
    {
    }

    // Représente la table "Employes" dans la BD
    public DbSet<Employe> Employes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuration : Id est la clé primaire (principale)
        modelBuilder.Entity<Employe>()
            .HasKey(e => e.Id);

        // Email doit être unique
        modelBuilder.Entity<Employe>()
            .HasIndex(e => e.Email)
            .IsUnique();
    }
}
```

**C'est quoi ?**
- `DbContext` = passerelle entre votre code C# et la base de données
- `DbSet<Employe>` = représente la table "Employes"
- Permet d'exécuter des requêtes SQL sans écrire du SQL !

---

### 3️⃣ LE SERVICE (Services/EmployeService.cs)
C'est la logique métier. Ici on fait les traitements.

```csharp
// Services/EmployeService.cs
public class EmployeService
{
    private readonly ApplicationDbContext _context;

    // Injection de dépendance : on reçoit le DbContext
    public EmployeService(ApplicationDbContext context)
    {
        _context = context;
    }

    // 📖 LIRE : Récupérer tous les employés
    public List<Employe> ObtenerTousLesEmployes()
    {
        return _context.Employes
            .OrderBy(e => e.Nom)  // Trier par nom
            .ToList();
    }

    // 📖 LIRE : Récupérer un employé par ID
    public Employe ObtenerEmployeParId(int id)
    {
        return _context.Employes.FirstOrDefault(e => e.Id == id);
    }

    // ✍️ CRÉER : Ajouter un nouvel employé
    public Employe CreerEmploye(Employe nouvelEmploye)
    {
        // Vérifications
        if (string.IsNullOrEmpty(nouvelEmploye.Nom))
            throw new Exception("Le nom est obligatoire");

        if (nouvelEmploye.Salaire <= 0)
            throw new Exception("Le salaire doit être positif");

        // Ajouter à la BD
        _context.Employes.Add(nouvelEmploye);
        _context.SaveChanges();  // 🔥 Sauvegarder dans la BD

        return nouvelEmploye;
    }

    // ✏️ MODIFIER : Mettre à jour un employé
    public Employe ModifierEmploye(int id, Employe employeMisAJour)
    {
        var employe = _context.Employes.FirstOrDefault(e => e.Id == id);
        
        if (employe == null)
            throw new Exception("Employé non trouvé");

        // Mise à jour des champs
        employe.Nom = employeMisAJour.Nom;
        employe.Email = employeMisAJour.Email;
        employe.Salaire = employeMisAJour.Salaire;

        _context.SaveChanges();  // 🔥 Sauvegarder
        return employe;
    }

    // 🗑️ SUPPRIMER : Supprimer un employé
    public void SupprimerEmploye(int id)
    {
        var employe = _context.Employes.FirstOrDefault(e => e.Id == id);
        
        if (employe == null)
            throw new Exception("Employé non trouvé");

        _context.Employes.Remove(employe);
        _context.SaveChanges();  // 🔥 Sauvegarder
    }

    // 💰 Cas d'usage : Augmenter tous les salaires de 10%
    public void AugmenterSalaires(decimal pourcentage)
    {
        var employes = _context.Employes.ToList();
        
        foreach (var emp in employes)
        {
            emp.Salaire *= (1 + pourcentage / 100);
        }

        _context.SaveChanges();
    }
}
```

**Points clés :**
- `FirstOrDefault()` = premier résultat ou null
- `Add()` = ajouter à la mémoire (pas sauvegardé tout de suite)
- `SaveChanges()` = confirmer les changements dans la BD (CRUCIAL !)
- Toujours valider les données avant de sauvegarder

---

### 4️⃣ LE CONTRÔLEUR (Controllers/EmployesController.cs)
C'est l'interface qui reçoit les requêtes HTTP.

```csharp
// Controllers/EmployesController.cs
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

[ApiController]           // C'est une API REST
[Route("api/[controller]")] // URL de base : /api/employes
public class EmployesController : ControllerBase
{
    private readonly EmployeService _service;

    // Injection du service
    public EmployesController(EmployeService service)
    {
        _service = service;
    }

    // ========== GET : Lire les données ==========

    // GET /api/employes
    // ➜ Récupère TOUS les employés
    [HttpGet]
    public ActionResult<List<Employe>> GetTousLesEmployes()
    {
        var employes = _service.ObtenerTousLesEmployes();
        return Ok(employes);  // Retourne 200 OK + les données
    }

    // GET /api/employes/5
    // ➜ Récupère l'employé avec l'ID 5
    [HttpGet("{id}")]
    public ActionResult<Employe> GetEmployeParId(int id)
    {
        var employe = _service.ObtenerEmployeParId(id);
        
        if (employe == null)
            return NotFound();  // Retourne 404 Not Found

        return Ok(employe);  // Retourne 200 OK + l'employé
    }

    // ========== POST : Créer les données ==========

    // POST /api/employes
    // Body JSON :
    // {
    //   "nom": "Jean Dupont",
    //   "email": "jean@example.com",
    //   "salaire": 3500,
    //   "departement": "IT"
    // }
    [HttpPost]
    public ActionResult<Employe> CreerEmploye([FromBody] Employe nouvelEmploye)
    {
        try
        {
            var employe = _service.CreerEmploye(nouvelEmploye);
            return CreatedAtAction(nameof(GetEmployeParId), 
                new { id = employe.Id }, employe);  // Retourne 201 Created
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });  // 400 Bad Request
        }
    }

    // ========== PUT : Modifier les données ==========

    // PUT /api/employes/5
    // Body JSON : les données mises à jour
    [HttpPut("{id}")]
    public ActionResult<Employe> ModifierEmploye(int id, [FromBody] Employe employeMisAJour)
    {
        try
        {
            var employe = _service.ModifierEmploye(id, employeMisAJour);
            return Ok(employe);  // Retourne 200 OK
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });  // 404
        }
    }

    // ========== DELETE : Supprimer les données ==========

    // DELETE /api/employes/5
    [HttpDelete("{id}")]
    public ActionResult SupprimerEmploye(int id)
    {
        try
        {
            _service.SupprimerEmploye(id);
            return NoContent();  // Retourne 204 No Content
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });  // 404
        }
    }
}
```

**Codes HTTP importants :**
| Code | Signification | Quand l'utiliser |
|------|---------------|------------------|
| 200 | OK | Succès général |
| 201 | Created | Création réussie |
| 204 | No Content | Succès sans données à retourner |
| 400 | Bad Request | Erreur dans les données envoyées |
| 404 | Not Found | Ressource inexistante |
| 500 | Server Error | Erreur serveur |

---

### 5️⃣ LA CONFIGURATION (Program.cs)
C'est le cœur qui met tout ensemble.

```csharp
// Program.cs
using Microsoft.EntityFrameworkCore;

var builder = WebApplicationBuilder.CreateBuilder(args);

// ===== ENREGISTRER LES SERVICES =====
// Ajouter le DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Enregistrer le service (Injection de dépendance)
builder.Services.AddScoped<EmployeService>();

// Ajouter les contrôleurs
builder.Services.AddControllers();

// Swagger (documentation interactive)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS (pour que d'autres sites puissent utiliser l'API)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()      // Autoriser toutes les origines
              .AllowAnyMethod()      // Autoriser tous les verbes HTTP
              .AllowAnyHeader();     // Autoriser tous les headers
    });
});

var app = builder.Build();

// ===== CONFIGURATION DU PIPELINE =====

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
```

**appsettings.json :**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=MonAPI_DB;Trusted_Connection=true;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

---

## PARTIE 4 : Le Flux Complet (Pas à Pas)

### Exemple : Créer un nouvel employé

**1. CLIENT envoie une requête POST :**
```json
POST /api/employes
Content-Type: application/json

{
  "nom": "Alice Martin",
  "email": "alice@example.com",
  "salaire": 4500,
  "departement": "IT",
  "dateEmbauche": "2024-01-15"
}
```

**2. CONTRÔLEUR reçoit la requête :**
```csharp
[HttpPost]
public ActionResult<Employe> CreerEmploye([FromBody] Employe nouvelEmploye)
{
    // nouvelEmploye = objet JSON reçu, converti en C#
    var employe = _service.CreerEmploye(nouvelEmploye);
    return CreatedAtAction(...);  // Retourne 201
}
```

**3. SERVICE traite la logique :**
```csharp
public Employe CreerEmploye(Employe nouvelEmploye)
{
    // Validation
    if (string.IsNullOrEmpty(nouvelEmploye.Nom))
        throw new Exception("Nom obligatoire");

    // Ajouter à la BD
    _context.Employes.Add(nouvelEmploye);
    _context.SaveChanges();  // ← SQL INSERT s'exécute ici

    return nouvelEmploye;
}
```

**4. BASE DE DONNÉES exécute :**
```sql
INSERT INTO Employes (Nom, Email, Salaire, Departement, DateEmbauche)
VALUES ('Alice Martin', 'alice@example.com', 4500, 'IT', '2024-01-15');
```

**5. RÉPONSE au CLIENT :**
```json
HTTP/1.1 201 Created
Content-Type: application/json

{
  "id": 1,
  "nom": "Alice Martin",
  "email": "alice@example.com",
  "salaire": 4500,
  "departement": "IT",
  "dateEmbauche": "2024-01-15"
}
```

---

## PARTIE 5 : Concepts Avancés

### A) Entity Framework (ORM)
Permet d'écrire du code C# au lieu du SQL directement.

```csharp
// ❌ SQL classique
SELECT * FROM Employes WHERE Departement = 'IT' ORDER BY Salaire DESC;

// ✅ C# avec Entity Framework
var employes = _context.Employes
    .Where(e => e.Departement == "IT")
    .OrderByDescending(e => e.Salaire)
    .ToList();
```

**Avantages :**
- Moins de SQL à écrire
- Protection contre l'injection SQL
- Typage fort (erreurs détectées tôt)

---

### B) Injection de Dépendance
Évite de créer manuellement les objets.

```csharp
// ❌ MAUVAIS : créer manuellement
public class EmployesController
{
    private EmployeService _service = new EmployeService(/* ... */);
}

// ✅ BON : injection automatique
public class EmployesController
{
    private readonly EmployeService _service;
    
    public EmployesController(EmployeService service)
    {
        _service = service;  // Fourni automatiquement par .NET
    }
}
```

**Déclaration dans Program.cs :**
```csharp
builder.Services.AddScoped<EmployeService>();
// Chaque requête HTTP reçoit une nouvelle instance
```

---

### C) DTOs (Data Transfer Objects)
Séparer les données en BD des données envoyées au client.

```csharp
// Model (ce qui est en BD)
public class Employe
{
    public int Id { get; set; }
    public string Nom { get; set; }
    public string Email { get; set; }
    public decimal Salaire { get; set; }
    public string MotDePasse { get; set; }  // Surtout pas exposer ça !
}

// DTO (ce qu'on envoie au client)
public class EmployeDTO
{
    public int Id { get; set; }
    public string Nom { get; set; }
    public string Email { get; set; }
    public decimal Salaire { get; set; }
    // ✅ MotDePasse absent : sécurité !
}

// Contrôleur
[HttpGet("{id}")]
public ActionResult<EmployeDTO> GetEmploye(int id)
{
    var employe = _service.GetEmploye(id);
    
    // Mapper Employe → EmployeDTO
    var dto = new EmployeDTO
    {
        Id = employe.Id,
        Nom = employe.Nom,
        Email = employe.Email,
        Salaire = employe.Salaire
    };
    
    return Ok(dto);
}
```

---

### D) Gestion des Erreurs (Try/Catch)

```csharp
[HttpPost]
public ActionResult<Employe> CreerEmploye([FromBody] Employe nouvelEmploye)
{
    try
    {
        // Tentative
        var employe = _service.CreerEmploye(nouvelEmploye);
        return CreatedAtAction(nameof(GetEmployeParId), 
            new { id = employe.Id }, employe);
    }
    catch (ArgumentException ex)  // Erreur d'argument
    {
        return BadRequest(new { message = ex.Message });  // 400
    }
    catch (InvalidOperationException ex)  // Opération invalide
    {
        return Conflict(new { message = ex.Message });  // 409
    }
    catch (Exception ex)  // Toute autre erreur
    {
        return StatusCode(500, new { message = "Erreur serveur" });  // 500
    }
}
```

---

## PARTIE 6 : Tester Votre API avec Postman

### Étape 1 : Télécharger Postman
https://www.postman.com/downloads/

### Étape 2 : Créer une collection "Employes"

**Test 1 : Récupérer tous les employés**
```
GET http://localhost:5000/api/employes
```

**Test 2 : Créer un employé**
```
POST http://localhost:5000/api/employes
Content-Type: application/json

{
  "nom": "Bob Durand",
  "email": "bob@example.com",
  "salaire": 3200,
  "departement": "RH",
  "dateEmbauche": "2023-06-01"
}
```

**Test 3 : Récupérer un employé spécifique**
```
GET http://localhost:5000/api/employes/1
```

**Test 4 : Modifier un employé**
```
PUT http://localhost:5000/api/employes/1
Content-Type: application/json

{
  "nom": "Bob Durand",
  "email": "bob.durand@example.com",
  "salaire": 3500,
  "departement": "IT",
  "dateEmbauche": "2023-06-01"
}
```

**Test 5 : Supprimer un employé**
```
DELETE http://localhost:5000/api/employes/1
```

---

## PARTIE 7 : Pièges à Éviter & Bonnes Pratiques

| Erreur | ❌ Mauvais | ✅ Bon |
|--------|-----------|--------|
| Oublier SaveChanges() | `_context.Employes.Add(e);` | `_context.Employes.Add(e); _context.SaveChanges();` |
| Retourner le modèle entier | Exposer mot de passe | Utiliser un DTO |
| Pas de validation | Accepter n'importe quoi | Vérifier avant SaveChanges() |
| Requêtes N+1 | Boucler et requêter | Utiliser `.Include()` (eager loading) |
| Pas de gestion erreur | Try/catch oublié | Toujours attraper les exceptions |
| Hardcoder la connexion BD | `"Server=localhost"` dans le code | Utiliser appsettings.json |
| Pas de logs | Aveugle en prod | Utiliser ILogger |

---

## PARTIE 8 : Commandes Utiles en CLI

```bash
# Créer un nouveau projet API
dotnet new webapi -n MonAPI
cd MonAPI

# Ajouter Entity Framework
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.SqlServer

# Créer une migration (crée les tables)
dotnet ef migrations add InitialCreate

# Appliquer la migration (exécute le script SQL)
dotnet ef database update

# Démarrer l'API
dotnet run

# L'API démarre sur https://localhost:5001
# Documentation Swagger : https://localhost:5001/swagger
```

---

## RÉSUMÉ : Le Flux Complet en 1 Page

```
┌─────────────────────────────────────────────────────────────┐
│ 1. REQUÊTE HTTP                                             │
│    POST /api/employes                                       │
│    { "nom": "Alice", "salaire": 4500 }                     │
└─────────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────────┐
│ 2. CONTRÔLEUR                                               │
│    Reçoit, valide le format JSON                           │
│    Appelle le service                                       │
└─────────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────────┐
│ 3. SERVICE                                                  │
│    Logique métier : vérifications, calculs                 │
│    Appelle le DbContext                                     │
└─────────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────────┐
│ 4. DbContext (Entity Framework)                             │
│    Convertit l'objet C# en requête SQL                     │
│    Envoie à la base de données                             │
└─────────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────────┐
│ 5. BASE DE DONNÉES SQL                                      │
│    INSERT INTO Employes (Nom, Salaire)                     │
│    VALUES ('Alice', 4500)                                  │
└─────────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────────┐
│ 6. RÉPONSE                                                  │
│    201 Created                                              │
│    { "id": 1, "nom": "Alice", "salaire": 4500 }           │
└─────────────────────────────────────────────────────────────┘
```

---

## 🎯 À Faire Avant Demain 15h

- [ ] Lire cette guide complètement (20-30 min)
- [ ] Copier les exemples de code (Modèle, Service, Contrôleur)
- [ ] Tester au moins 3 endpoints avec Postman
- [ ] Comprendre les 4 opérations CRUD
- [ ] Révoir les codes HTTP (200, 201, 404, 400, 500)
- [ ] Pratiquer l'explication du flux de données
- [ ] Vous sentir confiant ! 💪

Bonne chance ! 🚀
