# GSB — Gestion des patients et des ordonnances

> Application de bureau destinée aux **médecins** pour gérer leurs patients et générer des ordonnances au format PDF.
> Projet réalisé dans le cadre de l'épreuve de **BTS SIO option SLAM** (Solutions Logicielles et Applications Métiers).

Ce document présente le fonctionnement de l'application, écran par écran.

## Sommaire

1. [Présentation](#présentation)
2. [Authentification](#1-authentification)
3. [Gestion des patients](#2-gestion-des-patients)
4. [Création d'une ordonnance](#3-création-dune-ordonnance)
5. [Règles de gestion](#règles-de-gestion)

---

## Présentation

| Fonctionnalité | Description |
|---|---|
| Inscription / connexion | Un médecin crée son compte puis se connecte |
| Gestion des patients | Rechercher, créer, modifier et supprimer un patient |
| Ordonnances | Créer une ordonnance, la générer en PDF, la consulter ou la supprimer |

---

## 1. Authentification

### 1.1 Connexion

<img width="467" height="587" alt="01-connexion" src="https://github.com/user-attachments/assets/0a657a37-c1b8-42b8-b2fa-bfd46ceff2e0" />

| Élément | Description |
|---|---|
| Champs **Email** et **Mot de passe** | Identifiants du médecin |
| Bouton **Se connecter** | Mène à la page de recherche de patient |
| Lien **S'inscrire** | Mène à la page d'inscription en tant que médecin |

### 1.2 Inscription

<img width="506" height="551" alt="02-inscription" src="https://github.com/user-attachments/assets/a0ffd857-6e38-40f1-bfbd-d362aa41ca7b" />

| Élément | Description |
|---|---|
| Champs **Nom**, **Prénom**, **Date de naissance** | Identité du médecin |
| Champs **Spécialité** et **Numéro RPPS** | Informations professionnelles |
| Champs **Email**, **Mot de passe**, **Confirmer le mot de passe** | Identifiants de connexion |
| Bouton **S'inscrire** | Crée le compte médecin et mène à la page de recherche de patient |
| Lien **Se connecter** | Retour à la page de connexion |

---

## 2. Gestion des patients

### 2.1 Recherche d'un patient

<img width="795" height="485" alt="03-recherche-patient" src="https://github.com/user-attachments/assets/805eb62b-8e31-42f8-853d-a9f9cff86edd" />

| Élément | Description |
|---|---|
| Liste déroulante **Patient** | Permet de rechercher un patient dans toute la liste |
| Bouton **+ Nouveau Patient** | Mène à la création d'un patient |
| Bouton **Modifier** | Mène à la page de modification du patient sélectionné |
| Bouton **Supprimer patient** | Supprime le patient sélectionné (uniquement s'il n'a pas d'ordonnance) |
| Tableau des ordonnances | Liste les ordonnances du patient et leurs médicaments |
| Bouton **Ouvrir** | Ouvre l'ordonnance sélectionnée |
| Bouton **Supprimer** | Supprime l'ordonnance sélectionnée |
| Bouton **Créer** | Mène à la page de création d'ordonnance |

### 2.2 Création d'un patient

<img width="797" height="485" alt="04-creation-patient" src="https://github.com/user-attachments/assets/0fde1eed-092e-4ee5-be86-05b802af7745" />

| Élément | Description |
|---|---|
| Champs **Nom**, **Prénom**, **Date de naissance** | Identité du patient |
| Liste **Allergies** | Permet de choisir une ou plusieurs allergies |
| Champs **Poids**, **Taille**, **Sexe** | Données physiologiques |
| Champ **Numéro de Sécurité Sociale** | Identifiant du patient |
| Bouton **Créer** | Crée le patient et renvoie vers la recherche de patient |
| Bouton **retour** (flèche) | Renvoie vers la recherche de patient |

### 2.3 Modification d'un patient

<img width="798" height="483" alt="05-modification-patient" src="https://github.com/user-attachments/assets/7deadb9e-f78f-440c-9a47-a515f11e4cdd" />

| Élément | Description |
|---|---|
| Champs pré-remplis | Reprennent les informations actuelles du patient |
| Bouton **Modifier** | Enregistre les nouvelles informations et renvoie vers la recherche de patient |
| Bouton **retour** (flèche) | Renvoie vers la recherche de patient |

---

## 3. Création d'une ordonnance

<img width="793" height="557" alt="06-creation-ordonnance" src="https://github.com/user-attachments/assets/db339e32-fbc0-49c0-b9dc-3829b5d52f92" />

| Élément | Description |
|---|---|
| Liste **Nom médicament** | Choix du médicament |
| Champs **Fréquence** et **Unité** | Posologie |
| Champs **Durée de prescription** et **Unité** | Durée du traitement |
| Bouton **Valider** | Valide les informations saisies et ajoute le médicament au tableau |
| Tableau des médicaments | Liste les médicaments de l'ordonnance en cours |
| Bouton **Supprimer le médicament** | Supprime le médicament sélectionné dans le tableau |
| Bouton **Générer l'ordonnance** | Génère l'ordonnance en PDF et renvoie vers la recherche de patient |
| Bouton **retour** (flèche) | Renvoie vers la recherche de patient |

---

## Règles de gestion

- Un patient **ne peut pas être supprimé** s'il possède au moins une ordonnance.
- Un patient peut avoir **une ou plusieurs allergies**.
- Une ordonnance peut contenir **plusieurs médicaments**.
- L'ordonnance est générée au **format PDF**.
