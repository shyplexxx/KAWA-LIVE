-- MySqlBackup.NET 2.7.1.0
-- Dump Time: 2026-12-10 23:59:07
-- --------------------------------------
-- Server version 8.0.44 MySQL Community Server - GPL



CREATE DATABASE IF NOT EXISTS `kp` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;
USE `kp`;



/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;


-- 
-- Definition of categorycar
-- 

DROP TABLE IF EXISTS `categorycar`;
CREATE TABLE IF NOT EXISTS `categorycar` (
  `CategoryCarID` int NOT NULL AUTO_INCREMENT,
  `CategoryCarName` varchar(45) NOT NULL,
  PRIMARY KEY (`CategoryCarID`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 
-- Dumping data for table categorycar
-- 

/*!40000 ALTER TABLE `categorycar` DISABLE KEYS */;
INSERT INTO `categorycar`(`CategoryCarID`,`CategoryCarName`) VALUES(1,'ATV'),(2,'UTV'),(3,'Мотоциклы');
/*!40000 ALTER TABLE `categorycar` ENABLE KEYS */;

-- 
-- Definition of client
-- 

DROP TABLE IF EXISTS `client`;
CREATE TABLE IF NOT EXISTS `client` (
  `CleintID` int NOT NULL AUTO_INCREMENT,
  `ClentFIO` varchar(450) NOT NULL,
  `ClientNumberPhone` varchar(45) NOT NULL,
  PRIMARY KEY (`CleintID`)
) ENGINE=InnoDB AUTO_INCREMENT=59 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 
-- Dumping data for table client
-- 

/*!40000 ALTER TABLE `client` DISABLE KEYS */;
INSERT INTO `client`(`CleintID`,`ClentFIO`,`ClientNumberPhone`) VALUES(1,'Иванов Иван Иванович','+79991117889'),(2,'Петров Петр Петрович','+79991112202'),(3,'Сидорова Анна Сергеевна','+79991112203'),(4,'Смирнов Алексей Николаевич','+79991112204'),(5,'Кузнецова Елена Владимировна','+79991112205'),(6,'Иванов Иван Иванович','+79991112206'),(7,'Петров Петр Петрович','+79991112207'),(8,'Сидорова Анна Сергеевна','+79991112208'),(9,'Смирнов Алексей Николаевич','+79991112209'),(10,'Кузнецова Елена Владимировна','+79991112210'),(11,'Иванов Иван Иванович','+79797675569'),(12,'Петров Петр Петрович','+79991112212'),(13,'Сидорова Анна Сергеевна','+79991112213'),(14,'Смирнов Алексей Николаевич','+79991112214'),(15,'Кузнецова Елена Владимировна','+79991112215'),(16,'Иванов Иван Иванович','+79991112278'),(17,'Петров Петр Петрович','+79991112217'),(18,'Сидорова Анна Сергеевна','+79991112218'),(19,'Смирнов Алексей Николаевич','+79991112219'),(20,'Кузнецова Елена Владимировна','+79991112220'),(21,'Иванов Иван Иванович','+79991112221'),(22,'Петров Петр Петрович','+79991112222'),(23,'Сидорова Анна Сергеевна','+79991112223'),(24,'Смирнов Алексей Николаевич','+79991112224'),(25,'Кузнецова Елена Владимировна','+79991112225'),(26,'Иванов Иван Ивановичев','+79991112226'),(27,'Петров Петр Петрович','+79991112227'),(28,'Сидорова Анна Сергеевна','+79991112228'),(29,'Смирнов Алексей Николаевич','+79991112229'),(30,'Кузнецова Елена Владимировна','+79991112230'),(31,'Иванов Иван Иванович','+79991112231'),(32,'Петров Петр Петрович','+79991112232'),(33,'Сидорова Анна Сергеевна','+79991112233'),(34,'Смирнов Алексей Николаевич','+79991112234'),(35,'Кузнецова Елена Владимировна','+79991112235'),(36,'Иванов Иван Иванович','+79991112236'),(37,'Петров Петр Петрович','+79991112237'),(38,'Сидорова Анна Сергеевна','+79991112238'),(39,'Смирнов Алексей Николаевич','+79991112239'),(40,'Кузнецова Елена Владимировна','+79991112240'),(41,'Иванов Иван Иванович','+79996786545'),(42,'Петров Петр Петрович','+79991112242'),(43,'Сидорова Анна Сергеевна','+79991112243'),(44,'Смирнов Алексей Николаевич','+79991112244'),(45,'Кузнецова Елена Владимировна','+79991112245'),(46,'Иванов Иван Сергеевич','+79991112246'),(47,'Петров Петр Петрович','+79991112247'),(48,'Сидорова Анна Сергеевна','+79991112248'),(49,'Смирнов Алексей Николаевич','+79991112249'),(50,'Кузнецова Елена Владимировна','+79991112250'),(52,'Долматовааааааааааааааааааааа Алексей Георгиевич','+79087258968'),(54,'Кочерга Иван Натанович','+79737271834'),(55,'Иванов Иван Иванович','+79797675569'),(56,'Ивановввввв Иван Иванович','+79991112279'),(57,'Хахалин Роман Александрович','+79087258969'),(58,'Хахалин Роман Генадьевич','+79076338283');
/*!40000 ALTER TABLE `client` ENABLE KEYS */;

-- 
-- Definition of countrycar
-- 

DROP TABLE IF EXISTS `countrycar`;
CREATE TABLE IF NOT EXISTS `countrycar` (
  `CountryCarID` int NOT NULL AUTO_INCREMENT,
  `CountryCarName` varchar(50) NOT NULL,
  PRIMARY KEY (`CountryCarID`)
) ENGINE=InnoDB AUTO_INCREMENT=52 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 
-- Dumping data for table countrycar
-- 

/*!40000 ALTER TABLE `countrycar` DISABLE KEYS */;
INSERT INTO `countrycar`(`CountryCarID`,`CountryCarName`) VALUES(1,'Россия'),(2,'Германия'),(3,'Япония'),(4,'США'),(5,'Китай'),(6,'Южная Корея'),(7,'Франция'),(8,'Италия'),(9,'Великобритания'),(10,'Швеция'),(11,'Чехия'),(12,'Испания'),(13,'Индия'),(14,'Бразилия'),(15,'Канада'),(16,'Австралия'),(17,'Нидерланды'),(18,'Бельгия'),(19,'Австрия'),(20,'Швейцария'),(21,'Турция'),(22,'Иран'),(23,'Малайзия'),(24,'Таиланд'),(25,'Вьетнам'),(26,'Мексика'),(28,'ЮАР'),(29,'Египет'),(30,'ОАЭ'),(31,'Саудовская Аравия'),(32,'Польша'),(33,'Румыния'),(34,'Венгрия'),(35,'Финляндия'),(36,'Норвегия'),(37,'Дания'),(38,'Ирландия'),(39,'Португалия'),(40,'Греция'),(41,'Беларусь'),(42,'Казахстан'),(43,'Узбекистан'),(44,'Азербайджан'),(45,'Армения'),(46,'Грузия'),(47,'Индонезия'),(48,'Филиппины'),(49,'Новая Зеландия'),(50,'Сингапур'),(51,'');
/*!40000 ALTER TABLE `countrycar` ENABLE KEYS */;

-- 
-- Definition of mark
-- 

DROP TABLE IF EXISTS `mark`;
CREATE TABLE IF NOT EXISTS `mark` (
  `MarkID` int NOT NULL AUTO_INCREMENT,
  `MarkName` varchar(45) NOT NULL,
  `CountryCarID` int NOT NULL,
  PRIMARY KEY (`MarkID`),
  KEY `CountryCarID_idx` (`CountryCarID`),
  CONSTRAINT `CountryCarID` FOREIGN KEY (`CountryCarID`) REFERENCES `countrycar` (`CountryCarID`)
) ENGINE=InnoDB AUTO_INCREMENT=21 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 
-- Dumping data for table mark
-- 

/*!40000 ALTER TABLE `mark` DISABLE KEYS */;
INSERT INTO `mark`(`MarkID`,`MarkName`,`CountryCarID`) VALUES(1,'Yamaha',3),(2,'Honda',3),(3,'Kawasaki',3),(4,'Suzuki',3),(5,'Harley-Davidson',4),(6,'Arctic Cat',4),(7,'Stels',1),(8,'Русская Механика',1),(9,'BMW',2),(10,'CFMOTO',5),(11,'Voge',5),(12,'KTM',19),(13,'Ducati',8),(14,'Aprilia',8),(15,'BRP',15),(16,'Хусула али',22),(20,'ВЕЗУВИЙ',37);
/*!40000 ALTER TABLE `mark` ENABLE KEYS */;

-- 
-- Definition of mark_category
-- 

DROP TABLE IF EXISTS `mark_category`;
CREATE TABLE IF NOT EXISTS `mark_category` (
  `MarkCategoryID` int NOT NULL AUTO_INCREMENT,
  `MarkID` int NOT NULL,
  `CategoryID` int NOT NULL,
  PRIMARY KEY (`MarkCategoryID`),
  KEY `MarkID_idx` (`MarkID`),
  KEY `CategoryID_idx` (`CategoryID`),
  CONSTRAINT `CategoryID` FOREIGN KEY (`CategoryID`) REFERENCES `categorycar` (`CategoryCarID`),
  CONSTRAINT `MarkID` FOREIGN KEY (`MarkID`) REFERENCES `mark` (`MarkID`)
) ENGINE=InnoDB AUTO_INCREMENT=37 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 
-- Dumping data for table mark_category
-- 

/*!40000 ALTER TABLE `mark_category` DISABLE KEYS */;
INSERT INTO `mark_category`(`MarkCategoryID`,`MarkID`,`CategoryID`) VALUES(1,1,1),(2,1,3),(3,2,1),(4,2,3),(5,3,1),(6,3,3),(7,4,1),(8,4,3),(9,5,3),(10,6,1),(11,7,1),(12,7,3),(13,8,1),(14,9,3),(15,10,1),(16,10,2),(17,10,3),(18,11,3),(19,12,1),(20,12,3),(21,13,3),(22,14,3),(23,15,1),(24,15,1),(25,5,1),(34,20,2),(35,16,2),(36,16,1);
/*!40000 ALTER TABLE `mark_category` ENABLE KEYS */;

-- 
-- Definition of model
-- 

DROP TABLE IF EXISTS `model`;
CREATE TABLE IF NOT EXISTS `model` (
  `ModelID` int NOT NULL AUTO_INCREMENT,
  `ModelName` varchar(405) NOT NULL,
  `MarkCategoryID` int DEFAULT NULL,
  PRIMARY KEY (`ModelID`),
  KEY `MarkCategoryID_idx` (`MarkCategoryID`),
  CONSTRAINT `MarkCategoryID` FOREIGN KEY (`MarkCategoryID`) REFERENCES `mark_category` (`MarkCategoryID`)
) ENGINE=InnoDB AUTO_INCREMENT=53 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 
-- Dumping data for table model
-- 

/*!40000 ALTER TABLE `model` DISABLE KEYS */;
INSERT INTO `model`(`ModelID`,`ModelName`,`MarkCategoryID`) VALUES(1,'Grizzly 700 EPS',1),(2,'YFZ450R',1),(3,'YZ250F',2),(4,'WR450F',2),(5,'Tenere 700',2),(6,'FourTrax Foreman 4x4',3),(7,'CRF450R',4),(8,'CRF300L Enduro',4),(9,'Africa Twin CRF1100L',4),(10,'Brute Force 750',5),(11,'KX250',6),(12,'KingQuad 750AXi',7),(13,'RM-Z450',8),(14,'V-Strom 650XT',8),(15,'Pan America 1250',9),(16,'Alterra 600 TRV',10),(17,'Guepard 850 Trophy',11),(18,'Stels 400 Enduro',12),(19,'РМ 650-2',13),(20,'R 1300 GS yyyy',9),(21,'F 850 GS',14),(22,'CFORCE 600 EPS',15),(23,'CFORCE 1000 EPS',15),(24,'ZFORCE 1000 Sport',16),(25,'UFORCE 1000 EPS',16),(26,'450MT',17),(27,'700CL-X Heritage',17),(28,'300 Rally',18),(29,'525DSX',18),(30,'KTM 450 SX-F',20),(31,'KTM 300 EXC TBI',20),(32,'KTM 1290 Super Adv S',20),(33,'DesertX Rally',21),(34,'Multistrada V4 S',21),(35,'Tuareg 660',22),(36,'Outlander MAX 1000 XMR',23),(37,'Renegade 1000R X XC',23),(38,'Maverick X3 X RS Turbo',24),(39,'Traxter HD10 T',24),(40,'Maverick R X RS',24),(41,'YZF-R1',2),(42,'MT-09 SP',2),(43,'CBR1000RR-R Fireblade',4),(44,'CB650R Neo Sports',4),(45,'Ninja ZX-10R',6),(46,'Z900 SE',6),(47,'GSX-R1000R',8),(48,'S 1000 RR',14),(49,'Panigale V4 S',21),(50,'800NK Advanced',17),(52,'SUPER SPORT',34);
/*!40000 ALTER TABLE `model` ENABLE KEYS */;

-- 
-- Definition of orderstatus
-- 

DROP TABLE IF EXISTS `orderstatus`;
CREATE TABLE IF NOT EXISTS `orderstatus` (
  `OrderStatusID` int NOT NULL AUTO_INCREMENT,
  `OrderStatusName` varchar(45) NOT NULL,
  PRIMARY KEY (`OrderStatusID`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 
-- Dumping data for table orderstatus
-- 

/*!40000 ALTER TABLE `orderstatus` DISABLE KEYS */;
INSERT INTO `orderstatus`(`OrderStatusID`,`OrderStatusName`) VALUES(1,'Выполнен'),(2,'Отменен');
/*!40000 ALTER TABLE `orderstatus` ENABLE KEYS */;

-- 
-- Definition of order
-- 

DROP TABLE IF EXISTS `order`;
CREATE TABLE IF NOT EXISTS `order` (
  `OrderID` int NOT NULL AUTO_INCREMENT,
  `OrderCleintID` int NOT NULL,
  `OrderEmployeeID` int NOT NULL,
  `OrderDate` datetime NOT NULL,
  `OrderStatusID` int NOT NULL,
  `OrderDiscount` int NOT NULL DEFAULT '0',
  PRIMARY KEY (`OrderID`),
  KEY `OrderCleintID_idx` (`OrderCleintID`),
  KEY `OrderEmployeeID_idx` (`OrderEmployeeID`),
  KEY `OrderStatusID_idx` (`OrderStatusID`),
  CONSTRAINT `OrderCleintID` FOREIGN KEY (`OrderCleintID`) REFERENCES `client` (`CleintID`),
  CONSTRAINT `OrderEmployeeID` FOREIGN KEY (`OrderEmployeeID`) REFERENCES `employee` (`EmployeeID`),
  CONSTRAINT `OrderStatusID` FOREIGN KEY (`OrderStatusID`) REFERENCES `orderstatus` (`OrderStatusID`)
) ENGINE=InnoDB AUTO_INCREMENT=69 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 
-- Dumping data for table order
-- 

/*!40000 ALTER TABLE `order` DISABLE KEYS */;
INSERT INTO `order`(`OrderID`,`OrderCleintID`,`OrderEmployeeID`,`OrderDate`,`OrderStatusID`,`OrderDiscount`) VALUES(1,12,4,'2026-09-01 00:00:00',2,0),(2,5,2,'2026-09-01 00:00:00',1,0),(3,28,7,'2026-09-02 00:00:00',1,0),(4,42,11,'2026-09-02 00:00:00',1,0),(5,19,15,'2026-09-03 00:00:00',2,0),(6,3,44,'2026-09-03 00:00:00',2,0),(7,35,9,'2026-09-04 00:00:00',1,0),(8,14,23,'2026-09-05 00:00:00',2,0),(9,50,18,'2026-09-05 00:00:00',2,0),(10,22,31,'2026-09-06 00:00:00',1,0),(11,7,5,'2026-09-06 00:00:00',1,0),(12,31,12,'2026-09-07 00:00:00',1,0),(13,16,49,'2026-09-08 00:00:00',2,0),(14,45,20,'2026-09-09 00:00:00',1,0),(15,9,36,'2026-09-10 00:00:00',1,0),(16,26,14,'2026-09-10 00:00:00',1,0),(17,38,27,'2026-09-11 00:00:00',1,0),(18,11,41,'2026-09-12 00:00:00',2,0),(19,48,8,'2026-09-12 00:00:00',1,0),(20,1,33,'2026-09-13 00:00:00',1,0),(21,34,17,'2026-09-14 00:00:00',1,0),(22,20,25,'2026-09-15 00:00:00',1,0),(23,13,47,'2026-09-15 00:00:00',2,0),(24,40,2,'2026-09-16 00:00:00',1,0),(25,6,10,'2026-09-17 00:00:00',1,0),(26,29,38,'2026-09-17 00:00:00',1,0),(27,44,13,'2026-09-18 00:00:00',1,0),(28,17,30,'2026-09-19 00:00:00',2,0),(29,25,45,'2026-09-20 00:00:00',1,0),(30,2,22,'2026-09-20 00:00:00',1,0),(31,37,6,'2026-09-21 00:00:00',1,0),(32,10,19,'2026-09-22 00:00:00',1,0),(33,49,35,'2026-09-23 00:00:00',2,0),(34,15,42,'2026-09-23 00:00:00',1,0),(35,33,1,'2026-09-24 00:00:00',1,0),(36,8,29,'2026-09-25 00:00:00',1,0),(37,41,16,'2026-09-25 00:00:00',1,0),(38,24,48,'2026-09-26 00:00:00',2,0),(39,4,24,'2026-09-27 00:00:00',1,0),(40,30,37,'2026-09-28 00:00:00',1,0),(41,27,3,'2026-09-28 00:00:00',1,0),(42,46,12,'2026-09-28 00:00:00',2,0),(43,18,32,'2026-09-29 00:00:00',1,0),(44,39,43,'2026-09-29 00:00:00',1,0),(45,23,21,'2026-09-29 00:00:00',2,0),(46,36,26,'2026-09-29 00:00:00',1,0),(47,14,50,'2026-09-29 00:00:00',2,0),(48,47,34,'2026-09-29 00:00:00',1,0),(49,32,11,'2026-09-29 00:00:00',1,0),(50,8,40,'2026-09-29 00:00:00',2,0),(51,41,1,'2026-10-21 00:05:35',1,0),(52,40,3,'2026-10-21 00:17:15',1,0),(53,52,3,'2026-10-21 00:19:35',1,0),(54,16,3,'2026-11-18 00:23:14',1,0),(55,15,3,'2026-11-18 00:26:08',1,0),(56,44,3,'2026-11-18 00:28:53',1,0),(57,36,3,'2026-11-18 00:31:02',1,0),(58,21,3,'2026-11-18 00:38:07',1,0),(59,11,3,'2026-11-25 00:05:49',1,0),(60,6,3,'2026-11-27 17:36:57',1,0),(61,6,3,'2026-11-27 18:33:26',1,0),(62,11,3,'2026-11-29 16:29:19',1,0),(63,16,3,'2026-11-29 16:30:43',1,0),(64,16,3,'2026-11-29 16:31:36',1,0),(65,16,3,'2026-11-29 16:34:42',1,0),(66,52,3,'2026-11-29 16:39:20',1,0),(67,52,3,'2026-11-30 21:31:06',1,15),(68,57,3,'2026-11-30 21:34:59',1,0);
/*!40000 ALTER TABLE `order` ENABLE KEYS */;

-- 
-- Definition of role
-- 

DROP TABLE IF EXISTS `role`;
CREATE TABLE IF NOT EXISTS `role` (
  `RoleID` int NOT NULL AUTO_INCREMENT,
  `RoleName` varchar(45) NOT NULL,
  PRIMARY KEY (`RoleID`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 
-- Dumping data for table role
-- 

/*!40000 ALTER TABLE `role` DISABLE KEYS */;
INSERT INTO `role`(`RoleID`,`RoleName`) VALUES(1,'Администратор'),(2,'Менеджер'),(3,'Продавец');
/*!40000 ALTER TABLE `role` ENABLE KEYS */;

-- 
-- Definition of employee
-- 

DROP TABLE IF EXISTS `employee`;
CREATE TABLE IF NOT EXISTS `employee` (
  `EmployeeID` int NOT NULL AUTO_INCREMENT,
  `EmployeeFIO` varchar(450) NOT NULL,
  `EmployeeLogin` varchar(45) NOT NULL,
  `EmployeePassword` varchar(100) NOT NULL,
  `EmployeeRoleID` int NOT NULL,
  PRIMARY KEY (`EmployeeID`),
  KEY `EmployeeRoleID_idx` (`EmployeeRoleID`),
  CONSTRAINT `EmployeeRoleID` FOREIGN KEY (`EmployeeRoleID`) REFERENCES `role` (`RoleID`)
) ENGINE=InnoDB AUTO_INCREMENT=60 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 
-- Dumping data for table employee
-- 

/*!40000 ALTER TABLE `employee` DISABLE KEYS */;
INSERT INTO `employee`(`EmployeeID`,`EmployeeFIO`,`EmployeeLogin`,`EmployeePassword`,`EmployeeRoleID`) VALUES(1,'Иванов Кирилл Иванович','admin','ef797c8118f02dfb649607dd5d3f8c7623048c9c063d532cc95c5ed7a898a64f',1),(2,'Петров Петр Петрович','m','8fa1dddd53606ceb933c5c6a12e714ed41e11d37a2b7bc48e91d15b54171d033',2),(3,'Сидорова Анна Сергеевна','kas','62c66a7a5dd70c3146618063c344e531e6d4b59e379808443ce962b3abd63c5a',3),(4,'Смирнов Алексей Николаевич','smirnov4','pass123',3),(5,'Кузнецова Elena Владимировна','kuznecova5','pass123',2),(6,'Попов Дмитрий Андреевич','popov6','pass123',3),(7,'Васильев Сергей Петрович','vasiliev7','pass123',2),(8,'Соколов Андрей Владимирович','sokolov8','pass123',3),(9,'Михайлов Михаил Юрьевич','mihailov9','pass123',1),(10,'Новиков Федор Сергеевич','novikov10','pass123',2),(11,'Федоров Артем Игоревич','fedorov11','pass123',3),(12,'Морозов Егор Денисович','morozov12','pass123',2),(13,'Волков Александр Олегович','volkov13','pass123',3),(14,'Черпак Павел Андреевич','alekseev14','ibdciijocbojfebocv',2),(15,'Лебедев Максим Витальевич','lebedev15','pass123',3),(16,'Семенов Семен Семенович','semenov16','pass123',2),(17,'Егоров Илья Романович','egorov17','pass123',3),(18,'Павлов Виктор Николаевич','pavlov18','pass123',2),(19,'Козлов Денис Дмитриевич','kozlov19','pass123',3),(20,'Степанов Олег Игоревич','stepanov20','pass123',1),(21,'Николаев Кирилл Александрович','nikolaev21','pass123',2),(22,'Орлов Никита Сергеевич','orlov22','pass123',3),(23,'Андреев Константин Львович','ewvewve','chdhcidjicjdicjidcudicdicbidcbidbc',2),(24,'Макаров Арсений Петрович','makarov24','pass123',3),(25,'Никитин Богдан Русланович','nikitin25','pass123',2),(26,'Захаров Глеб Антонович','zaharov26','pass123',3),(27,'Зайцев Тимур Евгеньевич','zaycev27','pass123',2),(28,'Соловьев Матвей Маркович','soloviev28','pass123',3),(29,'Борисов Владислав Александрович','borisov29','pass123',1),(30,'Яковлев Никита Алексеевич','yakovlev30','pass123',2),(31,'Григорьев Роман Дмитриевич','grigoriev31','pass123',3),(32,'Романов Ярослав Игоревич','romanov32','pass123',2),(33,'Воробьев Михаил Артемович','vorobiev33','pass123',3),(34,'Сергеев Иван Евгеньевич','sergeev34','pass123',2),(35,'Кудрявцев Лев Максимович','kudryavcev35','pass123',3),(36,'Кулик Александр Даниилович','kulik36','pass123',2),(37,'Белов Данила Васильевич','wcsvewvewv','fevefvefvew',3),(38,'Киселев Вячеслав Павлович','kiselev38','pass123',1),(39,'Медведев Григорий Тимурович','medvedev39','pass123',2),(40,'Антонов Марк Елисеевич','antonov40','pass123',3),(41,'Тарасов Дамир Макарович','tarasov41','pass123',2),(42,'Жуков Савелий Никитич','zhukov42','pass123',3),(43,'Баранов Семен Антонович','antonov40','fsvfedvvfe',2),(44,'Филиппов Елисей Давидович','filippov44','pass123',3),(45,'Комаров Михаил Русланович','komarov45','pass123',1),(46,'Давыдов Марк Кириллович','davydov46','pass123',2),(47,'Мельников Александр Михайлович','melnikov47','pass123',3),(48,'Богданов Даниил Глебович','bogdanov48','pass123',2),(49,'Поляков Святослав Артемович','polyakov49','pass123',3),(50,'Власов Евгений Макарович','vlasov50','pass123',2),(51,'Андреев Игорь Львович','andreev234','pass123',2),(53,'Андреев Константин Львович','aaaaaa','n',2),(54,'Баранов Семен Антонович','antonov4323','dvfvdsfvsdvsdfvfsdvfsdvfsdfvsdvsdfvdsvf',2),(57,'Конюхов Владимир Ильич','konihov','12345678',2),(58,'Обухов Кирилл Витальевич','obuhovv','ef797c8118f02dfb649607dd5d3f8c7623048c9c063d532cc95c5ed7a898a64f',3),(59,'Камень Илья Иванович','kamennn','15e2b0d3c33891ebb0f1ef609ec419420c20e320ce94c65fbc8c3312448eb225',1);
/*!40000 ALTER TABLE `employee` ENABLE KEYS */;

-- 
-- Definition of supplier
-- 

DROP TABLE IF EXISTS `supplier`;
CREATE TABLE IF NOT EXISTS `supplier` (
  `SupplierID` int NOT NULL AUTO_INCREMENT,
  `SupplierName` varchar(405) NOT NULL,
  PRIMARY KEY (`SupplierID`)
) ENGINE=InnoDB AUTO_INCREMENT=55 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 
-- Dumping data for table supplier
-- 

/*!40000 ALTER TABLE `supplier` DISABLE KEYS */;
INSERT INTO `supplier`(`SupplierID`,`SupplierName`) VALUES(1,'ООО АвтоСнаб'),(2,'АО ТехноПром'),(3,'ООО ДетальТрейд'),(4,'ГК ПромПоставка'),(5,'ООО ИнтерЛогистик'),(6,'АО Компонент'),(7,'ООО Лидер-М'),(8,'ООО СнабИмпорт'),(9,'АО Вектор'),(10,'ООО ГлобалАвто'),(11,'ООО МегаТрейд'),(12,'АО ТехСервис'),(13,'ООО Партнер-Дистрибьюция'),(14,'ООО ПромРесурс'),(15,'АО АльянсГрупп'),(16,'ООО СпецЗапчасть'),(17,'ООО Прогресс'),(18,'АО ИнвестПром'),(19,'ООО Авангард'),(20,'ООО ТрейдМаркет'),(21,'АО Континент'),(22,'ООО ЕвроАвтоСнаб'),(23,'ООО Максимум'),(24,'АО Корпорация Деталь'),(25,'ООО ОптТорг'),(26,'ООО Спектр'),(27,'АО Орион'),(28,'ООО ТрансЛогистика'),(29,'ООО Магистраль'),(30,'АО РегионСнаб'),(31,'ООО ИмпортАвто'),(32,'ООО Феникс'),(33,'АО Атлант'),(34,'ООО АвтоДвижение'),(35,'ООО Прайм'),(36,'АО МеталлСнаб'),(37,'ООО Кронос'),(38,'ООО ДрайвОпт'),(39,'АО ЗенитСтрой'),(40,'ООО Сириус-М'),(41,'ООО Форвард'),(42,'АО ЭкспертПоставка'),(43,'ООО Кварц'),(44,'ООО АвтоИмпульс'),(45,'АО Рубин'),(46,'ООО Гамма'),(47,'ООО ВегаТрейдинг'),(48,'АО Магнат'),(49,'ООО СнабМастер'),(50,'ООО ЕвразияТрейд'),(52,'АО УРАЛСИБОР'),(53,'АО ЯЩЕН'),(54,'АО шлщ');
/*!40000 ALTER TABLE `supplier` ENABLE KEYS */;

-- 
-- Definition of product
-- 

DROP TABLE IF EXISTS `product`;
CREATE TABLE IF NOT EXISTS `product` (
  `ProductArticle` int NOT NULL,
  `ProductModelID` int NOT NULL,
  `ProductCost` int NOT NULL,
  `ProductSupplierID` int NOT NULL,
  `ProductVP` varchar(45) NOT NULL,
  `ProductSQ` int NOT NULL,
  `ProductImage` varchar(450) NOT NULL,
  `ProductDescription` varchar(805) NOT NULL,
  PRIMARY KEY (`ProductArticle`),
  KEY `ProductModelID_idx` (`ProductModelID`),
  KEY `ProductSupplierID_idx` (`ProductSupplierID`),
  CONSTRAINT `ProductModelID` FOREIGN KEY (`ProductModelID`) REFERENCES `model` (`ModelID`),
  CONSTRAINT `ProductSupplierID` FOREIGN KEY (`ProductSupplierID`) REFERENCES `supplier` (`SupplierID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 
-- Dumping data for table product
-- 

/*!40000 ALTER TABLE `product` DISABLE KEYS */;
INSERT INTO `product`(`ProductArticle`,`ProductModelID`,`ProductCost`,`ProductSupplierID`,`ProductVP`,`ProductSQ`,`ProductImage`,`ProductDescription`) VALUES(100001,1,1450000,1,'700',1,'yamaha_grizzly.jpg','Легендарный утилитарный квадроцикл для тяжелого бездорожья.'),(100002,2,1300000,3,'450',3,'yamaha_yfz450.jpg','Спортивный квадроцикл для соревнований и кроссовых трасс.'),(100003,3,980000,5,'250',5,'100003_2027-Yamaha-YZ250LC-EU-Icon_Blue-360-Degrees-001-03.jpg','Кроссовый мотоцикл профессионального уровня.'),(100004,4,1100000,10,'450',4,'100004_2027-Yamaha-WR450F-EU-Icon_Blue-360-Degrees-001-03.jpg','Хард-эндуро мотоцикл с ПТС для серьезных райдеров.'),(100005,5,1650000,12,'700',4,'yamaha_tenere.jpg','Популярный туристический эндуро для дальних путешествий.'),(100006,6,1350000,2,'500',1,'honda_foreman.jpg','Надежный рабочий квадроцикл с полным приводом.'),(100007,7,1050000,4,'450',4,'100007_ada08b9c7096f871816899faa4d88c08.png','Флагманский кроссовый мотоцикл от Honda.'),(100008,8,750000,6,'300',3,'100008_sxai0o4e65scnwinw65yrmb9jcrvgbui.png','Легкий и универсальный эндуро на каждый день.'),(100009,9,2100000,15,'1100',3,'honda_africa.jpg','Легендарный тур-эндуро для кругосветных маршрутов.'),(100010,10,1550000,7,'750',2,'kawasaki_brute.jpg','Мощный двухцилиндровый квадроцикл повышенной проходимости.'),(100011,11,950000,8,'250',7,'100011_cq5dam.thumbnail.600.600.png','Маневренный японский кроссовый тренажер для трека.'),(100012,12,1400000,11,'750',6,'suzuki_kingquad.jpg','Флагманский японский квадроцикл с отличной эргономикой.'),(100013,13,920000,14,'450',3,'100013_RM-Z450M6_YU1_Right_CGI_2400x1500.png','Проверенный временем кроссовый мотоцикл.'),(100014,14,1150000,16,'650',9,'100014_colors_ph01.jpg','Сбалансированный и комфортный дорожно-туристический эндуро.'),(100015,15,2750000,20,'1250',2,'hd_panamerica.jpg','Технологичный тяжелый туристический эндуро из США.'),(100016,16,6000000,9,'600',6,'arctic_cat_600.jpg','adb dvbdfvdafvfdavafsvfasvfvvfsva'),(100017,17,990000,21,'850',15,'100017_img-5019-layered-rezultat.jpg','Мощный российский квадроцикл в максимальной комплектации.'),(100018,18,320000,22,'400',20,'100018_enduro-400.jpg','Доступный отечественный эндуро для начинающих.'),(100019,19,750000,23,'650',11,'100019_kbkf0lba1ydx8qpq00ecyn5o0i0do39b.png','Утилитарный квадроцикл российского производства.'),(100020,20,3400000,25,'1300',3,'bmw_r1300gs.jpg','Эталон в классе тяжелых туристических эндуро.'),(100021,21,1950000,26,'850',5,'bmw_f850gs.jpg','Среднекубатурный премиальный туристический эндуро.'),(100022,22,920000,30,'600',17,'100022_sinyaya_ten_krasnye_pruzhiny.jpg','Универсальный квадроцикл, лидер продаж в своем классе.'),(100023,23,1450000,31,'1000',10,'2 превью.jpg','Топовый литровый квадроцикл для экстремальных поездок.'),(100024,24,1980000,32,'1000',4,'cfmoto_zforce1000.jpg','Спортивный багги (UTV) для скоростной езды.'),(100025,25,1850000,33,'1000',6,'cfmoto_uforce1000.jpg','Утилитарный багги с кабиной и самосвальным кузовом.'),(100026,26,32323,34,'450',26,'100026_450mt-touring-blue.png','Легкий и крайне популярный современный тур-эндуро.'),(100027,27,850000,35,'700',8,'100027_clx-700-black-new-768x498.png','Стильный нео-ретро мотоцикл для города и легкого бездорожья.'),(100028,28,866877,36,'300',0,'100028_7b2bd2cs-960.jpg','Легкий эндуро, идеально приспособленный для бездорожья.'),(100029,29,780000,37,'500',14,'100029_1052818786174-sx1920x1080i619938.jpg','Современный и оснащенный туристический эндуро.'),(100030,30,1150000,38,'450',5,'100030_PHO_BIKE_DET_KTM.png','Профессиональный готовый к гонкам кроссовый снаряд.'),(100031,31,1250000,39,'300',7,'ktm_300exc.jpg','Лучший двухтактный хард-эндуро мотоцикл в мире.'),(100032,32,2600000,40,'1300',2,'ktm_1290adv.jpg','Сверхмощный австрийский туристический эндуро.'),(100033,33,2450000,41,'930',3,'ducati_desertx.jpg','Премиальный пустынный эндуро с итальянским характером.'),(100034,34,2990000,42,'1150',0,'ducati_multistrada.jpg','Высокотехнологичный туристический мотоцикл мощностью 170 л.с.'),(100035,35,1580000,43,'660',4,'aprilia_tuareg.jpg','Прекрасно сбалансированный среднекубатурный эндуро.'),(100036,36,2950000,44,'1000',6,'brp_outlander.jpg','Премиальный грязевой квадроцикл, эталон мощности.'),(100037,37,2800000,45,'1000',3,'brp_renegade.jpg','Самый мощный спортивный полноприводный квадроцикл.'),(100038,38,4600000,46,'900',2,'brp_maverick_x3.jpg','Ультимативный спортивный багги для дюн и ралли-рейдов.'),(100039,39,3400000,47,'1000',3,'brp_traxter.jpg','Профессиональный утилитарный багги повышенной прочности.'),(100040,40,5800000,48,'1000',1,'brp_maverick_r.jpg','Новейший флагманский багги с мощностью 240 л.с.'),(100041,41,2350000,1,'1000',2,'yamaha_r1.jpg','Флагманский суперспорт от Yamaha, рожденный на треке.'),(100042,42,1450000,5,'890',1,'yamaha_mt09.jpg','Премиальный трехцилиндровый нейкед с взрывным характером.'),(100043,43,2900000,2,'1000',1,'honda_fireblade.jpg','Бескомпромиссный трековый снаряд серии Fireblade.'),(100044,44,1150000,6,'650',7,'honda_cb650r.jpg','Стильный четырехцилиндровый нейкед в стиле Neo Sports Cafe.'),(100045,45,2400000,7,'1000',3,'kawasaki_zx10r.jpg','Легендарный зеленый суперспорт, многократный чемпион WSBK.'),(100046,46,1300000,8,'948',5,'kawasaki_z900.jpg','Один из самых популярных мощных нейкедов в мире.'),(100047,47,2150000,11,'1000',2,'suzuki_gsxr.jpg','Классика японского мотостроения, мощный и сбалансированный Джиксер.'),(100048,48,3100000,25,'1000',2,'bmw_s1000rr.jpg','Технологичный немецкий супербайк с асимметричной ДНК.'),(100049,49,3950000,41,'1100',1,'ducati_panigale.jpg','Итальянское произведение искусства мощностью 214 л.с.'),(100050,50,890000,30,'800',11,'100050_800nk-black.png','Флагманский китайский нейкед на агрегатах KTM.'),(100223,21,920000,25,'0',17,'100223_github-logo-git-hub-icon-with-text-on-white-and-black-background-free-vector.jpg','Универсальный квадроцикл, лидер продаж в своем классе.'),(100232,49,32323,34,'0',26,'100232_bc6e0d346c245a1780281e14f1.jpg','Легкий и крайне популярный современный тур-эндуро.'),(102984,39,780000,32,'0',11,'102984_3627a12770574109954015ba1be89607.jpg','Утилитарный квадроцикл российского производства.'),(354356,52,600000,38,'0',5,'354356_s2_side_.png','hnhnhgdnhg');
/*!40000 ALTER TABLE `product` ENABLE KEYS */;

-- 
-- Definition of orderproduct
-- 

DROP TABLE IF EXISTS `orderproduct`;
CREATE TABLE IF NOT EXISTS `orderproduct` (
  `OrderProductID` int NOT NULL AUTO_INCREMENT,
  `OrderProductArticle` int NOT NULL,
  `OrderID` int NOT NULL,
  `OrderProductCount` int NOT NULL,
  `OrderProductFullPrice` int NOT NULL,
  PRIMARY KEY (`OrderProductID`),
  KEY `OrderProductArticle_idx` (`OrderProductArticle`),
  KEY `OrderID_idx` (`OrderID`),
  CONSTRAINT `OrderID` FOREIGN KEY (`OrderID`) REFERENCES `order` (`OrderID`),
  CONSTRAINT `OrderProductArticle` FOREIGN KEY (`OrderProductArticle`) REFERENCES `product` (`ProductArticle`)
) ENGINE=InnoDB AUTO_INCREMENT=373 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 
-- Dumping data for table orderproduct
-- 

/*!40000 ALTER TABLE `orderproduct` DISABLE KEYS */;
INSERT INTO `orderproduct`(`OrderProductID`,`OrderProductArticle`,`OrderID`,`OrderProductCount`,`OrderProductFullPrice`) VALUES(1,100001,1,1,1450000),(2,100006,2,2,2700000),(3,100011,3,1,950000),(4,100022,4,1,920000),(5,100036,5,1,2950000),(6,100003,6,2,1960000),(7,100008,7,1,750000),(8,100018,8,3,960000),(9,100026,9,1,760000),(10,100038,10,1,4600000),(11,100002,11,1,1300000),(12,100007,12,1,1050000),(13,100012,13,2,2800000),(14,100020,14,1,3400000),(15,100040,15,1,5800000),(16,100004,16,1,1100000),(17,100009,17,1,2100000),(18,100014,18,1,1150000),(19,100024,19,1,1980000),(20,100031,20,2,2500000),(21,100005,21,1,1650000),(22,100010,22,1,1550000),(23,100015,23,1,2750000),(24,100028,24,2,880000),(25,100033,25,1,2450000),(26,100013,26,1,920000),(27,100017,27,1,990000),(28,100021,28,1,1950000),(29,100029,29,1,780000),(30,100034,30,1,2990000),(31,100019,31,1,750000),(32,100023,32,1,1450000),(33,100030,33,1,1150000),(34,100035,34,1,1580000),(35,100037,35,1,2800000),(36,100001,36,2,2900000),(37,100006,37,1,1350000),(38,100011,38,1,950000),(39,100025,39,1,1850000),(40,100039,40,1,3400000),(41,100003,41,1,980000),(42,100008,42,2,1500000),(43,100014,43,1,1150000),(44,100027,44,1,850000),(45,100032,45,1,2600000),(46,100004,46,2,2200000),(47,100009,47,1,2100000),(48,100016,48,1,1280000),(49,100023,49,1,1450000),(50,100036,50,1,2950000),(51,100001,51,2,2900000),(52,100001,52,1,1450000),(53,100050,53,1,890000),(54,100001,54,1,1450000),(55,100042,54,2,2900000),(56,100001,55,1,1450000),(57,100006,55,2,2700000),(58,100010,55,2,3100000),(59,100042,56,1,1450000),(60,100034,56,2,5980000),(61,100039,56,1,3400000),(62,100005,57,1,1650000),(63,100005,58,1,1650000),(64,100003,59,1,980000),(364,100008,60,2,1500000),(365,100007,61,1,1050000),(366,100008,62,2,1500000),(367,100008,63,1,750000),(368,100006,64,1,1350000),(369,100008,65,2,1500000),(370,100008,66,2,1500000),(371,100003,67,2,1666000),(372,100003,68,2,1960000);
/*!40000 ALTER TABLE `orderproduct` ENABLE KEYS */;


/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;
/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;


-- Dump completed on 2026-12-10 23:59:07
-- Total time: 0:0:0:0:151 (d:h:m:s:ms)
