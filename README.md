# 🚗 HoraireConduite

Application Web de gestion des rendez-vous d'une école de conduite, bâtie comme projet portfolio.

*Web application for managing driving-school appointments, built as a portfolio project.*

## Fonctionnalités / Features

- 🎓 Gestion des élèves (ajout, modification, suppression, détails)
- 🧑‍🏫 Gestion des moniteurs
- 📅 Réservation de rendez-vous élève + moniteur, avec **règle anti-chevauchement** : un moniteur ne peut pas avoir deux cours en même temps
- 🔎 Pages de détails enrichies : rendez-vous cédulés d'un élève (avec le moniteur) et cours cédulés d'un moniteur (avec l'élève)
- 🌱 Données de test fictives amorcées automatiquement au premier démarrage
- ✅ 5 tests unitaires xUnit couvrant la règle anti-conflit

## Technologies / Tech stack

- C# / ASP.NET Core MVC (.NET 9)
- Entity Framework Core + SQL Server (LocalDB)
- HTML / CSS / Bootstrap
- xUnit (base de données en mémoire pour les tests)

## Démarrage / Getting started

Prérequis : SDK .NET 9 et SQL Server LocalDB (inclus avec Visual Studio / SQL Server Express).

```powershell
dotnet run
```

Puis ouvrir http://localhost:5165. La base de données est créée et amorcée avec des données fictives au premier démarrage.

Lancer les tests :

```powershell
dotnet test HoraireConduite.Tests
```

## Auteur / Author

Derek Harding — programmeur-analyste (AEC, Collège CDI), Saint-Bruno-de-Montarville, Québec.
Bilingue français / anglais. Ouvert aux occasions en C# / .NET et soutien applicatif.
