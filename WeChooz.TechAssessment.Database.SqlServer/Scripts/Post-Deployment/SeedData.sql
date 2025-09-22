-- Insert Identity Roles (check each role individually)
IF NOT EXISTS (SELECT 1 FROM [dbo].[AspNetRoles] WHERE [Name] = 'formation')
BEGIN
    INSERT INTO [dbo].[AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp])
    VALUES ('31E59087-6FA8-426D-995E-A5310194E5CF', 'formation', 'FORMATION', NEWID())
END

IF NOT EXISTS (SELECT 1 FROM [dbo].[AspNetRoles] WHERE [Name] = 'sales')
BEGIN
    INSERT INTO [dbo].[AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp])
    VALUES ('1B434807-1193-49FD-85A1-48B9B7015EEB', 'sales', 'SALES', NEWID())
END

-- Insert Users
IF NOT EXISTS (SELECT 1 FROM [dbo].[AspNetUsers] WHERE [Email] = 'formation@wechooz.com')
BEGIN
    INSERT INTO [dbo].[AspNetUsers] 
    ([Id], [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed], [PasswordHash], [SecurityStamp], [ConcurrencyStamp], [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnd], [LockoutEnabled], [AccessFailedCount])
    VALUES 
    ('30C60B93-3220-48A1-9827-08DDF9947366', 'formation@wechooz.com', 'FORMATION@WECHOOZ.COM', 'formation@wechooz.com', 'FORMATION@WECHOOZ.COM', 1, 'AQAAAAIAAYagAAAAEAM44TOQyrrcp1aDesK9DtHenhFAueLoLZKuu8Kw98lTCZ75me3AZBYIuK5SEcnPFg==', 'T2FG5MMJECAPISZSUDBO66WZYLIIA7TW', 'b566f852-0f91-4c99-9c1e-83859dc20f0c', NULL, 0, 0, NULL, 1, 0)
END

IF NOT EXISTS (SELECT 1 FROM [dbo].[AspNetUsers] WHERE [Email] = 'sales@wechooz.com')
BEGIN
    INSERT INTO [dbo].[AspNetUsers] 
    ([Id], [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed], [PasswordHash], [SecurityStamp], [ConcurrencyStamp], [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnd], [LockoutEnabled], [AccessFailedCount])
    VALUES 
    ('02EFF304-8E7C-4DF5-9828-08DDF9947366', 'sales@wechooz.com', 'SALES@WECHOOZ.COM', 'sales@wechooz.com', 'SALES@WECHOOZ.COM', 1, 'AQAAAAIAAYagAAAAEKekuLVwMkSwokUotLImYriBdlmdlzmMz9dgOjgOZbRMGNWM1wklpZAYqTElf+W6bA==', 'WDNPRKIQLQIGQG24XP5ZO46AJSBIKSDD', '9af2a518-818f-4e42-a238-dd853115bf3d', NULL, 0, 0, NULL, 1, 0)
END

-- Insert User Roles
IF NOT EXISTS (SELECT 1 FROM [dbo].[AspNetUserRoles] WHERE [UserId] = '30C60B93-3220-48A1-9827-08DDF9947366')
BEGIN
    INSERT INTO [dbo].[AspNetUserRoles] ([UserId], [RoleId])
    VALUES ('30C60B93-3220-48A1-9827-08DDF9947366', '31E59087-6FA8-426D-995E-A5310194E5CF')
END

IF NOT EXISTS (SELECT 1 FROM [dbo].[AspNetUserRoles] WHERE [UserId] = '02EFF304-8E7C-4DF5-9828-08DDF9947366')
BEGIN
    INSERT INTO [dbo].[AspNetUserRoles] ([UserId], [RoleId])
    VALUES ('02EFF304-8E7C-4DF5-9828-08DDF9947366', '1B434807-1193-49FD-85A1-48B9B7015EEB')
END

