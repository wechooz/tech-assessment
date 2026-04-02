# Conception et architecture de système

L'application dans son état pour le test technique n'est pas utilisable en production.

Faites une liste de l'ensemble des éléments que vous estimez devoir être corrigés et/ou améliorés pour avoir une application "prod-ready".
Pour chaque élément, proposez également un plan de remédiation.

Décrivez également comment ajouter une fonctionnalité permettant aux clients de s'inscrire par eux-même à une session de formation après l'avoir acheté auprès d'un commercial WeChooz.
Décrivez les flux d'intéraction utilisateurs, ainsi que les différents mécanismes de sécurité envisagés pour éviter les risques d'inscription frauduleuse (sans imposer aux clients de se connecter).

# Proposition de réponse

## 1) Liste des corrections et améliorations pour une version prod-ready

### Architecture et services
- Selon la publication sur différents domaines possibles, les applications catalog et admin pourraient être mis dans des projets séparés.
- Redis est lancé, mais n'est pas utilisé, dans cette ébauche.

### Sécurité et conformité
- Un vrai système d'authentification et autorisation doit être implémenté, avec gestion des membres, type ASP.NET Core Identity ou autre.
- Les identifiants et clés ne doivent plus être en clair dans les fichiers de configuration, avec adaptation selon l'environnement.
- La conformité RGPD doit être abordée.

#### Protections générales
- Sécurisation des requêtes avec CORS, CSP, si maintient de cookie d'authentification (garantir HttpOnly, SecurePolicy et SameSite)
- Ajout de solution de Rate limiting + CAPTCHA.
- Détection d'anomalies (multiples tentatives, géolocalisations incohérentes, rafales).

### Performance et sureté de fonctionnement
- Il faudrait aborder l'observabilité, notamment la journalisation des erreurs et leur gestion.
- Les performances pourraient être abordées par profilage, pour évenutelle indexation, pagination des données et cache (ouput cache avec invalidation sur modifications), et vérifiées par des tests de charge.
- La concurrence sur les réservations pourrait être abordée et traitée avec des transactions et mécanismes de contrôle de concurrence.

### Qualité et industrialisation
- Les contrats API pourarient être documentés.
- On pourrait tester plus de contextes (unitaires, intégration, E2E), notamment pour la non-regression en maintenance et évolution.
- Mettre en place un environnement de pré-production et du CI/CD, validé par succès de builds et tests automatisés.

## 2) Ajout de la fonctionnalité d'inscription client sans connexion

### Objectif
Permettre à un client ayant acheté une formation via un commercial de s'inscrire lui-même à une session, sans création de compte obligatoire.

### Principe fonctionnel
1. Le commercial enregistre la vente et les participants autorisés (email, nom).
2. Le système génère un lien d'inscription unique, envoyé par email.
3. Le client ouvre le lien, consulte les sessions éligibles, choisit un créneau et confirme.
4. Le système réserve la place, envoie la confirmation et journalise l'opération.

### Flux d'interaction utilisateur
1. Achat saisi côté interne WeChooz.
2. Email client avec lien d'inscription.
3. Écran public : choix session + identité pré-remplie.
4. Validation finale avec OTP email.
5. Confirmation et reçu d'inscription.

### Mécanismes de sécurité anti-fraude sans login
- Jeton du lien d'inscription, éventuellement avec expiration.
- Jeton du lien de confirmation, à usage unique, avec expiration, pour vérification forte de l'email du destinataire, puis invalidation après usage.

#### Controle d'intégrité généraux
- Contrôles de validité, métier et intégrité côté serveur systématiquement.

#### Monitoring de fraudes a posteriori
- Journal d'audit complet (IP, user-agent, tentative succès/échec, raison de rejet).