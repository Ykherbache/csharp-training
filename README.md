# C# — Notes de rafraîchissement
 
Ce dépôt est mon espace personnel pour raviver mes connaissances en C# en vue d’un futur test technique. J’y rassemble des rappels sur la syntaxe, l’outillage (compilateur, IDE, tests) et quelques exercices rapides afin de regagner de l’aisance avant l’entretien.

Code et notes sont en cours d’évolution : attendez-vous à des essais, brouillons et exemples courts plutôt qu’à un projet abouti.

## Plan d’entraînement (3 mini-apps)

1) **Migrateur de schéma et données**
   - Objectif : extraire le schéma Firebird, le mapper vers PostgreSQL (types, contraintes, index) et migrer les données avec journal des erreurs.
   - Points clés : ADO.NET Firebird + Npgsql, transactions, conversions de types, gestion des clés/contraintes.
   - Bonus : mode dry-run (sans écritures), parallélisme par table, checksums/compteurs pour valider la migration.

2) **API CRUD Postgres + vérification Firebird**
   - Objectif : exposer un CRUD (Minimal API ou ASP.NET Core) sur PostgreSQL, avec un mode comparaison qui lit la même donnée sur Firebird pour vérifier l’alignement.
   - Points clés : .NET + Npgsql, DTO/mapping, validation, tests d’intégration (ex. xUnit + Testcontainers Postgres).
   - Bonus : pagination/filtre, logging structuré, métriques simples, docker-compose pour lancer Postgres local.

3) **Outil de diff et optimisation SQL**
   - Objectif : exécuter une requête sur Firebird et sur PostgreSQL, comparer les résultats (deltas) et mesurer plans/temps d’exécution.
   - Points clés : analyse de requêtes, profiling (Stopwatch, EXPLAIN/EXPLAIN ANALYZE côté Postgres), rapport synthétique.
   - Bonus : suggestions de migration (remplacement de fonctions, réécriture JOIN/index), export du rapport en Markdown.

## Setup rapide

- **Env .NET** : .NET 8 SDK, Visual Studio ou Rider/VS Code + C# Dev Kit.
- **PostgreSQL local** : `docker run -d --name pg -e POSTGRES_PASSWORD=postgres -p 5432:5432 postgres:16`
- **Packages NuGet utiles** : `Npgsql`, `Dapper` ou `EF Core` (si besoin), `xunit`, `FluentAssertions`, `Testcontainers` (pour tests d’intégration), `Serilog` (logging).
- **Connexion Postgres** : `Host=localhost;Port=5432;Username=postgres;Password=postgres;Database=postgres`
- **Firebird local (option)** : utiliser une image Firebird Docker et tester la connexion ADO.NET Firebird.

## Organisation suggérée

- `migrateur/` : console app pour schéma + données
- `api-crud/` : Minimal API ou ASP.NET Core
- `sql-diff/` : outil de diff/perf des requêtes

## Prochaines étapes

- Créer la solution et les trois projets (console/API) correspondants.
- Écrire un petit jeu de tables d’exemple (PostgreSQL) pour tester migrations et CRUD.
- Ajouter des tests d’intégration ciblés (xUnit + Testcontainers) pour valider les flux.