-- Insert Courses
IF NOT EXISTS (SELECT 1 FROM [dbo].[Courses])
BEGIN
    INSERT INTO [dbo].[Courses] 
    ([Id], [Name], [ShortDescription], [LongDescriptionMarkdown], [DurationDays], [TargetAudience], [MaxCapacity], [TrainerFirstName], [TrainerLastName])
    VALUES 
    (NEWID(), 'Formation SSCT élus CSE', 
     'Formation Santé, Sécurité et Conditions de Travail (SSCT) pour les élus du CSE',
     '<div style="font-family: Arial, sans-serif; line-height: 1.8;"><h2 style="color: #2563eb; border-bottom: 3px solid #3b82f6; padding-bottom: 10px; margin-bottom: 20px;">&#x1F6E1;&#xFE0F; Formation SSCT pour élus du CSE</h2><div style="background: linear-gradient(135deg, #eff6ff 0%, #dbeafe 100%); padding: 20px; border-radius: 12px; margin: 15px 0; border-left: 5px solid #3b82f6;"><h3 style="color: #1e40af; margin-top: 0;">&#x1F4D6; Présentation générale</h3><p style="margin-bottom: 15px;">Cette formation <strong style="color: #dc2626;">Santé, Sécurité et Conditions de Travail (SSCT)</strong> est spécialement conçue pour les élus du CSE souhaitant maîtriser leurs prérogatives en matière de prévention des risques professionnels.</p><p><em style="color: #6b7280;">Formation certifiante conforme aux exigences légales du Code du travail.</em></p></div><h3 style="color: #059669; background: #ecfdf5; padding: 12px; border-radius: 8px; border-left: 4px solid #10b981;">&#x1F4CB; Objectifs pédagogiques détaillés</h3><ul style="background: #f9fafb; padding: 20px; border-radius: 8px; margin: 15px 0;"><li style="margin-bottom: 8px;">&#x1F3DB;&#xFE0F; Maîtriser le <strong>cadre légal</strong> de la SSCT et les responsabilités des élus</li><li style="margin-bottom: 8px;">&#x1F50D; Comprendre les <strong>missions et moyens de prévention</strong> à disposition</li><li style="margin-bottom: 8px;">&#x1F6B6;&#x200D;&#x2642;&#xFE0F; Savoir conduire des <strong>inspections efficaces</strong> sur le terrain</li><li style="margin-bottom: 8px;">&#x1F9E0; Identifier et prévenir les <strong>risques psychosociaux</strong> en entreprise</li><li style="margin-bottom: 8px;">&#x1F4CA; Utiliser les <strong>outils d''analyse des accidents</strong> et incidents</li><li style="margin-bottom: 8px;">&#x1F4DD; Rédiger des <strong>rapports d''expertise</strong> professionnels</li></ul><h3 style="color: #7c3aed; background: #faf5ff; padding: 12px; border-radius: 8px; border-left: 4px solid #8b5cf6;">&#x1F3AF; Modalités et formats</h3><div style="display: grid; gap: 15px; margin: 20px 0;"><div style="background: #fefefe; border: 2px solid #e5e7eb; padding: 15px; border-radius: 10px;"><h4 style="color: #374151; margin-top: 0;">&#x23F0; Durée flexible</h4><p>Formation disponible en <strong style="background: #fef3c7; padding: 2px 6px; border-radius: 4px;">3 ou 5 jours</strong> selon vos besoins spécifiques</p></div><div style="background: #fefefe; border: 2px solid #e5e7eb; padding: 15px; border-radius: 10px;"><h4 style="color: #374151; margin-top: 0;">&#x1F3E2; Formats disponibles</h4><p><em>Inter/intra entreprise</em> • <strong>Présentiel ou distanciel</strong> • Sessions personnalisées</p></div></div><div style="background: linear-gradient(135deg, #fef3c7 0%, #fde68a 100%); padding: 20px; border-radius: 12px; margin: 20px 0; border: 2px solid #f59e0b;"><h3 style="color: #92400e; margin-top: 0;">&#x1F4A1; Certification et validation</h3><p style="margin-bottom: 10px;"><strong>&#x1F4DC; Attestation officielle</strong> de formation SSCT délivrée en fin de parcours</p><p style="margin-bottom: 0;"><strong>&#x1F3C6; Reconnaissance</strong> : Formation éligible au plan de développement des compétences</p></div></div>',
     5, 'élu du CSE', 20, 'Sophie', 'Martin'),
     
    (NEWID(), 'Formation économique élus CSE', 
     'Formation économique obligatoire pour les élus du CSE dans les entreprises de plus de 50 salariés',
     '<div style="font-family: Arial, sans-serif; line-height: 1.8;"><h2 style="color: #059669; border-bottom: 3px solid #10b981; padding-bottom: 10px; margin-bottom: 20px;">&#x1F4B0; Formation Économique pour Élus du CSE</h2><div style="background: linear-gradient(135deg, #ecfdf5 0%, #d1fae5 100%); padding: 20px; border-radius: 12px; margin: 15px 0; border-left: 5px solid #10b981;"><h3 style="color: #065f46; margin-top: 0;">&#x2696;&#xFE0F; Cadre légal obligatoire</h3><p style="margin-bottom: 15px;">Formation <strong style="color: #dc2626;">économique obligatoire</strong> pour les élus du CSE dans les entreprises de plus de 50 salariés, conforme aux dispositions légales du Code du travail (Article L2315-63).</p><p><em style="color: #6b7280;">Durée minimale légale respectée • Formation certifiante • Prise en charge OPCO possible</em></p></div><h3 style="color: #7c2d12; background: #fef7ed; padding: 12px; border-radius: 8px; border-left: 4px solid #ea580c;">&#x1F4CA; Programme détaillé et complet</h3><div style="background: #f9fafb; padding: 20px; border-radius: 8px; margin: 15px 0;"><h4 style="color: #374151; border-bottom: 2px solid #e5e7eb; padding-bottom: 8px;">&#x1F3AF; Module 1 : Attributions économiques</h4><ul style="margin: 15px 0;"><li style="margin-bottom: 8px;">&#x1F4C8; Comprendre les <strong>attributions économiques</strong> des élus du CSE</li><li style="margin-bottom: 8px;">&#x1F4CB; Maîtriser le <strong>droit à l''information</strong> économique et financière</li><li style="margin-bottom: 8px;">&#x1F50D; Analyser les <strong>indicateurs de performance</strong> de l''entreprise</li></ul><h4 style="color: #374151; border-bottom: 2px solid #e5e7eb; padding-bottom: 8px;">&#x1F4BC; Module 2 : Analyse financière</h4><ul style="margin: 15px 0;"><li style="margin-bottom: 8px;">&#x1F4CA; Analyser la <strong>comptabilité de base</strong> de l''entreprise</li><li style="margin-bottom: 8px;">&#x1F4A1; Maîtriser les <strong>mécanismes juridiques et financiers</strong></li><li style="margin-bottom: 8px;">&#x1F4C8; Lire et interpréter les <strong>documents financiers</strong> (bilan, compte de résultat)</li></ul><h4 style="color: #374151; border-bottom: 2px solid #e5e7eb; padding-bottom: 8px;">&#x1F5E3;&#xFE0F; Module 3 : Consultations obligatoires</h4><ul style="margin: 15px 0;"><li style="margin-bottom: 8px;">&#x1F4DD; Préparer et analyser les <strong>consultations obligatoires</strong></li><li style="margin-bottom: 8px;">&#x1F3A4; Formuler des <strong>avis motivés</strong> et argumentés</li><li style="margin-bottom: 8px;">&#x26A1; Utiliser le <strong>droit d''alerte économique</strong></li></ul></div><div style="display: grid; grid-template-columns: 1fr 1fr; gap: 15px; margin: 20px 0;"><div style="background: #fefefe; border: 2px solid #f59e0b; padding: 15px; border-radius: 10px;"><h4 style="color: #92400e; margin-top: 0;">&#x23F1;&#xFE0F; Format intensif</h4><p style="margin-bottom: 0;">Formation de <strong style="background: #fef3c7; padding: 2px 6px; border-radius: 4px;">2 jours</strong> avec études de cas pratiques et exercices d''application sur données réelles</p></div><div style="background: #fefefe; border: 2px solid #8b5cf6; padding: 15px; border-radius: 10px;"><h4 style="color: #6b21a8; margin-top: 0;">&#x1F4DC; Validation officielle</h4><p style="margin-bottom: 0;"><strong>Attestation de formation économique obligatoire</strong> délivrée conformément aux exigences légales</p></div></div></div>',
     2, 'élu du CSE', 25, 'Jean', 'Dupont'),
     
    (NEWID(), 'Formation Présider le CSE', 
     'Formation dédiée au rôle du président du CSE',
     '<div style="font-family: Arial, sans-serif; line-height: 1.8;"><h2 style="color: #7c3aed; border-bottom: 3px solid #8b5cf6; padding-bottom: 10px; margin-bottom: 20px;">&#x1F451; Formation Présider le CSE</h2><div style="background: linear-gradient(135deg, #faf5ff 0%, #f3e8ff 100%); padding: 20px; border-radius: 12px; margin: 15px 0; border-left: 5px solid #8b5cf6;"><h3 style="color: #6b21a8; margin-top: 0;">&#x1F3AF; Leadership stratégique</h3><p style="margin-bottom: 15px;">Formation <strong style="color: #dc2626;">spécialisée</strong> dédiée au rôle stratégique du <strong>président du CSE</strong>, pour une présidence efficace et conforme aux exigences légales.</p><p><em style="color: #6b7280;">Formation certifiante pour dirigeants et présidents de CSE • Expertise juridique approfondie</em></p></div><h3 style="color: #dc2626; background: #fef2f2; padding: 12px; border-radius: 8px; border-left: 4px solid #ef4444;">&#x1F3AF; Compétences développées</h3><ul style="background: #f9fafb; padding: 20px; border-radius: 8px; margin: 15px 0;"><li style="margin-bottom: 8px;">&#x2696;&#xFE0F; Appréhender ses <strong>obligations légales</strong> et responsabilités</li><li style="margin-bottom: 8px;">&#x1F4DC; Maîtriser les <strong>responsabilités juridiques</strong> du président</li><li style="margin-bottom: 8px;">&#x1F4C5; Organiser le <strong>bon déroulé des réunions</strong></li><li style="margin-bottom: 8px;">&#x1F4CB; Préparer et gérer l''<strong>ordre du jour</strong></li><li style="margin-bottom: 8px;">&#x1F4E2; Optimiser la <strong>communication</strong> avec les élus</li><li style="margin-bottom: 8px;">&#x26A0;&#xFE0F; Gérer les <strong>situations conflictuelles</strong></li></ul><h3 style="color: #059669; background: #ecfdf5; padding: 12px; border-radius: 8px; border-left: 4px solid #10b981;">&#x1F3DB;&#xFE0F; Méthodes pédagogiques</h3><div style="background: #f9fafb; padding: 20px; border-radius: 8px; margin: 15px 0;"><p style="margin-bottom: 15px;">Formation <strong>interactive</strong> avec simulations de réunions, études de cas réels et partage d''expériences entre dirigeants.</p><div style="display: grid; grid-template-columns: 1fr 1fr; gap: 15px; margin: 15px 0;"><div style="background: #fefefe; border: 2px solid #3b82f6; padding: 15px; border-radius: 10px;"><h4 style="color: #1e40af; margin-top: 0;">&#x1F3AD; Simulations pratiques</h4><p style="margin-bottom: 0;">Mise en situation réelle avec gestion de conflits et prise de décision</p></div><div style="background: #fefefe; border: 2px solid #059669; padding: 15px; border-radius: 10px;"><h4 style="color: #065f46; margin-top: 0;">&#x1F4DA; Cas d''étude</h4><p style="margin-bottom: 0;">Analyse de situations concrètes et retours d''expérience</p></div></div></div><div style="background: linear-gradient(135deg, #fef3c7 0%, #fde68a 100%); padding: 20px; border-radius: 12px; margin: 20px 0; border: 2px solid #f59e0b;"><h3 style="color: #92400e; margin-top: 0;">&#x1F3C6; Expertise et reconnaissance</h3><p style="margin-bottom: 0;"><strong>&#x1F396;&#xFE0F; Formation animée par des experts</strong> en droit social et dialogue social reconnus dans leur domaine</p></div></div>',
     3, 'président du CSE', 15, 'Claire', 'Legrand'),
     
    (NEWID(), 'Formation élus CSE "Tout-en-un" : Rôle, Fonctionnement, CSE et SSCT', 
     'Formation globale pour les élus couvrant rôle, fonctionnement et SSCT',
     '<div style="font-family: Arial, sans-serif; line-height: 1.8;"><h2 style="color: #ea580c; border-bottom: 3px solid #f97316; padding-bottom: 10px; margin-bottom: 20px;">&#x1F3AF; Formation CSE "Tout-en-un" Complète</h2><div style="background: linear-gradient(135deg, #fff7ed 0%, #fed7aa 100%); padding: 20px; border-radius: 12px; margin: 15px 0; border-left: 5px solid #f97316;"><h3 style="color: #9a3412; margin-top: 0;">&#x1F4DA; Formation intégrale</h3><p style="margin-bottom: 15px;">Formation <strong style="color: #dc2626;">multi-jours</strong> complète mixant le rôle des élus du CSE, le fonctionnement de l''instance, et la <strong>Santé, Sécurité, Conditions de Travail (SSCT)</strong>.</p><p><em style="color: #6b7280;">Parcours complet • Formation certifiante • Montée en compétences globale</em></p></div><h3 style="color: #1e40af; background: #eff6ff; padding: 12px; border-radius: 8px; border-left: 4px solid #3b82f6;">&#x1F4DA; Programme complet modulaire</h3><div style="background: #f9fafb; padding: 20px; border-radius: 8px; margin: 15px 0;"><h4 style="color: #374151; border-bottom: 2px solid #e5e7eb; padding-bottom: 8px; margin-bottom: 15px;">&#x1F465; Module 1 - Rôle des élus</h4><ul style="margin: 15px 0;"><li style="margin-bottom: 8px;">&#x1F3AF; Missions et <strong>prérogatives des élus</strong></li><li style="margin-bottom: 8px;">&#x2694;&#xFE0F; Droits et <strong>moyens d''action</strong></li><li style="margin-bottom: 8px;">&#x1F91D; Relations avec la direction</li></ul><h4 style="color: #374151; border-bottom: 2px solid #e5e7eb; padding-bottom: 8px; margin-bottom: 15px;">&#x2699;&#xFE0F; Module 2 - Fonctionnement du CSE</h4><ul style="margin: 15px 0;"><li style="margin-bottom: 8px;">&#x1F4C5; Organisation des <strong>réunions</strong></li><li style="margin-bottom: 8px;">&#x1F4CB; Gestion des <strong>consultations</strong></li><li style="margin-bottom: 8px;">&#x1F4B0; Utilisation du <strong>budget de fonctionnement</strong></li></ul><h4 style="color: #374151; border-bottom: 2px solid #e5e7eb; padding-bottom: 8px; margin-bottom: 15px;">&#x1F6E1;&#xFE0F; Module 3 - SSCT</h4><ul style="margin: 15px 0;"><li style="margin-bottom: 8px;">&#x26A0;&#xFE0F; Prévention des <strong>risques professionnels</strong></li><li style="margin-bottom: 8px;">&#x1F4CA; Analyse des <strong>accidents du travail</strong></li><li style="margin-bottom: 8px;">&#x1F50D; Inspections et <strong>enquêtes</strong></li></ul></div><div style="background: linear-gradient(135deg, #f0fdf4 0%, #bbf7d0 100%); padding: 20px; border-radius: 12px; margin: 20px 0; border: 2px solid #22c55e;"><h3 style="color: #15803d; margin-top: 0;">&#x1F3C6; Avantage concurrentiel</h3><p style="margin-bottom: 0;"><strong>&#x1F680; Formation complète</strong> permettant une montée en compétences globale sur tous les aspects du mandat d''élu CSE avec certification reconnue</p></div></div>',
     5, 'élu du CSE', 30, 'Marc', 'Bernard'),
     
    (NEWID(), 'Leadership et Gouvernance CSE', 
     'Formation avancée pour présidents de CSE sur le leadership et la gouvernance',
     '<div style="font-family: Arial, sans-serif; line-height: 1.8;"><h2 style="color: #dc2626; border-bottom: 3px solid #ef4444; padding-bottom: 10px; margin-bottom: 20px;">🎯 Leadership et Gouvernance CSE</h2><div style="background: linear-gradient(135deg, #fef2f2 0%, #fecaca 100%); padding: 20px; border-radius: 12px; margin: 15px 0; border-left: 5px solid #ef4444;"><h3 style="color: #991b1b; margin-top: 0;">👑 Excellence en présidence</h3><p style="margin-bottom: 15px;">Formation <strong style="color: #dc2626;">leadership avancée</strong> destinée aux présidents de CSE pour développer leurs compétences en gouvernance et direction d''équipe.</p><p><em style="color: #6b7280;">Formation certifiante • Méthodes éprouvées • Cas pratiques</em></p></div><h3 style="color: #7c2d12; background: #fef7ed; padding: 12px; border-radius: 8px; border-left: 4px solid #ea580c;">📋 Compétences développées</h3><ul style="background: #f9fafb; padding: 20px; border-radius: 8px; margin: 15px 0;"><li style="margin-bottom: 8px;">🎯 Développer un <strong>leadership efficace</strong></li><li style="margin-bottom: 8px;">📊 Maîtriser la <strong>gouvernance d''entreprise</strong></li><li style="margin-bottom: 8px;">🤝 Optimiser la <strong>communication stratégique</strong></li><li style="margin-bottom: 8px;">⚖️ Gérer les <strong>conflits complexes</strong></li><li style="margin-bottom: 8px;">📈 Piloter la <strong>performance collective</strong></li></ul></div>',
     4, 'président du CSE', 12, 'Antoine', 'Rousseau')
