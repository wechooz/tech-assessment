# Conception et architecture de système

L'application dans son état pour le test technique n'est pas utilisable en production.

Faites une liste de l'ensemble des éléments que vous estimez devoir être corrigés et/ou améliorés pour avoir une application "prod-ready".
Pour chaque élément, proposez également un plan de remédiation.

Décrivez également comment ajouter une fonctionnalité permettant aux clients de s'inscrire par eux-même à une session de formation.
Décrivez les flux d'intéraction utilisateurs, ainsi que les différents mécanismes de sécurité envisagés pour éviter les risques d'inscription frauduleuse (sans imposer aux clients de se connecter).

# Réponse System Design part

## Améliorations requises

### Sécurité Et Authentification

Problèmes:
 - Auth basique ( formation/sales)
 - Pas de gestion des rôles/permissions robuste
 - Pas de rate limiting

Solutions:
 - ASP.NET Core Identity, JWT/OAuth2 avec refresh tokens, Azure AD
 - CORS et Rate Limiting middlewares

### Monotoring et Observabilité

Problèmes:
 - Pas de logs structurés
 - P as de métrique de performance
 - pas d'alerts

Solutions:
 - Serilog 
 - OpenTelemetry

### Performance:

Problèmes:
 - Pas de cache

Solutions:
 - Utilisation de Redis cache

### Error Handling

Problèmes:
 - Pas de gestion des erreurs robuste
 - Pas de validation coté serveur

Solutions:
 - Gestion centralisée des exceptions et erreurs
 - FluentValidation

## Auto-Inscription aux sessions

### Recherche et Sélection:

 - Client visite la page publique
 - Parcourt catalogue
 - Filtre
 - Selectionne Session
 - Vérifie détails et disponibilité
 - Clique sur "S'inscrire"

### Processus:

 1. Formulaire inscription
 2. Validation Données participant
 3. Vérification disponibilité session
 4. Mil confirmation
 5. Validation Token du mail
 6. Confirmer inscription
 7. Mail Récap

### Sécurité:
 - Mail Confirmation avec token temporaire
 - Limitation mail par session
 - blocage des email
 - Rate limiting: tetntative d'inscription par IP
 - Vérifiction temps réel de disponibilité
 - Logs/alerts 






