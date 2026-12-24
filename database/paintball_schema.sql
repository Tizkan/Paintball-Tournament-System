CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;
DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    ALTER DATABASE CHARACTER SET utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE TABLE `AuditLogs` (
        `Id` bigint NOT NULL AUTO_INCREMENT,
        `Target` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
        `ActorId` bigint NOT NULL,
        `ChangedAt` datetime(6) NOT NULL,
        `OldValue` longtext CHARACTER SET utf8mb4 NULL,
        `NewValue` longtext CHARACTER SET utf8mb4 NULL,
        `Reason` longtext CHARACTER SET utf8mb4 NULL,
        CONSTRAINT `PK_AuditLogs` PRIMARY KEY (`Id`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE TABLE `Tournaments` (
        `Id` bigint NOT NULL AUTO_INCREMENT,
        `Name` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
        `Description` longtext CHARACTER SET utf8mb4 NULL,
        `RegistrationStart` datetime(6) NOT NULL,
        `RegistrationEnd` datetime(6) NOT NULL,
        `MaxTeams` int NOT NULL,
        `GroupCount` int NOT NULL,
        `Format` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
        `Status` varchar(30) CHARACTER SET utf8mb4 NOT NULL,
        CONSTRAINT `PK_Tournaments` PRIMARY KEY (`Id`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE TABLE `Users` (
        `Id` bigint NOT NULL AUTO_INCREMENT,
        `FullName` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
        `LoginId` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
        `PasswordHash` longtext CHARACTER SET utf8mb4 NOT NULL,
        `Email` varchar(200) CHARACTER SET utf8mb4 NULL,
        `PhoneNumber` varchar(20) CHARACTER SET utf8mb4 NULL,
        `Role` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
        `Status` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
        `FailedLoginCount` int NOT NULL,
        `LockedUntil` datetime(6) NULL,
        `LastLoginAt` datetime(6) NULL,
        `CreatedAt` datetime(6) NOT NULL,
        CONSTRAINT `PK_Users` PRIMARY KEY (`Id`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE TABLE `Courts` (
        `Id` bigint NOT NULL AUTO_INCREMENT,
        `TournamentId` bigint NOT NULL,
        `Name` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
        `Available` tinyint(1) NOT NULL,
        CONSTRAINT `PK_Courts` PRIMARY KEY (`Id`),
        CONSTRAINT `FK_Courts_Tournaments_TournamentId` FOREIGN KEY (`TournamentId`) REFERENCES `Tournaments` (`Id`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE TABLE `Groups` (
        `Id` bigint NOT NULL AUTO_INCREMENT,
        `TournamentId` bigint NOT NULL,
        `Name` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
        CONSTRAINT `PK_Groups` PRIMARY KEY (`Id`),
        CONSTRAINT `FK_Groups_Tournaments_TournamentId` FOREIGN KEY (`TournamentId`) REFERENCES `Tournaments` (`Id`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE TABLE `ScoringRules` (
        `Id` bigint NOT NULL AUTO_INCREMENT,
        `TournamentId` bigint NOT NULL,
        `PointsWin` int NOT NULL,
        `PointsDraw` int NOT NULL,
        `PointsLoss` int NOT NULL,
        CONSTRAINT `PK_ScoringRules` PRIMARY KEY (`Id`),
        CONSTRAINT `FK_ScoringRules_Tournaments_TournamentId` FOREIGN KEY (`TournamentId`) REFERENCES `Tournaments` (`Id`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE TABLE `TieBreaks` (
        `Id` bigint NOT NULL AUTO_INCREMENT,
        `TournamentId` bigint NOT NULL,
        `Priority` int NOT NULL,
        `Criterion` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
        CONSTRAINT `PK_TieBreaks` PRIMARY KEY (`Id`),
        CONSTRAINT `FK_TieBreaks_Tournaments_TournamentId` FOREIGN KEY (`TournamentId`) REFERENCES `Tournaments` (`Id`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE TABLE `Notifications` (
        `Id` bigint NOT NULL AUTO_INCREMENT,
        `RecipientId` bigint NOT NULL,
        `Message` longtext CHARACTER SET utf8mb4 NOT NULL,
        `CreatedAt` datetime(6) NOT NULL,
        CONSTRAINT `PK_Notifications` PRIMARY KEY (`Id`),
        CONSTRAINT `FK_Notifications_Users_RecipientId` FOREIGN KEY (`RecipientId`) REFERENCES `Users` (`Id`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE TABLE `Teams` (
        `Id` bigint NOT NULL AUTO_INCREMENT,
        `Name` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
        `Contact` varchar(200) CHARACTER SET utf8mb4 NULL,
        `CaptainId` bigint NOT NULL,
        CONSTRAINT `PK_Teams` PRIMARY KEY (`Id`),
        CONSTRAINT `FK_Teams_Users_CaptainId` FOREIGN KEY (`CaptainId`) REFERENCES `Users` (`Id`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE TABLE `TimeSlots` (
        `Id` bigint NOT NULL AUTO_INCREMENT,
        `TournamentId` bigint NOT NULL,
        `CourtId` bigint NOT NULL,
        `Day` date NOT NULL,
        `StartTime` time(6) NOT NULL,
        `EndTime` time(6) NOT NULL,
        CONSTRAINT `PK_TimeSlots` PRIMARY KEY (`Id`),
        CONSTRAINT `FK_TimeSlots_Courts_CourtId` FOREIGN KEY (`CourtId`) REFERENCES `Courts` (`Id`) ON DELETE RESTRICT,
        CONSTRAINT `FK_TimeSlots_Tournaments_TournamentId` FOREIGN KEY (`TournamentId`) REFERENCES `Tournaments` (`Id`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE TABLE `Athletes` (
        `Id` bigint NOT NULL AUTO_INCREMENT,
        `TeamId` bigint NOT NULL,
        `FullName` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
        `Contact` varchar(200) CHARACTER SET utf8mb4 NULL,
        CONSTRAINT `PK_Athletes` PRIMARY KEY (`Id`),
        CONSTRAINT `FK_Athletes_Teams_TeamId` FOREIGN KEY (`TeamId`) REFERENCES `Teams` (`Id`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE TABLE `Rankings` (
        `Id` bigint NOT NULL AUTO_INCREMENT,
        `GroupId` bigint NOT NULL,
        `TeamId` bigint NOT NULL,
        `Played` int NOT NULL,
        `Points` int NOT NULL,
        `ScoreFor` int NOT NULL,
        `ScoreAgainst` int NOT NULL,
        `Rank` int NOT NULL,
        `Provisional` tinyint(1) NOT NULL,
        CONSTRAINT `PK_Rankings` PRIMARY KEY (`Id`),
        CONSTRAINT `FK_Rankings_Groups_GroupId` FOREIGN KEY (`GroupId`) REFERENCES `Groups` (`Id`) ON DELETE CASCADE,
        CONSTRAINT `FK_Rankings_Teams_TeamId` FOREIGN KEY (`TeamId`) REFERENCES `Teams` (`Id`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE TABLE `Registrations` (
        `Id` bigint NOT NULL AUTO_INCREMENT,
        `TournamentId` bigint NOT NULL,
        `TeamId` bigint NOT NULL,
        `Status` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
        `SubmittedAt` datetime(6) NOT NULL,
        `RejectReason` longtext CHARACTER SET utf8mb4 NULL,
        CONSTRAINT `PK_Registrations` PRIMARY KEY (`Id`),
        CONSTRAINT `FK_Registrations_Teams_TeamId` FOREIGN KEY (`TeamId`) REFERENCES `Teams` (`Id`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Registrations_Tournaments_TournamentId` FOREIGN KEY (`TournamentId`) REFERENCES `Tournaments` (`Id`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE TABLE `Matches` (
        `Id` bigint NOT NULL AUTO_INCREMENT,
        `GroupId` bigint NOT NULL,
        `TeamAId` bigint NOT NULL,
        `TeamBId` bigint NOT NULL,
        `SlotId` bigint NULL,
        `MainRefereeId` bigint NULL,
        `Published` tinyint(1) NOT NULL,
        CONSTRAINT `PK_Matches` PRIMARY KEY (`Id`),
        CONSTRAINT `FK_Matches_Groups_GroupId` FOREIGN KEY (`GroupId`) REFERENCES `Groups` (`Id`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Matches_Teams_TeamAId` FOREIGN KEY (`TeamAId`) REFERENCES `Teams` (`Id`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Matches_Teams_TeamBId` FOREIGN KEY (`TeamBId`) REFERENCES `Teams` (`Id`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Matches_TimeSlots_SlotId` FOREIGN KEY (`SlotId`) REFERENCES `TimeSlots` (`Id`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Matches_Users_MainRefereeId` FOREIGN KEY (`MainRefereeId`) REFERENCES `Users` (`Id`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE TABLE `MatchResults` (
        `Id` bigint NOT NULL AUTO_INCREMENT,
        `MatchId` bigint NOT NULL,
        `ScoreA` int NOT NULL,
        `ScoreB` int NOT NULL,
        `Status` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
        `EnteredBy` bigint NOT NULL,
        `EnteredAt` datetime(6) NOT NULL,
        CONSTRAINT `PK_MatchResults` PRIMARY KEY (`Id`),
        CONSTRAINT `CK_MatchResults_Status` CHECK (`Status` IN ('Draft', 'PendingApproval', 'Final')),
        CONSTRAINT `FK_MatchResults_Matches_MatchId` FOREIGN KEY (`MatchId`) REFERENCES `Matches` (`Id`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE INDEX `IX_Athletes_TeamId` ON `Athletes` (`TeamId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE INDEX `IX_Courts_TournamentId` ON `Courts` (`TournamentId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE INDEX `IX_Groups_TournamentId` ON `Groups` (`TournamentId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE INDEX `IX_Matches_GroupId` ON `Matches` (`GroupId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE INDEX `IX_Matches_MainRefereeId` ON `Matches` (`MainRefereeId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE UNIQUE INDEX `IX_Matches_SlotId` ON `Matches` (`SlotId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE INDEX `IX_Matches_TeamAId` ON `Matches` (`TeamAId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE INDEX `IX_Matches_TeamBId` ON `Matches` (`TeamBId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE UNIQUE INDEX `IX_MatchResults_MatchId` ON `MatchResults` (`MatchId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE INDEX `IX_Notifications_RecipientId` ON `Notifications` (`RecipientId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE UNIQUE INDEX `IX_Rankings_GroupId_TeamId` ON `Rankings` (`GroupId`, `TeamId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE INDEX `IX_Rankings_TeamId` ON `Rankings` (`TeamId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE INDEX `IX_Registrations_TeamId` ON `Registrations` (`TeamId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE UNIQUE INDEX `IX_Registrations_TournamentId_TeamId` ON `Registrations` (`TournamentId`, `TeamId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE UNIQUE INDEX `IX_ScoringRules_TournamentId` ON `ScoringRules` (`TournamentId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE INDEX `IX_Teams_CaptainId` ON `Teams` (`CaptainId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE INDEX `IX_TieBreaks_TournamentId` ON `TieBreaks` (`TournamentId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE INDEX `IX_TimeSlots_CourtId` ON `TimeSlots` (`CourtId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE INDEX `IX_TimeSlots_TournamentId` ON `TimeSlots` (`TournamentId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    CREATE UNIQUE INDEX `IX_Users_LoginId` ON `Users` (`LoginId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261121161312_InitialCreate') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261121161312_InitialCreate', '9.0.0');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130130000_AllowPendingApprovalStatus') THEN

    ALTER TABLE `MatchResults` DROP CHECK `CK_MatchResults_Status`;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130130000_AllowPendingApprovalStatus') THEN

    ALTER TABLE `MatchResults` ADD CONSTRAINT `CK_MatchResults_Status` CHECK (`Status` IN ('Draft', 'PendingApproval', 'Final'));

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130130000_AllowPendingApprovalStatus') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261130130000_AllowPendingApprovalStatus', '9.0.0');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203170611_OrganizerRequestFields') THEN

    ALTER TABLE `Users` ADD `TournamentId` bigint NULL;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203170611_OrganizerRequestFields') THEN

    ALTER TABLE `Tournaments` ADD `OrganizerEmail` longtext CHARACTER SET utf8mb4 NULL;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203170611_OrganizerRequestFields') THEN

    ALTER TABLE `Tournaments` ADD `OrganizerUserId` bigint NULL;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203170611_OrganizerRequestFields') THEN

    ALTER TABLE `Tournaments` ADD `RefereeUserId` bigint NULL;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203170611_OrganizerRequestFields') THEN

    ALTER TABLE `Courts` ADD `Address` varchar(300) CHARACTER SET utf8mb4 NULL;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203170611_OrganizerRequestFields') THEN

    ALTER TABLE `Courts` ADD `Province` varchar(100) CHARACTER SET utf8mb4 NULL;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203170611_OrganizerRequestFields') THEN

    CREATE TABLE `TournamentRequests` (
        `Id` bigint NOT NULL AUTO_INCREMENT,
        `OrganizerName` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
        `OrganizerEmail` varchar(200) CHARACTER SET utf8mb4 NOT NULL,
        `OrganizerLoginId` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
        `TournamentName` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
        `Description` longtext CHARACTER SET utf8mb4 NULL,
        `RegistrationStart` datetime(6) NOT NULL,
        `RegistrationEnd` datetime(6) NOT NULL,
        `MaxTeams` int NOT NULL,
        `GroupCount` int NOT NULL,
        `PointsWin` int NOT NULL,
        `PointsDraw` int NOT NULL,
        `PointsLoss` int NOT NULL,
        `CourtName` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
        `Province` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
        `CourtAddress` varchar(300) CHARACTER SET utf8mb4 NOT NULL,
        `Status` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
        `SubmittedAt` datetime(6) NOT NULL,
        `TournamentId` bigint NULL,
        CONSTRAINT `PK_TournamentRequests` PRIMARY KEY (`Id`),
        CONSTRAINT `FK_TournamentRequests_Tournaments_TournamentId` FOREIGN KEY (`TournamentId`) REFERENCES `Tournaments` (`Id`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203170611_OrganizerRequestFields') THEN

    CREATE INDEX `IX_Users_TournamentId` ON `Users` (`TournamentId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203170611_OrganizerRequestFields') THEN

    CREATE INDEX `IX_TournamentRequests_TournamentId` ON `TournamentRequests` (`TournamentId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203170611_OrganizerRequestFields') THEN

    ALTER TABLE `Users` ADD CONSTRAINT `FK_Users_Tournaments_TournamentId` FOREIGN KEY (`TournamentId`) REFERENCES `Tournaments` (`Id`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203170611_OrganizerRequestFields') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261203170611_OrganizerRequestFields', '9.0.0');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203171255_AddForcedPasswordChange') THEN

    ALTER TABLE `Users` ADD `MustChangePassword` tinyint(1) NOT NULL DEFAULT FALSE;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203171255_AddForcedPasswordChange') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261203171255_AddForcedPasswordChange', '9.0.0');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261204040522_AddGmailOAuthIntegration') THEN

    CREATE TABLE `GmailIntegrations` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `SenderEmail` varchar(200) CHARACTER SET utf8mb4 NOT NULL,
        `ProtectedRefreshToken` longtext CHARACTER SET utf8mb4 NOT NULL,
        `ConnectedAt` datetime(6) NOT NULL,
        CONSTRAINT `PK_GmailIntegrations` PRIMARY KEY (`Id`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261204040522_AddGmailOAuthIntegration') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261204040522_AddGmailOAuthIntegration', '9.0.0');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261204044414_AllowOrganizerRoleConstraint') THEN

    DROP PROCEDURE IF EXISTS `__update_ck_users_role`;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261204044414_AllowOrganizerRoleConstraint') THEN

    CREATE PROCEDURE `__update_ck_users_role`() BEGIN   IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS WHERE CONSTRAINT_SCHEMA = DATABASE() AND TABLE_NAME = 'Users' AND CONSTRAINT_NAME = 'CK_Users_Role' AND CONSTRAINT_TYPE = 'CHECK') THEN     ALTER TABLE `Users` DROP CHECK `CK_Users_Role`;   END IF;   ALTER TABLE `Users` ADD CONSTRAINT `CK_Users_Role` CHECK (`Role` IN ('Admin', 'Organizer', 'Captain', 'Referee')); END;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261204044414_AllowOrganizerRoleConstraint') THEN

    CALL `__update_ck_users_role`();

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261204044414_AllowOrganizerRoleConstraint') THEN

    DROP PROCEDURE IF EXISTS `__update_ck_users_role`;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261204044414_AllowOrganizerRoleConstraint') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261204044414_AllowOrganizerRoleConstraint', '9.0.0');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

COMMIT;

