-- MySQL dump 10.13  Distrib 8.0.46, for Win64 (x86_64)
--
-- Host: localhost    Database: paintball
-- ------------------------------------------------------
-- Server version	8.0.46

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Current Database: `paintball`
--

CREATE DATABASE /*!32312 IF NOT EXISTS*/ `paintball` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;

USE `paintball`;

--
-- Table structure for table `__efmigrationshistory`
--

DROP TABLE IF EXISTS `__efmigrationshistory`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `__efmigrationshistory` (
  `MigrationId` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `ProductVersion` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  PRIMARY KEY (`MigrationId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `__efmigrationshistory`
--

LOCK TABLES `__efmigrationshistory` WRITE;
/*!40000 ALTER TABLE `__efmigrationshistory` DISABLE KEYS */;
INSERT INTO `__efmigrationshistory` VALUES ('20261121161312_InitialCreate','9.0.0'),('20261130130000_AllowPendingApprovalStatus','9.0.0'),('20261203170611_OrganizerRequestFields','9.0.0'),('20261203171255_AddForcedPasswordChange','9.0.0'),('20261204040522_AddGmailOAuthIntegration','9.0.0'),('20261204044414_AllowOrganizerRoleConstraint','9.0.0');
/*!40000 ALTER TABLE `__efmigrationshistory` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `athletes`
--

DROP TABLE IF EXISTS `athletes`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `athletes` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `TeamId` bigint NOT NULL,
  `FullName` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Contact` varchar(200) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `FK_Athletes_Teams` (`TeamId`),
  CONSTRAINT `FK_Athletes_Teams` FOREIGN KEY (`TeamId`) REFERENCES `teams` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=117 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `athletes`
--

LOCK TABLES `athletes` WRITE;
/*!40000 ALTER TABLE `athletes` DISABLE KEYS */;
INSERT INTO `athletes` VALUES (19,7,'Trọng Tín','+84399894235'),(20,7,'Nhật Huy','812367781'),(21,7,'Văn Tèo','12873871235'),(22,7,'Đăng Kha','987983475'),(23,7,'Kỳ Đạt','349857345'),(24,7,'Bá Phương','94056094567'),(25,7,'Hoàng Lực','04956845906'),(26,8,'Nguyễn Văn B','0921391273'),(27,8,'Nguyễn Văn C','19023809123'),(28,8,'Nguyễn Văn D','123871623'),(29,8,'Nguyễn Văn E','23984237694'),(30,8,'Nguyễn Văn G','2348723648'),(31,8,'Nguyễn Văn T','23894623423423'),(32,9,'Nguyễn Văn 1','9812347324786'),(33,9,'ahgdsfagd','34534543'),(34,9,'dsfbsdfbsdfxb','35564356345'),(35,9,'dfshsdfhgdsf','4564356'),(36,9,'dfhsdfhsh','45634563456'),(37,9,'àgdsfhsdfjhsdg','54645634356'),(38,10,'Nguyễn Văn 2','348767345'),(39,10,'ẻwagaerhgager','3243453245'),(40,10,'adsfgadfhardfbhg','234123424'),(41,10,'ádfgsadgsdga','432562345'),(42,10,'ádgasdgasdg','4523452345'),(43,10,'ádbashasdhasdg','4564536'),(44,11,'Le Thi A','0399894235'),(45,11,'Le Thi B','3453453455234'),(46,11,'Le Thi C','432543253245'),(47,11,'Le Thi D','23423235235324'),(48,11,'Le Thi E','3451238712736'),(54,13,'Van Ta A','03495345'),(55,13,'Van Ta B','287346237846'),(56,13,'Van Ta D','328454324324'),(57,13,'Van Ta C','23231423123'),(58,13,'Van Ta E','34587342576'),(59,14,'Captain Test 5330e5','0901234567'),(60,15,'Captain Test 416c04','0901234567'),(61,16,'Captain Test 7cb78e','0901234567'),(62,17,'Auto Captain 1124133a','0901234567'),(63,18,'Auto Captain 5acf0c5b','0901234567'),(64,19,'Auto Captain 2fbc660c','0901234567'),(65,20,'Auto Captain a5e13ffd','0901234567'),(66,21,'Auto Captain c6f40be7','0901234567'),(67,22,'Auto Captain f416c582','0901234567'),(68,23,'Auto Captain e36b68ed','0901234567'),(69,24,'Auto Captain 9961fa5b','0901234567'),(70,25,'Auto Captain a6c7f083','0901234567'),(71,26,'Auto Captain fe5643ab','0901234567'),(72,27,'Auto Captain 92a8160f','0901234567'),(73,28,'Auto Captain 090dedbd','0901234567'),(74,29,'Auto Captain 4c61b3a7','0901234567'),(75,30,'Auto Captain e926cbf8','0901234567'),(76,31,'Auto Captain f5078590','0901234567'),(77,32,'Auto Captain 59d4edfd','0901234567'),(78,33,'Auto Captain 071396f1','0901234567'),(79,34,'Auto Captain dbe0cb8b','0901234567'),(80,35,'Auto Captain e77868fd','0901234567'),(81,36,'Auto Captain a6ec3a32','0901234567'),(82,37,'Auto Captain 67e4af55','0901234567'),(83,38,'Auto Captain 6a448e01','0901234567'),(84,39,'Auto Captain a15db8b3','0901234567'),(85,40,'Auto Captain efcb0234','0901234567'),(86,41,'Auto Captain af77c70c','0901234567'),(87,42,'Auto Captain 3c2f577e','0901234567'),(88,43,'Auto Captain 2326f55a','0901234567'),(89,44,'Auto Captain c98319c5','0901234567'),(90,45,'Auto Captain 15df6eb0','0901234567'),(91,46,'Auto Captain dbdbfceb','0901234567'),(92,47,'Auto Captain 778539b1','0901234567'),(93,48,'Auto Captain f1a236e8','0901234567'),(94,49,'Auto Captain bb4ebfe9','0901234567'),(95,50,'Auto Captain 400e86a2','0901234567'),(96,51,'Auto Captain 80a7fda1','0901234567'),(97,52,'Auto Captain a89441f3','0901234567'),(98,53,'Auto Captain c3239e11','0901234567'),(99,54,'Auto Captain f1a6b3ab','0901234567'),(100,55,'Auto Captain 7cc999e0','0901234567'),(101,56,'Auto Captain 905c7693','0901234567'),(102,56,'Nguyễn Thành Viên Auto','0911222333'),(103,57,'Auto Captain db9e4da0','0901234567'),(104,58,'Auto Captain 342496d9','0901234567'),(105,59,'Auto Captain 154db557','0901234567'),(106,60,'Auto Captain 8dcfce3d','0901234567'),(107,61,'Auto Captain 1e84cc4a','0901234567'),(108,62,'Auto Captain 33368e38','0901234567'),(109,63,'Auto Captain d9d6060c','0901234567'),(110,64,'Auto Captain b264f5e3','0901234567'),(111,64,'Nguyễn Thành Viên Auto','0911222333'),(112,65,'Auto Captain 6a7e43a0','0901234567'),(113,66,'Auto Captain 1faedac6','0901234567'),(114,67,'Auto Captain 4d3ebaed','0901234567'),(115,68,'Auto Captain f07f518b','0901234567'),(116,69,'Auto Captain f05396a1','0901234567');
/*!40000 ALTER TABLE `athletes` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `auditlogs`
--

DROP TABLE IF EXISTS `auditlogs`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `auditlogs` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `Target` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `ActorId` bigint NOT NULL,
  `ChangedAt` datetime(6) NOT NULL,
  `OldValue` text COLLATE utf8mb4_unicode_ci,
  `NewValue` text COLLATE utf8mb4_unicode_ci,
  `Reason` varchar(500) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `FK_AuditLogs_Users` (`ActorId`),
  KEY `IX_AuditLogs_Target` (`Target`,`ChangedAt`),
  CONSTRAINT `FK_AuditLogs_Users` FOREIGN KEY (`ActorId`) REFERENCES `users` (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `auditlogs`
--

LOCK TABLES `auditlogs` WRITE;
/*!40000 ALTER TABLE `auditlogs` DISABLE KEYS */;
/*!40000 ALTER TABLE `auditlogs` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `courts`
--

DROP TABLE IF EXISTS `courts`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `courts` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `TournamentId` bigint NOT NULL,
  `Name` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Available` tinyint(1) NOT NULL DEFAULT '1',
  `Address` varchar(300) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci DEFAULT NULL,
  `Province` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci DEFAULT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `UQ_Courts_Name` (`TournamentId`,`Name`),
  CONSTRAINT `FK_Courts_Tournaments` FOREIGN KEY (`TournamentId`) REFERENCES `tournaments` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=16 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `courts`
--

LOCK TABLES `courts` WRITE;
/*!40000 ALTER TABLE `courts` DISABLE KEYS */;
INSERT INTO `courts` VALUES (15,12,'Quy Nhơn',1,'230 Phan Bội Châu','Quy Nhơn');
/*!40000 ALTER TABLE `courts` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `matches`
--

DROP TABLE IF EXISTS `matches`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `matches` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `GroupId` bigint NOT NULL,
  `TeamAId` bigint NOT NULL,
  `TeamBId` bigint NOT NULL,
  `SlotId` bigint DEFAULT NULL,
  `MainRefereeId` bigint DEFAULT NULL,
  `Published` tinyint(1) NOT NULL DEFAULT '0',
  PRIMARY KEY (`Id`),
  UNIQUE KEY `UQ_Matches_Slot` (`SlotId`),
  KEY `FK_Matches_Groups` (`GroupId`),
  KEY `FK_Matches_TeamA` (`TeamAId`),
  KEY `FK_Matches_TeamB` (`TeamBId`),
  KEY `FK_Matches_Referee` (`MainRefereeId`),
  CONSTRAINT `FK_Matches_Groups` FOREIGN KEY (`GroupId`) REFERENCES `tournamentgroups` (`Id`),
  CONSTRAINT `FK_Matches_Referee` FOREIGN KEY (`MainRefereeId`) REFERENCES `users` (`Id`),
  CONSTRAINT `FK_Matches_Slots` FOREIGN KEY (`SlotId`) REFERENCES `timeslots` (`Id`),
  CONSTRAINT `FK_Matches_TeamA` FOREIGN KEY (`TeamAId`) REFERENCES `teams` (`Id`),
  CONSTRAINT `FK_Matches_TeamB` FOREIGN KEY (`TeamBId`) REFERENCES `teams` (`Id`),
  CONSTRAINT `CK_Matches_Published` CHECK (((`Published` = 0) or ((`SlotId` is not null) and (`MainRefereeId` is not null)))),
  CONSTRAINT `CK_Matches_Teams` CHECK ((`TeamAId` <> `TeamBId`))
) ENGINE=InnoDB AUTO_INCREMENT=19 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `matches`
--

LOCK TABLES `matches` WRITE;
/*!40000 ALTER TABLE `matches` DISABLE KEYS */;
INSERT INTO `matches` VALUES (13,10,11,10,13,29,1),(14,11,7,9,17,29,0),(15,11,7,13,18,29,1),(16,11,9,13,19,29,0),(17,10,10,8,15,29,0),(18,10,11,8,16,29,1);
/*!40000 ALTER TABLE `matches` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `matchresults`
--

DROP TABLE IF EXISTS `matchresults`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `matchresults` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `MatchId` bigint NOT NULL,
  `ScoreA` int NOT NULL,
  `ScoreB` int NOT NULL,
  `Status` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Draft',
  `EnteredBy` bigint NOT NULL,
  `EnteredAt` datetime(6) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `UQ_MatchResults_Match` (`MatchId`),
  KEY `FK_MatchResults_Users` (`EnteredBy`),
  CONSTRAINT `FK_MatchResults_Matches` FOREIGN KEY (`MatchId`) REFERENCES `matches` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_MatchResults_Users` FOREIGN KEY (`EnteredBy`) REFERENCES `users` (`Id`),
  CONSTRAINT `CK_MatchResults_Score` CHECK (((`ScoreA` >= 0) and (`ScoreB` >= 0))),
  CONSTRAINT `CK_MatchResults_Status` CHECK ((`Status` in (_utf8mb4'Draft',_utf8mb4'PendingApproval',_utf8mb4'Final')))
) ENGINE=InnoDB AUTO_INCREMENT=13 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `matchresults`
--

LOCK TABLES `matchresults` WRITE;
/*!40000 ALTER TABLE `matchresults` DISABLE KEYS */;
INSERT INTO `matchresults` VALUES (10,13,1,2,'Final',29,'2026-12-04 14:05:22.058464'),(11,18,3,2,'Final',29,'2026-12-04 14:05:27.757673'),(12,15,1,5,'Final',29,'2026-12-04 14:05:32.693999');
/*!40000 ALTER TABLE `matchresults` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `notifications`
--

DROP TABLE IF EXISTS `notifications`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `notifications` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `RecipientId` bigint NOT NULL,
  `Message` varchar(500) COLLATE utf8mb4_unicode_ci NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `IX_Notifications_Recipient` (`RecipientId`,`CreatedAt`),
  CONSTRAINT `FK_Notifications_Users` FOREIGN KEY (`RecipientId`) REFERENCES `users` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `notifications`
--

LOCK TABLES `notifications` WRITE;
/*!40000 ALTER TABLE `notifications` DISABLE KEYS */;
/*!40000 ALTER TABLE `notifications` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `rankingentries`
--

DROP TABLE IF EXISTS `rankingentries`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `rankingentries` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `GroupId` bigint NOT NULL,
  `TeamId` bigint NOT NULL,
  `Played` int NOT NULL DEFAULT '0',
  `Points` int NOT NULL DEFAULT '0',
  `ScoreFor` int NOT NULL DEFAULT '0',
  `ScoreAgainst` int NOT NULL DEFAULT '0',
  `Rank` int NOT NULL DEFAULT '0',
  `Provisional` tinyint(1) NOT NULL DEFAULT '0',
  PRIMARY KEY (`Id`),
  UNIQUE KEY `UQ_Ranking_GroupTeam` (`GroupId`,`TeamId`),
  KEY `FK_Ranking_Teams` (`TeamId`),
  CONSTRAINT `FK_Ranking_Groups` FOREIGN KEY (`GroupId`) REFERENCES `tournamentgroups` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_Ranking_Teams` FOREIGN KEY (`TeamId`) REFERENCES `teams` (`Id`),
  CONSTRAINT `CK_Ranking_NonNegative` CHECK (((`Played` >= 0) and (`ScoreFor` >= 0) and (`ScoreAgainst` >= 0)))
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `rankingentries`
--

LOCK TABLES `rankingentries` WRITE;
/*!40000 ALTER TABLE `rankingentries` DISABLE KEYS */;
INSERT INTO `rankingentries` VALUES (5,10,11,0,0,0,0,0,1),(6,11,7,0,0,0,0,0,1),(7,10,10,0,0,0,0,0,1),(8,11,9,0,0,0,0,0,1),(9,11,13,0,0,0,0,0,1),(10,10,8,0,0,0,0,0,1);
/*!40000 ALTER TABLE `rankingentries` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `registrations`
--

DROP TABLE IF EXISTS `registrations`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `registrations` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `TournamentId` bigint NOT NULL,
  `TeamId` bigint NOT NULL,
  `Status` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Pending',
  `SubmittedAt` datetime(6) NOT NULL,
  `RejectReason` varchar(500) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `GroupId` bigint DEFAULT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `UQ_Registrations_TournamentTeam` (`TournamentId`,`TeamId`),
  KEY `FK_Registrations_Teams` (`TeamId`),
  KEY `FK_Registrations_Groups` (`GroupId`),
  CONSTRAINT `FK_Registrations_Groups` FOREIGN KEY (`GroupId`) REFERENCES `tournamentgroups` (`Id`),
  CONSTRAINT `FK_Registrations_Teams` FOREIGN KEY (`TeamId`) REFERENCES `teams` (`Id`),
  CONSTRAINT `FK_Registrations_Tournaments` FOREIGN KEY (`TournamentId`) REFERENCES `tournaments` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `CK_Registrations_Group` CHECK (((`GroupId` is null) or (`Status` = _utf8mb4'Approved'))),
  CONSTRAINT `CK_Registrations_Reason` CHECK (((`Status` <> _utf8mb4'Rejected') or (`RejectReason` is not null))),
  CONSTRAINT `CK_Registrations_Status` CHECK ((`Status` in (_utf8mb4'Pending',_utf8mb4'Approved',_utf8mb4'Rejected')))
) ENGINE=InnoDB AUTO_INCREMENT=24 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `registrations`
--

LOCK TABLES `registrations` WRITE;
/*!40000 ALTER TABLE `registrations` DISABLE KEYS */;
INSERT INTO `registrations` VALUES (18,12,8,'Approved','2026-12-04 13:42:35.278359',NULL,NULL),(19,12,13,'Approved','2026-12-04 13:44:23.628904',NULL,NULL),(20,12,9,'Approved','2026-12-04 13:44:55.780205',NULL,NULL),(21,12,10,'Approved','2026-12-04 13:45:05.179828',NULL,NULL),(22,12,7,'Approved','2026-12-04 13:45:12.499899',NULL,NULL),(23,12,11,'Approved','2026-12-04 13:45:46.980312',NULL,NULL);
/*!40000 ALTER TABLE `registrations` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `scoringrules`
--

DROP TABLE IF EXISTS `scoringrules`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `scoringrules` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `TournamentId` bigint NOT NULL,
  `PointsWin` int NOT NULL,
  `PointsDraw` int NOT NULL,
  `PointsLoss` int NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `UQ_ScoringRules_Tournament` (`TournamentId`),
  CONSTRAINT `FK_ScoringRules_Tournaments` FOREIGN KEY (`TournamentId`) REFERENCES `tournaments` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `CK_ScoringRules_Order` CHECK (((`PointsWin` > `PointsDraw`) and (`PointsDraw` >= `PointsLoss`)))
) ENGINE=InnoDB AUTO_INCREMENT=13 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `scoringrules`
--

LOCK TABLES `scoringrules` WRITE;
/*!40000 ALTER TABLE `scoringrules` DISABLE KEYS */;
INSERT INTO `scoringrules` VALUES (12,12,3,1,0);
/*!40000 ALTER TABLE `scoringrules` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `teams`
--

DROP TABLE IF EXISTS `teams`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `teams` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `Name` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Contact` varchar(200) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `CaptainId` bigint NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `FK_Teams_Users` (`CaptainId`),
  KEY `IX_Teams_Name` (`Name`),
  CONSTRAINT `FK_Teams_Users` FOREIGN KEY (`CaptainId`) REFERENCES `users` (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=70 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `teams`
--

LOCK TABLES `teams` WRITE;
/*!40000 ALTER TABLE `teams` DISABLE KEYS */;
INSERT INTO `teams` VALUES (7,'Con Gà (Demo)','+84399894235',18),(8,'Con Mèo','0921391273',19),(9,'Đội Nguyễn Văn 1','9812347324786',20),(10,'Đội Nguyễn Văn 2','348767345',21),(11,'Đội Le Thi A','0399894235',26),(13,'Đội Van Ta A','03495345',27),(14,'Đội Captain Test 5330e5','0901234567',31),(15,'Đội Captain Test 416c04','0901234567',32),(16,'Đội Captain Test 7cb78e','0901234567',33),(17,'Đội Auto Captain 1124133a','0901234567',35),(18,'Đội Auto Captain 5acf0c5b','0901234567',41),(19,'Đội Auto Captain 2fbc660c','0901234567',46),(20,'Đội Auto Captain a5e13ffd','0901234567',47),(21,'Đội Auto Captain c6f40be7','0901234567',48),(22,'Đội Auto Captain f416c582','0901234567',49),(23,'Đội Auto Captain e36b68ed','0901234567',57),(24,'Đội Auto Captain 9961fa5b','0901234567',61),(25,'Đội Auto Captain a6c7f083','0901234567',62),(26,'Đội Auto Captain fe5643ab','0901234567',63),(27,'Đội Auto Captain 92a8160f','0901234567',64),(28,'Đội Auto Captain 090dedbd','0901234567',72),(29,'Đội Auto Captain 4c61b3a7','0901234567',76),(30,'Đội Auto Captain e926cbf8','0901234567',77),(31,'Đội Auto Captain f5078590','0901234567',78),(32,'Đội Auto Captain 59d4edfd','0901234567',79),(33,'Đội Auto Captain 071396f1','0901234567',87),(34,'Đội Auto Captain dbe0cb8b','0901234567',91),(35,'Đội Auto Captain e77868fd','0901234567',92),(36,'Đội Auto Captain a6ec3a32','0901234567',93),(37,'Đội Auto Captain 67e4af55','0901234567',94),(38,'Đội Auto Captain 6a448e01','0901234567',102),(39,'Đội Auto Captain a15db8b3','0901234567',106),(40,'Đội Auto Captain efcb0234','0901234567',107),(41,'Đội Auto Captain af77c70c','0901234567',108),(42,'Đội Auto Captain 3c2f577e','0901234567',109),(43,'Đội Auto Captain 2326f55a','0901234567',117),(44,'Đội Auto Captain c98319c5','0901234567',121),(45,'Đội Auto Captain 15df6eb0','0901234567',122),(46,'Đội Auto Captain dbdbfceb','0901234567',123),(47,'Đội Auto Captain 778539b1','0901234567',124),(48,'Đội Auto Captain f1a236e8','0901234567',132),(49,'Đội Auto Captain bb4ebfe9','0901234567',136),(50,'Đội Auto Captain 400e86a2','0901234567',137),(51,'Đội Auto Captain 80a7fda1','0901234567',138),(52,'Đội Auto Captain a89441f3','0901234567',139),(53,'Đội Auto Captain c3239e11','0901234567',147),(54,'Đội Auto Captain f1a6b3ab','0901234567',151),(55,'Đội Auto Captain 7cc999e0','0901234567',152),(56,'Auto Squad c440226','0909888777',153),(57,'Đội Auto Captain db9e4da0','0901234567',154),(58,'Đội Auto Captain 342496d9','0901234567',155),(59,'Đội Auto Captain 154db557','0901234567',156),(60,'Đội Auto Captain 8dcfce3d','0901234567',157),(61,'Đội Auto Captain 1e84cc4a','0901234567',169),(62,'Đội Auto Captain 33368e38','0901234567',173),(63,'Đội Auto Captain d9d6060c','0901234567',174),(64,'Auto Squad a8c37d6','0909888777',175),(65,'Đội Auto Captain 6a7e43a0','0901234567',176),(66,'Đội Auto Captain 1faedac6','0901234567',177),(67,'Đội Auto Captain 4d3ebaed','0901234567',178),(68,'Đội Auto Captain f07f518b','0901234567',179),(69,'Đội Auto Captain f05396a1','0901234567',191);
/*!40000 ALTER TABLE `teams` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `tiebreakcriteria`
--

DROP TABLE IF EXISTS `tiebreakcriteria`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `tiebreakcriteria` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `TournamentId` bigint NOT NULL,
  `Priority` int NOT NULL,
  `Criterion` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `UQ_TieBreak_Priority` (`TournamentId`,`Priority`),
  CONSTRAINT `FK_TieBreak_Tournaments` FOREIGN KEY (`TournamentId`) REFERENCES `tournaments` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `CK_TieBreak_Priority` CHECK ((`Priority` > 0))
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tiebreakcriteria`
--

LOCK TABLES `tiebreakcriteria` WRITE;
/*!40000 ALTER TABLE `tiebreakcriteria` DISABLE KEYS */;
/*!40000 ALTER TABLE `tiebreakcriteria` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `timeslots`
--

DROP TABLE IF EXISTS `timeslots`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `timeslots` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `TournamentId` bigint NOT NULL,
  `CourtId` bigint NOT NULL,
  `Day` date NOT NULL,
  `StartTime` time(6) NOT NULL,
  `EndTime` time(6) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `UQ_TimeSlots_CourtStart` (`CourtId`,`Day`,`StartTime`),
  KEY `FK_TimeSlots_Tournaments` (`TournamentId`),
  CONSTRAINT `FK_TimeSlots_Courts` FOREIGN KEY (`CourtId`) REFERENCES `courts` (`Id`),
  CONSTRAINT `FK_TimeSlots_Tournaments` FOREIGN KEY (`TournamentId`) REFERENCES `tournaments` (`Id`),
  CONSTRAINT `CK_TimeSlots_Time` CHECK ((`EndTime` > `StartTime`))
) ENGINE=InnoDB AUTO_INCREMENT=20 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `timeslots`
--

LOCK TABLES `timeslots` WRITE;
/*!40000 ALTER TABLE `timeslots` DISABLE KEYS */;
INSERT INTO `timeslots` VALUES (13,12,15,'2026-12-04','15:00:00.000000','17:00:00.000000'),(15,12,15,'2026-12-05','08:00:00.000000','09:00:00.000000'),(16,12,15,'2026-12-06','08:00:00.000000','09:00:00.000000'),(17,12,15,'2026-12-07','08:00:00.000000','09:00:00.000000'),(18,12,15,'2026-12-08','08:00:00.000000','09:00:00.000000'),(19,12,15,'2026-12-09','08:00:00.000000','09:00:00.000000');
/*!40000 ALTER TABLE `timeslots` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `tournamentgroups`
--

DROP TABLE IF EXISTS `tournamentgroups`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `tournamentgroups` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `TournamentId` bigint NOT NULL,
  `Name` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `UQ_Groups_Name` (`TournamentId`,`Name`),
  CONSTRAINT `FK_Groups_Tournaments` FOREIGN KEY (`TournamentId`) REFERENCES `tournaments` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=12 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tournamentgroups`
--

LOCK TABLES `tournamentgroups` WRITE;
/*!40000 ALTER TABLE `tournamentgroups` DISABLE KEYS */;
INSERT INTO `tournamentgroups` VALUES (10,12,'Bảng A'),(11,12,'Bảng B');
/*!40000 ALTER TABLE `tournamentgroups` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `tournamentrequests`
--

DROP TABLE IF EXISTS `tournamentrequests`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `tournamentrequests` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `OrganizerName` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `OrganizerEmail` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `OrganizerLoginId` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `TournamentName` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `Description` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci,
  `RegistrationStart` datetime(6) NOT NULL,
  `RegistrationEnd` datetime(6) NOT NULL,
  `MaxTeams` int NOT NULL,
  `GroupCount` int NOT NULL,
  `PointsWin` int NOT NULL,
  `PointsDraw` int NOT NULL,
  `PointsLoss` int NOT NULL,
  `CourtName` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `Province` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `CourtAddress` varchar(300) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `Status` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `SubmittedAt` datetime(6) NOT NULL,
  `TournamentId` bigint DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `IX_TournamentRequests_TournamentId` (`TournamentId`),
  CONSTRAINT `FK_TournamentRequests_Tournaments_TournamentId` FOREIGN KEY (`TournamentId`) REFERENCES `tournaments` (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tournamentrequests`
--

LOCK TABLES `tournamentrequests` WRITE;
/*!40000 ALTER TABLE `tournamentrequests` DISABLE KEYS */;
INSERT INTO `tournamentrequests` VALUES (1,'Võ Trọng Tín','votrongtin87@gmail.com','btc','Paintball 2026',NULL,'2026-12-04 00:00:00.000000','2026-12-18 00:00:00.000000',16,4,3,1,0,'Quy Nhơn','Quy Nhơn','230 Phan Bội Châu','Approved','2026-12-03 17:30:30.047285',NULL),(2,'Võ Trọng Tín','votrongtin87@gmail.com','btc','Paintball 2026',NULL,'2026-12-04 00:00:00.000000','2026-12-18 00:00:00.000000',6,2,3,1,0,'Quy Nhơn','Quy Nhơn','230 Phan Bội Châu','Approved','2026-12-04 05:55:42.420730',NULL),(3,'Võ Trọng Tín','votrongtin87@gmail.com','btc','Paintball 2026',NULL,'2026-12-04 00:00:00.000000','2026-12-18 00:00:00.000000',6,2,3,1,0,'Quy Nhơn','Quy Nhơn','230 Phan Bội Châu','Approved','2026-12-04 06:41:10.887063',NULL);
/*!40000 ALTER TABLE `tournamentrequests` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `tournaments`
--

DROP TABLE IF EXISTS `tournaments`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `tournaments` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `Name` varchar(150) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Description` text COLLATE utf8mb4_unicode_ci,
  `RegistrationStart` datetime(6) NOT NULL,
  `RegistrationEnd` datetime(6) NOT NULL,
  `MaxTeams` int NOT NULL,
  `GroupCount` int NOT NULL,
  `Format` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'RoundRobin',
  `Status` varchar(30) COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Preparing',
  `OrganizerEmail` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci,
  `OrganizerUserId` bigint DEFAULT NULL,
  `RefereeUserId` bigint DEFAULT NULL,
  PRIMARY KEY (`Id`),
  CONSTRAINT `CK_Tournaments_Dates` CHECK ((`RegistrationEnd` > `RegistrationStart`)),
  CONSTRAINT `CK_Tournaments_Groups` CHECK ((`GroupCount` > 0)),
  CONSTRAINT `CK_Tournaments_MaxTeams` CHECK ((`MaxTeams` > 0)),
  CONSTRAINT `CK_Tournaments_Status` CHECK ((`Status` in (_utf8mb4'Preparing',_utf8mb4'RegistrationOpen',_utf8mb4'TeamsLocked',_utf8mb4'GroupsDrawn',_utf8mb4'SchedulePublished',_utf8mb4'Finished')))
) ENGINE=InnoDB AUTO_INCREMENT=13 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tournaments`
--

LOCK TABLES `tournaments` WRITE;
/*!40000 ALTER TABLE `tournaments` DISABLE KEYS */;
INSERT INTO `tournaments` VALUES (12,'Paintball 2026',NULL,'2026-12-04 00:00:00.000000','2026-12-18 00:00:00.000000',6,2,'RoundRobin','RegistrationOpen','votrongtin87@gmail.com',28,29);
/*!40000 ALTER TABLE `tournaments` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `users` (
  `Id` bigint NOT NULL AUTO_INCREMENT,
  `FullName` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `LoginId` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `PasswordHash` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Role` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Status` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Active',
  `Email` varchar(200) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `CreatedAt` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `FailedLoginCount` int NOT NULL DEFAULT '0',
  `LastLoginAt` datetime(6) DEFAULT NULL,
  `LockedUntil` datetime(6) DEFAULT NULL,
  `PhoneNumber` varchar(20) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `TournamentId` bigint DEFAULT NULL,
  `MustChangePassword` tinyint(1) NOT NULL DEFAULT '0',
  PRIMARY KEY (`Id`),
  UNIQUE KEY `UQ_Users_LoginId` (`LoginId`),
  KEY `IX_Users_TournamentId` (`TournamentId`),
  CONSTRAINT `FK_Users_Tournaments_TournamentId` FOREIGN KEY (`TournamentId`) REFERENCES `tournaments` (`Id`),
  CONSTRAINT `CK_Users_Role` CHECK ((`Role` in (_utf8mb4'Admin',_utf8mb4'Organizer',_utf8mb4'Captain',_utf8mb4'Referee'))),
  CONSTRAINT `CK_Users_Status` CHECK ((`Status` in (_utf8mb4'Active',_utf8mb4'Locked')))
) ENGINE=InnoDB AUTO_INCREMENT=195 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `users`
--

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES (7,'Đặng Văn Lực','trongtai1','AQAAAAEAAYagAAAAEDn2M+vquVh+ohkV7U+wniB34Fab0YLl5hbDa9SLVP/gqcvdE91G7cGzQWRek73HwA==','Referee','Active',NULL,'2026-11-21 23:28:50.099590',0,NULL,NULL,NULL,NULL,0),(8,'Bùi Thanh Mai','trongtai2','AQAAAAEAAYagAAAAEByBT0IQFc9BXsEh2i6X6V3gbWDnNozawQTE5G0iMp+7hWHtb8cRMe7dgdOcXtEcBA==','Referee','Active',NULL,'2026-11-21 23:28:50.099590',0,NULL,NULL,NULL,NULL,0),(15,'Quản trị viên','admin','AQAAAAIAAYagAAAAEKjcESm/rVt1dQEpMFG3/c0TxzkFmML8X3MOriHE9TQ9DhKFJGt8eZAbJFW+r/RAoQ==','Admin','Active','admin@paintball.vn','2026-11-21 16:53:24.099699',0,'2026-12-19 12:16:16.036265',NULL,NULL,NULL,0),(17,'Trọng tài','referee','AQAAAAIAAYagAAAAEA7zr6cWdBHbyNoDvFVOTdKlvZGvqXLmibcXjRbKdjEdb9K/jHZ2mXoGNQOuemsShA==','Referee','Active',NULL,'2026-11-22 10:35:12.260549',0,'2026-12-09 10:52:33.365919',NULL,NULL,NULL,0),(18,'105-275-Võ Trọng Tín','votrongtin','AQAAAAIAAYagAAAAEBuhhDG4v03x5npG+7K0GH1/53L34H8WPQ4f1WFkvVDh/JEB+qhdk9qCEACTfpqR/g==','Captain','Active','votrongtin87@gmail.com','2026-11-30 05:31:34.260147',0,'2026-12-04 06:45:10.561447',NULL,'+84399894235',NULL,0),(19,'Nguyễn Văn B','vanb','AQAAAAIAAYagAAAAEDBprHLhxkwATYI7YBmHDRM7ekx3oHtWgcJXd/f/XMp6AIsLvz0vT5FJwTzv1UdQ4Q==','Captain','Active','vanb@gmail.com','2026-11-30 06:00:55.985590',0,'2026-12-09 10:41:08.322239',NULL,'0921391273',NULL,0),(20,'Nguyễn Văn 1','van1','AQAAAAIAAYagAAAAEOIuqeYeDuMH24Ec9z4fmwNDOtG7Oufqw0qR/9HQkq4aSYkmHZeDucXuW+Xe5zSiWw==','Captain','Active','dfgjkndfgjn@gmail.com','2026-11-30 10:59:05.036195',0,'2026-12-04 06:44:52.947009',NULL,'9812347324786',NULL,0),(21,'Nguyễn Văn 2','van2','AQAAAAIAAYagAAAAEIw4xAQogN0rOhQLbz5EtZvB6y4utISE1c+6sL8LHRqo1yWv/SUFMUnBq218L8jISg==','Captain','Active','dbjndfghbjbnhdfg@gmail.com','2026-11-30 11:00:26.317658',0,'2026-12-04 06:45:03.069223',NULL,'348767345',NULL,0),(26,'Le Thi A','thia','AQAAAAIAAYagAAAAEAHQDzCmO/AwUO3/nNL1I4sreHkmPpm5G21mdCe6NQKQQwRvDgnwYSsEDUiRW0Vc+Q==','Captain','Active','thia123@gmail.com','2026-12-04 06:00:18.605801',0,'2026-12-04 06:45:44.305110',NULL,'0399894235',NULL,0),(27,'Van Ta A','taa','AQAAAAIAAYagAAAAECpUb+JpmRW1I0IYt8MQohGnuvOR13rarx11CvA85QH67AyfP/B4UYBNBiHquca/Nw==','Captain','Active','taa123@gmail.com','2026-12-04 06:01:54.557663',0,'2026-12-04 06:42:49.749103',NULL,'03495345',NULL,0),(28,'Võ Trọng Tín','btc','AQAAAAIAAYagAAAAEC3BAWd9kcBRx75wFqgjdG/2wle1a1ARHfhiQIjsvsyfWBnzIvqdjdpPbbmTUiz3mw==','Organizer','Active','votrongtin87@gmail.com','2026-12-04 06:41:22.687557',0,'2026-12-11 13:41:07.742701',NULL,NULL,12,0),(29,'Trọng tài - Paintball 2026','ref_c088aab78f82','AQAAAAIAAYagAAAAEFBnpuGXlTxvUs1Fm9O2vnvcccWMjuR2jhvRVu1ONmmNxSIkmYvxIFmXone4jjEMQQ==','Referee','Active','votrongtin87@gmail.com','2026-12-04 06:41:22.747827',0,'2026-12-09 11:03:47.995101',NULL,NULL,12,0),(31,'Captain Test 5330e5','cap_test_5330e5','AQAAAAIAAYagAAAAEF9cuq1Flt1lPBCqWetu23hJ97drscEI2V79vrTNIl/sC7mmX12y1YsxIx6bsIR1jw==','Captain','Active','cap_test_5330e5@test.com','2026-12-12 13:47:31.188863',5,'2026-12-12 13:47:31.628226','2026-12-12 14:02:31.905934','0901234567',NULL,0),(32,'Captain Test 416c04','cap_test_416c04','AQAAAAIAAYagAAAAEK8wXAOO5mSOTR4mvkL+u48e4ZkuWXM8Wcn+p3pPJlkfuPN3n3z0Z9YZkgOO6z1psA==','Captain','Active','cap_test_416c04@test.com','2026-12-12 13:47:57.176052',5,'2026-12-12 13:47:57.606785','2026-12-12 14:02:57.877795','0901234567',NULL,0),(33,'Captain Test 7cb78e','cap_test_7cb78e','AQAAAAIAAYagAAAAEDthe4NAdnRQKw0PeN9JznO9z4CNTn2IUDZFaTqNPpn73OZZo3CmcVqCO90d/quKow==','Captain','Active','cap_test_7cb78e@test.com','2026-12-12 13:48:17.379288',5,'2026-12-12 13:48:17.820865','2026-12-12 14:03:18.085462','0901234567',NULL,0),(34,'Auto Captain dcb4d163','auto_cap_dcb4d163','AQAAAAIAAYagAAAAEJncVRPXh5ddYdagMGDfudXbNfz27AMbT2Oz3jNT+rZePtjA5wo1DFdGY38v58LfFQ==','Captain','Active','auto_cap_dcb4d163@paintball.test','2026-12-13 12:19:14.006220',0,'2026-12-13 12:19:14.301818',NULL,'0901234567',NULL,0),(35,'Auto Captain 1124133a','auto_cap_1124133a','AQAAAAIAAYagAAAAEAda3Mfd6qq+ixjg+HErPsBUloVgLxjBGOmHwalDbiEwxeuEXqVhvmD4r1q1LhP15w==','Captain','Active','auto_cap_1124133a@paintball.test','2026-12-13 12:19:14.482445',0,'2026-12-13 12:19:14.589268',NULL,'0901234567',NULL,0),(36,'Auto Captain 9b415ddd','auto_cap_9b415ddd','AQAAAAIAAYagAAAAEK13Nx5/1lRqKpktrF8cxl+W3cwVqxfDjJRZ2cRdtBzeMxwBDtitEc2awRO0QSYLQw==','Captain','Active','auto_cap_9b415ddd@paintball.test','2026-12-13 12:19:15.179883',0,NULL,NULL,'0901234567',NULL,0),(37,'Auto Captain ce83d2d6','auto_cap_ce83d2d6','AQAAAAIAAYagAAAAEMnCAiziKRpaStW6r2OvtMIlrcdIQigKiWfVxM5DKlZRq0eAVKns1MJnxWfIkLtd1A==','Captain','Active','auto_cap_ce83d2d6@paintball.test','2026-12-13 12:19:15.244635',1,'2026-12-13 12:19:15.506530',NULL,'0901234567',NULL,0),(38,'Auto Captain 62c03dc1','auto_cap_62c03dc1','AQAAAAIAAYagAAAAEFNRZmn+BMaNWqE1cMz6NkDHHK30lQ62kv1g8DikemfOamA0iPiIdbcE3Q01MnPDXQ==','Captain','Active','auto_cap_62c03dc1@paintball.test','2026-12-13 12:19:15.640567',0,'2026-12-13 12:19:15.745342',NULL,'0901234567',NULL,0),(39,'Auto Captain 3f15dffa','auto_cap_3f15dffa','AQAAAAIAAYagAAAAEPiJ8AVu5PGhUHVgYXoDsY50QlboyywSrxS+gNZtSapuPgcosXFIpDf4MlHEj666kw==','Captain','Active','auto_cap_3f15dffa@paintball.test','2026-12-13 12:19:15.947559',5,NULL,'2026-12-13 12:34:16.336682','0901234567',NULL,0),(40,'Auto Captain 84df500f','auto_cap_84df500f','AQAAAAIAAYagAAAAEO5ZmKvzeT3x6P0RJZVIjDaXC+RsKdXz3dqvBdiyfA0aDUuDy9jN6GbQV2DlErl/Xg==','Captain','Active','auto_cap_84df500f@paintball.test','2026-12-13 12:20:51.497726',0,'2026-12-13 12:20:51.700969',NULL,'0901234567',NULL,0),(41,'Auto Captain 5acf0c5b','auto_cap_5acf0c5b','AQAAAAIAAYagAAAAEFRs6/4aJlscBIMqTHVmTt+qgCCeZ5TbGybWk4QQiFvY3r5QEA+CcFIk8gHebHdw3g==','Captain','Active','auto_cap_5acf0c5b@paintball.test','2026-12-13 12:20:51.846677',0,'2026-12-13 12:20:51.931098',NULL,'0901234567',NULL,0),(42,'Auto Captain 0f94d6a9','auto_cap_0f94d6a9','AQAAAAIAAYagAAAAED+MymCR7bDyQH7JvMqm6kzZlE+lRgOWnWp7i5U2YPHMZK/qi95OysGPPprkw3979w==','Captain','Active','auto_cap_0f94d6a9@paintball.test','2026-12-13 12:20:52.417438',0,NULL,NULL,'0901234567',NULL,0),(43,'Auto Captain 10497cde','auto_cap_10497cde','AQAAAAIAAYagAAAAECKMATTE90tCy+JOZEgdUK0HGu9pff5iKfBjZB+K9X0gFKx/9rrdXe0aR2H2WJrbQw==','Captain','Active','auto_cap_10497cde@paintball.test','2026-12-13 12:20:52.475659',1,'2026-12-13 12:20:52.652787',NULL,'0901234567',NULL,0),(44,'Auto Captain 43016f85','auto_cap_43016f85','AQAAAAIAAYagAAAAECVKacTAafRPln/mF6O+0lFpf8R9NYAEnrcAYpSwqN0+xJMHJ78voS5IUpeKevLMHw==','Captain','Active','auto_cap_43016f85@paintball.test','2026-12-13 12:20:52.760963',0,'2026-12-13 12:20:52.845119',NULL,'0901234567',NULL,0),(45,'Auto Captain 5c5604d0','auto_cap_5c5604d0','AQAAAAIAAYagAAAAEE/tQHNmuez1ZjCbtiLh4axzObMT/AWxHJsQ9++acr9nrzoDbnlfn9Vnt8omtqdXQw==','Captain','Active','auto_cap_5c5604d0@paintball.test','2026-12-13 12:20:53.007070',5,NULL,'2026-12-13 12:35:53.278306','0901234567',NULL,0),(46,'Auto Captain 2fbc660c','auto_cap_2fbc660c','AQAAAAIAAYagAAAAEBQefKbZWdLKV9U4PDI6YKXJxQgLxWLj65Vk1gk2x9JhUdE76gZ5hSX3+Zvg7KqoJw==','Captain','Active','auto_cap_2fbc660c@paintball.test','2026-12-13 12:23:39.511641',0,'2026-12-13 12:23:39.638668',NULL,'0901234567',NULL,0),(47,'Auto Captain a5e13ffd','auto_cap_a5e13ffd','AQAAAAIAAYagAAAAEGZnc2cH6WjJMbN/TpbVM5yWOL/Ftl8X3cchJhSKsRR8e8Gtq1VNYqj05e1eb69f8Q==','Captain','Active','auto_cap_a5e13ffd@paintball.test','2026-12-13 12:23:39.751646',0,'2026-12-13 12:23:39.862650',NULL,'0901234567',NULL,0),(48,'Auto Captain c6f40be7','auto_cap_c6f40be7','AQAAAAIAAYagAAAAEDOzMCiXkv8ljoADOkf2Y4Z/kc1GeKZ5L9Ys7zRYAJAugXqPX5K//yKJB1BQNSRb9Q==','Captain','Active','auto_cap_c6f40be7@paintball.test','2026-12-13 12:23:39.926574',0,'2026-12-13 12:23:40.055179',NULL,'0901234567',NULL,0),(49,'Auto Captain f416c582','auto_cap_f416c582','AQAAAAIAAYagAAAAEHsBdhvAkZ60RIcuWn+mLp+MZfYXiPs2H1I+aTZ8qzTB8aYDu1lMEbjQFRyKHLU4Dw==','Captain','Active','auto_cap_f416c582@paintball.test','2026-12-13 12:23:40.132512',0,'2026-12-13 12:23:40.288183',NULL,'0901234567',NULL,0),(50,'Auto Captain 4dc64e88','auto_cap_4dc64e88','AQAAAAIAAYagAAAAEK3ucALufcEVqXWgMUl75nK1O0m2+Cg70WcFIEAmUYiqtxSgQkHOrsdPrQQF20gQXg==','Captain','Active','auto_cap_4dc64e88@paintball.test','2026-12-13 12:23:40.405231',0,'2026-12-13 12:23:40.592628',NULL,'0901234567',NULL,0),(51,'Auto Captain dd9c772d','auto_cap_dd9c772d','AQAAAAIAAYagAAAAEDoeXZ3XY65jUnmBPyM5xW6ZJVgOmDp4KY5Y8aYnyYMft2U9E7pH7ex/DXiEGsbrRg==','Captain','Active','auto_cap_dd9c772d@paintball.test','2026-12-13 12:23:41.026579',1,'2026-12-13 12:23:41.178385',NULL,'0901234567',NULL,0),(52,'Auto Captain eb1874a8','auto_cap_eb1874a8','AQAAAAIAAYagAAAAEEYIzj7wGlVLbnlpqz5LK0NkElEbqKcM0jI6RI6RrAFkcguZLfe4pq6sEPs7E3Rjeg==','Captain','Active','auto_cap_eb1874a8@paintball.test','2026-12-13 12:23:41.268293',0,'2026-12-13 12:23:41.407038',NULL,'0901234567',NULL,0),(53,'Auto Captain 575a28d0','auto_cap_575a28d0','AQAAAAIAAYagAAAAEO4TjBhAO1BC2vWSshib7Gtf17bAKdHpTUqe7EpJ44OcLZTnwwQ+XY7bcQeeWL+qGg==','Captain','Active','auto_cap_575a28d0@paintball.test','2026-12-13 12:23:41.421288',0,'2026-12-13 12:23:41.536631',NULL,'0901234567',NULL,0),(54,'Auto Captain aab1a4f9','auto_cap_aab1a4f9','AQAAAAIAAYagAAAAEJNAEXPQHDLFEQZj/kvccq1HTSozGOuoi6TPKz9mJI7x0EfXEIry6u1TF79uB18Atw==','Captain','Active','auto_cap_aab1a4f9@paintball.test','2026-12-13 12:23:41.744465',5,NULL,'2026-12-13 12:38:42.122378','0901234567',NULL,0),(55,'Auto Captain 6bfccbca','auto_cap_6bfccbca','AQAAAAIAAYagAAAAEJvnqRjOKpKtymAMn7QSANt8OtupR5/mmdSIXZtQE+1lek2hPAELekv+uQOH/OqXPQ==','Captain','Active','auto_cap_6bfccbca@paintball.test','2026-12-13 12:23:42.144874',0,'2026-12-13 12:23:42.278167',NULL,'0901234567',NULL,0),(56,'Auto Captain 7e7c82f8','auto_cap_7e7c82f8','AQAAAAIAAYagAAAAEDoVwbueE0VE9aKvzjumHysernJdeGHirqo8S0RTTYMRiaPeJ5qw1zg1CWtN4MYH3g==','Captain','Active','auto_cap_7e7c82f8@paintball.test','2026-12-13 12:23:42.328180',0,'2026-12-13 12:23:42.662991',NULL,'0901234567',NULL,0),(57,'Auto Captain e36b68ed','auto_cap_e36b68ed','AQAAAAIAAYagAAAAEFu+fMws2s9p3XhB98a22Nj5ETw6I6w8VAkd5etXbuwSA+NJH8MdIDAf6RuIgzf/MQ==','Captain','Active','auto_cap_e36b68ed@paintball.test','2026-12-13 12:23:42.677190',0,'2026-12-13 12:23:42.836796',NULL,'0901234567',NULL,0),(58,'Auto Captain 16834177','auto_cap_16834177','AQAAAAIAAYagAAAAEA6lIyxlQS++EyV95tkVwh1ropmMf7+GIQz8DWYaOu7wUlaSjGBQw9BEr0UQE2sG7A==','Captain','Active','auto_cap_16834177@paintball.test','2026-12-13 12:23:42.869002',0,NULL,NULL,'0901234567',NULL,0),(59,'Auto Captain 612554f4','auto_cap_612554f4','AQAAAAIAAYagAAAAEBPmxGii3c1IWDzOWUi2/YygpHJY53cg7H7hDFY46/JpNIkc8jgwZnMaR7S0crg9yg==','Captain','Active','auto_cap_612554f4@paintball.test','2026-12-13 12:23:42.958436',0,'2026-12-13 12:23:43.104064',NULL,'0901234567',NULL,0),(60,'Auto Captain c5f9bebf','auto_cap_c5f9bebf','AQAAAAIAAYagAAAAEJ0wkYaXrAGEx2/fQXqLBKXTFg5WLRUTPsE6VakSdy2sJMttlmozJ9YasPd2zkoYuA==','Captain','Active','auto_cap_c5f9bebf@paintball.test','2026-12-13 12:23:43.120258',0,NULL,NULL,'0901234567',NULL,0),(61,'Auto Captain 9961fa5b','auto_cap_9961fa5b','AQAAAAIAAYagAAAAEACUo7I98TCycZViUa27Ut3ytZgigyQkIu/Pd5oltDFMMJTX1SHW1m3VLhtSS4QvzA==','Captain','Active','auto_cap_9961fa5b@paintball.test','2026-12-13 12:27:52.149259',0,'2026-12-13 12:27:52.262792',NULL,'0901234567',NULL,0),(62,'Auto Captain a6c7f083','auto_cap_a6c7f083','AQAAAAIAAYagAAAAEDm7BNzSl32M0WsYJ6BUYo6WuhEgWdJDNtQeJDivsTNGs+YPNVMtAt37NA5zfl7tyg==','Captain','Active','auto_cap_a6c7f083@paintball.test','2026-12-13 12:27:52.369335',0,'2026-12-13 12:27:52.451257',NULL,'0901234567',NULL,0),(63,'Auto Captain fe5643ab','auto_cap_fe5643ab','AQAAAAIAAYagAAAAEDxnUBrHLj+zNZzJJxAAgPzimYQdIgameFkSjslCS4eqRf3TaNdH+X+TDhomwCrNtw==','Captain','Active','auto_cap_fe5643ab@paintball.test','2026-12-13 12:27:52.506190',0,'2026-12-13 12:27:52.593887',NULL,'0901234567',NULL,0),(64,'Auto Captain 92a8160f','auto_cap_92a8160f','AQAAAAIAAYagAAAAEIkcCMkXNB0XdoDxKO/nyZd+wUglCV+XrmIxPFp82Ke8EfdjLbugvVbId8FehT168A==','Captain','Active','auto_cap_92a8160f@paintball.test','2026-12-13 12:27:52.624105',0,'2026-12-13 12:27:52.707259',NULL,'0901234567',NULL,0),(65,'Auto Captain 64b53fd3','auto_cap_64b53fd3','AQAAAAIAAYagAAAAEOs5k2FxohfaKc50IyYSVbCVYQM1YdzWMwkZgBFO+psEPfe1vweOj+AzWWX6TYvR2w==','Captain','Active','auto_cap_64b53fd3@paintball.test','2026-12-13 12:27:52.778311',0,'2026-12-13 12:27:52.860441',NULL,'0901234567',NULL,0),(66,'Auto Captain bf43b3e8','auto_cap_bf43b3e8','AQAAAAIAAYagAAAAELHF3s6OF5swPZ0UdwTteLLQS9MDbSNVrFjW0zOvSMkWUUrrdRVhHMIQDPyh7Ewktw==','Captain','Active','auto_cap_bf43b3e8@paintball.test','2026-12-13 12:27:53.097993',1,'2026-12-13 12:27:53.181804',NULL,'0901234567',NULL,0),(67,'Auto Captain f8cff40b','auto_cap_f8cff40b','AQAAAAIAAYagAAAAEJT40egixXF+nD63lEpmTBWZyMMwsg+4lfIbvYStxEfZQsiMgwfXUedeejSURLKJHQ==','Captain','Active','auto_cap_f8cff40b@paintball.test','2026-12-13 12:27:53.242409',0,'2026-12-13 12:27:53.332427',NULL,'0901234567',NULL,0),(68,'Auto Captain 10e5589f','auto_cap_10e5589f','AQAAAAIAAYagAAAAEChmqHBt5zo4d4h2Yp0JCUK9tR30KSZ13sRxZVXbxuro0A7ARTMfcAkGplnGkN+woQ==','Captain','Active','auto_cap_10e5589f@paintball.test','2026-12-13 12:27:53.343168',0,'2026-12-13 12:27:53.433704',NULL,'0901234567',NULL,0),(69,'Auto Captain 6f338408','auto_cap_6f338408','AQAAAAIAAYagAAAAEClZ88WbdzQxkva7ICfBJLeco11GvLwCgefeab3dkhr90o2Uw4UgcYKOZCY84O9rYQ==','Captain','Active','auto_cap_6f338408@paintball.test','2026-12-13 12:27:53.578193',5,NULL,'2026-12-13 12:42:53.860035','0901234567',NULL,0),(70,'Auto Captain 36c4a089','auto_cap_36c4a089','AQAAAAIAAYagAAAAEJJ5NO45V0hTVDx4kVACb0ULeaOYVALuSyalgrxhogzBHv/Z41q/e1CFaE7orGBwMQ==','Captain','Active','auto_cap_36c4a089@paintball.test','2026-12-13 12:27:53.877663',0,'2026-12-13 12:27:53.963611',NULL,'0901234567',NULL,0),(71,'Auto Captain eb0fb33a','auto_cap_eb0fb33a','AQAAAAIAAYagAAAAEM40msPbCvggxW48aGpTbH8kWXk7m05+NITU1vq68sdavVa+JWI9ai78Ft/g+Y9TLA==','Captain','Active','auto_cap_eb0fb33a@paintball.test','2026-12-13 12:27:53.988203',0,'2026-12-13 12:27:54.175688',NULL,'0901234567',NULL,0),(72,'Auto Captain 090dedbd','auto_cap_090dedbd','AQAAAAIAAYagAAAAEETM9V9gwvkWCKzN2+XGDRqGWZDDyNIrsgGzyNAk8e+crQ0zoLg0PvR2sM9MCJsVBw==','Captain','Active','auto_cap_090dedbd@paintball.test','2026-12-13 12:27:54.186943',0,'2026-12-13 12:27:54.277356',NULL,'0901234567',NULL,0),(73,'Auto Captain 4c0b3f0f','auto_cap_4c0b3f0f','AQAAAAIAAYagAAAAENHKUvSD+UjO0mA9+PGDvJ8k6z/4lFzO9rSN8FMGuMnvIfj9xJiylUqLbZ/UmNYNbg==','Captain','Active','auto_cap_4c0b3f0f@paintball.test','2026-12-13 12:27:54.300404',0,NULL,NULL,'0901234567',NULL,0),(74,'Auto Captain 510cad3d','auto_cap_510cad3d','AQAAAAIAAYagAAAAEGGvtDAk0klZQhFv702tOC2W7Be+bxDgGfpJVqawFts3+RwjkFJjOfZBDAYQNYHkLg==','Captain','Active','auto_cap_510cad3d@paintball.test','2026-12-13 12:27:54.358625',0,'2026-12-13 12:27:54.441923',NULL,'0901234567',NULL,0),(75,'Auto Captain 8198954c','auto_cap_8198954c','AQAAAAIAAYagAAAAEOdKkZfriP0KivzinbdxSEHqAP+UxZmvQfXRINikwtPAIwyVNcdAw6JUZfcHGalIkA==','Captain','Active','auto_cap_8198954c@paintball.test','2026-12-13 12:27:54.452635',0,NULL,NULL,'0901234567',NULL,0),(76,'Auto Captain 4c61b3a7','auto_cap_4c61b3a7','AQAAAAIAAYagAAAAEKsrertm/G+iTLhLFc47F3Elof7nXhR7bVaFA9LYTcLMWKbBWLiWW4vuxGQakVVurw==','Captain','Active','auto_cap_4c61b3a7@paintball.test','2026-12-13 12:31:56.664156',0,'2026-12-13 12:31:56.780278',NULL,'0901234567',NULL,0),(77,'Auto Captain e926cbf8','auto_cap_e926cbf8','AQAAAAIAAYagAAAAEN4NmEQ0pkqzgY5tnYXUVNbvXaeFXzBtBV/TJQefM2f9WDYWwgcrq9Jw4kyBsuRTaw==','Captain','Active','auto_cap_e926cbf8@paintball.test','2026-12-13 12:31:56.907647',0,'2026-12-13 12:31:56.993813',NULL,'0901234567',NULL,0),(78,'Auto Captain f5078590','auto_cap_f5078590','AQAAAAIAAYagAAAAEH2o0C2FOMb96jJy10hCX3rYCjT2nnJCdQYa0qovv8WPNu+KM+CzM2ojYkhcPonD3w==','Captain','Active','auto_cap_f5078590@paintball.test','2026-12-13 12:31:57.059873',0,'2026-12-13 12:31:57.147547',NULL,'0901234567',NULL,0),(79,'Auto Captain 59d4edfd','auto_cap_59d4edfd','AQAAAAIAAYagAAAAECDrAKl1gyKSwijF/dF++HqLnoJ8EdSaeo2NJ/Sq0HIuXDommCF6WYWsEO4KbH6+aw==','Captain','Active','auto_cap_59d4edfd@paintball.test','2026-12-13 12:31:57.185826',0,'2026-12-13 12:31:57.274186',NULL,'0901234567',NULL,0),(80,'Auto Captain 4c2c629b','auto_cap_4c2c629b','AQAAAAIAAYagAAAAEMuGzmjQbuyULqZwB9muyJAx/MCEg99aKOqwP11BvMZY5UpzTg+Bn0L1cVcfB1zy7Q==','Captain','Active','auto_cap_4c2c629b@paintball.test','2026-12-13 12:31:57.354955',0,'2026-12-13 12:31:57.441986',NULL,'0901234567',NULL,0),(81,'Auto Captain 34622836','auto_cap_34622836','AQAAAAIAAYagAAAAENeQjrmPRILA5E2PfZzRVxCd8wAksqEwLr+UzQsJ/6jUHOEGfmT0cJK+Uz99Zqrq/Q==','Captain','Active','auto_cap_34622836@paintball.test','2026-12-13 12:31:57.715384',1,'2026-12-13 12:31:57.801436',NULL,'0901234567',NULL,0),(82,'Auto Captain 7f2e8713','auto_cap_7f2e8713','AQAAAAIAAYagAAAAENoxRHtqo5u8m+C5lubePvzVIJIAvoIVL32voi5PuMXJAiU6dZb3B2r0hAykA20VEA==','Captain','Active','auto_cap_7f2e8713@paintball.test','2026-12-13 12:31:57.860697',0,'2026-12-13 12:31:57.949760',NULL,'0901234567',NULL,0),(83,'Auto Captain b2d520e3','auto_cap_b2d520e3','AQAAAAIAAYagAAAAEHox5HZvGdVSpbs5jOt8QWhi3yFVkcdmr02HVJv/rBL025wXpTSP1wJnF8WUdrchqQ==','Captain','Active','auto_cap_b2d520e3@paintball.test','2026-12-13 12:31:57.965550',0,'2026-12-13 12:31:58.057658',NULL,'0901234567',NULL,0),(84,'Auto Captain 1faf7040','auto_cap_1faf7040','AQAAAAIAAYagAAAAEEAuOUPODyeUErizfXBgyNtLZ2gtMod3e40ttp/OGdmzzTBz4eWVlvYSrCeIRtukOw==','Captain','Active','auto_cap_1faf7040@paintball.test','2026-12-13 12:31:58.207265',5,NULL,'2026-12-13 12:46:58.475538','0901234567',NULL,0),(85,'Auto Captain 9fc7487a','auto_cap_9fc7487a','AQAAAAIAAYagAAAAENVd62KkOSaE0p0YZ8S+XSS6o/QSjHNM5BfZLi3QCGl0v7hbEXsmukQL1zMJJa8vrQ==','Captain','Active','auto_cap_9fc7487a@paintball.test','2026-12-13 12:31:58.491706',0,'2026-12-13 12:31:58.580768',NULL,'0901234567',NULL,0),(86,'Auto Captain 17a99c02','auto_cap_17a99c02','AQAAAAIAAYagAAAAEJ0B6J2k4lryOJvHYHIGkRmTXOg7PAwdDoq+FPMDPIYCHIczJ/OUW069zTbxsEPcpw==','Captain','Active','auto_cap_17a99c02@paintball.test','2026-12-13 12:31:58.605520',0,'2026-12-13 12:31:58.784664',NULL,'0901234567',NULL,0),(87,'Auto Captain 071396f1','auto_cap_071396f1','AQAAAAIAAYagAAAAEFqIJ0Ol6eEVSR5Ru4eRN5YCMI9Fj3oK6XZ7wxSi5CaPEYQ7nODgjMrwBfZEn79gyw==','Captain','Active','auto_cap_071396f1@paintball.test','2026-12-13 12:31:58.797066',0,'2026-12-13 12:31:58.880845',NULL,'0901234567',NULL,0),(88,'Auto Captain fb92d2bb','auto_cap_fb92d2bb','AQAAAAIAAYagAAAAEI81ixz32d8vj5nQyW78KTEjPUKTYy5Fy3YUzkbpmUYtyyZjuGPtH5OOFlFJYZ4lwg==','Captain','Active','auto_cap_fb92d2bb@paintball.test','2026-12-13 12:31:58.903414',0,NULL,NULL,'0901234567',NULL,0),(89,'Auto Captain 8977f37b','auto_cap_8977f37b','AQAAAAIAAYagAAAAEEfHa1jv+j/26ucKy4KzWcGa2+5cKI+xF9ulyeLJCmvnl4BEJG1Cs+Rq/KqGAm3f1A==','Captain','Active','auto_cap_8977f37b@paintball.test','2026-12-13 12:31:58.958353',0,'2026-12-13 12:31:59.042681',NULL,'0901234567',NULL,0),(90,'Auto Captain 39cd0331','auto_cap_39cd0331','AQAAAAIAAYagAAAAEAxxZub4rpDEKY/YKlwu92F0rUZKbj+E2jG2xwx+zSJXwpxeu0+xCUB6CXiEA/S/Xw==','Captain','Active','auto_cap_39cd0331@paintball.test','2026-12-13 12:31:59.053589',0,NULL,NULL,'0901234567',NULL,0),(91,'Auto Captain dbe0cb8b','auto_cap_dbe0cb8b','AQAAAAIAAYagAAAAEFKB2BvxrTol3PQhBC0ZPLuZeoFYgyqnyMH0gXR3/6SMg2tse+OYXEGpZgSAIUAQdQ==','Captain','Active','auto_cap_dbe0cb8b@paintball.test','2026-12-13 12:36:38.140878',0,'2026-12-13 12:36:38.253683',NULL,'0901234567',NULL,0),(92,'Auto Captain e77868fd','auto_cap_e77868fd','AQAAAAIAAYagAAAAEIOWfIrgBqoV0u/LUK760RRFf/2iPdraj7XUcv6MahIw/8/38dAv9xFXp2F+jyZDCw==','Captain','Active','auto_cap_e77868fd@paintball.test','2026-12-13 12:36:38.363898',0,'2026-12-13 12:36:38.446124',NULL,'0901234567',NULL,0),(93,'Auto Captain a6ec3a32','auto_cap_a6ec3a32','AQAAAAIAAYagAAAAEPFhVwXgxHFrwFPAzHngoBiEENjMTR7Us9hfbjltVsHl5yBnQg2M3vx+akyaJhzAIg==','Captain','Active','auto_cap_a6ec3a32@paintball.test','2026-12-13 12:36:38.504262',0,'2026-12-13 12:36:38.587861',NULL,'0901234567',NULL,0),(94,'Auto Captain 67e4af55','auto_cap_67e4af55','AQAAAAIAAYagAAAAEPR9ySt08yH2QtMRcCgvFZPIDuF4T1RfEL+57pzUxZJYilCmfXXmITCgdhCgHARlmw==','Captain','Active','auto_cap_67e4af55@paintball.test','2026-12-13 12:36:38.620284',0,'2026-12-13 12:36:38.702311',NULL,'0901234567',NULL,0),(95,'Auto Captain 223bb6e2','auto_cap_223bb6e2','AQAAAAIAAYagAAAAENXAi/We8la4Ukmufbso1Q6+ABuxfL/TIIdOAYU6uY25jVPKOo30NgB8zeOCaIXlug==','Captain','Active','auto_cap_223bb6e2@paintball.test','2026-12-13 12:36:38.774215',0,'2026-12-13 12:36:38.856426',NULL,'0901234567',NULL,0),(96,'Auto Captain 8d25bc00','auto_cap_8d25bc00','AQAAAAIAAYagAAAAEIWqdFQPPPCn4dKOcCUgX+99RjwM9YI1t3p7SvJsns9Yfob03xcyFYaUseUBTUfMEA==','Captain','Active','auto_cap_8d25bc00@paintball.test','2026-12-13 12:36:39.101283',1,'2026-12-13 12:36:39.185477',NULL,'0901234567',NULL,0),(97,'Auto Captain cf6bf49a','auto_cap_cf6bf49a','AQAAAAIAAYagAAAAEEx9R6enw/SSRC2yoCjIBo5KvXGr7a661WY8iofpUQs2WjzI+/QeF+6HJMxP4LYqhg==','Captain','Active','auto_cap_cf6bf49a@paintball.test','2026-12-13 12:36:39.256858',0,'2026-12-13 12:36:39.345284',NULL,'0901234567',NULL,0),(98,'Auto Captain 4bfc5d91','auto_cap_4bfc5d91','AQAAAAIAAYagAAAAEASy3jWCWjkkldAyYxFmxS/yJZrsMiQzn0JiIDE/9MXuvBkXlpxsVsUtL/RBKsnX5Q==','Captain','Active','auto_cap_4bfc5d91@paintball.test','2026-12-13 12:36:39.356751',0,'2026-12-13 12:36:39.443660',NULL,'0901234567',NULL,0),(99,'Auto Captain c9c90008','auto_cap_c9c90008','AQAAAAIAAYagAAAAEAgyrsQ4TWUsFUoH+hOttf327HTm8qrTNloH2B3z8tNFtLs6P6WoUu6/lI99gXN4Ow==','Captain','Active','auto_cap_c9c90008@paintball.test','2026-12-13 12:36:39.599861',5,NULL,'2026-12-13 12:51:39.907540','0901234567',NULL,0),(100,'Auto Captain 1af0b83d','auto_cap_1af0b83d','AQAAAAIAAYagAAAAELY1A1tNHmh2cENXCnSTloN8c5MqX7BU5OhV8X4rdTRiQIaAFZPopZ4OucqjjO/lDQ==','Captain','Active','auto_cap_1af0b83d@paintball.test','2026-12-13 12:36:39.928604',0,'2026-12-13 12:36:40.014581',NULL,'0901234567',NULL,0),(101,'Auto Captain e36a8e86','auto_cap_e36a8e86','AQAAAAIAAYagAAAAEF8b489V8CoruKdUvSeC2lKyvCaLlY4Z5MSFORDFG9zBA1IkbseCUY3kKAidyRElgw==','Captain','Active','auto_cap_e36a8e86@paintball.test','2026-12-13 12:36:40.040891',0,'2026-12-13 12:36:40.224365',NULL,'0901234567',NULL,0),(102,'Auto Captain 6a448e01','auto_cap_6a448e01','AQAAAAIAAYagAAAAEMicUIDu2JpRnUFupHmifILXAa+Npo39Wdi6jT7bHKFA7cT+fyhDHPWOYkDsqj4QEA==','Captain','Active','auto_cap_6a448e01@paintball.test','2026-12-13 12:36:40.235145',0,'2026-12-13 12:36:40.324333',NULL,'0901234567',NULL,0),(103,'Auto Captain 321644cb','auto_cap_321644cb','AQAAAAIAAYagAAAAEFGIGuMP4jAnBjiU4+wAznLLgFoPQbywt8QVrO0z8ODZMdiQpKyRanGDA8a1ub7zZQ==','Captain','Active','auto_cap_321644cb@paintball.test','2026-12-13 12:36:40.349243',0,NULL,NULL,'0901234567',NULL,0),(104,'Auto Captain 3cfe03a2','auto_cap_3cfe03a2','AQAAAAIAAYagAAAAEMIaMQ31ea+FDkMX9xmKyEIvAIvBO4gxpL5TEARwZPKEwvUI/SBwuWmBQ2iiksLZzQ==','Captain','Active','auto_cap_3cfe03a2@paintball.test','2026-12-13 12:36:40.406909',0,'2026-12-13 12:36:40.490574',NULL,'0901234567',NULL,0),(105,'Auto Captain 6a0ced0d','auto_cap_6a0ced0d','AQAAAAIAAYagAAAAEBzM0Luhilyszn+MgG7z4fNLudPw0xenudKMt2DZAiJiulB9mVn6+z39QDtRxyIj2g==','Captain','Active','auto_cap_6a0ced0d@paintball.test','2026-12-13 12:36:40.500928',0,NULL,NULL,'0901234567',NULL,0),(106,'Auto Captain a15db8b3','auto_cap_a15db8b3','AQAAAAIAAYagAAAAEO24etmYgPhYKxMZU4QoHpdT2vcB2Jzs7a4CgBHHLBP3iCmqyFadSW52kB0as7H+OQ==','Captain','Active','auto_cap_a15db8b3@paintball.test','2026-12-19 03:29:38.226970',0,'2026-12-19 03:29:38.399905',NULL,'0901234567',NULL,0),(107,'Auto Captain efcb0234','auto_cap_efcb0234','AQAAAAIAAYagAAAAEFpxOHcxvbMNZf43so2MGH+MlLrS52JNGhxojSWxwQt21uDwCpe2MiODbR8c3USQ0g==','Captain','Active','auto_cap_efcb0234@paintball.test','2026-12-19 03:29:38.616526',0,'2026-12-19 03:29:38.759368',NULL,'0901234567',NULL,0),(108,'Auto Captain af77c70c','auto_cap_af77c70c','AQAAAAIAAYagAAAAEN6yv8KUJxSW2qWYtoRmIN1x8+EkeAACqdSIbcSPgNrGg54nLb9VzhoaMVGuEFpyAg==','Captain','Active','auto_cap_af77c70c@paintball.test','2026-12-19 03:29:38.924427',0,'2026-12-19 03:29:39.052291',NULL,'0901234567',NULL,0),(109,'Auto Captain 3c2f577e','auto_cap_3c2f577e','AQAAAAIAAYagAAAAEKljwCWaGQc6vVkgDeS08pFC4KmD6DlV/dd3EbULZ8UfOAuftPfnUWcsCR/Ld5McFg==','Captain','Active','auto_cap_3c2f577e@paintball.test','2026-12-19 03:29:39.118059',0,'2026-12-19 03:29:39.244814',NULL,'0901234567',NULL,0),(110,'Auto Captain 98ba502e','auto_cap_98ba502e','AQAAAAIAAYagAAAAEIau2zq7liG5Bf7CrPTo09BamNLMddJMPsciXrR71S5sOeJTbX0f0r1TN/g/gMsP+A==','Captain','Active','auto_cap_98ba502e@paintball.test','2026-12-19 03:29:39.369797',0,'2026-12-19 03:29:39.496435',NULL,'0901234567',NULL,0),(111,'Auto Captain c5e9ec7d','auto_cap_c5e9ec7d','AQAAAAIAAYagAAAAECpFA00OJpm8DGR/dWJ0QjeJz4mAeogHUixwinafVm+TcdIkHhJrbOS/GsFgasn0nA==','Captain','Active','auto_cap_c5e9ec7d@paintball.test','2026-12-19 03:29:39.934876',1,'2026-12-19 03:29:40.040539',NULL,'0901234567',NULL,0),(112,'Auto Captain 34d9c4cd','auto_cap_34d9c4cd','AQAAAAIAAYagAAAAEMGNCApXaaKvSm5QU/gYX53wvPqSg3Iwiv+uPIW9RUBYMjo+qRyfkprQcyRqhJi2Ig==','Captain','Active','auto_cap_34d9c4cd@paintball.test','2026-12-19 03:29:40.125121',0,'2026-12-19 03:29:40.232931',NULL,'0901234567',NULL,0),(113,'Auto Captain 8bfd7b93','auto_cap_8bfd7b93','AQAAAAIAAYagAAAAEBrMDZk4lmu5bKM6nhn7Axi2GwiDFm96kakHhzgNknuD7O6Fau1INAadMw7xpk3B5A==','Captain','Active','auto_cap_8bfd7b93@paintball.test','2026-12-19 03:29:40.249390',0,'2026-12-19 03:29:40.354604',NULL,'0901234567',NULL,0),(114,'Auto Captain 92e09c69','auto_cap_92e09c69','AQAAAAIAAYagAAAAEG2WyYxGCUuX1lNgnlTL0TgSX+tcCFesNQjNtvSbHCW8qs7Ha5Zug8zRTD/Zav0sag==','Captain','Active','auto_cap_92e09c69@paintball.test','2026-12-19 03:29:40.565527',5,NULL,'2026-12-19 03:44:40.931017','0901234567',NULL,0),(115,'Auto Captain 2796db01','auto_cap_2796db01','AQAAAAIAAYagAAAAEPlITCmS2fXMMlSvwSQCMjLnFzuyfm/mG0jWElUGL7obM2G6BB5X9GyYrKSkIU2zmg==','Captain','Active','auto_cap_2796db01@paintball.test','2026-12-19 03:29:40.960839',0,'2026-12-19 03:29:41.078694',NULL,'0901234567',NULL,0),(116,'Auto Captain c2ffe451','auto_cap_c2ffe451','AQAAAAIAAYagAAAAELjVy3NdV/WR8DhXIFUkbJhKODmb3xqdmG4QkP0XNx7QwMurxh0gWoxJ3jjjIQqA2A==','Captain','Active','auto_cap_c2ffe451@paintball.test','2026-12-19 03:29:41.121167',0,'2026-12-19 03:29:41.364712',NULL,'0901234567',NULL,0),(117,'Auto Captain 2326f55a','auto_cap_2326f55a','AQAAAAIAAYagAAAAEFHv28RVPEv/X00SR4e2ftjcp9+Bj8AOSsF8fx7OCFWzZyEgeqqUYt6V0OsOUlbG+w==','Captain','Active','auto_cap_2326f55a@paintball.test','2026-12-19 03:29:41.379151',0,'2026-12-19 03:29:41.493176',NULL,'0901234567',NULL,0),(118,'Auto Captain 63b9301c','auto_cap_63b9301c','AQAAAAIAAYagAAAAEMnidgjN1uyrHU2rzAJ1SDqh2wSGd8XLmE5BHaTmuxHtrqNC8i6ovMbgb3yopnRTfg==','Captain','Active','auto_cap_63b9301c@paintball.test','2026-12-19 03:29:41.531181',0,NULL,NULL,'0901234567',NULL,0),(119,'Auto Captain 5dee5e83','auto_cap_5dee5e83','AQAAAAIAAYagAAAAEAXEAq8aHOyVRN0FrrKCDblro2tWE7hqHXr+GTcdqxCnfnexPd0jA18GCVCs8qHjeA==','Captain','Active','auto_cap_5dee5e83@paintball.test','2026-12-19 03:29:41.602806',0,'2026-12-19 03:29:41.729677',NULL,'0901234567',NULL,0),(120,'Auto Captain 81185362','auto_cap_81185362','AQAAAAIAAYagAAAAEGdSMqHL0tN1YteqI94K3CZF77dSFn41YHATEuc2Ch0Iu2aBE/Q4IrC6HUZUOHV3Ww==','Captain','Active','auto_cap_81185362@paintball.test','2026-12-19 03:29:41.748082',0,NULL,NULL,'0901234567',NULL,0),(121,'Auto Captain c98319c5','auto_cap_c98319c5','AQAAAAIAAYagAAAAEJ0QvCKlqB3zshVQMgLaD1emWOd/rbHKhd0pnQfAuV5ZN0i9DPQvjQHHago2CmyDCA==','Captain','Active','auto_cap_c98319c5@paintball.test','2026-12-19 03:31:18.541243',0,'2026-12-19 03:31:18.710663',NULL,'0901234567',NULL,0),(122,'Auto Captain 15df6eb0','auto_cap_15df6eb0','AQAAAAIAAYagAAAAEP3KfsAxQERv5dUrin3kakaLk5WZZUSNyXO1FEOShQa8A5ekSTU9Dv7lWF3CW9eIQw==','Captain','Active','auto_cap_15df6eb0@paintball.test','2026-12-19 03:31:18.917835',0,'2026-12-19 03:31:19.023164',NULL,'0901234567',NULL,0),(123,'Auto Captain dbdbfceb','auto_cap_dbdbfceb','AQAAAAIAAYagAAAAEJIESv55rFidpVf+duAUWvpn1mGQ9K4EZzZgYwZgrUOMQbE30C0Rpf28jXJmm369EA==','Captain','Active','auto_cap_dbdbfceb@paintball.test','2026-12-19 03:31:19.120726',0,'2026-12-19 03:31:19.232688',NULL,'0901234567',NULL,0),(124,'Auto Captain 778539b1','auto_cap_778539b1','AQAAAAIAAYagAAAAEKNHfIhLERu+ksSc9iOhAmxXsIsZNip0pgW6N5xsyxsX1urPZHzliJJZH+dnZlH7iA==','Captain','Active','auto_cap_778539b1@paintball.test','2026-12-19 03:31:19.287270',0,'2026-12-19 03:31:19.405674',NULL,'0901234567',NULL,0),(125,'Auto Captain 68ed55cb','auto_cap_68ed55cb','AQAAAAIAAYagAAAAEE0Q9uPDfEeqyMee34jeHYuStgy9NEmTEEonv2FRTX4MAvuPBMZ1c22XVn5DvTN6Nw==','Captain','Active','auto_cap_68ed55cb@paintball.test','2026-12-19 03:31:19.554964',0,'2026-12-19 03:31:19.661783',NULL,'0901234567',NULL,0),(126,'Auto Captain b98ecf30','auto_cap_b98ecf30','AQAAAAIAAYagAAAAEKg7yfES91SFWeamMZUq1RqGSYvt4O4E9EZL3TwNfDEmHn/SN+WxyccWqFlx0d190Q==','Captain','Active','auto_cap_b98ecf30@paintball.test','2026-12-19 03:31:20.082141',1,'2026-12-19 03:31:20.206770',NULL,'0901234567',NULL,0),(127,'Auto Captain c06bc7ce','auto_cap_c06bc7ce','AQAAAAIAAYagAAAAEPt8bUfzwjBu7xfG0ZM5e5BqJKzT/AjTpjHYzu9gWuP+6fZ2hReE9l8I1z9ue3dbzQ==','Captain','Active','auto_cap_c06bc7ce@paintball.test','2026-12-19 03:31:20.311770',0,'2026-12-19 03:31:20.419959',NULL,'0901234567',NULL,0),(128,'Auto Captain cf223869','auto_cap_cf223869','AQAAAAIAAYagAAAAECBOkwY+Ys5I9SFG85kfxFFnrNMFgugG6FHn0k3GAcV+o4rcwkTwQ+5ti0BoyA+TYQ==','Captain','Active','auto_cap_cf223869@paintball.test','2026-12-19 03:31:20.438114',0,'2026-12-19 03:31:20.546010',NULL,'0901234567',NULL,0),(129,'Auto Captain c9713fc4','auto_cap_c9713fc4','AQAAAAIAAYagAAAAEEEcOtvw8S1yKFORRyBXMXYcXZM2cHCT1ngYMyt8uW+0UXoTfUD7rlfgyqvXLCrsEQ==','Captain','Active','auto_cap_c9713fc4@paintball.test','2026-12-19 03:31:20.783537',5,NULL,'2026-12-19 03:46:21.181404','0901234567',NULL,0),(130,'Auto Captain 50ec35cd','auto_cap_50ec35cd','AQAAAAIAAYagAAAAEEBK7yl7danpOdHxAvOqJX4nzxpoD5Mpf8hAhFFhb3yfiXHVpJM9U4/HWH1zZKhK6g==','Captain','Active','auto_cap_50ec35cd@paintball.test','2026-12-19 03:31:21.212083',0,'2026-12-19 03:31:21.335548',NULL,'0901234567',NULL,0),(131,'Auto Captain c1068c98','auto_cap_c1068c98','AQAAAAIAAYagAAAAEHf8WlGTsH2ippJA+cNwP6BM4KIgwp/kl/x9ymJnwwL8RQWENvRLuXzRTQOcs3nyMA==','Captain','Active','auto_cap_c1068c98@paintball.test','2026-12-19 03:31:21.381657',0,'2026-12-19 03:31:21.643764',NULL,'0901234567',NULL,0),(132,'Auto Captain f1a236e8','auto_cap_f1a236e8','AQAAAAIAAYagAAAAEBd+ScVUYsu50NsH9ASMzA85AvKzc0ESwsl9z5mgJGYKxCgbkMnIuXxowUihhSmLVA==','Captain','Active','auto_cap_f1a236e8@paintball.test','2026-12-19 03:31:21.661067',0,'2026-12-19 03:31:21.771403',NULL,'0901234567',NULL,0),(133,'Auto Captain 1d276f4c','auto_cap_1d276f4c','AQAAAAIAAYagAAAAECjmIE4HDrr6tNgxTxFHscMEMX2g+zry+CKjtOApnzsDWpuMJfSl7Xx6TVlp5/ho0A==','Captain','Active','auto_cap_1d276f4c@paintball.test','2026-12-19 03:31:21.811157',0,NULL,NULL,'0901234567',NULL,0),(134,'Auto Captain 4d916e01','auto_cap_4d916e01','AQAAAAIAAYagAAAAEAltR0kwIY2Eeb3/xMULaXOH3q3yEvz7LtuUyC+pZKSyedCLtOSiIax8dtw87xq6WA==','Captain','Active','auto_cap_4d916e01@paintball.test','2026-12-19 03:31:21.891570',0,'2026-12-19 03:31:21.995492',NULL,'0901234567',NULL,0),(135,'Auto Captain 335939ad','auto_cap_335939ad','AQAAAAIAAYagAAAAEOxmDSYIu2dis7i1M1ZcBWEssQjPMT/DsIUV6FADfNJDkzFXDDi2ISXEvZnlsrMHDA==','Captain','Active','auto_cap_335939ad@paintball.test','2026-12-19 03:31:22.012136',0,NULL,NULL,'0901234567',NULL,0),(136,'Auto Captain bb4ebfe9','auto_cap_bb4ebfe9','AQAAAAIAAYagAAAAEI3J3a6Y9H+sny4liwstlJCJIOeVuZ6vwxK2ujxeXMX/WsphvjZwmzfCQmKHtjqg/A==','Captain','Active','auto_cap_bb4ebfe9@paintball.test','2026-12-19 03:42:39.281419',0,'2026-12-19 03:42:39.396447',NULL,'0901234567',NULL,0),(137,'Auto Captain 400e86a2','auto_cap_400e86a2','AQAAAAIAAYagAAAAEA7JMrPYC1/+5f3pT4GK+N/jUGqR7fvG3dR63KLtFtQ98IBqInfpMInDsEFMly1tAw==','Captain','Active','auto_cap_400e86a2@paintball.test','2026-12-19 03:42:39.505624',0,'2026-12-19 03:42:39.591321',NULL,'0901234567',NULL,0),(138,'Auto Captain 80a7fda1','auto_cap_80a7fda1','AQAAAAIAAYagAAAAEM6sPNgs8DGitDSPquiJXUImX8fPw1dw2OMmGWxCSPT+xWciurIiU2MuZtQFv+AZnQ==','Captain','Active','auto_cap_80a7fda1@paintball.test','2026-12-19 03:42:39.647866',0,'2026-12-19 03:42:39.739086',NULL,'0901234567',NULL,0),(139,'Auto Captain a89441f3','auto_cap_a89441f3','AQAAAAIAAYagAAAAEDF3A2Koorv8zgSmlNosKLua+6LvbZisSX9s3xlYMGe8rKBqPEg+KQi9CKTtAwOE9g==','Captain','Active','auto_cap_a89441f3@paintball.test','2026-12-19 03:42:39.771878',0,'2026-12-19 03:42:39.854706',NULL,'0901234567',NULL,0),(140,'Auto Captain db516487','auto_cap_db516487','AQAAAAIAAYagAAAAEGWfzP70ofOEO0F09jC3hNMrgzjE+CRvRzr82pquZlUS3RV8yIrdTjiVrC7hj9lY2A==','Captain','Active','auto_cap_db516487@paintball.test','2026-12-19 03:42:39.954127',0,'2026-12-19 03:42:40.081582',NULL,'0901234567',NULL,0),(141,'Auto Captain 43d0c0fa','auto_cap_43d0c0fa','AQAAAAIAAYagAAAAEH9uhwZQjc3acatiMo0vvPe1znTuGuNkgCdm/7jhRzCdwvDyn364G8IqZ2KifvmINA==','Captain','Active','auto_cap_43d0c0fa@paintball.test','2026-12-19 03:42:40.375734',1,'2026-12-19 03:42:40.462241',NULL,'0901234567',NULL,0),(142,'Auto Captain d938368d','auto_cap_d938368d','AQAAAAIAAYagAAAAEMZIONkX9UDHnqdhFd8iqvMu5Lw1vllccrYpUm+RxmXH/LbUcziR2NGNi/J+fFPKGA==','Captain','Active','auto_cap_d938368d@paintball.test','2026-12-19 03:42:40.523918',0,'2026-12-19 03:42:40.617438',NULL,'0901234567',NULL,0),(143,'Auto Captain f8d5244b','auto_cap_f8d5244b','AQAAAAIAAYagAAAAEBB5i4IQWuedPZJlVqIKbeg7cCr5z0Hidi9WyUDLDrlSReI+XVP8YxVSz5eSG8Ki4A==','Captain','Active','auto_cap_f8d5244b@paintball.test','2026-12-19 03:42:40.629021',0,'2026-12-19 03:42:40.726516',NULL,'0901234567',NULL,0),(144,'Auto Captain bb356e7b','auto_cap_bb356e7b','AQAAAAIAAYagAAAAELiCuTHceZHJUFVx8dK+/C41sSnufNS3MkgfAT5ouI4qnaJ+t/s4TpNPtoPCCecEtA==','Captain','Active','auto_cap_bb356e7b@paintball.test','2026-12-19 03:42:40.935073',5,NULL,'2026-12-19 03:57:41.276798','0901234567',NULL,0),(145,'Auto Captain 52cda14c','auto_cap_52cda14c','AQAAAAIAAYagAAAAEMyurzNUmBQTgUjPopny/wGcbRRSy05ReH/X8LPl256bY31kdTQFJCGKiutFdcAJhg==','Captain','Active','auto_cap_52cda14c@paintball.test','2026-12-19 03:42:41.292916',0,'2026-12-19 03:42:41.377055',NULL,'0901234567',NULL,0),(146,'Auto Captain 27ceea80','auto_cap_27ceea80','AQAAAAIAAYagAAAAEDyiC8O4YF9nGhOKMsjzqIxYxnVHHxZoFlEkrU4EOQJwQ1uQUgbAMCj0i6n0y/bDIQ==','Captain','Active','auto_cap_27ceea80@paintball.test','2026-12-19 03:42:41.401103',0,'2026-12-19 03:42:41.642007',NULL,'0901234567',NULL,0),(147,'Auto Captain c3239e11','auto_cap_c3239e11','AQAAAAIAAYagAAAAEB3vgU2z2ENO2q6MtMuonr566L+OtzbM8bCcYnG6GYLc6rKiEtOGDiGlm2D1ywcyvw==','Captain','Active','auto_cap_c3239e11@paintball.test','2026-12-19 03:42:41.653260',0,'2026-12-19 03:42:41.750275',NULL,'0901234567',NULL,0),(148,'Auto Captain c548e5ed','auto_cap_c548e5ed','AQAAAAIAAYagAAAAEL+0MAmlcMe/4Ha//UMYYu1s5aJ4BbD2ruHcwskgq+5GBcd1k69qtyoVMoeZWmWQPg==','Captain','Active','auto_cap_c548e5ed@paintball.test','2026-12-19 03:42:41.774574',0,NULL,NULL,'0901234567',NULL,0),(149,'Auto Captain 0e579176','auto_cap_0e579176','AQAAAAIAAYagAAAAEK6ADYFIDjB0eUR8CXAc2SNoWdn7xSEQ1j4GfKUg242VEMdsPwYsyHVSntZEmsHxew==','Captain','Active','auto_cap_0e579176@paintball.test','2026-12-19 03:42:41.829580',0,'2026-12-19 03:42:41.924036',NULL,'0901234567',NULL,0),(150,'Auto Captain 2ee1babc','auto_cap_2ee1babc','AQAAAAIAAYagAAAAEPkcp35980FCwMI7tXQ118w+q+PyrMjL7oWpA37vZwtTGT6weV2K5n647uADWssePA==','Captain','Active','auto_cap_2ee1babc@paintball.test','2026-12-19 03:42:41.934738',0,NULL,NULL,'0901234567',NULL,0),(151,'Auto Captain f1a6b3ab','auto_cap_f1a6b3ab','AQAAAAIAAYagAAAAECc9LPwwJf7ITJrU75tjfM79DdQN9k78kcrz0cTQAOL9qwsOx+lsIXygMyQRKXkabg==','Captain','Active','auto_cap_f1a6b3ab@paintball.test','2026-12-19 03:53:12.498388',0,'2026-12-19 03:53:12.742224',NULL,'0901234567',NULL,0),(152,'Auto Captain 7cc999e0','auto_cap_7cc999e0','AQAAAAIAAYagAAAAEP2q0MYJsnx3NcB+RWx0s8mjfgxFBrPpY9s+a4VrLCJA9LKRBL1yn5y+eCQuO4wxZw==','Captain','Active','auto_cap_7cc999e0@paintball.test','2026-12-19 03:53:12.942716',0,'2026-12-19 03:53:13.080068',NULL,'0901234567',NULL,0),(153,'Auto Captain 905c7693','auto_cap_905c7693','AQAAAAIAAYagAAAAELPcvFvUZPStMqs202qYTcL6+jbCbb9dUxfo6wtTwotcYyfdBiqeMsh57fImfnGr0w==','Captain','Active','auto_cap_905c7693@paintball.test','2026-12-19 03:53:13.172644',0,'2026-12-19 03:53:13.324839',NULL,'0901234567',NULL,0),(154,'Auto Captain db9e4da0','auto_cap_db9e4da0','AQAAAAIAAYagAAAAEJxL5Or/wgT+mDIFZfRVbzpiAPIrQtDePCQFbV/h83Xp3EZzI3xjYVtMJ4Ku/QazGw==','Captain','Active','auto_cap_db9e4da0@paintball.test','2026-12-19 03:53:13.426142',0,'2026-12-19 03:53:13.590093',NULL,'0901234567',NULL,0),(155,'Auto Captain 342496d9','auto_cap_342496d9','AQAAAAIAAYagAAAAEFrGjp6S3Q8Ee/FLOD5+istxY9jsQj3btWGoWXmBEP/b5H0MQaaFSc7x6XK3EWRM4A==','Captain','Active','auto_cap_342496d9@paintball.test','2026-12-19 03:53:13.640643',0,'2026-12-19 03:53:13.794362',NULL,'0901234567',NULL,0),(156,'Auto Captain 154db557','auto_cap_154db557','AQAAAAIAAYagAAAAEGOUPXBxy09e5H7sU/ldbt6DD+FXDwh5i68l1KLSqG4kHrBxJI6Gfp5ZP6Ue8DtzEw==','Captain','Active','auto_cap_154db557@paintball.test','2026-12-19 03:53:13.831703',0,'2026-12-19 03:53:13.984082',NULL,'0901234567',NULL,0),(157,'Auto Captain 8dcfce3d','auto_cap_8dcfce3d','AQAAAAIAAYagAAAAELttQjlKuyyS32jrKJuYhYy+4zgg0QOU6ydrXxqKzabqgfyzf/s4AzJLuYgTcKwZEw==','Captain','Active','auto_cap_8dcfce3d@paintball.test','2026-12-19 03:53:14.032543',0,'2026-12-19 03:53:14.175369',NULL,'0901234567',NULL,0),(158,'Auto Captain ea9547e5','auto_cap_ea9547e5','AQAAAAIAAYagAAAAEGzElt0ap8ZwON4Je0od6rBGhSLK6bruxjObSv0r9JmfeU0sWxB9uz50FfuZb2fHmg==','Referee','Active','auto_cap_ea9547e5@paintball.test','2026-12-19 03:53:14.330102',0,'2026-12-19 03:53:14.615466',NULL,'0901234567',NULL,0),(159,'Auto Captain 0c722de1','auto_cap_0c722de1','AQAAAAIAAYagAAAAEMPm5Jko4/nak3r883/0LdnI1DQ+AOuKJVJsjyZRxdBxLOBN2087R1907DJpzW5RLw==','Referee','Active','auto_cap_0c722de1@paintball.test','2026-12-19 03:53:14.634683',0,'2026-12-19 03:53:14.912649',NULL,'0901234567',NULL,0),(160,'Auto Captain 6eb6bc23','auto_cap_6eb6bc23','AQAAAAIAAYagAAAAEIo6JYlOHWmP8iS6dij5gBLJS8Tf48hfG6nrt4R0DcmAdLkflnPNkUA2juRN1VjaXQ==','Referee','Active','auto_cap_6eb6bc23@paintball.test','2026-12-19 03:53:14.981375',0,'2026-12-19 03:53:15.253109',NULL,'0901234567',NULL,0),(161,'Auto Captain 907b492e','auto_cap_907b492e','AQAAAAIAAYagAAAAEF02Fpx31iJjLNdxBrh7+mRzOoH55T+Chy1qfrcAg6fCRg1y2XynuM0qohPe3RbVUg==','Captain','Active','auto_cap_907b492e@paintball.test','2026-12-19 03:53:15.421848',0,'2026-12-19 03:53:15.597109',NULL,'0901234567',NULL,0),(162,'Auto Captain fc5bcd95','auto_cap_fc5bcd95','AQAAAAIAAYagAAAAEKKWrxI6tE4qADqmj6ewGWOgkTXWzv61E/guiGW4jQ/yHhWM3RKd7d0eMnArjifjnA==','Captain','Active','auto_cap_fc5bcd95@paintball.test','2026-12-19 03:53:16.813798',0,'2026-12-19 03:53:17.000935',NULL,'0901234567',NULL,0),(163,'Auto Captain 0c13536a','auto_cap_0c13536a','AQAAAAIAAYagAAAAEHVWFv1AgqlAj53PDfoLPgMENI8YbJ0zI3ji7AaBkANpcbUIiwQ5V7SxjwzRizinZw==','Captain','Active','auto_cap_0c13536a@paintball.test','2026-12-19 03:53:17.452002',1,'2026-12-19 03:53:17.594744',NULL,'0901234567',NULL,0),(164,'Auto Captain a54270d9','auto_cap_a54270d9','AQAAAAIAAYagAAAAEEAUF3RHM+xx7f4d4iSRGZjn/5EppXqWbEfrp23ABnvo6KGUtqVA4bAMtIQ39HIYkw==','Captain','Active','auto_cap_a54270d9@paintball.test','2026-12-19 03:53:17.699153',0,'2026-12-19 03:53:17.844823',NULL,'0901234567',NULL,0),(165,'Auto Captain 6afc2144','auto_cap_6afc2144','AQAAAAIAAYagAAAAEAx6IxVRx/MksnEQ88bWUhTK+fNBfj/J4YV7V1RuS1HgmAlUBGN7QdDUpuj5pji42w==','Captain','Active','auto_cap_6afc2144@paintball.test','2026-12-19 03:53:17.864804',0,'2026-12-19 03:53:18.007850',NULL,'0901234567',NULL,0),(166,'Auto Captain 3cd8701c','auto_cap_3cd8701c','AQAAAAIAAYagAAAAEBRv8xA5d5T4WzzaX4E/AhNKM9DnXBLusq2jPsgq+dQBws0gYd084D0FbE4Blo1B4Q==','Captain','Active','auto_cap_3cd8701c@paintball.test','2026-12-19 03:53:18.259937',5,NULL,'2026-12-19 04:08:18.735240','0901234567',NULL,0),(167,'Auto Captain e7b36829','auto_cap_e7b36829','AQAAAAIAAYagAAAAEMBgyLtBJ9RT5rrMP9jIUnZU6FQkRJddIXmpiGWTKzPB5ApG0vD2mPopkSe4nqkNsA==','Captain','Active','auto_cap_e7b36829@paintball.test','2026-12-19 03:53:18.760679',0,'2026-12-19 03:53:18.899296',NULL,'0901234567',NULL,0),(168,'Auto Captain 88f4df90','auto_cap_88f4df90','AQAAAAIAAYagAAAAEFFpFTQaNo8ugOZT4vXWIt1fsLFhkncldpZswrGyy6/T1FsPioQUGpy5GLRjHwT7SA==','Captain','Active','auto_cap_88f4df90@paintball.test','2026-12-19 03:53:18.950138',0,'2026-12-19 03:53:19.252890',NULL,'0901234567',NULL,0),(169,'Auto Captain 1e84cc4a','auto_cap_1e84cc4a','AQAAAAIAAYagAAAAEHpNDgY09r9dxjv4FPKEu7nBhz74SoNppcX/kH4p4bmDhFPFBsXr7cFHA4OcIkD42w==','Captain','Active','auto_cap_1e84cc4a@paintball.test','2026-12-19 03:53:19.265581',0,'2026-12-19 03:53:19.395009',NULL,'0901234567',NULL,0),(170,'Auto Captain 64c49076','auto_cap_64c49076','AQAAAAIAAYagAAAAEAqXJ3unAIG8JkXrT2Ss6cBDylZJAGVDf4xk8TlNlsoSMXj9IEb8oagMjbM6Di2TXQ==','Captain','Active','auto_cap_64c49076@paintball.test','2026-12-19 03:53:19.426407',0,NULL,NULL,'0901234567',NULL,0),(171,'Auto Captain 5bee4971','auto_cap_5bee4971','AQAAAAIAAYagAAAAEOLcdHx80xFtXaUpHz4FpruTxSixBx61qxo5d0qM3CIzeCoOf7d0p7Kq0dm9XhsRew==','Captain','Active','auto_cap_5bee4971@paintball.test','2026-12-19 03:53:19.506416',0,'2026-12-19 03:53:19.666142',NULL,'0901234567',NULL,0),(172,'Auto Captain 8e04e5d0','auto_cap_8e04e5d0','AQAAAAIAAYagAAAAEOkBrf7qu6sj14XazyPth/YyfHz7Z6Fe5hjNmJsoeZZYWT/h6ii2/1xgf/mRN3+4DA==','Captain','Active','auto_cap_8e04e5d0@paintball.test','2026-12-19 03:53:19.682722',0,NULL,NULL,'0901234567',NULL,0),(173,'Auto Captain 33368e38','auto_cap_33368e38','AQAAAAIAAYagAAAAECnz/HDGLMl0HlnCMyZJZBkfvw8d1esVsMrxtAmmU3GIi/9T/2hL5Wxdd7xHYWEoWw==','Captain','Active','auto_cap_33368e38@paintball.test','2026-12-19 12:16:11.745009',0,'2026-12-19 12:16:11.882008',NULL,'0901234567',NULL,0),(174,'Auto Captain d9d6060c','auto_cap_d9d6060c','AQAAAAIAAYagAAAAEEULaUX4EAKKnN+nfLN9hl6E33rcYQpHb/mgL0pPc4CrUMEggnGPX20nYX69DavqlQ==','Captain','Active','auto_cap_d9d6060c@paintball.test','2026-12-19 12:16:12.022566',0,'2026-12-19 12:16:12.113199',NULL,'0901234567',NULL,0),(175,'Auto Captain b264f5e3','auto_cap_b264f5e3','AQAAAAIAAYagAAAAEMKbXTDUw14djJj8IEQoIXLIc/vM6abIxieri6zoyvvx4Btwu+8f+Wpv6W3rhaXoHg==','Captain','Active','auto_cap_b264f5e3@paintball.test','2026-12-19 12:16:12.200411',0,'2026-12-19 12:16:12.327043',NULL,'0901234567',NULL,0),(176,'Auto Captain 6a7e43a0','auto_cap_6a7e43a0','AQAAAAIAAYagAAAAEPB0Ohdq+xWbwWldLVBUsT8zRcaoOfYKEl19RYRMrue785X9V8pfnGmnzaqxiOSGnw==','Captain','Active','auto_cap_6a7e43a0@paintball.test','2026-12-19 12:16:12.425963',0,'2026-12-19 12:16:12.518673',NULL,'0901234567',NULL,0),(177,'Auto Captain 1faedac6','auto_cap_1faedac6','AQAAAAIAAYagAAAAED6T4ii3NpNqlKfPlYpx+6VCTKw37/D962X/lrdeJLozGL4PG2Jg9CimBjb1K6ocLg==','Captain','Active','auto_cap_1faedac6@paintball.test','2026-12-19 12:16:12.561500',0,'2026-12-19 12:16:12.675548',NULL,'0901234567',NULL,0),(178,'Auto Captain 4d3ebaed','auto_cap_4d3ebaed','AQAAAAIAAYagAAAAEE/bqPoMHUeMvk/sCe6pp2Ddz2lXgsYxAEByfGptX3B6+7xh6L0X+Oj1Fo9LdQtUsg==','Captain','Active','auto_cap_4d3ebaed@paintball.test','2026-12-19 12:16:12.712402',0,'2026-12-19 12:16:12.837921',NULL,'0901234567',NULL,0),(179,'Auto Captain f07f518b','auto_cap_f07f518b','AQAAAAIAAYagAAAAEIt3VCdtu/MZ0ivybHVrbItO2K9k92nsF3hH8C5TCDMaffWqBZYO7/9Gb46bYehkuw==','Captain','Active','auto_cap_f07f518b@paintball.test','2026-12-19 12:16:12.878540',0,'2026-12-19 12:16:12.970998',NULL,'0901234567',NULL,0),(180,'Auto Captain d5fa9fdd','auto_cap_d5fa9fdd','AQAAAAIAAYagAAAAEFT8RIRUsvqJji8rbPuFLaLkQ5XrdttYWGnEuJXHpJ9L6IBQ+wexHK7ZlewfjiwUCA==','Referee','Active','auto_cap_d5fa9fdd@paintball.test','2026-12-19 12:16:13.078054',0,'2026-12-19 12:16:13.276576',NULL,'0901234567',NULL,0),(181,'Auto Captain 596e5768','auto_cap_596e5768','AQAAAAIAAYagAAAAEGhdpfkJwW5IHCMFT898YlOyyqZC/Ep4+Gk9g1Cx0kjkgcv5y2vrEwjSzJRl2KG3ug==','Referee','Active','auto_cap_596e5768@paintball.test','2026-12-19 12:16:13.293008',0,'2026-12-19 12:16:13.489093',NULL,'0901234567',NULL,0),(182,'Auto Captain cb10d582','auto_cap_cb10d582','AQAAAAIAAYagAAAAEHfw38UFq+9UeNIzt2TrCGR0H8XPl2GZXDbHU+FOYapPQeVTXVkAQYFx7YQqBHh+KQ==','Referee','Active','auto_cap_cb10d582@paintball.test','2026-12-19 12:16:13.535302',0,'2026-12-19 12:16:13.736277',NULL,'0901234567',NULL,0),(183,'Auto Captain eeeff043','auto_cap_eeeff043','AQAAAAIAAYagAAAAEG39VITMqodCWHj271L2lyGNYYJtSyUtn5EyxWOkkk/NkGrLCTrTPFvs4c0xkpUPuw==','Captain','Active','auto_cap_eeeff043@paintball.test','2026-12-19 12:16:13.886486',0,'2026-12-19 12:16:13.977171',NULL,'0901234567',NULL,0),(184,'Auto Captain 80dcdc42','auto_cap_80dcdc42','AQAAAAIAAYagAAAAEKSvwBwodOFFjzqRqcN3uCEbj8E/P9f56fxe/S6S7VY83BDoYNIunBx2RjuJPP+u4w==','Captain','Active','auto_cap_80dcdc42@paintball.test','2026-12-19 12:16:14.975059',0,'2026-12-19 12:16:15.089173',NULL,'0901234567',NULL,0),(185,'Auto Captain caf57ef1','auto_cap_caf57ef1','AQAAAAIAAYagAAAAEMjmklHfU/wAwWNtr5MeAAeSqnWMuPUR7FVaf3n6flTR8K64sQx46LRjzS5Udy6wtA==','Captain','Active','auto_cap_caf57ef1@paintball.test','2026-12-19 12:16:15.431646',1,'2026-12-19 12:16:15.557005',NULL,'0901234567',NULL,0),(186,'Auto Captain 733ba5b2','auto_cap_733ba5b2','AQAAAAIAAYagAAAAEO54qKttvkBy6ukNsvkTekCftY8NEdyO5z7E5MeROhf/LHlrohCYa3RnI8pH2nnK0A==','Captain','Active','auto_cap_733ba5b2@paintball.test','2026-12-19 12:16:15.639776',0,'2026-12-19 12:16:15.738549',NULL,'0901234567',NULL,0),(187,'Auto Captain 5865c649','auto_cap_5865c649','AQAAAAIAAYagAAAAEDSHX8I6wVrp22E4qGpKlpIQvfuMBuqy0LTkk9PBqEjlaQeiBQU/y8+zsVo9dUTuSA==','Captain','Active','auto_cap_5865c649@paintball.test','2026-12-19 12:16:15.752248',0,'2026-12-19 12:16:15.848332',NULL,'0901234567',NULL,0),(188,'Auto Captain 9202848d','auto_cap_9202848d','AQAAAAIAAYagAAAAELnQE5pXEq2WfDkAGRflj6Xyi5fNV1Bjw3Xh8gdQGG+TzO09o5G+TMYDY75BTTqCpQ==','Captain','Active','auto_cap_9202848d@paintball.test','2026-12-19 12:16:16.049423',5,NULL,'2026-12-19 12:31:16.422307','0901234567',NULL,0),(189,'Auto Captain 97481ac1','auto_cap_97481ac1','AQAAAAIAAYagAAAAELvKIJwcyf5QEn+okcXSZmT6OTj4rAHkBU1VKNJ2llgUN4C90UxRayET2tjlMvlzqg==','Captain','Active','auto_cap_97481ac1@paintball.test','2026-12-19 12:16:16.442604',0,'2026-12-19 12:16:16.533667',NULL,'0901234567',NULL,0),(190,'Auto Captain b54fd72c','auto_cap_b54fd72c','AQAAAAIAAYagAAAAEMttBjLMUCzpqkv9/lbO0YtFg9Xhgra3Y7Vr7Ca1xSRtNwB90zAu84In3t4OAuXAnQ==','Captain','Active','auto_cap_b54fd72c@paintball.test','2026-12-19 12:16:16.565514',0,'2026-12-19 12:16:16.815011',NULL,'0901234567',NULL,0),(191,'Auto Captain f05396a1','auto_cap_f05396a1','AQAAAAIAAYagAAAAEE8sHgFpZvqu9Wz7fkUza9Pn4u4cBF4c94vPwqXfYM4ZRqDZ3azKL76T20SLsO8O1w==','Captain','Active','auto_cap_f05396a1@paintball.test','2026-12-19 12:16:16.827227',0,'2026-12-19 12:16:16.937466',NULL,'0901234567',NULL,0),(192,'Auto Captain 11b5523e','auto_cap_11b5523e','AQAAAAIAAYagAAAAEEy4eAqi05VoFZ/TGbgqIOtsVPKXSy5ka3BK2c9vPwCRS1knuvKuHZ/R+fdmdrx31Q==','Captain','Active','auto_cap_11b5523e@paintball.test','2026-12-19 12:16:16.964450',0,NULL,NULL,'0901234567',NULL,0),(193,'Auto Captain ea7a239a','auto_cap_ea7a239a','AQAAAAIAAYagAAAAECyhVtFZGr2xORNfD5wJC444yEFgZsOx0QjyceTY8k9cT0XoXaQivT94FUEn2v085Q==','Captain','Active','auto_cap_ea7a239a@paintball.test','2026-12-19 12:16:17.024355',0,'2026-12-19 12:16:17.134045',NULL,'0901234567',NULL,0),(194,'Auto Captain 3be99f59','auto_cap_3be99f59','AQAAAAIAAYagAAAAEJ/LB8dqfyqk5hTkLnMlS7G3wcEJHfChQ1lZRsi6BeKCtKJDVuy+wdSJaBQJH6zuaQ==','Captain','Active','auto_cap_3be99f59@paintball.test','2026-12-19 12:16:17.148968',0,NULL,NULL,'0901234567',NULL,0);
/*!40000 ALTER TABLE `users` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `gmailintegrations` (schema only - OAuth token excluded)
--

DROP TABLE IF EXISTS `gmailintegrations`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `gmailintegrations` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `SenderEmail` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `ProtectedRefreshToken` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `ConnectedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping routines for database 'paintball'
--
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-20 10:44:56