END

-- Insert 20 demo participants
IF NOT EXISTS (SELECT 1 FROM [dbo].[Participants])
BEGIN
    INSERT INTO [dbo].[Participants] ([Id], [FirstName], [LastName], [Email], [CompanyName])
    VALUES 
    -- Élus CSE
    (NEWID(), 'Pierre', 'Durand', 'pierre.durand@entreprise-abc.fr', 'Entreprise ABC'),
    (NEWID(), 'Claire', 'Moreau', 'claire.moreau@societe-xyz.fr', 'Société XYZ'),
    (NEWID(), 'Michel', 'Leroy', 'michel.leroy@groupe-def.fr', 'Groupe DEF'),
    (NEWID(), 'Sophie', 'Bernard', 'sophie.bernard@company-ghi.fr', 'Company GHI'),
    (NEWID(), 'Jean', 'Petit', 'jean.petit@firme-jkl.fr', 'Firme JKL'),
    (NEWID(), 'Marie', 'Dubois', 'marie.dubois@corp-mno.fr', 'Corporation MNO'),
    (NEWID(), 'François', 'Martin', 'francois.martin@direction-pqr.fr', 'Direction PQR'),
    (NEWID(), 'Isabelle', 'Rousseau', 'isabelle.rousseau@societe-stu.fr', 'Société STU'),
    (NEWID(), 'Philippe', 'Garnier', 'philippe.garnier@groupe-vwx.fr', 'Groupe VWX'),
    (NEWID(), 'Nathalie', 'Roux', 'nathalie.roux@entreprise-yza.fr', 'Entreprise YZA'),
    
    -- Présidents CSE
    (NEWID(), 'Olivier', 'Blanc', 'olivier.blanc@direction-bcd.fr', 'Direction BCD'),
    (NEWID(), 'Céline', 'Faure', 'celine.faure@management-efg.fr', 'Management EFG'),
    (NEWID(), 'Laurent', 'Mercier', 'laurent.mercier@direction-hij.fr', 'Direction HIJ'),
    (NEWID(), 'Sylvie', 'Girard', 'sylvie.girard@leadership-klm.fr', 'Leadership KLM'),
    (NEWID(), 'Thierry', 'Morel', 'thierry.morel@direction-nop.fr', 'Direction NOP'),
    
    -- Autres participants
    (NEWID(), 'Valérie', 'Lemoine', 'valerie.lemoine@societe-qrs.fr', 'Société QRS'),
    (NEWID(), 'Christophe', 'Perrin', 'christophe.perrin@groupe-tuv.fr', 'Groupe TUV'),
    (NEWID(), 'Sandrine', 'Leclerc', 'sandrine.leclerc@entreprise-wxy.fr', 'Entreprise WXY'),
    (NEWID(), 'Julien', 'Bonnet', 'julien.bonnet@company-zab.fr', 'Company ZAB'),
    (NEWID(), 'Émilie', 'Dupuis', 'emilie.dupuis@corporation-cde.fr', 'Corporation CDE')
