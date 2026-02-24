# RecetteApp — Application de gestion de recettes

# Présentation

RecetteApp est une application web développée en ASP.NET Core MVC permettant de gérer des recettes de cuisine et leurs ingrédients.

L’utilisateur peut :

- Créer, modifier, supprimer et consulter des recettes
- Gérer des ingrédients
- Associer des ingrédients à une recette avec une quantité
- Supprimer un ingrédient d’une recette

Le projet utilise une architecture en couches pour organiser le code.

---

# Technologies utilisées

- ASP.NET Core MVC (.NET 8)
- C#
- Entity Framework Core
- MySQL
- Visual Studio

---

# Base de données

Le projet repose sur trois tables principales :

# Recette

Contient les informations d’une recette :

- Id
- Nom
- Description
- TempsPreparation
- Difficulte

# Ingredient

Contient la liste des ingrédients :

- Id
- Nom

# RecetteIngredient

Table de liaison entre Recette et Ingredient :

- RecetteId
- IngredientId
- Quantite

Cette table permet de gérer la relation plusieurs-à-plusieurs entre recettes et ingrédients.

---

# Architecture du projet

Le projet est organisé en plusieurs dossiers :

```text
Controllers/
Models/
DTOs/
Repository/
Services/
Views/
Data/
```

# Controllers

Gèrent les requêtes HTTP et la navigation entre les pages.

# Models

Représentent les tables de la base de données.

# DTOs

Objets utilisés pour transférer les données vers les vues sans exposer directement les modèles.

# Repository

Couche d’accès aux données (Entity Framework).

# Services

Logique métier intermédiaire entre Controllers et Repository.

# Views

Interface utilisateur (pages Razor).

# Data

DbContext et configuration de la base de données.

---

# Fonctionnement principal

# Gestion des recettes

- Liste des recettes
- Détail d’une recette
- Création et modification via un formulaire unique
- Suppression

# Gestion des ingrédients

- CRUD complet des ingrédients
- Formulaire unique pour création et modification

# Association ingrédients ↔ recettes

Depuis la page détail d’une recette :

- Ajouter un ingrédient avec une quantité
- Supprimer un ingrédient

---

# Thème du projet

Les recettes ont été inspirées du jeu Zelda Breath of the Wild afin de rendre l’application plus ludique.

---

# Lancer le projet

1. Ouvrir le projet dans Visual Studio
2. Vérifier la chaîne de connexion MySQL dans `appsettings.json`
3. Lancer l’application

---

# Améliorations possibles

- Validation des formulaires
- Ajout d’images
- Filtrage des recettes
- Authentification utilisateur
- Amélioration du design (HTML CSS)

---

# Auteur

Maxeile
