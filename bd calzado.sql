-- MySQL dump 10.13  Distrib 8.0.19, for Win64 (x86_64)
--
-- Host: localhost    Database: demo_db
-- ------------------------------------------------------
-- Server version	5.5.5-10.4.32-MariaDB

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
-- Table structure for table `calzado`
--

DROP TABLE IF EXISTS `calzado`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `calzado` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `id_tipo` int(11) NOT NULL,
  `nombre` varchar(100) NOT NULL,
  `marca` varchar(100) DEFAULT NULL,
  `talla` varchar(10) DEFAULT NULL,
  `color` varchar(50) DEFAULT NULL,
  `precio` decimal(10,2) DEFAULT NULL,
  `user_create` int(11) NOT NULL,
  `user_update` int(11) DEFAULT NULL,
  `date_created` timestamp NOT NULL DEFAULT current_timestamp(),
  `date_update` timestamp NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`id`),
  KEY `fk_calzado_tipo` (`id_tipo`),
  CONSTRAINT `fk_calzado_tipo` FOREIGN KEY (`id_tipo`) REFERENCES `calzado_tipo` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `calzado`
--

LOCK TABLES `calzado` WRITE;
/*!40000 ALTER TABLE `calzado` DISABLE KEYS */;
INSERT INTO `calzado` VALUES (1,1,'Air Max','Nike','42','Blanco',350.00,1,NULL,'2026-03-01 03:22:32',NULL),(2,2,'Oxford','Clarks','41','Negro',280.00,1,NULL,'2026-03-01 03:22:32',NULL),(3,3,'Stan Smith','Adidas','43','Verde',220.00,1,NULL,'2026-03-01 03:22:32',NULL),(4,3,'Bota','Calimod','40','Marrón',400.00,0,0,'2026-03-01 09:37:12',NULL);
/*!40000 ALTER TABLE `calzado` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `calzado_tipo`
--

DROP TABLE IF EXISTS `calzado_tipo`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `calzado_tipo` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `codigo` varchar(20) NOT NULL,
  `descripcion` varchar(50) NOT NULL,
  `user_create` int(11) NOT NULL,
  `user_update` int(11) DEFAULT NULL,
  `date_created` timestamp NOT NULL DEFAULT current_timestamp(),
  `date_update` timestamp NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `calzado_tipo`
--

LOCK TABLES `calzado_tipo` WRITE;
/*!40000 ALTER TABLE `calzado_tipo` DISABLE KEYS */;
INSERT INTO `calzado_tipo` VALUES (1,'DEP','Deportivo',1,NULL,'2026-03-01 03:22:29',NULL),(2,'FOR','Formal',1,NULL,'2026-03-01 03:22:29',NULL),(3,'CAS','Casual',1,NULL,'2026-03-01 03:22:29',NULL),(4,'BOT','Bota',1,NULL,'2026-03-01 03:22:29',NULL);
/*!40000 ALTER TABLE `calzado_tipo` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping routines for database 'demo_db'
--
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-02-28 23:47:51