END

-- Insert 6 demo sessions
IF NOT EXISTS (SELECT 1 FROM [dbo].[Sessions])
BEGIN
    DECLARE @Course1Id UNIQUEIDENTIFIER, @Course2Id UNIQUEIDENTIFIER, @Course3Id UNIQUEIDENTIFIER, @Course4Id UNIQUEIDENTIFIER
    
    SELECT @Course1Id = [Id] FROM [dbo].[Courses] WHERE [Name] = 'Formation SSCT élus CSE'
    SELECT @Course2Id = [Id] FROM [dbo].[Courses] WHERE [Name] = 'Formation économique élus CSE'
    SELECT @Course3Id = [Id] FROM [dbo].[Courses] WHERE [Name] = 'Formation Présider le CSE'
    SELECT @Course4Id = [Id] FROM [dbo].[Courses] WHERE [Name] = 'Formation élus CSE "Tout-en-un" : Rôle, Fonctionnement, CSE et SSCT'
    
    INSERT INTO [dbo].[Sessions] ([Id], [CourseId], [StartDate], [DeliveryMode])
    VALUES 
    -- SSCT Sessions
    (NEWID(), @Course1Id, DATEADD(day, 15, GETUTCDATE()), 'présentiel'),
    (NEWID(), @Course1Id, DATEADD(day, 45, GETUTCDATE()), 'à distance'),
    
    -- Economic Session
    (NEWID(), @Course2Id, DATEADD(day, 30, GETUTCDATE()), 'présentiel'),
    
    -- President Sessions
    (NEWID(), @Course3Id, DATEADD(day, 20, GETUTCDATE()), 'à distance'),
    (NEWID(), @Course3Id, DATEADD(day, 60, GETUTCDATE()), 'présentiel'),
    
    -- All-in-one Session
    (NEWID(), @Course4Id, DATEADD(day, 90, GETUTCDATE()), 'présentiel')
END