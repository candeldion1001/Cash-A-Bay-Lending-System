/*
SQLyog Community v13.3.1 (64 bit)
MySQL - 10.4.32-MariaDB : Database - cashabay_lending
*********************************************************************
*/

/*!40101 SET NAMES utf8 */;

/*!40101 SET SQL_MODE=''*/;

/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;
CREATE DATABASE /*!32312 IF NOT EXISTS*/`cashabay_lending` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci */;

USE `cashabay_lending`;

/*Table structure for table `app_migrations` */

DROP TABLE IF EXISTS `app_migrations`;

CREATE TABLE `app_migrations` (
  `migration_key` varchar(100) NOT NULL,
  `completed_at` datetime NOT NULL,
  PRIMARY KEY (`migration_key`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/*Data for the table `app_migrations` */

insert  into `app_migrations`(`migration_key`,`completed_at`) values 
('007_database_normalization','2026-12-16 01:13:27'),
('legacy_xml_v1','2026-12-08 08:33:11');

/*Table structure for table `borrower_blacklist` */

DROP TABLE IF EXISTS `borrower_blacklist`;

CREATE TABLE `borrower_blacklist` (
  `borrower_id` varchar(64) NOT NULL,
  `listed_at` datetime NOT NULL DEFAULT current_timestamp(),
  `reason` varchar(500) NOT NULL,
  PRIMARY KEY (`borrower_id`),
  CONSTRAINT `borrower_blacklist_ibfk_1` FOREIGN KEY (`borrower_id`) REFERENCES `borrowers` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/*Data for the table `borrower_blacklist` */

insert  into `borrower_blacklist`(`borrower_id`,`listed_at`,`reason`) values 
('b690bd219ff555fa8f1cf8146d6612dc','2026-11-03 09:14:00','Unresolved identity discrepancy on submitted documents.');

/*Table structure for table `borrower_details` */

DROP TABLE IF EXISTS `borrower_details`;

CREATE TABLE `borrower_details` (
  `borrower_id` varchar(64) NOT NULL,
  `employer` varchar(150) NOT NULL,
  `monthly_income` decimal(14,2) NOT NULL,
  `employed_since` date DEFAULT NULL,
  `vip` tinyint(1) NOT NULL DEFAULT 0,
  PRIMARY KEY (`borrower_id`),
  CONSTRAINT `borrower_details_ibfk_1` FOREIGN KEY (`borrower_id`) REFERENCES `borrowers` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/*Data for the table `borrower_details` */

insert  into `borrower_details`(`borrower_id`,`employer`,`monthly_income`,`employed_since`,`vip`) values 
('0462b88fc627596ab181a771efcafc62','Meridian Business Services',71500.00,'2016-08-21',1),
('0621fa3a1b9a54b5b21e9ba5e347b8fe','Vela Accounting Services',67000.00,'2017-08-07',1),
('0ad5579b70a65d2fa07197ac324bfd5a','Amihan Garments',29000.00,'2016-01-15',0),
('21737f807ddc548292bf37e20badac53','Luntian Dental Studio',32800.00,'2022-08-18',0),
('4320aa1495f85e60b62a83b06d6247bf','Sierra Electrical Services',63500.00,'2016-05-03',1),
('46799d5d5c2b592f8494f57336508564','Beacon IT Services',59000.00,'2024-10-20',0),
('5b82973c245a5277bae2865a41270ce5','Balangay Refrigeration',42000.00,'2016-05-16',0),
('6e532397c62a5e2ca32989f03edc3bfd','Dayap Furniture',35000.00,'2025-02-12',0),
('8870621b0c0651ae8bae58587b34a156','Luzon Office Supply',32700.00,'2015-07-26',0),
('90e4c4aaddf85932b1be9edcbf0def0d','Eastbank Hardware',44500.00,'2014-09-28',0),
('921e70a90a675692b3b2fdaf8e05687e','Northline Auto Works',45200.00,'2014-08-28',0),
('a89caa4a39d854e99c22ebebe77656e5','Mirasol Bakery',27600.00,'2014-11-04',0),
('ade3fc3868d7517ba54bee441a9c9b80','Biyahe Transport Services',38000.00,'2021-12-11',0),
('b14811d784a85455b7b4e8ad2cf27bfb','Hiraya Logistics',55000.00,'2021-09-06',1),
('b46a77be590951379289740c2ba5fa77','Mayumi Bookkeeping',38500.00,'2017-12-14',1),
('b690bd219ff555fa8f1cf8146d6612dc','Sampaguita Pharmacy',26500.00,'2015-09-13',0),
('bccbb5676785567d88a04d8cc0d8ebfe','Solano Design Studio',49000.00,'2021-05-27',0),
('dc9a1fdcf9045a7f88713f66a969a92b','Silangan Medical Supplies',41200.00,'2022-09-17',0),
('f9884cff2485567a9a08a3389ff5f8f2','Pandan Print House',36800.00,'2015-08-25',0),
('fff3f3cb87255e9dbfede8bb1ddfccb1','Lakeview Learning Center',31500.00,'2025-03-10',0);

/*Table structure for table `borrower_guarantors` */

DROP TABLE IF EXISTS `borrower_guarantors`;

CREATE TABLE `borrower_guarantors` (
  `borrower_id` varchar(64) NOT NULL,
  `position_no` int(11) NOT NULL,
  `full_name` varchar(100) NOT NULL,
  `contact` varchar(80) NOT NULL,
  PRIMARY KEY (`borrower_id`,`position_no`),
  CONSTRAINT `fk_guarantor_profile` FOREIGN KEY (`borrower_id`) REFERENCES `borrowers` (`id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/*Data for the table `borrower_guarantors` */

insert  into `borrower_guarantors`(`borrower_id`,`position_no`,`full_name`,`contact`) values 
('0462b88fc627596ab181a771efcafc62',1,'Noel Soriano','09XX XXX 5963'),
('0462b88fc627596ab181a771efcafc62',2,'Rafael Jacinto','09XX XXX 7214'),
('0621fa3a1b9a54b5b21e9ba5e347b8fe',1,'Felix Rosales','09XX XXX 8610'),
('0621fa3a1b9a54b5b21e9ba5e347b8fe',2,'Teresita Palma','09XX XXX 9448'),
('0ad5579b70a65d2fa07197ac324bfd5a',1,'Clara Alcantara','09XX XXX 1620'),
('4320aa1495f85e60b62a83b06d6247bf',1,'Patricia Dimaculangan','09XX XXX 1752'),
('46799d5d5c2b592f8494f57336508564',1,'Josef Abad','09XX XXX 1396'),
('6e532397c62a5e2ca32989f03edc3bfd',1,'Elisa Mendoza','09XX XXX 4603'),
('90e4c4aaddf85932b1be9edcbf0def0d',1,'Ariel Mercado','09XX XXX 4009'),
('921e70a90a675692b3b2fdaf8e05687e',1,'Rose Serrano','09XX XXX 9227'),
('a89caa4a39d854e99c22ebebe77656e5',1,'Marvin Macaraig','09XX XXX 2126'),
('ade3fc3868d7517ba54bee441a9c9b80',1,'Theresa Bautista','09XX XXX 5166'),
('b14811d784a85455b7b4e8ad2cf27bfb',1,'Irene Villaflor','09XX XXX 1428'),
('b14811d784a85455b7b4e8ad2cf27bfb',2,'Rafael Medina','09XX XXX 5357'),
('b46a77be590951379289740c2ba5fa77',1,'Liza Dizon','09XX XXX 7474'),
('bccbb5676785567d88a04d8cc0d8ebfe',1,'Daniel Ocampo','09XX XXX 2737'),
('dc9a1fdcf9045a7f88713f66a969a92b',1,'Edgar Cabral','09XX XXX 7709');

/*Table structure for table `borrowers` */

DROP TABLE IF EXISTS `borrowers`;

CREATE TABLE `borrowers` (
  `id` varchar(64) NOT NULL,
  `account_id` varchar(64) DEFAULT NULL,
  `full_name` varchar(100) NOT NULL,
  `phone` text DEFAULT NULL,
  `email` text DEFAULT NULL,
  `address` text DEFAULT NULL,
  `identification_type` varchar(50) DEFAULT NULL,
  `identification_number` text DEFAULT NULL,
  `created_at` datetime NOT NULL,
  `archived_at` datetime DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `account_id` (`account_id`),
  KEY `ix_borrowers_name` (`full_name`),
  CONSTRAINT `fk_borrowers_account` FOREIGN KEY (`account_id`) REFERENCES `user_accounts` (`id`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/*Data for the table `borrowers` */

insert  into `borrowers`(`id`,`account_id`,`full_name`,`phone`,`email`,`address`,`identification_type`,`identification_number`,`created_at`,`archived_at`) values 
('0462b88fc627596ab181a771efcafc62',NULL,'Nicole E. Soriano','09XX XXX 5455','nicole.soriano@example.com','28 Mahogany Street, Taguig','UMID','XXXX-XXXX-664512','2025-07-17 15:06:00',NULL),
('0621fa3a1b9a54b5b21e9ba5e347b8fe',NULL,'Beatriz T. Rosales','09XX XXX 3410','beatriz.rosales@example.com','80 Mabini Street, Makati','Passport','XXXX-XXXX-693006','2024-12-21 11:34:00',NULL),
('0ad5579b70a65d2fa07197ac324bfd5a',NULL,'Renato P. Alcantara','09XX XXX 1257','renato.alcantara@example.com','21 Acacia Street, Taytay','UMID','XXXX-XXXX-690904','2025-11-17 12:47:00',NULL),
('21737f807ddc548292bf37e20badac53',NULL,'Camille R. Estrella','09XX XXX 6253','camille.estrella@example.com','129 Rosal Street, Mandaluyong','UMID','XXXX-XXXX-402757','2025-08-15 15:30:00',NULL),
('4320aa1495f85e60b62a83b06d6247bf',NULL,'Paolo J. Dimaculangan','09XX XXX 2954','paolo.dimaculangan@example.com','40 Ilang-Ilang Street, Cainta','UMID','XXXX-XXXX-390390','2024-11-07 16:12:00',NULL),
('46799d5d5c2b592f8494f57336508564',NULL,'Ronald S. Abad','09XX XXX 8513','ronald.abad@example.com','101 Banaba Street, Mandaluyong','Philippine National ID','XXXX-XXXX-699433','2026-03-16 15:39:00',NULL),
('5b82973c245a5277bae2865a41270ce5',NULL,'Vincent K. Ramos','09XX XXX 4394','vincent.ramos@example.com','58 Acacia Street, Pasig','Passport','XXXX-XXXX-699845','2026-11-15 15:37:00',NULL),
('6e532397c62a5e2ca32989f03edc3bfd',NULL,'Danilo B. Mendoza','09XX XXX 3389','danilo.mendoza@example.com','119 Mahogany Street, Antipolo','UMID','XXXX-XXXX-813885','2026-11-08 14:08:00',NULL),
('7a320dbbe3d147fdbe8cf24a9768c49b','9bafaaa6eb7742b5811042268e6a4520','Dion Miranda Candel',NULL,NULL,NULL,NULL,NULL,'2026-12-17 04:26:11',NULL),
('8870621b0c0651ae8bae58587b34a156',NULL,'Erika M. Tolentino','09XX XXX 3180','erika.tolentino@example.com','23 Ilang-Ilang Street, Caloocan','UMID','XXXX-XXXX-718504','2026-11-16 12:51:00',NULL),
('90e4c4aaddf85932b1be9edcbf0def0d',NULL,'Adrian V. Mercado','09XX XXX 9860','adrian.mercado@example.com','152 Sampaguita Street, Pasig','Passport','XXXX-XXXX-681288','2025-01-10 11:53:00',NULL),
('921e70a90a675692b3b2fdaf8e05687e',NULL,'Miguel D. Serrano','09XX XXX 2814','miguel.serrano@example.com','56 Narra Street, San Juan','Philippine National ID','XXXX-XXXX-686532','2026-07-03 15:23:00',NULL),
('9feecb044b1e479d950df07f2d923402','a2e2f4cb7457419290bb3f78ab070ee8','Raph Altair','09491259577','d.candel.152837.tc@umindanao.edu.ph','Dun sa faraway Phase 2, Apokon','Philippine National ID','010010100101','2026-12-09 10:17:36',NULL),
('a89caa4a39d854e99c22ebebe77656e5',NULL,'Rina S. Macaraig','09XX XXX 5117','rina.macaraig@example.com','11 Mabini Street, Antipolo','Passport','XXXX-XXXX-225474','2025-09-05 14:44:00',NULL),
('ade3fc3868d7517ba54bee441a9c9b80',NULL,'Carlo N. Bautista','09XX XXX 5786','carlo.bautista@example.com','102 Ilang-Ilang Street, Pasay','Passport','XXXX-XXXX-466617','2026-11-08 11:44:00',NULL),
('b14811d784a85455b7b4e8ad2cf27bfb',NULL,'Joel A. Villaflor','09XX XXX 2867','joel.villaflor@example.com','148 Rosal Street, Quezon City','Passport','XXXX-XXXX-591045','2025-03-02 16:20:00',NULL),
('b46a77be590951379289740c2ba5fa77',NULL,'Isabela M. Dizon','09XX XXX 9017','isabela.dizon@example.com','151 Molave Street, Marikina','Philippine National ID','XXXX-XXXX-697945','2024-10-29 11:46:00',NULL),
('b690bd219ff555fa8f1cf8146d6612dc',NULL,'Lara P. Agustin','09XX XXX 8061','lara.agustin@example.com','114 Ilang-Ilang Street, Manila','Philippine National ID','XXXX-XXXX-253735','2026-10-24 12:05:00',NULL),
('bccbb5676785567d88a04d8cc0d8ebfe',NULL,'Jasmine L. Ocampo','09XX XXX 5683','jasmine.ocampo@example.com','100 Ilang-Ilang Street, Taguig','UMID','XXXX-XXXX-859593','2025-04-12 09:26:00',NULL),
('dc9a1fdcf9045a7f88713f66a969a92b',NULL,'Alyssa G. Cabral','09XX XXX 8898','alyssa.cabral@example.com','137 Narra Street, Marikina','UMID','XXXX-XXXX-730978','2025-12-08 10:33:00',NULL),
('f9884cff2485567a9a08a3389ff5f8f2',NULL,'Luis F. Manaloto','09XX XXX 8214','luis.manaloto@example.com','71 Mabini Street, Quezon City','UMID','XXXX-XXXX-798968','2026-12-14 12:07:00',NULL),
('fff3f3cb87255e9dbfede8bb1ddfccb1',NULL,'Faye C. Navarro','09XX XXX 1927','faye.navarro@example.com','140 Banaba Street, Pasig','Philippine National ID','XXXX-XXXX-823800','2026-11-29 16:33:00',NULL);

/*Table structure for table `lending_settings` */

DROP TABLE IF EXISTS `lending_settings`;

CREATE TABLE `lending_settings` (
  `id` int(11) NOT NULL,
  `officer_limit` decimal(14,2) NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/*Data for the table `lending_settings` */

insert  into `lending_settings`(`id`,`officer_limit`) values 
(1,50000.00);

/*Table structure for table `loan_application_document_reviews` */

DROP TABLE IF EXISTS `loan_application_document_reviews`;

CREATE TABLE `loan_application_document_reviews` (
  `application_id` varchar(64) NOT NULL,
  `document_name` varchar(120) NOT NULL,
  `verification_status` varchar(30) NOT NULL DEFAULT 'Pending',
  `verification_notes` varchar(500) DEFAULT NULL,
  `verified_at` datetime DEFAULT NULL,
  PRIMARY KEY (`application_id`,`document_name`),
  CONSTRAINT `fk_application_document_review` FOREIGN KEY (`application_id`, `document_name`) REFERENCES `loan_application_documents` (`application_id`, `document_name`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/*Data for the table `loan_application_document_reviews` */

insert  into `loan_application_document_reviews`(`application_id`,`document_name`,`verification_status`,`verification_notes`,`verified_at`) values 
('00eaf0da1cfd52bb87bffe6276a55058','Certificate of employment','Verified','Checked against the submitted copy.','2025-05-07 12:12:00'),
('00eaf0da1cfd52bb87bffe6276a55058','Government ID','Verified','Checked against the submitted copy.','2025-05-07 11:39:00'),
('00eaf0da1cfd52bb87bffe6276a55058','Recent payslips','Verified','Checked against the submitted copy.','2025-05-07 13:33:00'),
('0a44ad394ef75578a2586d36998b9f45','Government ID','Verified','Checked against the submitted copy.','2026-12-09 11:41:00'),
('0a44ad394ef75578a2586d36998b9f45','Proof of address','Verified','Checked against the submitted copy.','2026-12-09 13:48:00'),
('0a44ad394ef75578a2586d36998b9f45','Proof of income','Verified','Checked against the submitted copy.','2026-12-09 12:53:00'),
('0e86bb0cb4f658d4aafa3fc548030f10','Government ID','Verified','Checked against the submitted copy.','2026-06-27 11:26:00'),
('0e86bb0cb4f658d4aafa3fc548030f10','Proof of income','Verified','Checked against the submitted copy.','2026-06-27 12:43:00'),
('14d62bb727ff53119878eec426244f0b','Certificate of employment','Verified','Checked against the submitted copy.','2026-04-03 12:31:00'),
('14d62bb727ff53119878eec426244f0b','Government ID','Verified','Checked against the submitted copy.','2026-04-03 11:10:00'),
('14d62bb727ff53119878eec426244f0b','Recent payslips','Verified','Checked against the submitted copy.','2026-04-03 13:18:00'),
('1607ff04a1975a51bcbdbde7f9410bc3','Government ID','Verified','Checked against the submitted copy.','2026-12-08 11:53:00'),
('1607ff04a1975a51bcbdbde7f9410bc3','Proof of address','Verified','Checked against the submitted copy.','2026-12-08 13:41:00'),
('1607ff04a1975a51bcbdbde7f9410bc3','Proof of income','Verified','Checked against the submitted copy.','2026-12-08 12:25:00'),
('19ee1dd8aaa65afe9da1cd4de88b0466','Government ID','Verified','Checked against the submitted copy.','2026-05-01 11:23:00'),
('19ee1dd8aaa65afe9da1cd4de88b0466','Proof of address','Verified','Checked against the submitted copy.','2026-05-01 13:30:00'),
('19ee1dd8aaa65afe9da1cd4de88b0466','Proof of income','Verified','Checked against the submitted copy.','2026-05-01 12:19:00'),
('1a0a76cfa3e255aaadf4b01a7b715a05','Government ID','Needs Attention','Please submit a clearer copy for verification.','2026-11-18 11:34:00'),
('1a0a76cfa3e255aaadf4b01a7b715a05','Proof of income','Verified','Checked against the submitted copy.','2026-11-18 12:54:00'),
('1aeab6bdd6d058e48a5a1ce955af3715','Government ID','Verified','Checked against the submitted copy.','2026-01-05 11:40:00'),
('1aeab6bdd6d058e48a5a1ce955af3715','Proof of income','Verified','Checked against the submitted copy.','2026-01-05 12:26:00'),
('211f1ff0dda3531f81a267846918e944','Certificate of employment','Verified','Checked against the submitted copy.','2026-08-20 12:38:00'),
('211f1ff0dda3531f81a267846918e944','Government ID','Verified','Checked against the submitted copy.','2026-08-20 11:46:00'),
('211f1ff0dda3531f81a267846918e944','Recent payslips','Verified','Checked against the submitted copy.','2026-08-20 13:37:00'),
('247bef9e63a95d209e55fe095ab889b7','Certificate of employment','Verified','Checked against the submitted copy.','2026-07-09 12:33:00'),
('247bef9e63a95d209e55fe095ab889b7','Government ID','Verified','Checked against the submitted copy.','2026-07-09 11:47:00'),
('247bef9e63a95d209e55fe095ab889b7','Recent payslips','Verified','Checked against the submitted copy.','2026-07-09 13:35:00'),
('255c965481c3566c8d1ed4d956e5013f','Government ID','Pending',NULL,NULL),
('255c965481c3566c8d1ed4d956e5013f','Proof of income','Pending',NULL,NULL),
('25e71ac2967354cda3fa6c8f0c0603c6','Government ID','Verified','Checked against the submitted copy.','2025-10-02 11:38:00'),
('25e71ac2967354cda3fa6c8f0c0603c6','Proof of address','Verified','Checked against the submitted copy.','2025-10-02 13:35:00'),
('25e71ac2967354cda3fa6c8f0c0603c6','Proof of income','Verified','Checked against the submitted copy.','2025-10-02 12:20:00'),
('4d9cb15d589f50dcbd0bd081f4ecfcdc','Government ID','Verified','Checked against the submitted copy.','2025-02-07 11:52:00'),
('4d9cb15d589f50dcbd0bd081f4ecfcdc','Proof of address','Verified','Checked against the submitted copy.','2025-02-07 13:44:00'),
('4d9cb15d589f50dcbd0bd081f4ecfcdc','Proof of income','Verified','Checked against the submitted copy.','2025-02-07 12:18:00'),
('55c0f5c4c14e54648e0f81345d9fe512','Certificate of employment','Verified','Checked against the submitted copy.','2026-03-25 12:48:00'),
('55c0f5c4c14e54648e0f81345d9fe512','Government ID','Verified','Checked against the submitted copy.','2026-03-25 11:39:00'),
('55c0f5c4c14e54648e0f81345d9fe512','Recent payslips','Verified','Checked against the submitted copy.','2026-03-25 13:09:00'),
('6584b5aef81d5df0965e38308b1674b9','Government ID','Verified','Checked against the submitted copy.','2026-12-15 11:49:00'),
('6584b5aef81d5df0965e38308b1674b9','Proof of address','Pending',NULL,NULL),
('6584b5aef81d5df0965e38308b1674b9','Proof of income','Verified','Checked against the submitted copy.','2026-12-15 12:15:00'),
('6b7432f6cc5650a787be34a3515a14a3','Certificate of employment','Verified','Checked against the submitted copy.','2026-12-11 12:51:00'),
('6b7432f6cc5650a787be34a3515a14a3','Government ID','Verified','Checked against the submitted copy.','2026-12-11 11:26:00'),
('6b7432f6cc5650a787be34a3515a14a3','Recent payslips','Verified','Checked against the submitted copy.','2026-12-11 13:14:00'),
('76ed550b33415370b3602b17064404b5','Government ID','Verified','Checked against the submitted copy.','2026-06-11 11:54:00'),
('76ed550b33415370b3602b17064404b5','Proof of address','Verified','Checked against the submitted copy.','2026-06-11 13:49:00'),
('76ed550b33415370b3602b17064404b5','Proof of income','Verified','Checked against the submitted copy.','2026-06-11 12:48:00'),
('7f3c5bd133195fca83daa8e55cbdf594','Government ID','Verified','Checked against the submitted copy.','2025-08-14 11:31:00'),
('7f3c5bd133195fca83daa8e55cbdf594','Proof of address','Verified','Checked against the submitted copy.','2025-08-14 13:27:00'),
('7f3c5bd133195fca83daa8e55cbdf594','Proof of income','Verified','Checked against the submitted copy.','2025-08-14 12:46:00'),
('800c2779eebd5bedab54bcc0d964a8f4','Government ID','Verified','Checked against the submitted copy.','2026-03-08 11:13:00'),
('800c2779eebd5bedab54bcc0d964a8f4','Proof of address','Verified','Checked against the submitted copy.','2026-03-08 13:37:00'),
('800c2779eebd5bedab54bcc0d964a8f4','Proof of income','Verified','Checked against the submitted copy.','2026-03-08 12:14:00'),
('810fb84c8f665121b5a09eeac596d332','Government ID','Needs Attention','Please submit a clearer copy for verification.','2026-10-27 11:52:00'),
('810fb84c8f665121b5a09eeac596d332','Proof of address','Verified','Checked against the submitted copy.','2026-10-27 13:43:00'),
('810fb84c8f665121b5a09eeac596d332','Proof of income','Verified','Checked against the submitted copy.','2026-10-27 12:10:00'),
('909f7b52344f5684bfd518e797a03d0a','Government ID','Verified','Checked against the submitted copy.','2026-12-04 11:27:00'),
('909f7b52344f5684bfd518e797a03d0a','Proof of income','Verified','Checked against the submitted copy.','2026-12-04 12:54:00'),
('9e4bcf50e41858b59f90e696f5efd5a4','Certificate of employment','Verified','Checked against the submitted copy.','2025-04-01 12:44:00'),
('9e4bcf50e41858b59f90e696f5efd5a4','Government ID','Verified','Checked against the submitted copy.','2025-04-01 11:43:00'),
('9e4bcf50e41858b59f90e696f5efd5a4','Recent payslips','Verified','Checked against the submitted copy.','2025-04-01 13:33:00'),
('a051b413d4e4568cb7bb0ae317b00250','Government ID','Verified','Checked against the submitted copy.','2026-11-16 11:38:00'),
('a051b413d4e4568cb7bb0ae317b00250','Proof of address','Verified','Checked against the submitted copy.','2026-11-16 13:48:00'),
('a051b413d4e4568cb7bb0ae317b00250','Proof of income','Verified','Checked against the submitted copy.','2026-11-16 12:16:00'),
('a3ce2fc8af9e5523819f7eabb22c6004','Certificate of employment','Verified','Checked against the submitted copy.','2025-01-22 12:09:00'),
('a3ce2fc8af9e5523819f7eabb22c6004','Government ID','Verified','Checked against the submitted copy.','2025-01-22 11:24:00'),
('a3ce2fc8af9e5523819f7eabb22c6004','Recent payslips','Verified','Checked against the submitted copy.','2025-01-22 13:33:00'),
('aa3146f057ed516b9023ff9f34c1d823','Government ID','Verified','Checked against the submitted copy.','2024-11-14 11:10:00'),
('aa3146f057ed516b9023ff9f34c1d823','Proof of income','Verified','Checked against the submitted copy.','2024-11-14 12:51:00'),
('b91a959d4b6e559cbbd5e11c26908353','Certificate of employment','Needs Attention','Please submit a clearer copy for verification.','2026-12-14 12:16:00'),
('b91a959d4b6e559cbbd5e11c26908353','Government ID','Verified','Checked against the submitted copy.','2026-12-14 11:42:00'),
('b91a959d4b6e559cbbd5e11c26908353','Recent payslips','Pending',NULL,NULL),
('d198b98d2ae85700a420d86bd8cc4646','Government ID','Pending',NULL,NULL),
('e71ae055b1ca593abf364edf3ef03e96','Government ID','Pending',NULL,NULL),
('e71ae055b1ca593abf364edf3ef03e96','Proof of income','Pending',NULL,NULL),
('eac1e8b7e50b5dfb86809f266ce83ad0','Government ID','Verified','Checked against the submitted copy.','2025-09-17 11:30:00'),
('eac1e8b7e50b5dfb86809f266ce83ad0','Proof of income','Verified','Checked against the submitted copy.','2025-09-17 12:40:00'),
('ef042a9ef3165108b2176e3b92d02ef8','Government ID','Verified','Checked against the submitted copy.','2024-11-27 11:37:00'),
('ef042a9ef3165108b2176e3b92d02ef8','Proof of address','Verified','Checked against the submitted copy.','2024-11-27 13:39:00'),
('ef042a9ef3165108b2176e3b92d02ef8','Proof of income','Verified','Checked against the submitted copy.','2024-11-27 12:43:00'),
('f7222256669a5b4cad81483c06082754','Government ID','Verified','Checked against the submitted copy.','2026-08-29 11:38:00'),
('f7222256669a5b4cad81483c06082754','Proof of income','Verified','Checked against the submitted copy.','2026-08-29 12:50:00'),
('fa43d516a37f555d998970e75d307b9c','Government ID','Verified','Checked against the submitted copy.','2025-12-10 11:20:00'),
('fa43d516a37f555d998970e75d307b9c','Proof of income','Verified','Checked against the submitted copy.','2025-12-10 12:27:00');

/*Table structure for table `loan_application_documents` */

DROP TABLE IF EXISTS `loan_application_documents`;

CREATE TABLE `loan_application_documents` (
  `application_id` varchar(64) NOT NULL,
  `document_name` varchar(120) NOT NULL,
  PRIMARY KEY (`application_id`,`document_name`),
  CONSTRAINT `fk_application_documents_application` FOREIGN KEY (`application_id`) REFERENCES `loan_applications` (`id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/*Data for the table `loan_application_documents` */

insert  into `loan_application_documents`(`application_id`,`document_name`) values 
('00eaf0da1cfd52bb87bffe6276a55058','Certificate of employment'),
('00eaf0da1cfd52bb87bffe6276a55058','Government ID'),
('00eaf0da1cfd52bb87bffe6276a55058','Recent payslips'),
('0a44ad394ef75578a2586d36998b9f45','Government ID'),
('0a44ad394ef75578a2586d36998b9f45','Proof of address'),
('0a44ad394ef75578a2586d36998b9f45','Proof of income'),
('0e86bb0cb4f658d4aafa3fc548030f10','Government ID'),
('0e86bb0cb4f658d4aafa3fc548030f10','Proof of income'),
('14d62bb727ff53119878eec426244f0b','Certificate of employment'),
('14d62bb727ff53119878eec426244f0b','Government ID'),
('14d62bb727ff53119878eec426244f0b','Recent payslips'),
('1607ff04a1975a51bcbdbde7f9410bc3','Government ID'),
('1607ff04a1975a51bcbdbde7f9410bc3','Proof of address'),
('1607ff04a1975a51bcbdbde7f9410bc3','Proof of income'),
('19ee1dd8aaa65afe9da1cd4de88b0466','Government ID'),
('19ee1dd8aaa65afe9da1cd4de88b0466','Proof of address'),
('19ee1dd8aaa65afe9da1cd4de88b0466','Proof of income'),
('1a0a76cfa3e255aaadf4b01a7b715a05','Government ID'),
('1a0a76cfa3e255aaadf4b01a7b715a05','Proof of income'),
('1aeab6bdd6d058e48a5a1ce955af3715','Government ID'),
('1aeab6bdd6d058e48a5a1ce955af3715','Proof of income'),
('211f1ff0dda3531f81a267846918e944','Certificate of employment'),
('211f1ff0dda3531f81a267846918e944','Government ID'),
('211f1ff0dda3531f81a267846918e944','Recent payslips'),
('247bef9e63a95d209e55fe095ab889b7','Certificate of employment'),
('247bef9e63a95d209e55fe095ab889b7','Government ID'),
('247bef9e63a95d209e55fe095ab889b7','Recent payslips'),
('255c965481c3566c8d1ed4d956e5013f','Government ID'),
('255c965481c3566c8d1ed4d956e5013f','Proof of income'),
('25e71ac2967354cda3fa6c8f0c0603c6','Government ID'),
('25e71ac2967354cda3fa6c8f0c0603c6','Proof of address'),
('25e71ac2967354cda3fa6c8f0c0603c6','Proof of income'),
('4d9cb15d589f50dcbd0bd081f4ecfcdc','Government ID'),
('4d9cb15d589f50dcbd0bd081f4ecfcdc','Proof of address'),
('4d9cb15d589f50dcbd0bd081f4ecfcdc','Proof of income'),
('55c0f5c4c14e54648e0f81345d9fe512','Certificate of employment'),
('55c0f5c4c14e54648e0f81345d9fe512','Government ID'),
('55c0f5c4c14e54648e0f81345d9fe512','Recent payslips'),
('6584b5aef81d5df0965e38308b1674b9','Government ID'),
('6584b5aef81d5df0965e38308b1674b9','Proof of address'),
('6584b5aef81d5df0965e38308b1674b9','Proof of income'),
('6b7432f6cc5650a787be34a3515a14a3','Certificate of employment'),
('6b7432f6cc5650a787be34a3515a14a3','Government ID'),
('6b7432f6cc5650a787be34a3515a14a3','Recent payslips'),
('76ed550b33415370b3602b17064404b5','Government ID'),
('76ed550b33415370b3602b17064404b5','Proof of address'),
('76ed550b33415370b3602b17064404b5','Proof of income'),
('7f3c5bd133195fca83daa8e55cbdf594','Government ID'),
('7f3c5bd133195fca83daa8e55cbdf594','Proof of address'),
('7f3c5bd133195fca83daa8e55cbdf594','Proof of income'),
('800c2779eebd5bedab54bcc0d964a8f4','Government ID'),
('800c2779eebd5bedab54bcc0d964a8f4','Proof of address'),
('800c2779eebd5bedab54bcc0d964a8f4','Proof of income'),
('810fb84c8f665121b5a09eeac596d332','Government ID'),
('810fb84c8f665121b5a09eeac596d332','Proof of address'),
('810fb84c8f665121b5a09eeac596d332','Proof of income'),
('82320984b664447e800ac013a7d54fc4','Government ID'),
('82320984b664447e800ac013a7d54fc4','Proof of income'),
('909f7b52344f5684bfd518e797a03d0a','Government ID'),
('909f7b52344f5684bfd518e797a03d0a','Proof of income'),
('9e4bcf50e41858b59f90e696f5efd5a4','Certificate of employment'),
('9e4bcf50e41858b59f90e696f5efd5a4','Government ID'),
('9e4bcf50e41858b59f90e696f5efd5a4','Recent payslips'),
('a051b413d4e4568cb7bb0ae317b00250','Government ID'),
('a051b413d4e4568cb7bb0ae317b00250','Proof of address'),
('a051b413d4e4568cb7bb0ae317b00250','Proof of income'),
('a3ce2fc8af9e5523819f7eabb22c6004','Certificate of employment'),
('a3ce2fc8af9e5523819f7eabb22c6004','Government ID'),
('a3ce2fc8af9e5523819f7eabb22c6004','Recent payslips'),
('aa3146f057ed516b9023ff9f34c1d823','Government ID'),
('aa3146f057ed516b9023ff9f34c1d823','Proof of income'),
('b91a959d4b6e559cbbd5e11c26908353','Certificate of employment'),
('b91a959d4b6e559cbbd5e11c26908353','Government ID'),
('b91a959d4b6e559cbbd5e11c26908353','Recent payslips'),
('c5c9f2442f4e4e6bbbf90e28671b14d7','Government ID'),
('c5c9f2442f4e4e6bbbf90e28671b14d7','Proof of income'),
('d198b98d2ae85700a420d86bd8cc4646','Government ID'),
('e71ae055b1ca593abf364edf3ef03e96','Government ID'),
('e71ae055b1ca593abf364edf3ef03e96','Proof of income'),
('eac1e8b7e50b5dfb86809f266ce83ad0','Government ID'),
('eac1e8b7e50b5dfb86809f266ce83ad0','Proof of income'),
('ef042a9ef3165108b2176e3b92d02ef8','Government ID'),
('ef042a9ef3165108b2176e3b92d02ef8','Proof of address'),
('ef042a9ef3165108b2176e3b92d02ef8','Proof of income'),
('f7222256669a5b4cad81483c06082754','Government ID'),
('f7222256669a5b4cad81483c06082754','Proof of income'),
('fa43d516a37f555d998970e75d307b9c','Government ID'),
('fa43d516a37f555d998970e75d307b9c','Proof of income');

/*Table structure for table `loan_application_status_history` */

DROP TABLE IF EXISTS `loan_application_status_history`;

CREATE TABLE `loan_application_status_history` (
  `id` bigint(20) NOT NULL AUTO_INCREMENT,
  `application_id` varchar(64) NOT NULL,
  `previous_status` varchar(30) DEFAULT NULL,
  `new_status` varchar(30) NOT NULL,
  `changed_at` datetime NOT NULL,
  `notes` varchar(1000) DEFAULT NULL,
  PRIMARY KEY (`id`),
  KEY `ix_application_history` (`application_id`,`changed_at`),
  CONSTRAINT `fk_application_status_history` FOREIGN KEY (`application_id`) REFERENCES `loan_applications` (`id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=139 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/*Data for the table `loan_application_status_history` */

insert  into `loan_application_status_history`(`id`,`application_id`,`previous_status`,`new_status`,`changed_at`,`notes`) values 
(1,'82320984b664447e800ac013a7d54fc4','Pending','Approved','2026-12-13 00:28:01',''),
(2,'82320984b664447e800ac013a7d54fc4','Approved','Under Review','2026-12-13 00:28:05',''),
(3,'a5d9a91495eb4512be05ee5850350639','Under Review','Approved','2026-12-13 00:37:59',''),
(4,'a5d9a91495eb4512be05ee5850350639','Approved','Active','2026-12-13 19:47:07','Disbursement DIS-20261213-53E460 recorded by CashABay Admin.'),
(5,'aa3146f057ed516b9023ff9f34c1d823',NULL,'Pending','2024-11-13 14:50:00','Application submitted.'),
(6,'aa3146f057ed516b9023ff9f34c1d823','Pending','Under Review','2024-11-14 09:21:00','Income and supporting documents under review.'),
(7,'aa3146f057ed516b9023ff9f34c1d823','Under Review','Approved','2024-11-16 10:32:00','Income and repayment capacity verified.'),
(8,'aa3146f057ed516b9023ff9f34c1d823','Approved','Active','2024-11-21 13:46:00','Disbursement DIS-20241121-7832C5 recorded by Mara Villanueva.'),
(9,'aa3146f057ed516b9023ff9f34c1d823','Active','Paid','2025-05-21 12:50:10','Final installment received.'),
(10,'4d9cb15d589f50dcbd0bd081f4ecfcdc',NULL,'Pending','2025-02-06 09:13:00','Application submitted.'),
(11,'4d9cb15d589f50dcbd0bd081f4ecfcdc','Pending','Under Review','2025-02-07 09:41:00','Income and supporting documents under review.'),
(12,'4d9cb15d589f50dcbd0bd081f4ecfcdc','Under Review','Approved','2025-02-09 15:31:00','Income and repayment capacity verified.'),
(13,'4d9cb15d589f50dcbd0bd081f4ecfcdc','Approved','Active','2025-02-14 09:40:00','Disbursement DIS-20250214-041095 recorded by Jerome Castillo.'),
(14,'4d9cb15d589f50dcbd0bd081f4ecfcdc','Active','Paid','2026-02-14 14:13:10','Final installment received.'),
(15,'eac1e8b7e50b5dfb86809f266ce83ad0',NULL,'Pending','2025-09-16 16:46:00','Application submitted.'),
(16,'eac1e8b7e50b5dfb86809f266ce83ad0','Pending','Under Review','2025-09-17 09:18:00','Income and supporting documents under review.'),
(17,'eac1e8b7e50b5dfb86809f266ce83ad0','Under Review','Approved','2025-09-19 13:26:00','Income and repayment capacity verified.'),
(18,'eac1e8b7e50b5dfb86809f266ce83ad0','Approved','Active','2025-09-24 16:52:00','Disbursement DIS-20250924-2F198F recorded by Jerome Castillo.'),
(19,'eac1e8b7e50b5dfb86809f266ce83ad0','Active','Paid','2026-03-24 13:40:10','Final installment received.'),
(20,'9e4bcf50e41858b59f90e696f5efd5a4',NULL,'Pending','2025-03-31 12:31:00','Application submitted.'),
(21,'9e4bcf50e41858b59f90e696f5efd5a4','Pending','Under Review','2025-04-01 09:08:00','Income and supporting documents under review.'),
(22,'9e4bcf50e41858b59f90e696f5efd5a4','Under Review','Pending Level 2 Approval','2025-04-02 16:52:00','Officer recommendation submitted for final approval.'),
(23,'9e4bcf50e41858b59f90e696f5efd5a4','Pending Level 2 Approval','Approved','2025-04-04 12:23:00','Income and repayment capacity verified.'),
(24,'9e4bcf50e41858b59f90e696f5efd5a4','Approved','Active','2025-04-09 11:45:00','Disbursement DIS-20250409-FF4ED6 recorded by Jerome Castillo.'),
(25,'9e4bcf50e41858b59f90e696f5efd5a4','Active','Paid','2025-10-04 11:46:10','Early settlement received.'),
(26,'25e71ac2967354cda3fa6c8f0c0603c6',NULL,'Pending','2025-10-01 11:05:00','Application submitted.'),
(27,'25e71ac2967354cda3fa6c8f0c0603c6','Pending','Under Review','2025-10-02 09:51:00','Income and supporting documents under review.'),
(28,'25e71ac2967354cda3fa6c8f0c0603c6','Under Review','Approved','2025-10-04 12:23:00','Income and repayment capacity verified.'),
(29,'25e71ac2967354cda3fa6c8f0c0603c6','Approved','Active','2025-10-08 11:47:00','Disbursement DIS-20251008-5E071D recorded by Jerome Castillo.'),
(30,'25e71ac2967354cda3fa6c8f0c0603c6','Active','Paid','2026-04-08 15:25:10','Final installment received.'),
(31,'ef042a9ef3165108b2176e3b92d02ef8',NULL,'Pending','2024-11-26 16:16:00','Application submitted.'),
(32,'ef042a9ef3165108b2176e3b92d02ef8','Pending','Under Review','2024-11-27 09:51:00','Income and supporting documents under review.'),
(33,'ef042a9ef3165108b2176e3b92d02ef8','Under Review','Approved','2024-11-29 13:47:00','Income and repayment capacity verified.'),
(34,'ef042a9ef3165108b2176e3b92d02ef8','Approved','Active','2024-12-05 13:42:00','Disbursement DIS-20241205-020113 recorded by Mara Villanueva.'),
(35,'ef042a9ef3165108b2176e3b92d02ef8','Active','Paid','2025-12-05 12:20:10','Final installment received.'),
(36,'00eaf0da1cfd52bb87bffe6276a55058',NULL,'Pending','2025-05-06 12:45:00','Application submitted.'),
(37,'00eaf0da1cfd52bb87bffe6276a55058','Pending','Under Review','2025-05-07 09:48:00','Income and supporting documents under review.'),
(38,'00eaf0da1cfd52bb87bffe6276a55058','Under Review','Pending Level 2 Approval','2025-05-08 12:31:00','Officer recommendation submitted for final approval.'),
(39,'00eaf0da1cfd52bb87bffe6276a55058','Pending Level 2 Approval','Approved','2025-05-10 13:54:00','Income and repayment capacity verified.'),
(40,'00eaf0da1cfd52bb87bffe6276a55058','Approved','Active','2025-05-12 15:42:00','Disbursement DIS-20250512-8F3BB5 recorded by Jerome Castillo.'),
(41,'00eaf0da1cfd52bb87bffe6276a55058','Active','Paid','2026-05-12 09:22:10','Final installment received.'),
(42,'fa43d516a37f555d998970e75d307b9c',NULL,'Pending','2025-12-09 16:40:00','Application submitted.'),
(43,'fa43d516a37f555d998970e75d307b9c','Pending','Under Review','2025-12-10 09:39:00','Income and supporting documents under review.'),
(44,'fa43d516a37f555d998970e75d307b9c','Under Review','Approved','2025-12-12 11:10:00','Income and repayment capacity verified.'),
(45,'fa43d516a37f555d998970e75d307b9c','Approved','Active','2025-12-17 13:09:00','Disbursement DIS-20251217-A8DE83 recorded by Jerome Castillo.'),
(46,'fa43d516a37f555d998970e75d307b9c','Active','Paid','2026-06-17 10:54:10','Final installment received.'),
(47,'a3ce2fc8af9e5523819f7eabb22c6004',NULL,'Pending','2025-01-21 13:09:00','Application submitted.'),
(48,'a3ce2fc8af9e5523819f7eabb22c6004','Pending','Under Review','2025-01-22 09:47:00','Income and supporting documents under review.'),
(49,'a3ce2fc8af9e5523819f7eabb22c6004','Under Review','Pending Level 2 Approval','2025-01-23 11:29:00','Officer recommendation submitted for final approval.'),
(50,'a3ce2fc8af9e5523819f7eabb22c6004','Pending Level 2 Approval','Approved','2025-01-25 10:07:00','Income and repayment capacity verified.'),
(51,'a3ce2fc8af9e5523819f7eabb22c6004','Approved','Active','2025-01-27 11:47:00','Disbursement DIS-20250127-286A91 recorded by Jerome Castillo.'),
(52,'a3ce2fc8af9e5523819f7eabb22c6004','Active','Paid','2025-10-22 09:49:10','Early settlement received.'),
(53,'1aeab6bdd6d058e48a5a1ce955af3715',NULL,'Pending','2026-01-04 15:50:00','Application submitted.'),
(54,'1aeab6bdd6d058e48a5a1ce955af3715','Pending','Under Review','2026-01-05 09:20:00','Income and supporting documents under review.'),
(55,'1aeab6bdd6d058e48a5a1ce955af3715','Under Review','Approved','2026-01-07 16:16:00','Income and repayment capacity verified.'),
(56,'1aeab6bdd6d058e48a5a1ce955af3715','Approved','Active','2026-01-10 14:20:00','Disbursement DIS-20260110-00B9F4 recorded by Mara Villanueva.'),
(57,'1aeab6bdd6d058e48a5a1ce955af3715','Active','Paid','2026-07-10 09:22:10','Final installment received.'),
(58,'7f3c5bd133195fca83daa8e55cbdf594',NULL,'Pending','2025-08-13 14:32:00','Application submitted.'),
(59,'7f3c5bd133195fca83daa8e55cbdf594','Pending','Under Review','2025-08-14 09:13:00','Income and supporting documents under review.'),
(60,'7f3c5bd133195fca83daa8e55cbdf594','Under Review','Pending Level 2 Approval','2025-08-15 10:52:00','Officer recommendation submitted for final approval.'),
(61,'7f3c5bd133195fca83daa8e55cbdf594','Pending Level 2 Approval','Approved','2025-08-17 12:20:00','Income and repayment capacity verified.'),
(62,'7f3c5bd133195fca83daa8e55cbdf594','Approved','Active','2025-08-20 12:18:00','Disbursement DIS-20250820-72A0E8 recorded by Mara Villanueva.'),
(63,'7f3c5bd133195fca83daa8e55cbdf594','Active','Paid','2026-08-20 13:19:10','Final installment received.'),
(64,'14d62bb727ff53119878eec426244f0b',NULL,'Pending','2026-04-02 14:30:00','Application submitted.'),
(65,'14d62bb727ff53119878eec426244f0b','Pending','Under Review','2026-04-03 09:35:00','Income and supporting documents under review.'),
(66,'14d62bb727ff53119878eec426244f0b','Under Review','Approved','2026-04-05 12:38:00','Income and repayment capacity verified.'),
(67,'14d62bb727ff53119878eec426244f0b','Approved','Active','2026-04-11 12:18:00','Disbursement DIS-20260411-EC13A0 recorded by Jerome Castillo.'),
(68,'14d62bb727ff53119878eec426244f0b','Active','Paid','2026-10-11 14:51:10','Final installment received.'),
(69,'76ed550b33415370b3602b17064404b5',NULL,'Pending','2026-06-10 16:43:00','Application submitted.'),
(70,'76ed550b33415370b3602b17064404b5','Pending','Under Review','2026-06-11 09:25:00','Income and supporting documents under review.'),
(71,'76ed550b33415370b3602b17064404b5','Under Review','Approved','2026-06-13 09:09:00','Income and repayment capacity verified.'),
(72,'76ed550b33415370b3602b17064404b5','Approved','Active','2026-06-16 09:35:00','Disbursement DIS-20260616-8DF5B9 recorded by Mara Villanueva.'),
(73,'211f1ff0dda3531f81a267846918e944',NULL,'Pending','2026-08-19 10:48:00','Application submitted.'),
(74,'211f1ff0dda3531f81a267846918e944','Pending','Under Review','2026-08-20 09:20:00','Income and supporting documents under review.'),
(75,'211f1ff0dda3531f81a267846918e944','Under Review','Pending Level 2 Approval','2026-08-21 11:54:00','Officer recommendation submitted for final approval.'),
(76,'211f1ff0dda3531f81a267846918e944','Pending Level 2 Approval','Approved','2026-08-23 11:36:00','Income and repayment capacity verified.'),
(77,'211f1ff0dda3531f81a267846918e944','Approved','Active','2026-08-25 13:33:00','Disbursement DIS-20260825-F47811 recorded by Mara Villanueva.'),
(78,'f7222256669a5b4cad81483c06082754',NULL,'Pending','2026-08-28 16:54:00','Application submitted.'),
(79,'f7222256669a5b4cad81483c06082754','Pending','Under Review','2026-08-29 09:50:00','Income and supporting documents under review.'),
(80,'f7222256669a5b4cad81483c06082754','Under Review','Approved','2026-08-31 13:24:00','Income and repayment capacity verified.'),
(81,'f7222256669a5b4cad81483c06082754','Approved','Active','2026-09-05 16:49:00','Disbursement DIS-20260905-E400AC recorded by Mara Villanueva.'),
(82,'55c0f5c4c14e54648e0f81345d9fe512',NULL,'Pending','2026-03-24 11:22:00','Application submitted.'),
(83,'55c0f5c4c14e54648e0f81345d9fe512','Pending','Under Review','2026-03-25 09:45:00','Income and supporting documents under review.'),
(84,'55c0f5c4c14e54648e0f81345d9fe512','Under Review','Pending Level 2 Approval','2026-03-26 13:45:00','Officer recommendation submitted for final approval.'),
(85,'55c0f5c4c14e54648e0f81345d9fe512','Pending Level 2 Approval','Approved','2026-03-28 16:17:00','Income and repayment capacity verified.'),
(86,'55c0f5c4c14e54648e0f81345d9fe512','Approved','Active','2026-04-02 09:45:00','Disbursement DIS-20260402-B862EA recorded by Mara Villanueva.'),
(87,'0e86bb0cb4f658d4aafa3fc548030f10',NULL,'Pending','2026-06-26 09:50:00','Application submitted.'),
(88,'0e86bb0cb4f658d4aafa3fc548030f10','Pending','Under Review','2026-06-27 09:35:00','Income and supporting documents under review.'),
(89,'0e86bb0cb4f658d4aafa3fc548030f10','Under Review','Approved','2026-06-29 15:05:00','Income and repayment capacity verified.'),
(90,'0e86bb0cb4f658d4aafa3fc548030f10','Approved','Active','2026-07-03 16:15:00','Disbursement DIS-20260703-CD2BC9 recorded by Jerome Castillo.'),
(91,'a051b413d4e4568cb7bb0ae317b00250',NULL,'Pending','2026-11-15 10:16:00','Application submitted.'),
(92,'a051b413d4e4568cb7bb0ae317b00250','Pending','Under Review','2026-11-16 09:27:00','Income and supporting documents under review.'),
(93,'a051b413d4e4568cb7bb0ae317b00250','Under Review','Pending Level 2 Approval','2026-11-17 15:46:00','Officer recommendation submitted for final approval.'),
(94,'a051b413d4e4568cb7bb0ae317b00250','Pending Level 2 Approval','Approved','2026-11-19 16:32:00','Income and repayment capacity verified.'),
(95,'a051b413d4e4568cb7bb0ae317b00250','Approved','Active','2026-11-22 11:50:00','Disbursement DIS-20261122-F3B20E recorded by Jerome Castillo.'),
(96,'800c2779eebd5bedab54bcc0d964a8f4',NULL,'Pending','2026-03-07 16:53:00','Application submitted.'),
(97,'800c2779eebd5bedab54bcc0d964a8f4','Pending','Under Review','2026-03-08 09:35:00','Income and supporting documents under review.'),
(98,'800c2779eebd5bedab54bcc0d964a8f4','Under Review','Approved','2026-03-10 11:39:00','Income and repayment capacity verified.'),
(99,'800c2779eebd5bedab54bcc0d964a8f4','Approved','Active','2026-03-16 14:36:00','Disbursement DIS-20260316-6E1F52 recorded by Mara Villanueva.'),
(100,'19ee1dd8aaa65afe9da1cd4de88b0466',NULL,'Pending','2026-04-30 13:05:00','Application submitted.'),
(101,'19ee1dd8aaa65afe9da1cd4de88b0466','Pending','Under Review','2026-05-01 09:19:00','Income and supporting documents under review.'),
(102,'19ee1dd8aaa65afe9da1cd4de88b0466','Under Review','Approved','2026-05-03 16:21:00','Income and repayment capacity verified.'),
(103,'19ee1dd8aaa65afe9da1cd4de88b0466','Approved','Active','2026-05-08 09:14:00','Disbursement DIS-20260508-8E0C27 recorded by Jerome Castillo.'),
(104,'909f7b52344f5684bfd518e797a03d0a',NULL,'Pending','2026-12-03 15:29:00','Application submitted.'),
(105,'909f7b52344f5684bfd518e797a03d0a','Pending','Under Review','2026-12-04 09:37:00','Income and supporting documents under review.'),
(106,'909f7b52344f5684bfd518e797a03d0a','Under Review','Approved','2026-12-06 12:45:00','Income and repayment capacity verified.'),
(107,'909f7b52344f5684bfd518e797a03d0a','Approved','Active','2026-12-11 14:33:00','Disbursement DIS-20261211-108232 recorded by Mara Villanueva.'),
(108,'247bef9e63a95d209e55fe095ab889b7',NULL,'Pending','2026-07-08 12:51:00','Application submitted.'),
(109,'247bef9e63a95d209e55fe095ab889b7','Pending','Under Review','2026-07-09 09:40:00','Income and supporting documents under review.'),
(110,'247bef9e63a95d209e55fe095ab889b7','Under Review','Pending Level 2 Approval','2026-07-10 11:15:00','Officer recommendation submitted for final approval.'),
(111,'247bef9e63a95d209e55fe095ab889b7','Pending Level 2 Approval','Approved','2026-07-12 13:23:00','Income and repayment capacity verified.'),
(112,'247bef9e63a95d209e55fe095ab889b7','Approved','Active','2026-07-15 10:34:00','Disbursement DIS-20260715-5F8DCA recorded by Mara Villanueva.'),
(113,'6584b5aef81d5df0965e38308b1674b9',NULL,'Pending','2026-12-14 09:16:00','Application submitted.'),
(114,'6584b5aef81d5df0965e38308b1674b9','Pending','Under Review','2026-12-15 09:40:00','Income and supporting documents under review.'),
(115,'e71ae055b1ca593abf364edf3ef03e96',NULL,'Pending','2026-12-15 15:19:00','Application submitted.'),
(116,'0a44ad394ef75578a2586d36998b9f45',NULL,'Pending','2026-12-08 15:08:00','Application submitted.'),
(117,'0a44ad394ef75578a2586d36998b9f45','Pending','Under Review','2026-12-09 09:05:00','Income and supporting documents under review.'),
(118,'0a44ad394ef75578a2586d36998b9f45','Under Review','Approved','2026-12-11 10:38:00','Income and repayment capacity verified.'),
(119,'1a0a76cfa3e255aaadf4b01a7b715a05',NULL,'Pending','2026-11-17 10:42:00','Application submitted.'),
(120,'1a0a76cfa3e255aaadf4b01a7b715a05','Pending','Under Review','2026-11-18 09:34:00','Income and supporting documents under review.'),
(121,'1a0a76cfa3e255aaadf4b01a7b715a05','Under Review','Rejected','2026-11-20 09:09:00','Unable to verify income documentation.'),
(122,'6b7432f6cc5650a787be34a3515a14a3',NULL,'Pending','2026-12-10 10:29:00','Application submitted.'),
(123,'6b7432f6cc5650a787be34a3515a14a3','Pending','Under Review','2026-12-11 09:49:00','Income and supporting documents under review.'),
(124,'6b7432f6cc5650a787be34a3515a14a3','Under Review','Pending Level 2 Approval','2026-12-12 14:38:00','Officer recommendation submitted for final approval.'),
(125,'1607ff04a1975a51bcbdbde7f9410bc3',NULL,'Pending','2026-12-07 10:07:00','Application submitted.'),
(126,'1607ff04a1975a51bcbdbde7f9410bc3','Pending','Under Review','2026-12-08 09:54:00','Income and supporting documents under review.'),
(127,'1607ff04a1975a51bcbdbde7f9410bc3','Under Review','Approved with Conditions','2026-12-10 09:32:00','Present the original payslip and signed co-maker agreement at release.'),
(128,'255c965481c3566c8d1ed4d956e5013f',NULL,'Pending','2026-12-02 09:45:00','Application submitted.'),
(129,'255c965481c3566c8d1ed4d956e5013f','Pending','Under Review','2026-12-03 09:41:00','Income and supporting documents under review.'),
(130,'255c965481c3566c8d1ed4d956e5013f','Under Review','Cancelled','2026-12-04 14:48:00','Withdrawn at the request of the borrower.'),
(131,'b91a959d4b6e559cbbd5e11c26908353',NULL,'Pending','2026-12-13 14:14:00','Application submitted.'),
(132,'b91a959d4b6e559cbbd5e11c26908353','Pending','Under Review','2026-12-14 09:50:00','Income and supporting documents under review.'),
(133,'810fb84c8f665121b5a09eeac596d332',NULL,'Pending','2026-10-26 15:31:00','Application submitted.'),
(134,'810fb84c8f665121b5a09eeac596d332','Pending','Under Review','2026-10-27 09:10:00','Income and supporting documents under review.'),
(135,'810fb84c8f665121b5a09eeac596d332','Under Review','Rejected','2026-10-29 12:20:00','Identification details could not be confirmed.'),
(136,'d198b98d2ae85700a420d86bd8cc4646',NULL,'Pending','2026-12-15 16:10:00','Application submitted.'),
(137,'c5c9f2442f4e4e6bbbf90e28671b14d7',NULL,'Pending','2026-12-17 12:28:16','Application submitted.'),
(138,'c5c9f2442f4e4e6bbbf90e28671b14d7','Pending','Approved','2026-12-17 12:29:06','CashAdmin - ');

/*Table structure for table `loan_applications` */

DROP TABLE IF EXISTS `loan_applications`;

CREATE TABLE `loan_applications` (
  `id` varchar(64) NOT NULL,
  `reference` varchar(64) NOT NULL,
  `name_at_submission` varchar(100) NOT NULL,
  `requested_amount` decimal(14,2) NOT NULL,
  `purpose` varchar(500) NOT NULL,
  `term_months` int(11) NOT NULL,
  `desired_release_date` date NOT NULL,
  `co_maker` varchar(150) DEFAULT NULL,
  `collateral_notes` varchar(500) DEFAULT NULL,
  `status` varchar(30) NOT NULL DEFAULT 'Pending',
  `submitted_at` datetime NOT NULL,
  `review_notes` varchar(1000) DEFAULT NULL,
  `profile_id` varchar(64) NOT NULL,
  `officer_id` varchar(64) DEFAULT NULL,
  `loan_product_id` varchar(64) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `reference` (`reference`),
  KEY `ix_applications_status_date` (`status`,`submitted_at`),
  KEY `fk_application_officer` (`officer_id`),
  KEY `fk_application_profile` (`profile_id`),
  KEY `fk_application_product` (`loan_product_id`),
  CONSTRAINT `fk_application_officer` FOREIGN KEY (`officer_id`) REFERENCES `user_accounts` (`id`) ON DELETE SET NULL,
  CONSTRAINT `fk_application_product` FOREIGN KEY (`loan_product_id`) REFERENCES `loan_products` (`id`),
  CONSTRAINT `fk_application_profile` FOREIGN KEY (`profile_id`) REFERENCES `borrowers` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/*Data for the table `loan_applications` */

insert  into `loan_applications`(`id`,`reference`,`name_at_submission`,`requested_amount`,`purpose`,`term_months`,`desired_release_date`,`co_maker`,`collateral_notes`,`status`,`submitted_at`,`review_notes`,`profile_id`,`officer_id`,`loan_product_id`) values 
('00eaf0da1cfd52bb87bffe6276a55058','APP-20250506-484571','Jasmine L. Ocampo',54000.00,'Home improvements',12,'2025-05-12','Daniel Ocampo',NULL,'Paid','2025-05-06 12:45:00','Income and repayment capacity verified.','bccbb5676785567d88a04d8cc0d8ebfe','f13a61b039bd4b3091fe904ee7eec909','seed-salary'),
('0a44ad394ef75578a2586d36998b9f45','APP-20261208-2E9A58','Alyssa G. Cabral',28000.00,'Kitchen appliances',12,'2026-12-18','Edgar Cabral',NULL,'Approved','2026-12-08 15:08:00','Income and repayment capacity verified.','dc9a1fdcf9045a7f88713f66a969a92b','f13a61b039bd4b3091fe904ee7eec909','seed-personal'),
('0e86bb0cb4f658d4aafa3fc548030f10','APP-20260626-477D09','Rina S. Macaraig',10500.00,'Bakery freezer repairs',6,'2026-07-03','Marvin Macaraig',NULL,'Active','2026-06-26 09:50:00','Income and repayment capacity verified.','a89caa4a39d854e99c22ebebe77656e5','f13a61b039bd4b3091fe904ee7eec909','seed-emergency'),
('14d62bb727ff53119878eec426244f0b','APP-20260402-C05194','Ronald S. Abad',45000.00,'Laptop replacement',6,'2026-04-11','Josef Abad',NULL,'Paid','2026-04-02 14:30:00','Income and repayment capacity verified.','46799d5d5c2b592f8494f57336508564','f13a61b039bd4b3091fe904ee7eec909','seed-salary'),
('1607ff04a1975a51bcbdbde7f9410bc3','APP-20261207-150EC7','Carlo N. Bautista',38000.00,'Motorcycle repairs',12,'2026-12-19','Theresa Bautista',NULL,'Approved with Conditions','2026-12-07 10:07:00','Present the original payslip and signed co-maker agreement at release.','ade3fc3868d7517ba54bee441a9c9b80','f13a61b039bd4b3091fe904ee7eec909','seed-personal'),
('19ee1dd8aaa65afe9da1cd4de88b0466','APP-20260430-A0F0C2','Renato P. Alcantara',27500.00,'Sewing machine replacement',12,'2026-05-08','Clara Alcantara',NULL,'Active','2026-04-30 13:05:00','Income and repayment capacity verified.','0ad5579b70a65d2fa07197ac324bfd5a','f13a61b039bd4b3091fe904ee7eec909','seed-personal'),
('1a0a76cfa3e255aaadf4b01a7b715a05','APP-20261117-3F8993','Danilo B. Mendoza',18000.00,'Hospital expenses',12,'2026-11-27','Elisa Mendoza',NULL,'Rejected','2026-11-17 10:42:00','Unable to verify income documentation.','6e532397c62a5e2ca32989f03edc3bfd','f13a61b039bd4b3091fe904ee7eec909','seed-emergency'),
('1aeab6bdd6d058e48a5a1ce955af3715','APP-20260104-695432','Alyssa G. Cabral',9500.00,'Dental treatment',6,'2026-01-10','Edgar Cabral',NULL,'Paid','2026-01-04 15:50:00','Income and repayment capacity verified.','dc9a1fdcf9045a7f88713f66a969a92b','f13a61b039bd4b3091fe904ee7eec909','seed-emergency'),
('211f1ff0dda3531f81a267846918e944','APP-20260819-1F6074','Adrian V. Mercado',85000.00,'Professional training',18,'2026-08-25','Ariel Mercado',NULL,'Active','2026-08-19 10:48:00','Income and repayment capacity verified.','90e4c4aaddf85932b1be9edcbf0def0d','f13a61b039bd4b3091fe904ee7eec909','seed-salary'),
('247bef9e63a95d209e55fe095ab889b7','APP-20260708-A1AB23','Miguel D. Serrano',50500.00,'Vehicle maintenance',12,'2026-07-15','Rose Serrano',NULL,'Active','2026-07-08 12:51:00','Income and repayment capacity verified.','921e70a90a675692b3b2fdaf8e05687e','f13a61b039bd4b3091fe904ee7eec909','seed-salary'),
('255c965481c3566c8d1ed4d956e5013f','APP-20261202-412221','Erika M. Tolentino',11500.00,'Emergency travel',6,'2026-12-12',NULL,NULL,'Cancelled','2026-12-02 09:45:00','Withdrawn at the request of the borrower.','8870621b0c0651ae8bae58587b34a156','f13a61b039bd4b3091fe904ee7eec909','seed-emergency'),
('25e71ac2967354cda3fa6c8f0c0603c6','APP-20251001-A76E3A','Rina S. Macaraig',24000.00,'Baking equipment',6,'2025-10-08','Marvin Macaraig',NULL,'Paid','2025-10-01 11:05:00','Income and repayment capacity verified.','a89caa4a39d854e99c22ebebe77656e5','f13a61b039bd4b3091fe904ee7eec909','seed-personal'),
('4d9cb15d589f50dcbd0bd081f4ecfcdc','APP-20250206-A67C15','Adrian V. Mercado',32000.00,'Kitchen renovation',12,'2025-02-14','Ariel Mercado',NULL,'Paid','2025-02-06 09:13:00','Income and repayment capacity verified.','90e4c4aaddf85932b1be9edcbf0def0d','f13a61b039bd4b3091fe904ee7eec909','seed-personal'),
('55c0f5c4c14e54648e0f81345d9fe512','APP-20260324-BBCEF8','Joel A. Villaflor',125000.00,'College expenses',24,'2026-04-02','Irene Villaflor',NULL,'Active','2026-03-24 11:22:00','Income and repayment capacity verified.','b14811d784a85455b7b4e8ad2cf27bfb','f13a61b039bd4b3091fe904ee7eec909','seed-salary'),
('6584b5aef81d5df0965e38308b1674b9','APP-20261214-1F08FB','Beatriz T. Rosales',55000.00,'Home plumbing repairs',12,'2026-12-24','Felix Rosales',NULL,'Under Review','2026-12-14 09:16:00','Income and supporting documents under review.','0621fa3a1b9a54b5b21e9ba5e347b8fe','f13a61b039bd4b3091fe904ee7eec909','seed-personal'),
('6b7432f6cc5650a787be34a3515a14a3','APP-20261210-BC77D6','Nicole E. Soriano',142000.00,'Graduate school fees',24,'2026-12-20','Noel Soriano',NULL,'Pending Level 2 Approval','2026-12-10 10:29:00','Officer recommendation submitted for final approval.','0462b88fc627596ab181a771efcafc62','f13a61b039bd4b3091fe904ee7eec909','seed-salary'),
('76ed550b33415370b3602b17064404b5','APP-20260610-9A8EA6','Isabela M. Dizon',36500.00,'Bathroom renovation',12,'2026-06-16','Liza Dizon',NULL,'Active','2026-06-10 16:43:00','Income and repayment capacity verified.','b46a77be590951379289740c2ba5fa77','f13a61b039bd4b3091fe904ee7eec909','seed-personal'),
('7f3c5bd133195fca83daa8e55cbdf594','APP-20250813-2125E2','Nicole E. Soriano',60000.00,'Home office setup',12,'2025-08-20','Noel Soriano',NULL,'Paid','2025-08-13 14:32:00','Income and repayment capacity verified.','0462b88fc627596ab181a771efcafc62','f13a61b039bd4b3091fe904ee7eec909','seed-personal'),
('800c2779eebd5bedab54bcc0d964a8f4','APP-20260307-B1B2A1','Jasmine L. Ocampo',42000.00,'Family relocation',12,'2026-03-16','Daniel Ocampo',NULL,'Active','2026-03-07 16:53:00','Income and repayment capacity verified.','bccbb5676785567d88a04d8cc0d8ebfe','f13a61b039bd4b3091fe904ee7eec909','seed-personal'),
('810fb84c8f665121b5a09eeac596d332','APP-20261026-292FA6','Lara P. Agustin',47000.00,'Rental deposit',12,'2026-11-05',NULL,NULL,'Rejected','2026-10-26 15:31:00','Identification details could not be confirmed.','b690bd219ff555fa8f1cf8146d6612dc','f13a61b039bd4b3091fe904ee7eec909','seed-personal'),
('82320984b664447e800ac013a7d54fc4','APP-20261212-444550','Raph Altair',25000.00,'Edsaed',6,'2026-12-12','Optional','Optional','Under Review','2026-12-12 23:52:26','','9feecb044b1e479d950df07f2d923402',NULL,'seed-emergency'),
('909f7b52344f5684bfd518e797a03d0a','APP-20261203-12F775','Faye C. Navarro',18000.00,'Emergency roof repairs',6,'2026-12-11',NULL,NULL,'Active','2026-12-03 15:29:00','Income and repayment capacity verified.','fff3f3cb87255e9dbfede8bb1ddfccb1','f13a61b039bd4b3091fe904ee7eec909','seed-emergency'),
('9e4bcf50e41858b59f90e696f5efd5a4','APP-20250331-CDF56B','Joel A. Villaflor',72000.00,'School enrollment',12,'2025-04-09','Irene Villaflor',NULL,'Paid','2025-03-31 12:31:00','Income and repayment capacity verified.','b14811d784a85455b7b4e8ad2cf27bfb','f13a61b039bd4b3091fe904ee7eec909','seed-salary'),
('a051b413d4e4568cb7bb0ae317b00250','APP-20261115-FF286B','Paolo J. Dimaculangan',67000.00,'Workshop upgrade',18,'2026-11-22','Patricia Dimaculangan',NULL,'Active','2026-11-15 10:16:00','Income and repayment capacity verified.','4320aa1495f85e60b62a83b06d6247bf','f13a61b039bd4b3091fe904ee7eec909','seed-personal'),
('a3ce2fc8af9e5523819f7eabb22c6004','APP-20250121-9D835A','Beatriz T. Rosales',96000.00,'Tuition and school supplies',18,'2025-01-27','Felix Rosales',NULL,'Paid','2025-01-21 13:09:00','Income and repayment capacity verified.','0621fa3a1b9a54b5b21e9ba5e347b8fe','f13a61b039bd4b3091fe904ee7eec909','seed-salary'),
('a5d9a91495eb4512be05ee5850350639','APP-20261209-006419','Raph Altair',25000.00,'hospital bills',6,'2026-12-11','Optional','Optional','Active','2026-12-09 16:08:27','','9feecb044b1e479d950df07f2d923402',NULL,'seed-emergency'),
('aa3146f057ed516b9023ff9f34c1d823','APP-20241113-2937B4','Isabela M. Dizon',12500.00,'Appliance repairs',6,'2024-11-21','Liza Dizon',NULL,'Paid','2024-11-13 14:50:00','Income and repayment capacity verified.','b46a77be590951379289740c2ba5fa77','f13a61b039bd4b3091fe904ee7eec909','seed-emergency'),
('b91a959d4b6e559cbbd5e11c26908353','APP-20261213-E6D31C','Ronald S. Abad',80000.00,'Certification program',18,'2026-12-23','Josef Abad',NULL,'Under Review','2026-12-13 14:14:00','Income and supporting documents under review.','46799d5d5c2b592f8494f57336508564','f13a61b039bd4b3091fe904ee7eec909','seed-salary'),
('c5c9f2442f4e4e6bbbf90e28671b14d7','APP-20261217-122194','Dion Miranda Candel',25000.00,'House Renovations',12,'2026-12-17','Optional','Optional','Approved','2026-12-17 12:28:16','','7a320dbbe3d147fdbe8cf24a9768c49b',NULL,'seed-personal'),
('d198b98d2ae85700a420d86bd8cc4646','APP-20261215-2F11AD','Vincent K. Ramos',22000.00,'Car repairs',12,'2026-12-25',NULL,NULL,'Pending','2026-12-15 16:10:00',NULL,'5b82973c245a5277bae2865a41270ce5',NULL,'seed-emergency'),
('e71ae055b1ca593abf364edf3ef03e96','APP-20261215-D4C71D','Luis F. Manaloto',13000.00,'Urgent dental surgery',6,'2026-12-25',NULL,NULL,'Pending','2026-12-15 15:19:00',NULL,'f9884cff2485567a9a08a3389ff5f8f2',NULL,'seed-emergency'),
('eac1e8b7e50b5dfb86809f266ce83ad0','APP-20250916-6B089D','Camille R. Estrella',8000.00,'Medical bills',6,'2025-09-24',NULL,NULL,'Paid','2025-09-16 16:46:00','Income and repayment capacity verified.','21737f807ddc548292bf37e20badac53','f13a61b039bd4b3091fe904ee7eec909','seed-emergency'),
('ef042a9ef3165108b2176e3b92d02ef8','APP-20241126-FF0153','Paolo J. Dimaculangan',48000.00,'Electrical tools',12,'2024-12-05','Patricia Dimaculangan',NULL,'Paid','2024-11-26 16:16:00','Income and repayment capacity verified.','4320aa1495f85e60b62a83b06d6247bf','f13a61b039bd4b3091fe904ee7eec909','seed-personal'),
('f7222256669a5b4cad81483c06082754','APP-20260828-C5F138','Camille R. Estrella',15000.00,'Medical follow-up',6,'2026-09-05',NULL,NULL,'Active','2026-08-28 16:54:00','Income and repayment capacity verified.','21737f807ddc548292bf37e20badac53','f13a61b039bd4b3091fe904ee7eec909','seed-emergency'),
('fa43d516a37f555d998970e75d307b9c','APP-20251209-77796B','Renato P. Alcantara',7500.00,'Typhoon repairs',6,'2025-12-17','Clara Alcantara',NULL,'Paid','2025-12-09 16:40:00','Income and repayment capacity verified.','0ad5579b70a65d2fa07197ac324bfd5a','f13a61b039bd4b3091fe904ee7eec909','seed-emergency');

/*Table structure for table `loan_disbursements` */

DROP TABLE IF EXISTS `loan_disbursements`;

CREATE TABLE `loan_disbursements` (
  `id` varchar(64) NOT NULL,
  `reference` varchar(64) NOT NULL,
  `application_id` varchar(64) NOT NULL,
  `borrower_name` varchar(100) NOT NULL,
  `loan_product` varchar(80) NOT NULL,
  `interest_type` varchar(20) NOT NULL,
  `principal` decimal(14,2) NOT NULL,
  `annual_interest_rate` decimal(7,4) NOT NULL,
  `service_charge` decimal(14,2) NOT NULL,
  `monthly_installment` decimal(14,2) NOT NULL,
  `total_payable` decimal(14,2) NOT NULL,
  `term_months` int(11) NOT NULL,
  `disbursed_at` datetime NOT NULL,
  `recorded_by` varchar(100) NOT NULL,
  `calculation_method` varchar(20) NOT NULL DEFAULT 'Diminishing',
  `daily_penalty_rate` decimal(7,4) DEFAULT NULL,
  `grace_days` int(11) NOT NULL DEFAULT 0,
  PRIMARY KEY (`id`),
  UNIQUE KEY `reference` (`reference`),
  UNIQUE KEY `application_id` (`application_id`),
  KEY `ix_disbursements_date` (`disbursed_at`),
  CONSTRAINT `fk_disbursements_application` FOREIGN KEY (`application_id`) REFERENCES `loan_applications` (`id`) ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/*Data for the table `loan_disbursements` */

insert  into `loan_disbursements`(`id`,`reference`,`application_id`,`borrower_name`,`loan_product`,`interest_type`,`principal`,`annual_interest_rate`,`service_charge`,`monthly_installment`,`total_payable`,`term_months`,`disbursed_at`,`recorded_by`,`calculation_method`,`daily_penalty_rate`,`grace_days`) values 
('00b9f41101c75ba68ba663e6348ac960','DIS-20260110-00B9F4','1aeab6bdd6d058e48a5a1ce955af3715','Alyssa G. Cabral','Emergency Loan','Fixed',9500.00,10.0000,95.00,1629.83,9874.00,6,'2026-01-10 14:20:00','Mara Villanueva','Diminishing',2.0000,2),
('020113000ea05bc29c5efb289d84c0ee','DIS-20241205-020113','ef042a9ef3165108b2176e3b92d02ef8','Paolo J. Dimaculangan','Personal Loan','Fixed',48000.00,12.0000,960.00,4264.74,52136.91,12,'2024-12-05 13:42:00','Mara Villanueva','Diminishing',2.0000,3),
('04109524b4d85f519959a74fb2960468','DIS-20250214-041095','4d9cb15d589f50dcbd0bd081f4ecfcdc','Adrian V. Mercado','Personal Loan','Fixed',32000.00,12.0000,640.00,2843.16,34757.93,12,'2025-02-14 09:40:00','Jerome Castillo','Diminishing',2.0000,3),
('108232fe6291576aa9308bda3bc4570f','DIS-20261211-108232','909f7b52344f5684bfd518e797a03d0a','Faye C. Navarro','Emergency Loan','Fixed',18000.00,10.0000,180.00,3088.11,18708.63,6,'2026-12-11 14:33:00','Mara Villanueva','Diminishing',2.0000,2),
('286a910764ea53fa9d51bc4002f99cd5','DIS-20250127-286A91','a3ce2fc8af9e5523819f7eabb22c6004','Beatriz T. Rosales','Salary Loan','Fixed',96000.00,9.0000,960.00,5721.38,103944.76,18,'2025-01-27 11:47:00','Jerome Castillo','Diminishing',2.0000,3),
('2f198fd272bf526584d6fc2f9ceec409','DIS-20250924-2F198F','eac1e8b7e50b5dfb86809f266ce83ad0','Camille R. Estrella','Emergency Loan','Fixed',8000.00,10.0000,80.00,1372.49,8314.94,6,'2025-09-24 16:52:00','Jerome Castillo','Diminishing',2.0000,2),
('5e071d370b60571f98a04fe5c811db0d','DIS-20251008-5E071D','25e71ac2967354cda3fa6c8f0c0603c6','Rina S. Macaraig','Personal Loan','Fixed',24000.00,12.0000,480.00,4141.16,25326.97,6,'2025-10-08 11:47:00','Jerome Castillo','Diminishing',2.0000,3),
('5f8dca6ff3b759c3a7f678d52218595f','DIS-20260715-5F8DCA','247bef9e63a95d209e55fe095ab889b7','Miguel D. Serrano','Salary Loan','Fixed',50500.00,9.0000,505.00,4416.30,53500.59,12,'2026-07-15 10:34:00','Mara Villanueva','Diminishing',2.0000,3),
('6e1f522953aa53488bdd841863531db7','DIS-20260316-6E1F52','800c2779eebd5bedab54bcc0d964a8f4','Jasmine L. Ocampo','Personal Loan','Fixed',42000.00,12.0000,840.00,3731.65,45619.79,12,'2026-03-16 14:36:00','Mara Villanueva','Diminishing',2.0000,3),
('72a0e898e9655fd281a8ecde83c3d8a1','DIS-20250820-72A0E8','7f3c5bd133195fca83daa8e55cbdf594','Nicole E. Soriano','Personal Loan','Fixed',60000.00,12.0000,1200.00,5330.93,65171.13,12,'2025-08-20 12:18:00','Mara Villanueva','Diminishing',2.0000,3),
('7832c5ab52d75a5e963a05cc144f0dc4','DIS-20241121-7832C5','aa3146f057ed516b9023ff9f34c1d823','Isabela M. Dizon','Emergency Loan','Fixed',12500.00,10.0000,125.00,2144.52,12992.10,6,'2024-11-21 13:46:00','Mara Villanueva','Diminishing',2.0000,2),
('8df5b9711a7b59f99e1fd31b01baad97','DIS-20260616-8DF5B9','76ed550b33415370b3602b17064404b5','Isabela M. Dizon','Personal Loan','Fixed',36500.00,12.0000,730.00,3242.98,39645.77,12,'2026-06-16 09:35:00','Mara Villanueva','Diminishing',2.0000,3),
('8e0c270260825e27befcd9e905605d32','DIS-20260508-8E0C27','19ee1dd8aaa65afe9da1cd4de88b0466','Renato P. Alcantara','Personal Loan','Fixed',27500.00,12.0000,550.00,2443.34,29870.11,12,'2026-05-08 09:14:00','Jerome Castillo','Diminishing',2.0000,3),
('8f3bb571bf805bab9d17fa0cad4d928c','DIS-20250512-8F3BB5','00eaf0da1cfd52bb87bffe6276a55058','Jasmine L. Ocampo','Salary Loan','Fixed',54000.00,9.0000,540.00,4722.38,57208.55,12,'2025-05-12 15:42:00','Jerome Castillo','Diminishing',2.0000,3),
('a8de834b138951dba333fd91c1a1bc6c','DIS-20251217-A8DE83','fa43d516a37f555d998970e75d307b9c','Renato P. Alcantara','Emergency Loan','Fixed',7500.00,10.0000,75.00,1286.71,7795.26,6,'2025-12-17 13:09:00','Jerome Castillo','Diminishing',2.0000,2),
('b862ead846e95b52ac95b5d3f8ac2b5f','DIS-20260402-B862EA','55c0f5c4c14e54648e0f81345d9fe512','Joel A. Villaflor','Salary Loan','Fixed',125000.00,9.0000,1250.00,5710.59,138304.22,24,'2026-04-02 09:45:00','Mara Villanueva','Diminishing',2.0000,3),
('bbdaa2b2792b4d2cac0d554ae47e793e','DIS-20261213-53E460','a5d9a91495eb4512be05ee5850350639','Raph Altair','Emergency Loan','Fixed',25000.00,10.0000,250.00,4289.03,25984.21,6,'2026-12-13 19:46:43','CashABay Admin','Diminishing',NULL,0),
('cd2bc9c5efba54bbb05b126a1fd29c51','DIS-20260703-CD2BC9','0e86bb0cb4f658d4aafa3fc548030f10','Rina S. Macaraig','Emergency Loan','Fixed',10500.00,10.0000,105.00,1801.39,10913.37,6,'2026-07-03 16:15:00','Jerome Castillo','Diminishing',2.0000,2),
('e400ac6967ff508c8b600c46aa74e724','DIS-20260905-E400AC','f7222256669a5b4cad81483c06082754','Camille R. Estrella','Emergency Loan','Fixed',15000.00,10.0000,150.00,2573.42,15590.53,6,'2026-09-05 16:49:00','Mara Villanueva','Diminishing',2.0000,2),
('ec13a0293b875f7b9689b6fccec4153d','DIS-20260411-EC13A0','14d62bb727ff53119878eec426244f0b','Ronald S. Abad','Salary Loan','Fixed',45000.00,9.0000,450.00,7698.10,46638.62,6,'2026-04-11 12:18:00','Jerome Castillo','Diminishing',2.0000,3),
('f3b20e3d397552f989c48f1f0916a8fa','DIS-20261122-F3B20E','a051b413d4e4568cb7bb0ae317b00250','Paolo J. Dimaculangan','Personal Loan','Fixed',67000.00,12.0000,1340.00,4085.80,74884.34,18,'2026-11-22 11:50:00','Jerome Castillo','Diminishing',2.0000,3),
('f4781188d54d585b86b06c16b4247170','DIS-20260825-F47811','211f1ff0dda3531f81a267846918e944','Adrian V. Mercado','Salary Loan','Fixed',85000.00,9.0000,850.00,5065.80,92034.42,18,'2026-08-25 13:33:00','Mara Villanueva','Diminishing',2.0000,3),
('ff4ed64e868c535d94a424904af1ca6a','DIS-20250409-FF4ED6','9e4bcf50e41858b59f90e696f5efd5a4','Joel A. Villaflor','Salary Loan','Fixed',72000.00,9.0000,720.00,6296.51,76278.08,12,'2025-04-09 11:45:00','Jerome Castillo','Diminishing',2.0000,3);

/*Table structure for table `loan_payment_allocations` */

DROP TABLE IF EXISTS `loan_payment_allocations`;

CREATE TABLE `loan_payment_allocations` (
  `payment_id` varchar(64) NOT NULL,
  `installment_id` varchar(64) NOT NULL,
  `interest_amount` decimal(14,2) NOT NULL DEFAULT 0.00,
  `principal_amount` decimal(14,2) NOT NULL DEFAULT 0.00,
  `penalty_amount` decimal(14,2) NOT NULL DEFAULT 0.00,
  `charges_amount` decimal(14,2) NOT NULL DEFAULT 0.00,
  PRIMARY KEY (`payment_id`,`installment_id`),
  KEY `fk_allocation_schedule` (`installment_id`),
  CONSTRAINT `fk_allocation_payment` FOREIGN KEY (`payment_id`) REFERENCES `loan_payments` (`id`) ON UPDATE CASCADE,
  CONSTRAINT `fk_allocation_schedule` FOREIGN KEY (`installment_id`) REFERENCES `loan_payment_schedule` (`id`) ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/*Data for the table `loan_payment_allocations` */

insert  into `loan_payment_allocations`(`payment_id`,`installment_id`,`interest_amount`,`principal_amount`,`penalty_amount`,`charges_amount`) values 
('0720ccc044d856e8883402cdc83f60aa','2f64eaf007f650f09e5d24e0cfb57dce',13.47,1616.38,0.00,0.00),
('09d5c55ea943510a981695126a0cef11','d16f7b229d6659948f282f1c589c1886',456.65,4874.28,0.00,0.00),
('0a3a6eefc28a57fd81740b0074179220','df16bea3449c52ffab37c95a0a071bed',218.19,3024.79,0.00,0.00),
('0b92a0e0d6f95b0989d025a1c2787af9','13f30bae4f2a56e4aeb4e7f5422bdb67',53.21,1576.62,0.00,0.00),
('0d281e20e1a55eba8b4c12f269f65266','c7db75fc728d5c858f4cbcc77c9904a5',121.79,4019.37,0.00,0.00),
('0edd119f8e005356bf1c69102ccb0b66','d8392c46a74053ef89d11b297b555bb2',87.50,1713.89,0.00,105.00),
('0f2a5c58177357dbab58de6441e69068','76a286566419548e9b50f34a0925c8c8',348.47,4067.83,0.00,0.00),
('0f9ca86d5b6957b1a4287c15f43752c5','469377143b3d5640ad2fa140c16c11d8',70.05,4652.33,0.00,0.00),
('1163ce2314015f79b6472d18a1b9ffde','e814efd90cd35016b494c1e731ba51ec',139.05,4583.33,0.00,0.00),
('124f3a77f7a258d7bedd315abdf6e415','430a5f95996956fe982b6018e071a016',670.00,1130.00,0.00,0.00),
('1281578692ef5442a31b7ce4f07ebc42','cebab3d9af8650afaf27aa4954b8be3f',504.91,4826.02,0.00,0.00),
('1315d663bcac5f90a6e3e9203d07a6bf','de26c683ecc55df9ac48752d3c41e243',294.77,2548.39,0.00,0.00),
('1453a08741ac52628bb56ef29b8054ca','34cd65ff42085bc2b4e9e504b49a576c',537.11,1462.89,0.00,0.00),
('1722fbc585e550c2979889ea19947a08','9f6c18cbdfca5532a01683490a8e7269',365.00,2877.98,0.00,730.00),
('187dcb33e2565f66ae1ac6f159540c50','fe0b4e1fe2f456e3bf073f680bb2c084',490.68,5230.70,0.00,0.00),
('1a0e96e4b6ec52c29e723e15330bae38','8234c5a4cddf510a8769c735a5b2321c',156.78,5174.15,0.00,0.00),
('1c923be821f85427b199bef59f01926a','17780d9b8a405f79bc3b88b603defc30',336.22,2906.76,0.00,0.00),
('2023aa642cbd53c1a81f6c3591d406f0','f4cdff5543565dc1a6e450ed5679e46a',253.32,2190.02,0.00,0.00),
('2114c9ae3a7c5b4d9644bfe046801db1','f3c5aa3367385cc896981cde393f2b8a',451.45,5269.93,0.00,0.00),
('23b501dc70c65cb888c0a04cc4a2c32e','8d9e9b3b01a95334bbc6b4a8298c55ac',231.42,2211.92,0.00,0.00),
('25f2cf712f4758a289d2f634842ca797','c40ec0052c4c56f19c685ba2a88628e1',173.17,4549.21,0.00,0.00),
('298797bc58a0592389694df41a46851c','921f292bce1f56f587cc77b9923a6d85',42.23,4222.54,0.00,0.00),
('29e766e0c40858cca1e839e2d6e8ffaf','abd53d323a555ec4b275723145ef3254',326.32,3938.42,0.00,0.00),
('2b9f976f03205a238c308f75861228cb','323b9f3b545f577d9ddfe1c07afa7790',937.50,4773.09,0.00,1250.00),
('2dd68d7b5f9f50b1a402dd7ba9635a49','33653fe8530e5ee4b618e76a4d395e40',307.15,2935.83,0.00,0.00),
('2fc70f03aab85a668ad921ede31849dd','1a4431090eca57a8a3c6170ff48e4eb5',682.49,5038.89,0.00,0.00),
('326655d2a64e51648051313493c87f9c','a78e7b8b11a85379a2332fb1a496ff10',409.50,5887.01,0.00,0.00),
('327e99250d10591b9c6c3e59d7dc15e7','1d4a1bf82cfb53e89ac3a6c986d0bc0f',274.01,4448.37,0.00,0.00),
('32a19e347d7d5d21bef2c25e7711d7cf','3038e9dac90b537f8f8d43a1c7a52dae',11.34,1361.15,0.00,0.00),
('331454e27217533d9c0c28eb01d8a670','969cec2d420559b1a408ae7649b985c6',181.11,3550.54,0.00,0.00),
('33f7c85cdc26514c85c4234ab49c251b','7d9b4c87f0785cb5af250a35d03c1157',57.31,7640.81,0.00,0.00),
('34b51020921551a0969596cd8b192779','6c1519fb86ef538fa1c118c923cd3bae',358.68,4972.25,0.00,0.00),
('356439cd497555498fe254399fb15e3b','5d193c8cc02a5896b5f851ae6716645d',248.14,2994.84,0.00,0.00),
('35f4a93e6d0e57609e070f9952c79912','0affe1fd681a5fdca3dcb6a793312cbf',52.73,2091.79,0.00,0.00),
('38772940adc6552686b7dbca06473794','1dc538d102f45f48bcbbd5d78dc7cbc6',44.81,1327.68,0.00,0.00),
('428a62f0dc705bdbb14b0aabf96333ce','18fe04cb1dcf5bb9aac110ae906ea368',453.33,5843.18,0.00,0.00),
('42ae03e2175f5f59b4d53f82c58df0cf','1fc060bd81ea581b8e281958b3b818cc',606.62,5114.76,0.00,0.00),
('42df897a75775d1b9337130431c1b069','ed0e9719849355e0a15ae33642c24d15',28.15,2815.02,0.00,0.00),
('4322a8468894590e81c2854e0a38fa97','0ef71e7408db5132aac492853de3938a',125.00,2448.42,0.00,150.00),
('48935c2370865111ba0323379f384a78','6e0a8131267a5f76bffd300308fa8cb3',282.30,7415.80,0.00,0.00),
('4998433b6c97570e83532ae431529d80','aa9fe504df805ff7ab2c2c304a5ece32',275.00,2168.34,0.00,550.00),
('4a56b003e6635ddc9de9a33406ebdc62','2584270941895200880634122c919a3c',240.00,3901.16,0.00,480.00),
('4a803b092c255c15ad66e22ffb342191','95841cc7eed3535daef0832495aef179',552.69,4778.24,0.00,0.00),
('4b227d48db275ff58093761250026666','216e2907b466598cb6981f4aefda9ca7',540.00,5756.51,0.00,720.00),
('4c2be3101f2851ef82c21c76dabb8721','72da555f74e5503b9121c699a71a0bf8',226.68,7471.42,0.00,0.00),
('4e93c3ca2cc1518da06bfd022de6dd75','29d70a4f8a21554091e3a6abf27be6b1',755.80,4954.79,0.00,0.00),
('51e7e34d51ec5e0381233b0069bd3862','ce1d9d494cb25d1db9128c7a5441e61c',52.30,1234.41,0.00,0.00),
('547b874fac33592da2faf4b7a3cbe61c','6b0abdc2a1a0542e9c9fd003d9fba266',84.03,4180.71,0.00,0.00),
('572b98db04ff57fdb2a5a28348219604','e9186de5d5585f718825d2f275e531ff',70.02,2074.50,0.00,0.00),
('57932e9fcdc85d9fb645c93b62076653','a0402cca7b325bfab6a30af7708bba39',442.15,3822.59,0.00,0.00),
('58607bc006ab5fa688e1e2ed56d4c240','47af64019b5c58f9ae9648ea4a42e696',319.65,3412.00,0.00,0.00),
('5a1c0a56b1a75bbfbe65ec02c35ac2b6','b9301cb4dead57179fe07eef27253c77',83.62,2759.54,0.00,0.00),
('5baca81aecb85d2dbf5491088adf98df','8495ddab774a56cf8855edef04e0fb25',22.59,1349.90,0.00,0.00),
('5c3a8b3902b25dc6b94d15cdedf9b359','1191d813d3cc52f7912d3e3df44b8647',52.78,5278.12,0.00,0.00),
('5def26ccb0e65873b69ad11d45339689','8f93521094e0557b8d19ab298ccb67f4',161.59,3979.57,0.00,0.00),
('5f02568e8e095a9f8691dd6ffe48acb4','54ac186454d853de910dfecb4c122d17',114.19,7583.91,0.00,0.00),
('6178fbeee45850af8553b87b0b54ddc2','8dce8f589e635f80afe826b7603b650e',365.32,3899.42,0.00,0.00),
('62c6875964445ae5a6847e381d266b57','260ba020200153fab1cc93a1bbe7f691',720.00,5001.38,0.00,960.00),
('62ff2f2423e85500adbba74fd7b2fabc','2274b3409748599eae961187617f793c',243.55,2599.61,0.00,0.00),
('6681497da584542cab1f83e7f4544bf5','8425ba8e27e0524e9136eeb0bd447ddc',166.41,4098.33,0.00,0.00),
('6853b53a84d9524380e55853acb4c1a7','ebf238a33273518b801974bfd11424d2',496.83,5799.68,0.00,0.00),
('68a6cbc788405ea6a40d8319ea0f3c2c','88a342c1be7d5cdc8d64d599bcc44803',125.43,4139.31,0.00,0.00),
('6a3a51b97f0c514082eee8ea163e27f5','518c5e9aaacc55ea8042f8856829c9cb',372.62,4349.76,0.00,0.00),
('6ca5e6a26634530eada096babfaa2965','c7f9959fd6595d7bb8b4c2689a0cd346',405.00,4317.38,0.00,540.00),
('7042ff618b9d50f4a361da15e644dcbf','7e0f188378be5fa4b7d228125df600e9',17.72,2126.78,0.00,0.00),
('706ca103613a5c26808a5092851667e5','9ab078ccc1e65d55851948109b7e5a55',206.99,4057.75,0.00,0.00),
('71403c981e655105822376c23f4862b5','bc6aaa8894b85743a4b1f8b846d22201',901.70,4808.89,0.00,0.00),
('740a075e211c5ecaa5f68d73c17834bf','ee0fb5db8c825d998ac6064675cf171c',41.00,4100.17,0.00,0.00),
('750503c804765f4aa99908996b9ff2b1','54ec6db7cf715abaa357dba87a244dea',277.79,2965.19,0.00,0.00),
('784b615e85065fbcbd3a7583c7b76898','b6a738e93ad45e96ba2bf41c539a883c',21.18,1265.53,0.00,0.00),
('849d351bd57d5f38b089df96c7fda624','1b35a33296795beca5fbef155a85b923',386.88,3344.77,0.00,0.00),
('849e6b4ec9e25a69b066c2319e307495','5b32ce51d7cf5e99a98ad0013e20fa92',66.24,1563.59,0.00,0.00),
('85500d126c2559a5bb433cd8e6033513','ddf80d1daed15b8eae8c175a62124bcf',104.17,2040.35,0.00,125.00),
('85669cb34a0b5c0b89046fa82f4e6217','c45b30080c805fd2b499bf56c70e9937',81.60,4059.56,0.00,0.00),
('8ac275d17a6c5b33905c39abc7364b4f','d3e7366087c15b1ebdf44d9fe068bd49',604.29,4461.51,0.00,0.00),
('8d3b9ff922985cb6a5829229bc1e57a2','20455023424e58de9a88f8b44e88839f',62.50,1224.21,0.00,75.00),
('944973e38cbc5b2da43a0601ef639b7d','24887afea33250748c094c213f2347b7',286.94,3977.80,0.00,0.00),
('94b7da33c5fa5589b36a6c8f829b40ca','14b6c5d364235f76bfe66bee20325c3b',10.63,1276.08,0.00,0.00),
('95060a688b50572b8fe0fa532949a67b','c17bf876f5ce5bf292d49778f1d352cd',56.02,2787.14,0.00,0.00),
('9587e9950eb4577eb8fc53a646e98553','02cb6da97e19559080cc2ea12153dc40',126.82,5594.56,0.00,0.00),
('9587e9950eb4577eb8fc53a646e98553','04fe109af8785fe5b97603e20ad61dde',42.59,5678.71,0.00,0.00),
('9587e9950eb4577eb8fc53a646e98553','18f35cd26feb5d54a3833e60c73dbdff',291.56,5429.82,0.00,0.00),
('9587e9950eb4577eb8fc53a646e98553','3ae9dc164a0758daad77071fd63f4e7f',209.81,5511.57,0.00,0.00),
('9587e9950eb4577eb8fc53a646e98553','474cee771f315db6b09626d02d2dc2a5',331.98,5389.40,0.00,0.00),
('9587e9950eb4577eb8fc53a646e98553','4cb7f9d4c0fb5942acc62f9def35c03a',250.84,5470.54,0.00,0.00),
('9587e9950eb4577eb8fc53a646e98553','5075c76ceb015b1bbe13ab2cb71359b4',372.10,5349.28,0.00,0.00),
('9587e9950eb4577eb8fc53a646e98553','538ab99bd4ae50e5aba3cbdc171e6474',84.86,5636.52,0.00,0.00),
('9587e9950eb4577eb8fc53a646e98553','b9ed259a70d25905aad4a684994818ac',168.47,5552.91,0.00,0.00),
('9587e9950eb4577eb8fc53a646e98553','cb2e0ce0bfd0576785e226af1d1c0412',411.92,5309.46,0.00,0.00),
('9943c700ad2b5c668cdc7943385a855b','c69ac8e6fb0552ebb6a126ebdfbd7c24',40.08,1589.75,65.19,0.00),
('9a44e96579d0531c8e0cb8bbd422f105','a7f7050f624e5f37996bda68974b74f9',269.28,2573.88,0.00,0.00),
('9db6a170bc5855b29c0bf69e9e412af6','45596a8d8ba153dc9cc3cce4cccf3549',170.64,7527.46,0.00,0.00),
('9ee5046133235ddf844179d260611ef5','5627727a86d85a0c8ffe6d8f7b5f0d10',73.22,1728.17,0.00,0.00),
('9f5a528d7ea2598a95afcb570f5c794c','f3f8b4a58513540a99c9ae7f8978bec6',307.13,4415.25,0.00,0.00),
('9f7839735dac5f2ba253db055fd7163b','20054befb70a5af791a935fd2711a32b',637.50,4428.30,0.00,850.00),
('a07d5b5f3c465008bbb115cecfebdf8c','d67b03b44e4058b98b7234d8b192ed6f',829.30,4881.29,228.42,0.00),
('a6141675c5e25f82aaee903533da35fa','3abd7fdf14ac59be8a65022fa6759c9d',681.20,5029.39,0.00,0.00),
('a74ea3190c1f51a899bf8725c26023d9','7783f7b814ed5bd7b811df34792b7a2c',200.99,3940.17,165.65,0.00),
('a76b0f4e121f57bdb3738adac83786e0','668e489b78e258c4b55782b1c90177c8',480.00,3784.74,0.00,960.00),
('a8fcb3f6323a57e196e3fd1abe1a1717','b1a8663032ba5071a2ef4d779b649554',792.69,4917.90,0.00,0.00),
('acc9ec7f863c571ba487986047caded5','07ee333e959257cc96f2591cf5837e44',251.07,3480.58,0.00,0.00),
('add0fce63a865c12ac0f6394f0203970','5f5bf54199365164ad42cc8bb697bc89',337.50,7360.60,0.00,450.00),
('ae979c153b73583399b72f30730cfb06','efc06db11d335256985601214f3c50d6',320.00,2523.16,0.00,640.00),
('b0018e37844b59cfb94e050a0d93efb9','2ed2aa61e800599b992a5d910b96364c',403.93,3860.81,0.00,0.00),
('b318b420f2b352fd9fa4fc458cee145f','36ee6439029b52728f006e4ce056fec6',110.94,2732.22,0.00,0.00),
('b707a539ce3254d4b59c3e6caf62d6eb','bd8910e1cf6a55b7b15d94f25581b8f9',42.01,1244.70,51.47,0.00),
('bd3588b4a8c555f4990f13a908652fa6','54aea05f5b68580d9feb9f67963ff48a',240.65,4481.73,0.00,0.00),
('bd6e2bccf594554595e5933ec2828ec0','779608336d215b6eb0043ef4b6a2b08e',26.83,1603.00,0.00,0.00),
('bdc689a6f2095012814f8577f4c168d5','ce31a2a8a1ff56ec982740bb8916a8eb',207.04,4515.34,0.00,0.00),
('c1974915530a50b8af87ea06be6ecf78','a0016f7b21e65c0c98e56c4356e1550b',365.35,5931.16,0.00,0.00),
('c24610ec7926501f9d6e6c654a966fd1','4fabda1d3c5258cfbe7f8066ce1022c7',66.67,1305.82,0.00,80.00),
('c3aa352796d554ebbb9d4f981f6c4da9','60f1d7f5de2751ef9d0fa73fa87d402e',208.01,5122.92,0.00,0.00),
('c472946cd58f5cb1a0c0946dc94a8363','753385a16ae3548b8e2adbd844bcf850',317.96,4098.34,0.00,0.00),
('c4a892486af156f78e6e865cbe611afd','01c41ad385c757e8a667ac650ccce307',55.78,1316.71,0.00,0.00),
('c69f555d5f615790847bbeab1dfee11a','379d871c8b505932864814565d5e2565',600.00,4730.93,0.00,1200.00),
('c995a442778255f0bf8feb83e79869bc','f629d9ac7a5f561eafde9a4dd1d8d9eb',105.04,5225.89,0.00,0.00),
('c9a35dfbd79d53cb898e2e405f6e8c71','a7df42c797a25a0e8a3a0296f00ab8d0',35.30,2109.22,0.00,0.00),
('ca8e94294a9857d7a6fcb4d89843a54f','bd326914bc845227933816d5204975c3',137.99,2705.17,0.00,0.00),
('cbc1a6ac522352acae30383cee84ba94','2dd5c948b4895fbf803fe126f18f8b87',164.77,2678.39,0.00,0.00),
('cd7e637589ea556ab242c64478477270','d8ca009baf2151149a892705d7d83bec',568.26,5153.12,0.00,0.00),
('cece5291f2f75d20be68a33768528ebd','c99a3b2107f751449d0eeb815062a9d9',340.00,4382.38,0.00,0.00),
('cfef4bc18ebb56fb8def7ba998a930b6','afc0c6e3bc61579fa9d395037c1ceb9c',287.22,4129.08,0.00,0.00),
('d13af2305dbb54e182d6952531733fbe','1e072a0454e75a9d8c703d59c6ab7a05',308.95,5021.98,0.00,0.00),
('d388c6c09e7c51c19000f88fe05d435a','15e223b06e2f53d798014e0d9f2899b5',87.16,2057.36,0.00,0.00),
('d565da6e9dec5ca197f3af46f3a6fe6e','3ad1ab42f1375d6aae27d59e1be1738c',407.91,4923.02,0.00,0.00),
('d584ba22860a5b9e99c441eabb6ca7e1','9d62782132fb513f8e63c9cacae12767',191.29,2651.87,0.00,0.00),
('d616fe7244c950af84018202eba9c645','6528179d303c522387996deb156af66d',420.00,3311.65,0.00,840.00),
('d8dff92b83e85b3db5a30ea9c38b4bbd','86885e3a30c55568918c3e14982eb4be',378.75,4037.55,0.00,505.00),
('d9adc0cceaec505e967f5edafc4097c2','97c86a480f895e71ae7083d2bae0b337',247.16,4017.58,0.00,0.00),
('db3b4a3dc2f05969b61a0e37f173f7f6','c0e95823b7665f29aa9ee0195bf04fdd',718.64,4991.95,0.00,0.00),
('dd97597e75af4dafb158093c8dd97b05','a1549b52c13c416fb9b766aec0bbcb69',208.33,1791.67,0.00,0.00),
('de9d0563253f58a89c2776cf4e06e928','2970c45a4d0252b8a341b57c61eb0a16',644.70,5076.68,0.00,0.00),
('e04534d28a575871a277dbfa16e421e6','0da0dc7f7ab65bae90117372a801e13f',58.82,1742.57,0.00,0.00),
('e0b72d1e018b561db89d5e3e99857b53','cfa311964a9f54ae90e677b9fd0cb97c',33.75,1338.74,0.00,0.00),
('e13d4a8687ab576eb45c167b5b506109','524900ca248752c08a021f840947c386',285.53,3446.12,0.00,0.00),
('e1660109cdde5079a88e2b5b60da24af','d623c2700ab4584ebed82b82384df907',216.27,3515.38,0.00,0.00),
('e29f1319b7d3574f9ac0a29b47c08612','c66f451d0ceb532a80771df4d8a9db1a',353.44,3378.21,0.00,0.00),
('e37e65cd04ac5d49abd920768919fa87','91966f09748b5ace8ee963d70f558c55',258.73,5072.20,0.00,0.00),
('e6e581870085594c81776a9004aec8fa','727bfcd0d43d5aa39d9b2db85f13da38',529.61,5191.77,0.00,0.00),
('e8034f834347504e924dcc1db6efc623','4f962ea8b59e59b68f2289a75705e094',104.68,4617.70,0.00,0.00),
('eb83784735db5b1397bab3cd41821d1f','6e3e4db0dc8253a99dd5ad4079d25423',31.64,1255.07,0.00,0.00),
('ef614ed1cfe6543db445559e035f1114','d584d593af22547388ed490712dc9a22',79.17,1550.66,0.00,95.00),
('effca7160e645fada70b2706e6bd2ee5','1feda0b8331c5f9f856a61624fe14679',217.55,2625.61,113.73,0.00),
('f35ff1d281dc5f8596ca8f498e4191df','d5354ddb5e105d99ad9a0db390515450',865.64,4844.95,0.00,0.00),
('f462c73318c7536991b35b56f23e1e41','7fb735f6fd8c515395e5f86d74321b3a',570.83,4494.97,0.00,0.00),
('f4d7fd0f4f7351a8ad259e1494318b95','b101bdcda1a250318f8f1881629c1c68',104.60,2468.82,0.00,0.00),
('fa42233014355362ae24a4fd50fd974e','416e81cb6bf454229f9a96aab6090281',230.90,6065.61,0.00,0.00),
('fa42233014355362ae24a4fd50fd974e','7afde69ca8b1579aa4d4a90eac6fc35d',139.57,6156.94,0.00,0.00),
('fa42233014355362ae24a4fd50fd974e','9dfce09865c9552c8854b771c28ed6ce',276.05,6020.46,0.00,0.00),
('fa42233014355362ae24a4fd50fd974e','a6d62850dfec54dea3655a33f9a53a59',93.40,6203.11,0.00,0.00),
('fa42233014355362ae24a4fd50fd974e','a6dccbec71245c42804d80773fba21e5',320.87,5975.64,0.00,0.00),
('fa42233014355362ae24a4fd50fd974e','b8504164a8a25c4598fad84988d1e130',46.87,6249.60,0.00,0.00),
('fa42233014355362ae24a4fd50fd974e','fb158f280c6c5eb09c8e946646ee17cb',185.41,6111.10,0.00,0.00),
('fe64aeb8256c58a4bb0df0e8e4a2b520','f832dde2867153f48a5dba5ee59c790d',35.15,4687.22,0.00,0.00);

/*Table structure for table `loan_payment_schedule` */

DROP TABLE IF EXISTS `loan_payment_schedule`;

CREATE TABLE `loan_payment_schedule` (
  `id` varchar(64) NOT NULL,
  `loan_application_id` varchar(64) NOT NULL,
  `installment_no` int(11) NOT NULL,
  `due_date` date NOT NULL,
  `principal_due` decimal(14,2) NOT NULL,
  `interest_due` decimal(14,2) NOT NULL,
  `penalty_due` decimal(14,2) NOT NULL DEFAULT 0.00,
  `charges_due` decimal(14,2) NOT NULL DEFAULT 0.00,
  `carried_penalty` decimal(14,2) NOT NULL DEFAULT 0.00,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_schedule_installment` (`loan_application_id`,`installment_no`),
  KEY `ix_schedule_due` (`due_date`),
  CONSTRAINT `fk_schedule_application` FOREIGN KEY (`loan_application_id`) REFERENCES `loan_applications` (`id`) ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/*Data for the table `loan_payment_schedule` */

insert  into `loan_payment_schedule`(`id`,`loan_application_id`,`installment_no`,`due_date`,`principal_due`,`interest_due`,`penalty_due`,`charges_due`,`carried_penalty`) values 
('01c41ad385c757e8a667ac650ccce307','eac1e8b7e50b5dfb86809f266ce83ad0',2,'2025-11-24',1316.71,55.78,0.00,0.00,0.00),
('0272fd6388985567b5d597caf5295640','a051b413d4e4568cb7bb0ae317b00250',9,'2027-08-22',3698.82,386.98,0.00,0.00,0.00),
('0295232fcaa7532bb7cfc8d9e38d1ed0','a051b413d4e4568cb7bb0ae317b00250',14,'2028-01-22',3887.50,198.30,0.00,0.00,0.00),
('02cb6da97e19559080cc2ea12153dc40','a3ce2fc8af9e5523819f7eabb22c6004',16,'2026-05-27',5594.56,126.82,0.00,0.00,0.00),
('04fe109af8785fe5b97603e20ad61dde','a3ce2fc8af9e5523819f7eabb22c6004',18,'2026-07-27',5678.71,42.59,0.00,0.00,0.00),
('07235c96053759189ad68cd855e0d196','211f1ff0dda3531f81a267846918e944',9,'2027-05-25',4701.08,364.72,0.00,0.00,0.00),
('07ee333e959257cc96f2591cf5837e44','800c2779eebd5bedab54bcc0d964a8f4',6,'2026-09-16',3480.58,251.07,0.00,0.00,0.00),
('0affe1fd681a5fdca3dcb6a793312cbf','aa3146f057ed516b9023ff9f34c1d823',4,'2025-03-21',2091.79,52.73,0.00,0.00,0.00),
('0da0dc7f7ab65bae90117372a801e13f','0e86bb0cb4f658d4aafa3fc548030f10',3,'2026-10-03',1742.57,58.82,0.00,0.00,0.00),
('0ec80a40982f5ecf8f5429eec420a647','800c2779eebd5bedab54bcc0d964a8f4',10,'2027-01-16',3621.90,109.75,0.00,0.00,0.00),
('0ef71e7408db5132aac492853de3938a','f7222256669a5b4cad81483c06082754',1,'2026-10-05',2448.42,125.00,0.00,150.00,0.00),
('0ff71a36384d52d5a7eca30fa6d5283e','a051b413d4e4568cb7bb0ae317b00250',17,'2028-04-22',4005.29,80.51,0.00,0.00,0.00),
('10e8f4409107502faa9433e9e3bfb000','55c0f5c4c14e54648e0f81345d9fe512',12,'2027-04-02',5181.97,528.62,0.00,0.00,0.00),
('1191d813d3cc52f7912d3e3df44b8647','7f3c5bd133195fca83daa8e55cbdf594',12,'2026-08-20',5278.12,52.78,0.00,0.00,0.00),
('13f30bae4f2a56e4aeb4e7f5422bdb67','1aeab6bdd6d058e48a5a1ce955af3715',3,'2026-04-10',1576.62,53.21,0.00,0.00,0.00),
('14b6c5d364235f76bfe66bee20325c3b','fa43d516a37f555d998970e75d307b9c',6,'2026-06-17',1276.08,10.63,0.00,0.00,0.00),
('15e223b06e2f53d798014e0d9f2899b5','aa3146f057ed516b9023ff9f34c1d823',2,'2025-01-21',2057.36,87.16,0.00,0.00,0.00),
('17780d9b8a405f79bc3b88b603defc30','76ed550b33415370b3602b17064404b5',2,'2026-08-16',2906.76,336.22,0.00,0.00,0.00),
('18f35cd26feb5d54a3833e60c73dbdff','a3ce2fc8af9e5523819f7eabb22c6004',12,'2026-01-27',5429.82,291.56,0.00,0.00,0.00),
('18fe04cb1dcf5bb9aac110ae906ea368','9e4bcf50e41858b59f90e696f5efd5a4',3,'2025-07-09',5843.18,453.33,0.00,0.00,0.00),
('1a4431090eca57a8a3c6170ff48e4eb5','a3ce2fc8af9e5523819f7eabb22c6004',2,'2025-03-27',5038.89,682.49,0.00,0.00,0.00),
('1b35a33296795beca5fbef155a85b923','800c2779eebd5bedab54bcc0d964a8f4',2,'2026-05-16',3344.77,386.88,0.00,0.00,0.00),
('1d4a1bf82cfb53e89ac3a6c986d0bc0f','00eaf0da1cfd52bb87bffe6276a55058',5,'2025-10-12',4448.37,274.01,0.00,0.00,0.00),
('1dc538d102f45f48bcbbd5d78dc7cbc6','eac1e8b7e50b5dfb86809f266ce83ad0',3,'2025-12-24',1327.68,44.81,0.00,0.00,0.00),
('1e072a0454e75a9d8c703d59c6ab7a05','7f3c5bd133195fca83daa8e55cbdf594',7,'2026-03-20',5021.98,308.95,0.00,0.00,0.00),
('1fc060bd81ea581b8e281958b3b818cc','a3ce2fc8af9e5523819f7eabb22c6004',4,'2025-05-27',5114.76,606.62,0.00,0.00,0.00),
('1feda0b8331c5f9f856a61624fe14679','4d9cb15d589f50dcbd0bd081f4ecfcdc',5,'2025-07-14',2625.61,217.55,113.73,0.00,0.00),
('20054befb70a5af791a935fd2711a32b','211f1ff0dda3531f81a267846918e944',1,'2026-09-25',4428.30,637.50,0.00,850.00,0.00),
('20455023424e58de9a88f8b44e88839f','fa43d516a37f555d998970e75d307b9c',1,'2026-01-17',1224.21,62.50,0.00,75.00,0.00),
('216e2907b466598cb6981f4aefda9ca7','9e4bcf50e41858b59f90e696f5efd5a4',1,'2025-05-09',5756.51,540.00,0.00,720.00,0.00),
('2274b3409748599eae961187617f793c','4d9cb15d589f50dcbd0bd081f4ecfcdc',4,'2025-06-14',2599.61,243.55,0.00,0.00,0.00),
('242782b4df475efaa985e25260314886','19ee1dd8aaa65afe9da1cd4de88b0466',11,'2027-04-08',2395.20,48.14,0.00,0.00,0.00),
('2432208cc0044349b78266004a8da101','a5d9a91495eb4512be05ee5850350639',2,'2027-02-13',4114.70,174.33,0.00,0.00,0.00),
('24887afea33250748c094c213f2347b7','ef042a9ef3165108b2176e3b92d02ef8',6,'2025-06-05',3977.80,286.94,0.00,0.00,0.00),
('2584270941895200880634122c919a3c','25e71ac2967354cda3fa6c8f0c0603c6',1,'2025-11-08',3901.16,240.00,0.00,480.00,0.00),
('260ba020200153fab1cc93a1bbe7f691','a3ce2fc8af9e5523819f7eabb22c6004',1,'2025-02-27',5001.38,720.00,0.00,960.00,0.00),
('28f947e7af1a511f8f56ae8dfb6e0fff','55c0f5c4c14e54648e0f81345d9fe512',22,'2028-02-02',5584.00,126.59,0.00,0.00,0.00),
('296f3f06ad4753c8b04bf85cc6698357','0e86bb0cb4f658d4aafa3fc548030f10',5,'2026-12-03',1771.74,29.65,432.33,0.00,0.00),
('2970c45a4d0252b8a341b57c61eb0a16','a3ce2fc8af9e5523819f7eabb22c6004',3,'2025-04-27',5076.68,644.70,0.00,0.00,0.00),
('29d70a4f8a21554091e3a6abf27be6b1','55c0f5c4c14e54648e0f81345d9fe512',6,'2026-10-02',4954.79,755.80,0.00,0.00,0.00),
('2c9e16ebebb250919b62ebcee84f5199','247bef9e63a95d209e55fe095ab889b7',11,'2027-06-15',4350.79,65.51,0.00,0.00,0.00),
('2ca39b0befda5493bdfc7f9adcf90216','f7222256669a5b4cad81483c06082754',5,'2027-02-05',2531.06,42.36,0.00,0.00,0.00),
('2d5a54bdaa984a41b324ae4564fc17e2','a5d9a91495eb4512be05ee5850350639',3,'2027-03-13',4148.99,140.04,0.00,0.00,0.00),
('2dd5c948b4895fbf803fe126f18f8b87','4d9cb15d589f50dcbd0bd081f4ecfcdc',7,'2025-09-14',2678.39,164.77,0.00,0.00,0.00),
('2ed2aa61e800599b992a5d910b96364c','ef042a9ef3165108b2176e3b92d02ef8',3,'2025-03-05',3860.81,403.93,0.00,0.00,0.00),
('2f64eaf007f650f09e5d24e0cfb57dce','1aeab6bdd6d058e48a5a1ce955af3715',6,'2026-07-10',1616.38,13.47,0.00,0.00,0.00),
('3038e9dac90b537f8f8d43a1c7a52dae','eac1e8b7e50b5dfb86809f266ce83ad0',6,'2026-03-24',1361.15,11.34,0.00,0.00,0.00),
('309be5d78ae25cb6a24dd7e241d1a3d9','19ee1dd8aaa65afe9da1cd4de88b0466',5,'2026-10-08',2256.38,186.96,3274.08,0.00,0.00),
('323b9f3b545f577d9ddfe1c07afa7790','55c0f5c4c14e54648e0f81345d9fe512',1,'2026-05-02',4773.09,937.50,0.00,1250.00,0.00),
('332223623fca5075851f57d2c9f4a4cf','909f7b52344f5684bfd518e797a03d0a',6,'2027-06-11',3062.56,25.52,0.00,0.00,0.00),
('33653fe8530e5ee4b618e76a4d395e40','76ed550b33415370b3602b17064404b5',3,'2026-09-16',2935.83,307.15,0.00,0.00,0.00),
('33e6b264b6175fc8a12aaf4c9d6f604d','f7222256669a5b4cad81483c06082754',3,'2026-12-05',2489.40,84.02,514.68,0.00,0.00),
('34cd65ff42085bc2b4e9e504b49a576c','211f1ff0dda3531f81a267846918e944',4,'2026-12-25',4528.69,537.11,0.00,0.00,0.00),
('36ee6439029b52728f006e4ce056fec6','4d9cb15d589f50dcbd0bd081f4ecfcdc',9,'2025-11-14',2732.22,110.94,0.00,0.00,0.00),
('379d871c8b505932864814565d5e2565','7f3c5bd133195fca83daa8e55cbdf594',1,'2025-09-20',4730.93,600.00,0.00,1200.00,0.00),
('38473cf77af057cbbe18916c26cfc69b','19ee1dd8aaa65afe9da1cd4de88b0466',10,'2027-03-08',2371.48,71.86,0.00,0.00,0.00),
('39445785a8d254379299ed8ee6ff9d4d','909f7b52344f5684bfd518e797a03d0a',4,'2027-04-11',3012.18,75.93,0.00,0.00,0.00),
('3986495e82095c4abe4464b771439be5','247bef9e63a95d209e55fe095ab889b7',12,'2027-07-15',4383.41,32.88,0.00,0.00,0.00),
('3abd7fdf14ac59be8a65022fa6759c9d','55c0f5c4c14e54648e0f81345d9fe512',8,'2026-12-02',5029.39,681.20,0.00,0.00,0.00),
('3ad1ab42f1375d6aae27d59e1be1738c','7f3c5bd133195fca83daa8e55cbdf594',5,'2026-01-20',4923.02,407.91,0.00,0.00,0.00),
('3ae9dc164a0758daad77071fd63f4e7f','a3ce2fc8af9e5523819f7eabb22c6004',14,'2026-03-27',5511.57,209.81,0.00,0.00,0.00),
('3d596a2e3d19530d8610c80cf5af5dc4','55c0f5c4c14e54648e0f81345d9fe512',23,'2028-03-02',5625.88,84.71,0.00,0.00,0.00),
('416e81cb6bf454229f9a96aab6090281','9e4bcf50e41858b59f90e696f5efd5a4',8,'2025-12-09',6065.61,230.90,0.00,0.00,0.00),
('430a5f95996956fe982b6018e071a016','a051b413d4e4568cb7bb0ae317b00250',1,'2026-12-22',3415.80,670.00,0.00,1340.00,0.00),
('431e393122485d1aadba3ca1025fccca','19ee1dd8aaa65afe9da1cd4de88b0466',8,'2027-01-08',2324.75,118.59,0.00,0.00,0.00),
('45596a8d8ba153dc9cc3cce4cccf3549','14d62bb727ff53119878eec426244f0b',4,'2026-08-11',7527.46,170.64,0.00,0.00,0.00),
('469377143b3d5640ad2fa140c16c11d8','00eaf0da1cfd52bb87bffe6276a55058',11,'2026-04-12',4652.33,70.05,0.00,0.00,0.00),
('474cee771f315db6b09626d02d2dc2a5','a3ce2fc8af9e5523819f7eabb22c6004',11,'2025-12-27',5389.40,331.98,0.00,0.00,0.00),
('47af64019b5c58f9ae9648ea4a42e696','800c2779eebd5bedab54bcc0d964a8f4',4,'2026-07-16',3412.00,319.65,0.00,0.00,0.00),
('4cb7f9d4c0fb5942acc62f9def35c03a','a3ce2fc8af9e5523819f7eabb22c6004',13,'2026-02-27',5470.54,250.84,0.00,0.00,0.00),
('4f962ea8b59e59b68f2289a75705e094','00eaf0da1cfd52bb87bffe6276a55058',10,'2026-03-12',4617.70,104.68,0.00,0.00,0.00),
('4fabda1d3c5258cfbe7f8066ce1022c7','eac1e8b7e50b5dfb86809f266ce83ad0',1,'2025-10-24',1305.82,66.67,0.00,80.00,0.00),
('5075c76ceb015b1bbe13ab2cb71359b4','a3ce2fc8af9e5523819f7eabb22c6004',10,'2025-11-27',5349.28,372.10,0.00,0.00,0.00),
('518c5e9aaacc55ea8042f8856829c9cb','00eaf0da1cfd52bb87bffe6276a55058',2,'2025-07-12',4349.76,372.62,0.00,0.00,0.00),
('524900ca248752c08a021f840947c386','800c2779eebd5bedab54bcc0d964a8f4',5,'2026-08-16',3446.12,285.53,0.00,0.00,0.00),
('538ab99bd4ae50e5aba3cbdc171e6474','a3ce2fc8af9e5523819f7eabb22c6004',17,'2026-06-27',5636.52,84.86,0.00,0.00,0.00),
('54200358fe575cfd954ca747dc42ac05','55c0f5c4c14e54648e0f81345d9fe512',17,'2027-09-02',5379.23,331.36,0.00,0.00,0.00),
('54ac186454d853de910dfecb4c122d17','14d62bb727ff53119878eec426244f0b',5,'2026-09-11',7583.91,114.19,0.00,0.00,0.00),
('54aea05f5b68580d9feb9f67963ff48a','00eaf0da1cfd52bb87bffe6276a55058',6,'2025-11-12',4481.73,240.65,0.00,0.00,0.00),
('54ec6db7cf715abaa357dba87a244dea','76ed550b33415370b3602b17064404b5',4,'2026-10-16',2965.19,277.79,0.00,0.00,0.00),
('5627727a86d85a0c8ffe6d8f7b5f0d10','0e86bb0cb4f658d4aafa3fc548030f10',2,'2026-09-03',1728.17,73.22,0.00,0.00,0.00),
('58171479919a50e7ba6f474f282c4cc3','909f7b52344f5684bfd518e797a03d0a',5,'2027-05-11',3037.28,50.83,0.00,0.00,0.00),
('5b32ce51d7cf5e99a98ad0013e20fa92','1aeab6bdd6d058e48a5a1ce955af3715',2,'2026-03-10',1563.59,66.24,0.00,0.00,0.00),
('5d193c8cc02a5896b5f851ae6716645d','76ed550b33415370b3602b17064404b5',5,'2026-11-16',2994.84,248.14,0.00,0.00,0.00),
('5d1b07fe394f5f89978e4acebc54a8be','55c0f5c4c14e54648e0f81345d9fe512',16,'2027-08-02',5339.19,371.40,0.00,0.00,0.00),
('5d6d1e1864b35a8891853906af6ef301','211f1ff0dda3531f81a267846918e944',5,'2027-01-25',4562.65,503.15,0.00,0.00,0.00),
('5f5bf54199365164ad42cc8bb697bc89','14d62bb727ff53119878eec426244f0b',1,'2026-05-11',7360.60,337.50,0.00,450.00,0.00),
('60f1d7f5de2751ef9d0fa73fa87d402e','7f3c5bd133195fca83daa8e55cbdf594',9,'2026-05-20',5122.92,208.01,0.00,0.00,0.00),
('6528179d303c522387996deb156af66d','800c2779eebd5bedab54bcc0d964a8f4',1,'2026-04-16',3311.65,420.00,0.00,840.00,0.00),
('668e489b78e258c4b55782b1c90177c8','ef042a9ef3165108b2176e3b92d02ef8',1,'2025-01-05',3784.74,480.00,0.00,960.00,0.00),
('696bad5d6dfd58baa1cbf3fb45bdf0b9','211f1ff0dda3531f81a267846918e944',12,'2027-08-25',4807.65,258.15,0.00,0.00,0.00),
('69db970190c352e0bdffaa0fedaf6f1a','76ed550b33415370b3602b17064404b5',11,'2027-05-16',3179.08,63.90,0.00,0.00,0.00),
('6b0abdc2a1a0542e9c9fd003d9fba266','ef042a9ef3165108b2176e3b92d02ef8',11,'2025-11-05',4180.71,84.03,0.00,0.00,0.00),
('6c1519fb86ef538fa1c118c923cd3bae','7f3c5bd133195fca83daa8e55cbdf594',6,'2026-02-20',4972.25,358.68,0.00,0.00,0.00),
('6cdd1c1a364f567a958364319ea907f3','a051b413d4e4568cb7bb0ae317b00250',5,'2027-04-22',3554.50,531.30,0.00,0.00,0.00),
('6e0a8131267a5f76bffd300308fa8cb3','14d62bb727ff53119878eec426244f0b',2,'2026-06-11',7415.80,282.30,0.00,0.00,0.00),
('6e3e4db0dc8253a99dd5ad4079d25423','fa43d516a37f555d998970e75d307b9c',4,'2026-04-17',1255.07,31.64,0.00,0.00,0.00),
('6ff14e75f37054f0839f92b87242412c','211f1ff0dda3531f81a267846918e944',10,'2027-06-25',4736.34,329.46,0.00,0.00,0.00),
('71ee45a6dcec5016b152a789cf2e0402','76ed550b33415370b3602b17064404b5',12,'2027-06-16',3210.88,32.11,0.00,0.00,0.00),
('727bfcd0d43d5aa39d9b2db85f13da38','a3ce2fc8af9e5523819f7eabb22c6004',6,'2025-07-27',5191.77,529.61,0.00,0.00,0.00),
('72da555f74e5503b9121c699a71a0bf8','14d62bb727ff53119878eec426244f0b',3,'2026-07-11',7471.42,226.68,0.00,0.00,0.00),
('75236787a67458d4adba94316a85891a','a051b413d4e4568cb7bb0ae317b00250',6,'2027-05-22',3590.04,495.76,0.00,0.00,0.00),
('753385a16ae3548b8e2adbd844bcf850','247bef9e63a95d209e55fe095ab889b7',3,'2026-10-15',4098.34,317.96,0.00,0.00,0.00),
('76a286566419548e9b50f34a0925c8c8','247bef9e63a95d209e55fe095ab889b7',2,'2026-09-15',4067.83,348.47,0.00,0.00,0.00),
('76caf8778a1d54128cf9554fb30c453e','909f7b52344f5684bfd518e797a03d0a',2,'2027-02-11',2962.59,125.52,0.00,0.00,0.00),
('7783f7b814ed5bd7b811df34792b7a2c','25e71ac2967354cda3fa6c8f0c0603c6',2,'2025-12-08',3940.17,200.99,165.65,0.00,0.00),
('779608336d215b6eb0043ef4b6a2b08e','1aeab6bdd6d058e48a5a1ce955af3715',5,'2026-06-10',1603.00,26.83,0.00,0.00,0.00),
('78fb6da5091e50acb68c969dd169aaef','55c0f5c4c14e54648e0f81345d9fe512',15,'2027-07-02',5299.45,411.14,0.00,0.00,0.00),
('7a79714a8bca5e70a978df459a27c305','a051b413d4e4568cb7bb0ae317b00250',2,'2027-01-22',3449.96,635.84,0.00,0.00,0.00),
('7afde69ca8b1579aa4d4a90eac6fc35d','9e4bcf50e41858b59f90e696f5efd5a4',10,'2026-02-09',6156.94,139.57,0.00,0.00,0.00),
('7d9b4c87f0785cb5af250a35d03c1157','14d62bb727ff53119878eec426244f0b',6,'2026-10-11',7640.81,57.31,0.00,0.00,0.00),
('7e0f188378be5fa4b7d228125df600e9','aa3146f057ed516b9023ff9f34c1d823',6,'2025-05-21',2126.78,17.72,0.00,0.00,0.00),
('7f2d5136b4f05f8e867fd1984a2c5ebc','211f1ff0dda3531f81a267846918e944',6,'2027-02-25',4596.87,468.93,0.00,0.00,0.00),
('7f2daafa4e745b5fa6b660ccc66e85c2','211f1ff0dda3531f81a267846918e944',17,'2028-01-25',4990.66,75.14,0.00,0.00,0.00),
('7fb735f6fd8c515395e5f86d74321b3a','211f1ff0dda3531f81a267846918e944',3,'2026-11-25',4494.97,570.83,0.00,0.00,0.00),
('8178a47fb13055a38455a46192dd2033','a051b413d4e4568cb7bb0ae317b00250',12,'2027-11-22',3810.90,274.90,0.00,0.00,0.00),
('8234c5a4cddf510a8769c735a5b2321c','7f3c5bd133195fca83daa8e55cbdf594',10,'2026-06-20',5174.15,156.78,0.00,0.00,0.00),
('8425ba8e27e0524e9136eeb0bd447ddc','ef042a9ef3165108b2176e3b92d02ef8',9,'2025-09-05',4098.33,166.41,0.00,0.00,0.00),
('8495ddab774a56cf8855edef04e0fb25','eac1e8b7e50b5dfb86809f266ce83ad0',5,'2026-02-24',1349.90,22.59,0.00,0.00,0.00),
('84ad99a9a86357e09502096a07e9798c','a051b413d4e4568cb7bb0ae317b00250',7,'2027-06-22',3625.94,459.86,0.00,0.00,0.00),
('8681370c489b5500b17587f2fc11e278','a051b413d4e4568cb7bb0ae317b00250',3,'2027-02-22',3484.46,601.34,0.00,0.00,0.00),
('86885e3a30c55568918c3e14982eb4be','247bef9e63a95d209e55fe095ab889b7',1,'2026-08-15',4037.55,378.75,0.00,505.00,0.00),
('87088ef3bff153099822a5cda3da28d3','0e86bb0cb4f658d4aafa3fc548030f10',6,'2027-01-03',1786.53,14.89,0.00,0.00,0.00),
('87934c23026658aca292cb8854ba83ed','f7222256669a5b4cad81483c06082754',4,'2027-01-05',2510.14,63.28,0.00,0.00,0.00),
('8894240740cf505e8a5ff0c2103d8de1','76ed550b33415370b3602b17064404b5',9,'2027-03-16',3116.44,126.54,0.00,0.00,0.00),
('88a342c1be7d5cdc8d64d599bcc44803','ef042a9ef3165108b2176e3b92d02ef8',10,'2025-10-05',4139.31,125.43,0.00,0.00,0.00),
('89e9ef03a7504c9c8635415b8d8c23da','a5d9a91495eb4512be05ee5850350639',4,'2027-04-13',4183.57,105.46,0.00,0.00,0.00),
('8b42ea9e6256567d923f7613eee78be3','211f1ff0dda3531f81a267846918e944',13,'2027-09-25',4843.71,222.09,0.00,0.00,0.00),
('8d9e9b3b01a95334bbc6b4a8298c55ac','19ee1dd8aaa65afe9da1cd4de88b0466',3,'2026-08-08',2211.92,231.42,0.00,0.00,0.00),
('8dac4663f5dd5dd7bea5b696fef15117','19ee1dd8aaa65afe9da1cd4de88b0466',4,'2026-09-08',2234.04,209.30,4740.08,0.00,0.00),
('8dce8f589e635f80afe826b7603b650e','ef042a9ef3165108b2176e3b92d02ef8',4,'2025-04-05',3899.42,365.32,0.00,0.00,0.00),
('8e5e7efcd1225ed5be7e3343f4bb815d','a051b413d4e4568cb7bb0ae317b00250',13,'2027-12-22',3849.01,236.79,0.00,0.00,0.00),
('8f93521094e0557b8d19ab298ccb67f4','25e71ac2967354cda3fa6c8f0c0603c6',3,'2026-01-08',3979.57,161.59,0.00,0.00,0.00),
('91966f09748b5ace8ee963d70f558c55','7f3c5bd133195fca83daa8e55cbdf594',8,'2026-04-20',5072.20,258.73,0.00,0.00,0.00),
('921f292bce1f56f587cc77b9923a6d85','ef042a9ef3165108b2176e3b92d02ef8',12,'2025-12-05',4222.54,42.23,0.00,0.00,0.00),
('957f9e020efb54a2bddf9b692456c7f2','a051b413d4e4568cb7bb0ae317b00250',4,'2027-03-22',3519.30,566.50,0.00,0.00,0.00),
('95841cc7eed3535daef0832495aef179','7f3c5bd133195fca83daa8e55cbdf594',2,'2025-10-20',4778.24,552.69,0.00,0.00,0.00),
('969cec2d420559b1a408ae7649b985c6','800c2779eebd5bedab54bcc0d964a8f4',8,'2026-11-16',3550.54,181.11,0.00,0.00,0.00),
('97c86a480f895e71ae7083d2bae0b337','ef042a9ef3165108b2176e3b92d02ef8',7,'2025-07-05',4017.58,247.16,0.00,0.00,0.00),
('982a60b8ad995baaa328a1fed8e17a12','55c0f5c4c14e54648e0f81345d9fe512',9,'2027-01-02',5067.11,643.48,0.00,0.00,0.00),
('9ab078ccc1e65d55851948109b7e5a55','ef042a9ef3165108b2176e3b92d02ef8',8,'2025-08-05',4057.75,206.99,0.00,0.00,0.00),
('9d62782132fb513f8e63c9cacae12767','4d9cb15d589f50dcbd0bd081f4ecfcdc',6,'2025-08-14',2651.87,191.29,0.00,0.00,0.00),
('9dfce09865c9552c8854b771c28ed6ce','9e4bcf50e41858b59f90e696f5efd5a4',7,'2025-11-09',6020.46,276.05,0.00,0.00,0.00),
('9f30e764c90c5dac8a7064aa36728d14','909f7b52344f5684bfd518e797a03d0a',1,'2027-01-11',2938.11,150.00,0.00,180.00,0.00),
('9f6c18cbdfca5532a01683490a8e7269','76ed550b33415370b3602b17064404b5',1,'2026-07-16',2877.98,365.00,0.00,730.00,0.00),
('a0016f7b21e65c0c98e56c4356e1550b','9e4bcf50e41858b59f90e696f5efd5a4',5,'2025-09-09',5931.16,365.35,0.00,0.00,0.00),
('a0402cca7b325bfab6a30af7708bba39','ef042a9ef3165108b2176e3b92d02ef8',2,'2025-02-05',3822.59,442.15,0.00,0.00,0.00),
('a1549b52c13c416fb9b766aec0bbcb69','a5d9a91495eb4512be05ee5850350639',1,'2027-01-13',4080.70,208.33,0.00,250.00,0.00),
('a1a0036cdb2e5d5994b09e6131285688','19ee1dd8aaa65afe9da1cd4de88b0466',9,'2027-02-08',2348.00,95.34,0.00,0.00,0.00),
('a6d62850dfec54dea3655a33f9a53a59','9e4bcf50e41858b59f90e696f5efd5a4',11,'2026-03-09',6203.11,93.40,0.00,0.00,0.00),
('a6dccbec71245c42804d80773fba21e5','9e4bcf50e41858b59f90e696f5efd5a4',6,'2025-10-09',5975.64,320.87,0.00,0.00,0.00),
('a76a8ad8f7d156b48e7a0613f2c4a95b','55c0f5c4c14e54648e0f81345d9fe512',10,'2027-02-02',5105.11,605.48,0.00,0.00,0.00),
('a78e7b8b11a85379a2332fb1a496ff10','9e4bcf50e41858b59f90e696f5efd5a4',4,'2025-08-09',5887.01,409.50,0.00,0.00,0.00),
('a7df42c797a25a0e8a3a0296f00ab8d0','aa3146f057ed516b9023ff9f34c1d823',5,'2025-04-21',2109.22,35.30,0.00,0.00,0.00),
('a7f7050f624e5f37996bda68974b74f9','4d9cb15d589f50dcbd0bd081f4ecfcdc',3,'2025-05-14',2573.88,269.28,0.00,0.00,0.00),
('a9de2aeb58f75f0da1110603c9f6c9dd','a051b413d4e4568cb7bb0ae317b00250',15,'2028-02-22',3926.37,159.43,0.00,0.00,0.00),
('aa6e7d4ef18957d7bd338c0d2935f488','800c2779eebd5bedab54bcc0d964a8f4',9,'2026-12-16',3586.04,145.61,0.00,0.00,0.00),
('aa9fe504df805ff7ab2c2c304a5ece32','19ee1dd8aaa65afe9da1cd4de88b0466',1,'2026-06-08',2168.34,275.00,0.00,550.00,0.00),
('abd53d323a555ec4b275723145ef3254','ef042a9ef3165108b2176e3b92d02ef8',5,'2025-05-05',3938.42,326.32,0.00,0.00,0.00),
('afc0c6e3bc61579fa9d395037c1ceb9c','247bef9e63a95d209e55fe095ab889b7',4,'2026-11-15',4129.08,287.22,0.00,0.00,0.00),
('b101bdcda1a250318f8f1881629c1c68','f7222256669a5b4cad81483c06082754',2,'2026-11-05',2468.82,104.60,0.00,0.00,0.00),
('b1a8663032ba5071a2ef4d779b649554','55c0f5c4c14e54648e0f81345d9fe512',5,'2026-09-02',4917.90,792.69,0.00,0.00,0.00),
('b1fee89725be51d6a0d7067e772de919','211f1ff0dda3531f81a267846918e944',7,'2027-03-25',4631.35,434.45,0.00,0.00,0.00),
('b6a738e93ad45e96ba2bf41c539a883c','fa43d516a37f555d998970e75d307b9c',5,'2026-05-17',1265.53,21.18,0.00,0.00,0.00),
('b8504164a8a25c4598fad84988d1e130','9e4bcf50e41858b59f90e696f5efd5a4',12,'2026-04-09',6249.60,46.87,0.00,0.00,0.00),
('b851f139465b5a10a03008da735a6949','a051b413d4e4568cb7bb0ae317b00250',8,'2027-07-22',3662.20,423.60,0.00,0.00,0.00),
('b8908ab9492353efa0d55e189c9d910b','909f7b52344f5684bfd518e797a03d0a',3,'2027-03-11',2987.28,100.83,0.00,0.00,0.00),
('b9301cb4dead57179fe07eef27253c77','4d9cb15d589f50dcbd0bd081f4ecfcdc',10,'2025-12-14',2759.54,83.62,0.00,0.00,0.00),
('b938209cb2bd5d41b197e0d80fcac5ce','211f1ff0dda3531f81a267846918e944',16,'2027-12-25',4953.51,112.29,0.00,0.00,0.00),
('b9ed259a70d25905aad4a684994818ac','a3ce2fc8af9e5523819f7eabb22c6004',15,'2026-04-27',5552.91,168.47,0.00,0.00,0.00),
('bc6aaa8894b85743a4b1f8b846d22201','55c0f5c4c14e54648e0f81345d9fe512',2,'2026-06-02',4808.89,901.70,0.00,0.00,0.00),
('bd326914bc845227933816d5204975c3','4d9cb15d589f50dcbd0bd081f4ecfcdc',8,'2025-10-14',2705.17,137.99,0.00,0.00,0.00),
('bd6799c098985b3bb95a2f495388683c','a051b413d4e4568cb7bb0ae317b00250',16,'2028-03-22',3965.64,120.16,0.00,0.00,0.00),
('bd8910e1cf6a55b7b15d94f25581b8f9','fa43d516a37f555d998970e75d307b9c',3,'2026-03-17',1244.70,42.01,51.47,0.00,0.00),
('bea9cc06363d54ba9d8ac7907ccacf42','55c0f5c4c14e54648e0f81345d9fe512',19,'2027-11-02',5460.23,250.36,0.00,0.00,0.00),
('c0e95823b7665f29aa9ee0195bf04fdd','55c0f5c4c14e54648e0f81345d9fe512',7,'2026-11-02',4991.95,718.64,0.00,0.00,0.00),
('c17bf876f5ce5bf292d49778f1d352cd','4d9cb15d589f50dcbd0bd081f4ecfcdc',11,'2026-01-14',2787.14,56.02,0.00,0.00,0.00),
('c40ec0052c4c56f19c685ba2a88628e1','00eaf0da1cfd52bb87bffe6276a55058',8,'2026-01-12',4549.21,173.17,0.00,0.00,0.00),
('c45b30080c805fd2b499bf56c70e9937','25e71ac2967354cda3fa6c8f0c0603c6',5,'2026-03-08',4059.56,81.60,0.00,0.00,0.00),
('c46d440283d355c2b8da5271d3278c95','211f1ff0dda3531f81a267846918e944',15,'2027-11-25',4916.63,149.17,0.00,0.00,0.00),
('c6047323ba3952208a789ea0480a7ceb','211f1ff0dda3531f81a267846918e944',18,'2028-02-25',5028.11,37.71,0.00,0.00,0.00),
('c66f451d0ceb532a80771df4d8a9db1a','800c2779eebd5bedab54bcc0d964a8f4',3,'2026-06-16',3378.21,353.44,0.00,0.00,0.00),
('c69ac8e6fb0552ebb6a126ebdfbd7c24','1aeab6bdd6d058e48a5a1ce955af3715',4,'2026-05-10',1589.75,40.08,65.19,0.00,0.00),
('c7db75fc728d5c858f4cbcc77c9904a5','25e71ac2967354cda3fa6c8f0c0603c6',4,'2026-02-08',4019.37,121.79,0.00,0.00,0.00),
('c7f9959fd6595d7bb8b4c2689a0cd346','00eaf0da1cfd52bb87bffe6276a55058',1,'2025-06-12',4317.38,405.00,0.00,540.00,0.00),
('c85f1dc15ed45c26b48bd8a53ff290c9','76ed550b33415370b3602b17064404b5',10,'2027-04-16',3147.60,95.38,0.00,0.00,0.00),
('c99a3b2107f751449d0eeb815062a9d9','00eaf0da1cfd52bb87bffe6276a55058',3,'2025-08-12',4382.38,340.00,0.00,0.00,0.00),
('cb2e0ce0bfd0576785e226af1d1c0412','a3ce2fc8af9e5523819f7eabb22c6004',9,'2025-10-27',5309.46,411.92,0.00,0.00,0.00),
('cdce038e5cae5d919bbc38f9dbc4dfad','a051b413d4e4568cb7bb0ae317b00250',11,'2027-10-22',3773.17,312.63,0.00,0.00,0.00),
('ce1d9d494cb25d1db9128c7a5441e61c','fa43d516a37f555d998970e75d307b9c',2,'2026-02-17',1234.41,52.30,0.00,0.00,0.00),
('ce31a2a8a1ff56ec982740bb8916a8eb','00eaf0da1cfd52bb87bffe6276a55058',7,'2025-12-12',4515.34,207.04,0.00,0.00,0.00),
('cebab3d9af8650afaf27aa4954b8be3f','7f3c5bd133195fca83daa8e55cbdf594',3,'2025-11-20',4826.02,504.91,0.00,0.00,0.00),
('cf61a5a1a25155b68945a45d1fa9fb86','55c0f5c4c14e54648e0f81345d9fe512',21,'2028-01-02',5542.44,168.15,0.00,0.00,0.00),
('cfa311964a9f54ae90e677b9fd0cb97c','eac1e8b7e50b5dfb86809f266ce83ad0',4,'2026-01-24',1338.74,33.75,0.00,0.00,0.00),
('d06963563be5588dbebdc148cbab2b8e','19ee1dd8aaa65afe9da1cd4de88b0466',7,'2026-12-08',2301.74,141.60,293.20,0.00,0.00),
('d16f7b229d6659948f282f1c589c1886','7f3c5bd133195fca83daa8e55cbdf594',4,'2025-12-20',4874.28,456.65,0.00,0.00,0.00),
('d3a59b2a243251c99c09d2e44dfff9c3','55c0f5c4c14e54648e0f81345d9fe512',20,'2027-12-02',5501.18,209.41,0.00,0.00,0.00),
('d3e7366087c15b1ebdf44d9fe068bd49','211f1ff0dda3531f81a267846918e944',2,'2026-10-25',4461.51,604.29,0.00,0.00,0.00),
('d5354ddb5e105d99ad9a0db390515450','55c0f5c4c14e54648e0f81345d9fe512',3,'2026-07-02',4844.95,865.64,0.00,0.00,0.00),
('d584d593af22547388ed490712dc9a22','1aeab6bdd6d058e48a5a1ce955af3715',1,'2026-02-10',1550.66,79.17,0.00,95.00,0.00),
('d594ef0044705597b42d35cd01d365d8','247bef9e63a95d209e55fe095ab889b7',10,'2027-05-15',4318.41,97.89,0.00,0.00,0.00),
('d623c2700ab4584ebed82b82384df907','800c2779eebd5bedab54bcc0d964a8f4',7,'2026-10-16',3515.38,216.27,0.00,0.00,0.00),
('d67b03b44e4058b98b7234d8b192ed6f','55c0f5c4c14e54648e0f81345d9fe512',4,'2026-08-02',4881.29,829.30,228.42,0.00,0.00),
('d6ae9888e6fc55b4bb4cc51bb32b6172','800c2779eebd5bedab54bcc0d964a8f4',11,'2027-02-16',3658.12,73.53,0.00,0.00,0.00),
('d8392c46a74053ef89d11b297b555bb2','0e86bb0cb4f658d4aafa3fc548030f10',1,'2026-08-03',1713.89,87.50,0.00,105.00,0.00),
('d8ca009baf2151149a892705d7d83bec','a3ce2fc8af9e5523819f7eabb22c6004',5,'2025-06-27',5153.12,568.26,0.00,0.00,0.00),
('d903e91595765fe794174def3203b03c','55c0f5c4c14e54648e0f81345d9fe512',13,'2027-05-02',5220.84,489.75,0.00,0.00,0.00),
('dc7017d407515f8d8d038f30d2b5e2b8','247bef9e63a95d209e55fe095ab889b7',8,'2027-03-15',4254.35,161.95,0.00,0.00,0.00),
('ddf80d1daed15b8eae8c175a62124bcf','aa3146f057ed516b9023ff9f34c1d823',1,'2024-12-21',2040.35,104.17,0.00,125.00,0.00),
('de26c683ecc55df9ac48752d3c41e243','4d9cb15d589f50dcbd0bd081f4ecfcdc',2,'2025-04-14',2548.39,294.77,0.00,0.00,0.00),
('de5d3fa3779159f6a7e75ea5836c510f','19ee1dd8aaa65afe9da1cd4de88b0466',12,'2027-05-08',2419.18,24.19,0.00,0.00,0.00),
('df16bea3449c52ffab37c95a0a071bed','76ed550b33415370b3602b17064404b5',6,'2026-12-16',3024.79,218.19,0.00,0.00,0.00),
('e23ad65957cc56b6be8c8d5bd71531a5','f7222256669a5b4cad81483c06082754',6,'2027-03-05',2552.16,21.27,0.00,0.00,0.00),
('e4b4c37e1ef0530ba31672eecee10810','211f1ff0dda3531f81a267846918e944',11,'2027-07-25',4771.86,293.94,0.00,0.00,0.00),
('e592e4e30759586583ff010c53b05981','247bef9e63a95d209e55fe095ab889b7',6,'2027-01-15',4191.25,225.05,0.00,0.00,0.00),
('e5aa64913a7b5bbeaae872b3d4f7da80','55c0f5c4c14e54648e0f81345d9fe512',24,'2028-04-02',5668.14,42.51,0.00,0.00,0.00),
('e814efd90cd35016b494c1e731ba51ec','00eaf0da1cfd52bb87bffe6276a55058',9,'2026-02-12',4583.33,139.05,0.00,0.00,0.00),
('e9186de5d5585f718825d2f275e531ff','aa3146f057ed516b9023ff9f34c1d823',3,'2025-02-21',2074.50,70.02,0.00,0.00,0.00),
('eb75f48504075b2fb4521c3d76e5a7dc','76ed550b33415370b3602b17064404b5',8,'2027-02-16',3085.58,157.40,0.00,0.00,0.00),
('ebe08fb5a38a5104a9f44870942ea62f','211f1ff0dda3531f81a267846918e944',14,'2027-10-25',4880.03,185.77,0.00,0.00,0.00),
('ebf238a33273518b801974bfd11424d2','9e4bcf50e41858b59f90e696f5efd5a4',2,'2025-06-09',5799.68,496.83,0.00,0.00,0.00),
('ed0e9719849355e0a15ae33642c24d15','4d9cb15d589f50dcbd0bd081f4ecfcdc',12,'2026-02-14',2815.02,28.15,0.00,0.00,0.00),
('ee0fb5db8c825d998ac6064675cf171c','25e71ac2967354cda3fa6c8f0c0603c6',6,'2026-04-08',4100.17,41.00,0.00,0.00,0.00),
('ee863f98c1425e15909566fb227aae7d','247bef9e63a95d209e55fe095ab889b7',7,'2027-02-15',4222.68,193.62,0.00,0.00,0.00),
('ef57510188985f7a9c8bc93ff8248620','247bef9e63a95d209e55fe095ab889b7',5,'2026-12-15',4160.05,256.25,0.00,0.00,0.00),
('efc06db11d335256985601214f3c50d6','4d9cb15d589f50dcbd0bd081f4ecfcdc',1,'2025-03-14',2523.16,320.00,0.00,640.00,0.00),
('f0afd958ec765002823de1c7beba38de','55c0f5c4c14e54648e0f81345d9fe512',11,'2027-03-02',5143.40,567.19,0.00,0.00,0.00),
('f0c1ceddb1245046a09d3040186cf1b4','800c2779eebd5bedab54bcc0d964a8f4',12,'2027-03-16',3694.69,36.95,0.00,0.00,0.00),
('f234051a366e572a8666053c96fcce8e','19ee1dd8aaa65afe9da1cd4de88b0466',6,'2026-11-08',2278.95,164.39,1759.20,0.00,0.00),
('f26ba44e30745901bef6e86e958bfada','247bef9e63a95d209e55fe095ab889b7',9,'2027-04-15',4286.26,130.04,0.00,0.00,0.00),
('f2d782e611c3480596c46647a3b82245','a5d9a91495eb4512be05ee5850350639',5,'2027-05-13',4218.43,70.60,0.00,0.00,0.00),
('f3c5aa3367385cc896981cde393f2b8a','a3ce2fc8af9e5523819f7eabb22c6004',8,'2025-09-27',5269.93,451.45,0.00,0.00,0.00),
('f3f8b4a58513540a99c9ae7f8978bec6','00eaf0da1cfd52bb87bffe6276a55058',4,'2025-09-12',4415.25,307.13,0.00,0.00,0.00),
('f4cdff5543565dc1a6e450ed5679e46a','19ee1dd8aaa65afe9da1cd4de88b0466',2,'2026-07-08',2190.02,253.32,0.00,0.00,0.00),
('f52fcd61c1a75217b29314ad3f12b96a','a051b413d4e4568cb7bb0ae317b00250',18,'2028-05-22',4045.29,40.45,0.00,0.00,0.00),
('f5876504fe815b8a9f294ec4c5cb358c','211f1ff0dda3531f81a267846918e944',8,'2027-04-25',4666.08,399.72,0.00,0.00,0.00),
('f5b579d67447403d85a6dc55c973fc52','a5d9a91495eb4512be05ee5850350639',6,'2027-06-13',4253.61,35.45,0.00,0.00,0.00),
('f629d9ac7a5f561eafde9a4dd1d8d9eb','7f3c5bd133195fca83daa8e55cbdf594',11,'2026-07-20',5225.89,105.04,0.00,0.00,0.00),
('f68d2a5d073955eeaa2cbfcd28a1ce0c','76ed550b33415370b3602b17064404b5',7,'2027-01-16',3055.03,187.95,0.00,0.00,0.00),
('f6e794741eb05107966ffadedbeb19be','55c0f5c4c14e54648e0f81345d9fe512',18,'2027-10-02',5419.58,291.01,0.00,0.00,0.00),
('f832dde2867153f48a5dba5ee59c790d','00eaf0da1cfd52bb87bffe6276a55058',12,'2026-05-12',4687.22,35.15,0.00,0.00,0.00),
('f8cbf6dd86bf5a6b94f7c5352f85caf5','a051b413d4e4568cb7bb0ae317b00250',10,'2027-09-22',3735.81,349.99,0.00,0.00,0.00),
('fb158f280c6c5eb09c8e946646ee17cb','9e4bcf50e41858b59f90e696f5efd5a4',9,'2026-01-09',6111.10,185.41,0.00,0.00,0.00),
('fb208889b63d5180baeea5c871ab58d0','0e86bb0cb4f658d4aafa3fc548030f10',4,'2026-11-03',1757.10,44.29,1513.17,0.00,0.00),
('fbf094f7479a52f3bcc08332af468059','55c0f5c4c14e54648e0f81345d9fe512',14,'2027-06-02',5260.00,450.59,0.00,0.00,0.00),
('fe0b4e1fe2f456e3bf073f680bb2c084','a3ce2fc8af9e5523819f7eabb22c6004',7,'2025-08-27',5230.70,490.68,0.00,0.00,0.00);

/*Table structure for table `loan_payments` */

DROP TABLE IF EXISTS `loan_payments`;

CREATE TABLE `loan_payments` (
  `id` varchar(64) NOT NULL,
  `reference` varchar(64) NOT NULL,
  `loan_application_id` varchar(64) NOT NULL,
  `amount` decimal(14,2) NOT NULL,
  `payment_method` varchar(30) NOT NULL,
  `paid_at` datetime NOT NULL,
  `recorded_by` varchar(100) NOT NULL,
  `payment_type` varchar(30) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `reference` (`reference`),
  KEY `ix_loan_payments_application_date` (`loan_application_id`,`paid_at`),
  CONSTRAINT `fk_loan_payments_application` FOREIGN KEY (`loan_application_id`) REFERENCES `loan_applications` (`id`) ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/*Data for the table `loan_payments` */

insert  into `loan_payments`(`id`,`reference`,`loan_application_id`,`amount`,`payment_method`,`paid_at`,`recorded_by`,`payment_type`) values 
('0720ccc044d856e8883402cdc83f60aa','OR-2026-000043','1aeab6bdd6d058e48a5a1ce955af3715',1629.85,'Cash','2026-07-10 09:22:00','Mara Villanueva','Regular'),
('09d5c55ea943510a981695126a0cef11','OR-2025-000057','7f3c5bd133195fca83daa8e55cbdf594',5330.93,'Cash','2025-12-18 16:10:00','Jerome Castillo','Advance'),
('0a3a6eefc28a57fd81740b0074179220','OR-2026-000080','76ed550b33415370b3602b17064404b5',3242.98,'Bank transfer','2026-12-16 00:27:00','Mara Villanueva','Regular'),
('0b92a0e0d6f95b0989d025a1c2787af9','OR-2026-000021','1aeab6bdd6d058e48a5a1ce955af3715',1629.83,'E-wallet','2026-04-07 12:31:00','Jerome Castillo','Advance'),
('0d281e20e1a55eba8b4c12f269f65266','OR-2026-000008','25e71ac2967354cda3fa6c8f0c0603c6',4141.16,'Cash','2026-02-05 09:38:00','Jerome Castillo','Advance'),
('0edd119f8e005356bf1c69102ccb0b66','OR-2026-000048','0e86bb0cb4f658d4aafa3fc548030f10',1906.39,'Cash','2026-08-03 16:07:00','Mara Villanueva','Regular'),
('0f2a5c58177357dbab58de6441e69068','OR-2026-000060','247bef9e63a95d209e55fe095ab889b7',4416.30,'E-wallet','2026-09-15 12:10:00','Mara Villanueva','Regular'),
('0f9ca86d5b6957b1a4287c15f43752c5','OR-2026-000023','00eaf0da1cfd52bb87bffe6276a55058',4722.38,'E-wallet','2026-04-12 12:32:00','Jerome Castillo','Regular'),
('1163ce2314015f79b6472d18a1b9ffde','OR-2026-000010','00eaf0da1cfd52bb87bffe6276a55058',4722.38,'Bank transfer','2026-02-10 10:14:00','Mara Villanueva','Advance'),
('124f3a77f7a258d7bedd315abdf6e415','OR-2026-000079','a051b413d4e4568cb7bb0ae317b00250',1800.00,'E-wallet','2026-12-16 00:25:00','Mara Villanueva','Advance'),
('1281578692ef5442a31b7ce4f07ebc42','OR-2025-000051','7f3c5bd133195fca83daa8e55cbdf594',5330.93,'Cash','2025-11-19 16:45:00','Jerome Castillo','Advance'),
('1315d663bcac5f90a6e3e9203d07a6bf','OR-2025-000011','4d9cb15d589f50dcbd0bd081f4ecfcdc',2843.16,'Cash','2025-04-14 16:53:00','Jerome Castillo','Regular'),
('1453a08741ac52628bb56ef29b8054ca','OR-2026-000078','211f1ff0dda3531f81a267846918e944',2000.00,'E-wallet','2026-12-14 14:27:00','Mara Villanueva','Advance'),
('1722fbc585e550c2979889ea19947a08','OR-2026-000046','76ed550b33415370b3602b17064404b5',3972.98,'Cash','2026-07-16 16:20:00','Jerome Castillo','Regular'),
('187dcb33e2565f66ae1ac6f159540c50','OR-2025-000033','a3ce2fc8af9e5523819f7eabb22c6004',5721.38,'Cash','2025-08-27 11:09:00','Jerome Castillo','Regular'),
('1a0e96e4b6ec52c29e723e15330bae38','OR-2026-000040','7f3c5bd133195fca83daa8e55cbdf594',5330.93,'Bank transfer','2026-06-20 15:35:00','Mara Villanueva','Regular'),
('1c923be821f85427b199bef59f01926a','OR-2026-000052','76ed550b33415370b3602b17064404b5',3242.98,'Bank transfer','2026-08-14 11:05:00','Mara Villanueva','Advance'),
('2023aa642cbd53c1a81f6c3591d406f0','OR-2026-000042','19ee1dd8aaa65afe9da1cd4de88b0466',2443.34,'Cash','2026-07-08 12:54:00','Mara Villanueva','Regular'),
('2114c9ae3a7c5b4d9644bfe046801db1','OR-2025-000039','a3ce2fc8af9e5523819f7eabb22c6004',5721.38,'Cash','2025-09-28 10:32:00','Jerome Castillo','Regular'),
('23b501dc70c65cb888c0a04cc4a2c32e','OR-2026-000050','19ee1dd8aaa65afe9da1cd4de88b0466',2443.34,'Cash','2026-08-08 11:44:00','Mara Villanueva','Regular'),
('25f2cf712f4758a289d2f634842ca797','OR-2026-000004','00eaf0da1cfd52bb87bffe6276a55058',4722.38,'Bank transfer','2026-01-12 11:21:00','Mara Villanueva','Regular'),
('298797bc58a0592389694df41a46851c','OR-2025-000053','ef042a9ef3165108b2176e3b92d02ef8',4264.77,'Bank transfer','2025-12-05 12:20:00','Jerome Castillo','Regular'),
('29e766e0c40858cca1e839e2d6e8ffaf','OR-2025-000014','ef042a9ef3165108b2176e3b92d02ef8',4264.74,'Cash','2025-05-05 10:42:00','Mara Villanueva','Regular'),
('2b9f976f03205a238c308f75861228cb','OR-2026-000027','55c0f5c4c14e54648e0f81345d9fe512',6960.59,'Cash','2026-05-03 15:30:00','Jerome Castillo','Regular'),
('2dd68d7b5f9f50b1a402dd7ba9635a49','OR-2026-000058','76ed550b33415370b3602b17064404b5',3242.98,'Bank transfer','2026-09-13 10:24:00','Mara Villanueva','Advance'),
('2fc70f03aab85a668ad921ede31849dd','OR-2025-000009','a3ce2fc8af9e5523819f7eabb22c6004',5721.38,'Cash','2025-03-28 12:16:00','Mara Villanueva','Regular'),
('326655d2a64e51648051313493c87f9c','OR-2025-000030','9e4bcf50e41858b59f90e696f5efd5a4',6296.51,'Cash','2025-08-07 09:44:00','Jerome Castillo','Advance'),
('327e99250d10591b9c6c3e59d7dc15e7','OR-2025-000042','00eaf0da1cfd52bb87bffe6276a55058',4722.38,'Cash','2025-10-13 16:23:00','Jerome Castillo','Regular'),
('32a19e347d7d5d21bef2c25e7711d7cf','OR-2026-000020','eac1e8b7e50b5dfb86809f266ce83ad0',1372.49,'Bank transfer','2026-03-24 13:40:00','Jerome Castillo','Regular'),
('331454e27217533d9c0c28eb01d8a670','OR-2026-000075','800c2779eebd5bedab54bcc0d964a8f4',3731.65,'E-wallet','2026-11-17 10:29:00','Mara Villanueva','Regular'),
('33f7c85cdc26514c85c4234ab49c251b','OR-2026-000066','14d62bb727ff53119878eec426244f0b',7698.12,'Cash','2026-10-11 14:51:00','Mara Villanueva','Regular'),
('34b51020921551a0969596cd8b192779','OR-2026-000013','7f3c5bd133195fca83daa8e55cbdf594',5330.93,'Bank transfer','2026-02-19 13:54:00','Mara Villanueva','Advance'),
('356439cd497555498fe254399fb15e3b','OR-2026-000074','76ed550b33415370b3602b17064404b5',3242.98,'Cash','2026-11-15 12:15:00','Jerome Castillo','Advance'),
('35f4a93e6d0e57609e070f9952c79912','OR-2025-000008','aa3146f057ed516b9023ff9f34c1d823',2144.52,'E-wallet','2025-03-21 15:14:00','Mara Villanueva','Regular'),
('38772940adc6552686b7dbca06473794','OR-2025-000058','eac1e8b7e50b5dfb86809f266ce83ad0',1372.49,'E-wallet','2025-12-24 12:30:00','Jerome Castillo','Regular'),
('428a62f0dc705bdbb14b0aabf96333ce','OR-2025-000025','9e4bcf50e41858b59f90e696f5efd5a4',6296.51,'Cash','2025-07-09 11:29:00','Jerome Castillo','Regular'),
('42ae03e2175f5f59b4d53f82c58df0cf','OR-2025-000018','a3ce2fc8af9e5523819f7eabb22c6004',5721.38,'Cash','2025-05-29 14:39:00','Mara Villanueva','Regular'),
('42df897a75775d1b9337130431c1b069','OR-2026-000011','4d9cb15d589f50dcbd0bd081f4ecfcdc',2843.17,'Cash','2026-02-14 14:13:00','Mara Villanueva','Regular'),
('4322a8468894590e81c2854e0a38fa97','OR-2026-000065','f7222256669a5b4cad81483c06082754',2723.42,'Bank transfer','2026-10-05 12:43:00','Jerome Castillo','Regular'),
('48935c2370865111ba0323379f384a78','OR-2026-000036','14d62bb727ff53119878eec426244f0b',7698.10,'Cash','2026-06-09 15:08:00','Jerome Castillo','Advance'),
('4998433b6c97570e83532ae431529d80','OR-2026-000035','19ee1dd8aaa65afe9da1cd4de88b0466',2993.34,'Cash','2026-06-08 12:28:00','Mara Villanueva','Regular'),
('4a56b003e6635ddc9de9a33406ebdc62','OR-2025-000048','25e71ac2967354cda3fa6c8f0c0603c6',4621.16,'Bank transfer','2025-11-07 14:32:00','Mara Villanueva','Advance'),
('4a803b092c255c15ad66e22ffb342191','OR-2025-000044','7f3c5bd133195fca83daa8e55cbdf594',5330.93,'Cash','2025-10-19 16:05:00','Mara Villanueva','Advance'),
('4b227d48db275ff58093761250026666','OR-2025-000015','9e4bcf50e41858b59f90e696f5efd5a4',7016.51,'Bank transfer','2025-05-11 12:33:00','Jerome Castillo','Regular'),
('4c2be3101f2851ef82c21c76dabb8721','OR-2026-000044','14d62bb727ff53119878eec426244f0b',7698.10,'Cash','2026-07-11 11:38:00','Jerome Castillo','Regular'),
('4e93c3ca2cc1518da06bfd022de6dd75','OR-2026-000063','55c0f5c4c14e54648e0f81345d9fe512',5710.59,'E-wallet','2026-10-01 10:06:00','Mara Villanueva','Advance'),
('51e7e34d51ec5e0381233b0069bd3862','OR-2026-000012','fa43d516a37f555d998970e75d307b9c',1286.71,'Cash','2026-02-18 12:16:00','Jerome Castillo','Regular'),
('547b874fac33592da2faf4b7a3cbe61c','OR-2025-000047','ef042a9ef3165108b2176e3b92d02ef8',4264.74,'Bank transfer','2025-11-05 11:54:00','Jerome Castillo','Regular'),
('572b98db04ff57fdb2a5a28348219604','OR-2025-000004','aa3146f057ed516b9023ff9f34c1d823',2144.52,'Bank transfer','2025-02-22 14:07:00','Mara Villanueva','Regular'),
('57932e9fcdc85d9fb645c93b62076653','OR-2025-000003','ef042a9ef3165108b2176e3b92d02ef8',4264.74,'Cash','2025-02-05 14:47:00','Jerome Castillo','Regular'),
('58607bc006ab5fa688e1e2ed56d4c240','OR-2026-000045','800c2779eebd5bedab54bcc0d964a8f4',3731.65,'Cash','2026-07-16 11:51:00','Mara Villanueva','Regular'),
('5a1c0a56b1a75bbfbe65ec02c35ac2b6','OR-2025-000056','4d9cb15d589f50dcbd0bd081f4ecfcdc',2843.16,'Cash','2025-12-14 16:06:00','Jerome Castillo','Regular'),
('5baca81aecb85d2dbf5491088adf98df','OR-2026-000014','eac1e8b7e50b5dfb86809f266ce83ad0',1372.49,'E-wallet','2026-02-24 16:50:00','Mara Villanueva','Regular'),
('5c3a8b3902b25dc6b94d15cdedf9b359','OR-2026-000055','7f3c5bd133195fca83daa8e55cbdf594',5330.90,'Cash','2026-08-20 13:19:00','Jerome Castillo','Regular'),
('5def26ccb0e65873b69ad11d45339689','OR-2026-000002','25e71ac2967354cda3fa6c8f0c0603c6',4141.16,'E-wallet','2026-01-08 13:16:00','Mara Villanueva','Regular'),
('5f02568e8e095a9f8691dd6ffe48acb4','OR-2026-000059','14d62bb727ff53119878eec426244f0b',7698.10,'Cash','2026-09-13 16:22:00','Jerome Castillo','Regular'),
('6178fbeee45850af8553b87b0b54ddc2','OR-2025-000010','ef042a9ef3165108b2176e3b92d02ef8',4264.74,'E-wallet','2025-04-04 13:29:00','Mara Villanueva','Advance'),
('62c6875964445ae5a6847e381d266b57','OR-2025-000005','a3ce2fc8af9e5523819f7eabb22c6004',6681.38,'Cash','2025-02-26 09:43:00','Jerome Castillo','Advance'),
('62ff2f2423e85500adbba74fd7b2fabc','OR-2025-000022','4d9cb15d589f50dcbd0bd081f4ecfcdc',2843.16,'Bank transfer','2025-06-16 14:33:00','Jerome Castillo','Regular'),
('6681497da584542cab1f83e7f4544bf5','OR-2025-000034','ef042a9ef3165108b2176e3b92d02ef8',4264.74,'Bank transfer','2025-09-06 14:50:00','Jerome Castillo','Regular'),
('6853b53a84d9524380e55853acb4c1a7','OR-2025-000020','9e4bcf50e41858b59f90e696f5efd5a4',6296.51,'Cash','2025-06-09 13:24:00','Mara Villanueva','Regular'),
('68a6cbc788405ea6a40d8319ea0f3c2c','OR-2025-000040','ef042a9ef3165108b2176e3b92d02ef8',4264.74,'Bank transfer','2025-10-03 15:05:00','Jerome Castillo','Advance'),
('6a3a51b97f0c514082eee8ea163e27f5','OR-2025-000026','00eaf0da1cfd52bb87bffe6276a55058',4722.38,'Cash','2025-07-12 15:39:00','Jerome Castillo','Regular'),
('6ca5e6a26634530eada096babfaa2965','OR-2025-000021','00eaf0da1cfd52bb87bffe6276a55058',5262.38,'Bank transfer','2025-06-13 12:18:00','Jerome Castillo','Regular'),
('7042ff618b9d50f4a361da15e644dcbf','OR-2025-000017','aa3146f057ed516b9023ff9f34c1d823',2144.50,'Bank transfer','2025-05-21 12:50:00','Mara Villanueva','Regular'),
('706ca103613a5c26808a5092851667e5','OR-2025-000029','ef042a9ef3165108b2176e3b92d02ef8',4264.74,'Cash','2025-08-03 15:53:00','Jerome Castillo','Advance'),
('71403c981e655105822376c23f4862b5','OR-2026-000034','55c0f5c4c14e54648e0f81345d9fe512',5710.59,'E-wallet','2026-06-03 15:24:00','Mara Villanueva','Regular'),
('740a075e211c5ecaa5f68d73c17834bf','OR-2026-000022','25e71ac2967354cda3fa6c8f0c0603c6',4141.17,'E-wallet','2026-04-08 15:25:00','Mara Villanueva','Regular'),
('750503c804765f4aa99908996b9ff2b1','OR-2026-000067','76ed550b33415370b3602b17064404b5',3242.98,'Cash','2026-10-13 15:08:00','Jerome Castillo','Advance'),
('784b615e85065fbcbd3a7583c7b76898','OR-2026-000032','fa43d516a37f555d998970e75d307b9c',1286.71,'Cash','2026-05-17 14:10:00','Mara Villanueva','Regular'),
('849d351bd57d5f38b089df96c7fda624','OR-2026-000031','800c2779eebd5bedab54bcc0d964a8f4',3731.65,'Cash','2026-05-16 16:34:00','Mara Villanueva','Regular'),
('849e6b4ec9e25a69b066c2319e307495','OR-2026-000015','1aeab6bdd6d058e48a5a1ce955af3715',1629.83,'Bank transfer','2026-03-07 13:15:00','Mara Villanueva','Advance'),
('85500d126c2559a5bb433cd8e6033513','OR-2024-000001','aa3146f057ed516b9023ff9f34c1d823',2269.52,'Cash','2024-12-19 09:41:00','Mara Villanueva','Advance'),
('85669cb34a0b5c0b89046fa82f4e6217','OR-2026-000016','25e71ac2967354cda3fa6c8f0c0603c6',4141.16,'Cash','2026-03-08 15:48:00','Jerome Castillo','Regular'),
('8ac275d17a6c5b33905c39abc7364b4f','OR-2026-000070','211f1ff0dda3531f81a267846918e944',5065.80,'E-wallet','2026-10-25 12:47:00','Mara Villanueva','Regular'),
('8d3b9ff922985cb6a5829229bc1e57a2','OR-2026-000005','fa43d516a37f555d998970e75d307b9c',1361.71,'E-wallet','2026-01-17 14:38:00','Jerome Castillo','Regular'),
('944973e38cbc5b2da43a0601ef639b7d','OR-2025-000019','ef042a9ef3165108b2176e3b92d02ef8',4264.74,'Cash','2025-06-04 09:19:00','Mara Villanueva','Advance'),
('94b7da33c5fa5589b36a6c8f829b40ca','OR-2026-000039','fa43d516a37f555d998970e75d307b9c',1286.71,'Cash','2026-06-17 10:54:00','Mara Villanueva','Regular'),
('95060a688b50572b8fe0fa532949a67b','OR-2026-000003','4d9cb15d589f50dcbd0bd081f4ecfcdc',2843.16,'Cash','2026-01-11 13:47:00','Jerome Castillo','Advance'),
('9587e9950eb4577eb8fc53a646e98553','OR-2025-000045','a3ce2fc8af9e5523819f7eabb22c6004',57213.72,'Cash','2025-10-22 09:49:00','Jerome Castillo','Early Settlement'),
('9943c700ad2b5c668cdc7943385a855b','OR-2026-000030','1aeab6bdd6d058e48a5a1ce955af3715',1695.02,'E-wallet','2026-05-14 14:32:00','Jerome Castillo','Regular'),
('9a44e96579d0531c8e0cb8bbd422f105','OR-2025-000016','4d9cb15d589f50dcbd0bd081f4ecfcdc',2843.16,'Cash','2025-05-11 16:43:00','Mara Villanueva','Advance'),
('9db6a170bc5855b29c0bf69e9e412af6','OR-2026-000051','14d62bb727ff53119878eec426244f0b',7698.10,'E-wallet','2026-08-09 12:34:00','Jerome Castillo','Advance'),
('9ee5046133235ddf844179d260611ef5','OR-2026-000056','0e86bb0cb4f658d4aafa3fc548030f10',1801.39,'Bank transfer','2026-09-01 10:30:00','Mara Villanueva','Advance'),
('9f5a528d7ea2598a95afcb570f5c794c','OR-2025-000036','00eaf0da1cfd52bb87bffe6276a55058',4722.38,'E-wallet','2025-09-12 12:21:00','Mara Villanueva','Regular'),
('9f7839735dac5f2ba253db055fd7163b','OR-2026-000062','211f1ff0dda3531f81a267846918e944',5915.80,'Cash','2026-09-23 13:46:00','Mara Villanueva','Advance'),
('a07d5b5f3c465008bbb115cecfebdf8c','OR-2026-000049','55c0f5c4c14e54648e0f81345d9fe512',5939.01,'Bank transfer','2026-08-07 13:52:00','Mara Villanueva','Regular'),
('a6141675c5e25f82aaee903533da35fa','OR-2026-000077','55c0f5c4c14e54648e0f81345d9fe512',5710.59,'Cash','2026-12-03 15:39:00','Jerome Castillo','Regular'),
('a74ea3190c1f51a899bf8725c26023d9','OR-2025-000055','25e71ac2967354cda3fa6c8f0c0603c6',4306.81,'E-wallet','2025-12-13 13:50:00','Jerome Castillo','Regular'),
('a76b0f4e121f57bdb3738adac83786e0','OR-2025-000001','ef042a9ef3165108b2176e3b92d02ef8',5224.74,'Bank transfer','2025-01-06 15:54:00','Mara Villanueva','Regular'),
('a8fcb3f6323a57e196e3fd1abe1a1717','OR-2026-000057','55c0f5c4c14e54648e0f81345d9fe512',5710.59,'E-wallet','2026-09-03 16:27:00','Mara Villanueva','Regular'),
('acc9ec7f863c571ba487986047caded5','OR-2026-000061','800c2779eebd5bedab54bcc0d964a8f4',3731.65,'E-wallet','2026-09-16 10:31:00','Mara Villanueva','Regular'),
('add0fce63a865c12ac0f6394f0203970','OR-2026-000028','14d62bb727ff53119878eec426244f0b',8148.10,'Cash','2026-05-11 11:13:00','Jerome Castillo','Regular'),
('ae979c153b73583399b72f30730cfb06','OR-2025-000007','4d9cb15d589f50dcbd0bd081f4ecfcdc',3483.16,'Cash','2025-03-14 16:25:00','Jerome Castillo','Regular'),
('b0018e37844b59cfb94e050a0d93efb9','OR-2025-000006','ef042a9ef3165108b2176e3b92d02ef8',4264.74,'Cash','2025-03-06 14:22:00','Mara Villanueva','Regular'),
('b318b420f2b352fd9fa4fc458cee145f','OR-2025-000050','4d9cb15d589f50dcbd0bd081f4ecfcdc',2843.16,'Cash','2025-11-14 15:28:00','Jerome Castillo','Regular'),
('b707a539ce3254d4b59c3e6caf62d6eb','OR-2026-000018','fa43d516a37f555d998970e75d307b9c',1338.18,'Cash','2026-03-21 10:33:00','Mara Villanueva','Regular'),
('bd3588b4a8c555f4990f13a908652fa6','OR-2025-000049','00eaf0da1cfd52bb87bffe6276a55058',4722.38,'Cash','2025-11-10 13:18:00','Mara Villanueva','Advance'),
('bd6e2bccf594554595e5933ec2828ec0','OR-2026-000037','1aeab6bdd6d058e48a5a1ce955af3715',1629.83,'E-wallet','2026-06-10 11:13:00','Jerome Castillo','Regular'),
('bdc689a6f2095012814f8577f4c168d5','OR-2025-000054','00eaf0da1cfd52bb87bffe6276a55058',4722.38,'Bank transfer','2025-12-12 10:47:00','Jerome Castillo','Regular'),
('c1974915530a50b8af87ea06be6ecf78','OR-2025-000035','9e4bcf50e41858b59f90e696f5efd5a4',6296.51,'Cash','2025-09-08 11:11:00','Mara Villanueva','Advance'),
('c24610ec7926501f9d6e6c654a966fd1','OR-2025-000046','eac1e8b7e50b5dfb86809f266ce83ad0',1452.49,'Bank transfer','2025-10-24 12:46:00','Jerome Castillo','Regular'),
('c3aa352796d554ebbb9d4f981f6c4da9','OR-2026-000033','7f3c5bd133195fca83daa8e55cbdf594',5330.93,'E-wallet','2026-05-18 11:25:00','Jerome Castillo','Advance'),
('c472946cd58f5cb1a0c0946dc94a8363','OR-2026-000068','247bef9e63a95d209e55fe095ab889b7',4416.30,'E-wallet','2026-10-15 15:34:00','Jerome Castillo','Regular'),
('c4a892486af156f78e6e865cbe611afd','OR-2025-000052','eac1e8b7e50b5dfb86809f266ce83ad0',1372.49,'Cash','2025-11-24 12:12:00','Mara Villanueva','Regular'),
('c69f555d5f615790847bbeab1dfee11a','OR-2025-000038','7f3c5bd133195fca83daa8e55cbdf594',6530.93,'Cash','2025-09-20 15:50:00','Mara Villanueva','Regular'),
('c995a442778255f0bf8feb83e79869bc','OR-2026-000047','7f3c5bd133195fca83daa8e55cbdf594',5330.93,'Bank transfer','2026-07-22 13:35:00','Mara Villanueva','Regular'),
('c9a35dfbd79d53cb898e2e405f6e8c71','OR-2025-000012','aa3146f057ed516b9023ff9f34c1d823',2144.52,'Bank transfer','2025-04-22 11:21:00','Mara Villanueva','Regular'),
('ca8e94294a9857d7a6fcb4d89843a54f','OR-2025-000043','4d9cb15d589f50dcbd0bd081f4ecfcdc',2843.16,'Cash','2025-10-15 10:25:00','Jerome Castillo','Regular'),
('cbc1a6ac522352acae30383cee84ba94','OR-2025-000037','4d9cb15d589f50dcbd0bd081f4ecfcdc',2843.16,'Cash','2025-09-16 13:45:00','Mara Villanueva','Regular'),
('cd7e637589ea556ab242c64478477270','OR-2025-000023','a3ce2fc8af9e5523819f7eabb22c6004',5721.38,'Cash','2025-06-25 15:13:00','Jerome Castillo','Advance'),
('cece5291f2f75d20be68a33768528ebd','OR-2025-000032','00eaf0da1cfd52bb87bffe6276a55058',4722.38,'Bank transfer','2025-08-13 10:11:00','Jerome Castillo','Regular'),
('cfef4bc18ebb56fb8def7ba998a930b6','OR-2026-000073','247bef9e63a95d209e55fe095ab889b7',4416.30,'Cash','2026-11-13 15:52:00','Mara Villanueva','Advance'),
('d13af2305dbb54e182d6952531733fbe','OR-2026-000019','7f3c5bd133195fca83daa8e55cbdf594',5330.93,'Cash','2026-03-22 13:09:00','Mara Villanueva','Regular'),
('d388c6c09e7c51c19000f88fe05d435a','OR-2025-000002','aa3146f057ed516b9023ff9f34c1d823',2144.52,'Cash','2025-01-20 11:14:00','Jerome Castillo','Advance'),
('d565da6e9dec5ca197f3af46f3a6fe6e','OR-2026-000006','7f3c5bd133195fca83daa8e55cbdf594',5330.93,'Cash','2026-01-20 15:18:00','Jerome Castillo','Regular'),
('d584ba22860a5b9e99c441eabb6ca7e1','OR-2025-000031','4d9cb15d589f50dcbd0bd081f4ecfcdc',2843.16,'Cash','2025-08-12 16:29:00','Mara Villanueva','Advance'),
('d616fe7244c950af84018202eba9c645','OR-2026-000024','800c2779eebd5bedab54bcc0d964a8f4',4571.65,'Cash','2026-04-16 10:31:00','Mara Villanueva','Regular'),
('d8dff92b83e85b3db5a30ea9c38b4bbd','OR-2026-000053','247bef9e63a95d209e55fe095ab889b7',4921.30,'Cash','2026-08-15 13:48:00','Mara Villanueva','Regular'),
('d9adc0cceaec505e967f5edafc4097c2','OR-2025-000024','ef042a9ef3165108b2176e3b92d02ef8',4264.74,'Bank transfer','2025-07-05 10:20:00','Jerome Castillo','Regular'),
('db3b4a3dc2f05969b61a0e37f173f7f6','OR-2026-000071','55c0f5c4c14e54648e0f81345d9fe512',5710.59,'Bank transfer','2026-11-02 14:46:00','Mara Villanueva','Regular'),
('dd97597e75af4dafb158093c8dd97b05','OR-2026-000001','a5d9a91495eb4512be05ee5850350639',2000.00,'Cash','2026-12-13 00:00:00','CashABay Admin','Advance'),
('de9d0563253f58a89c2776cf4e06e928','OR-2025-000013','a3ce2fc8af9e5523819f7eabb22c6004',5721.38,'Bank transfer','2025-04-27 15:35:00','Jerome Castillo','Regular'),
('e04534d28a575871a277dbfa16e421e6','OR-2026-000064','0e86bb0cb4f658d4aafa3fc548030f10',1801.39,'E-wallet','2026-10-04 11:48:00','Jerome Castillo','Regular'),
('e0b72d1e018b561db89d5e3e99857b53','OR-2026-000007','eac1e8b7e50b5dfb86809f266ce83ad0',1372.49,'Cash','2026-01-25 13:45:00','Mara Villanueva','Regular'),
('e13d4a8687ab576eb45c167b5b506109','OR-2026-000054','800c2779eebd5bedab54bcc0d964a8f4',3731.65,'Cash','2026-08-16 11:10:00','Mara Villanueva','Regular'),
('e1660109cdde5079a88e2b5b60da24af','OR-2026-000069','800c2779eebd5bedab54bcc0d964a8f4',3731.65,'Bank transfer','2026-10-16 09:50:00','Jerome Castillo','Regular'),
('e29f1319b7d3574f9ac0a29b47c08612','OR-2026-000038','800c2779eebd5bedab54bcc0d964a8f4',3731.65,'Bank transfer','2026-06-16 12:10:00','Mara Villanueva','Regular'),
('e37e65cd04ac5d49abd920768919fa87','OR-2026-000026','7f3c5bd133195fca83daa8e55cbdf594',5330.93,'E-wallet','2026-04-21 09:29:00','Jerome Castillo','Regular'),
('e6e581870085594c81776a9004aec8fa','OR-2025-000028','a3ce2fc8af9e5523819f7eabb22c6004',5721.38,'E-wallet','2025-07-24 10:15:00','Mara Villanueva','Advance'),
('e8034f834347504e924dcc1db6efc623','OR-2026-000017','00eaf0da1cfd52bb87bffe6276a55058',4722.38,'Cash','2026-03-12 16:22:00','Mara Villanueva','Regular'),
('eb83784735db5b1397bab3cd41821d1f','OR-2026-000025','fa43d516a37f555d998970e75d307b9c',1286.71,'Bank transfer','2026-04-17 13:23:00','Mara Villanueva','Regular'),
('ef614ed1cfe6543db445559e035f1114','OR-2026-000009','1aeab6bdd6d058e48a5a1ce955af3715',1724.83,'Bank transfer','2026-02-07 13:54:00','Jerome Castillo','Advance'),
('effca7160e645fada70b2706e6bd2ee5','OR-2025-000027','4d9cb15d589f50dcbd0bd081f4ecfcdc',2956.89,'Cash','2025-07-19 11:51:00','Mara Villanueva','Regular'),
('f35ff1d281dc5f8596ca8f498e4191df','OR-2026-000041','55c0f5c4c14e54648e0f81345d9fe512',5710.59,'Cash','2026-07-03 11:07:00','Mara Villanueva','Regular'),
('f462c73318c7536991b35b56f23e1e41','OR-2026-000076','211f1ff0dda3531f81a267846918e944',5065.80,'Cash','2026-11-25 10:17:00','Mara Villanueva','Regular'),
('f4d7fd0f4f7351a8ad259e1494318b95','OR-2026-000072','f7222256669a5b4cad81483c06082754',2573.42,'Cash','2026-11-05 11:54:00','Jerome Castillo','Regular'),
('fa42233014355362ae24a4fd50fd974e','OR-2025-000041','9e4bcf50e41858b59f90e696f5efd5a4',44075.53,'Cash','2025-10-04 11:46:00','Jerome Castillo','Early Settlement'),
('fe64aeb8256c58a4bb0df0e8e4a2b520','OR-2026-000029','00eaf0da1cfd52bb87bffe6276a55058',4722.37,'Bank transfer','2026-05-12 09:22:00','Mara Villanueva','Regular');

/*Table structure for table `loan_product_documents` */

DROP TABLE IF EXISTS `loan_product_documents`;

CREATE TABLE `loan_product_documents` (
  `product_id` varchar(64) NOT NULL,
  `document_name` varchar(120) NOT NULL,
  PRIMARY KEY (`product_id`,`document_name`),
  CONSTRAINT `fk_product_documents_product` FOREIGN KEY (`product_id`) REFERENCES `loan_products` (`id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/*Data for the table `loan_product_documents` */

insert  into `loan_product_documents`(`product_id`,`document_name`) values 
('seed-emergency','Government ID'),
('seed-emergency','Proof of income'),
('seed-personal','Government ID'),
('seed-personal','Proof of address'),
('seed-personal','Proof of income'),
('seed-salary','Certificate of employment'),
('seed-salary','Government ID'),
('seed-salary','Recent payslips');

/*Table structure for table `loan_product_terms` */

DROP TABLE IF EXISTS `loan_product_terms`;

CREATE TABLE `loan_product_terms` (
  `product_id` varchar(64) NOT NULL,
  `term_months` int(11) NOT NULL,
  PRIMARY KEY (`product_id`,`term_months`),
  CONSTRAINT `fk_product_terms_product` FOREIGN KEY (`product_id`) REFERENCES `loan_products` (`id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/*Data for the table `loan_product_terms` */

insert  into `loan_product_terms`(`product_id`,`term_months`) values 
('seed-emergency',6),
('seed-emergency',12),
('seed-personal',6),
('seed-personal',12),
('seed-personal',18),
('seed-personal',24),
('seed-salary',6),
('seed-salary',12),
('seed-salary',18),
('seed-salary',24);

/*Table structure for table `loan_products` */

DROP TABLE IF EXISTS `loan_products`;

CREATE TABLE `loan_products` (
  `id` varchar(64) NOT NULL,
  `name` varchar(80) NOT NULL,
  `interest_type` varchar(20) NOT NULL,
  `annual_interest_rate` decimal(7,4) NOT NULL,
  `processing_fee` decimal(7,4) NOT NULL,
  `minimum_amount` decimal(14,2) NOT NULL,
  `maximum_amount` decimal(14,2) NOT NULL,
  `collateral_required` tinyint(1) NOT NULL DEFAULT 0,
  `grace_period_days` int(11) NOT NULL DEFAULT 0,
  `late_penalty_rate` decimal(7,4) NOT NULL DEFAULT 0.0000,
  `is_active` tinyint(1) NOT NULL DEFAULT 1,
  `calculation_method` varchar(20) NOT NULL DEFAULT 'Diminishing',
  PRIMARY KEY (`id`),
  UNIQUE KEY `name` (`name`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/*Data for the table `loan_products` */

insert  into `loan_products`(`id`,`name`,`interest_type`,`annual_interest_rate`,`processing_fee`,`minimum_amount`,`maximum_amount`,`collateral_required`,`grace_period_days`,`late_penalty_rate`,`is_active`,`calculation_method`) values 
('seed-emergency','Emergency Loan','Fixed',10.0000,1.0000,2000.00,30000.00,0,2,2.0000,1,'Diminishing'),
('seed-personal','Personal Loan','Fixed',12.0000,2.0000,5000.00,100000.00,0,3,2.0000,1,'Diminishing'),
('seed-salary','Salary Loan','Fixed',9.0000,1.0000,10000.00,250000.00,0,3,2.0000,1,'Diminishing');

/*Table structure for table `loan_receipt_sequences` */

DROP TABLE IF EXISTS `loan_receipt_sequences`;

CREATE TABLE `loan_receipt_sequences` (
  `receipt_year` int(11) NOT NULL,
  `last_number` bigint(20) NOT NULL DEFAULT 0,
  PRIMARY KEY (`receipt_year`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/*Data for the table `loan_receipt_sequences` */

insert  into `loan_receipt_sequences`(`receipt_year`,`last_number`) values 
(2024,1),
(2025,58),
(2026,80);

/*Table structure for table `staff_audit` */

DROP TABLE IF EXISTS `staff_audit`;

CREATE TABLE `staff_audit` (
  `id` bigint(20) NOT NULL AUTO_INCREMENT,
  `actor_id` varchar(64) NOT NULL,
  `actor_name` varchar(100) NOT NULL,
  `event_type` varchar(64) NOT NULL,
  `subject_id` varchar(64) NOT NULL,
  `details` varchar(1500) NOT NULL,
  `created_at` datetime NOT NULL DEFAULT current_timestamp(),
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/*Data for the table `staff_audit` */

insert  into `staff_audit`(`id`,`actor_id`,`actor_name`,`event_type`,`subject_id`,`details`,`created_at`) values 
(1,'b546fdb12cde4bf3ae02fb26677106ab','CashAdmin','Credit decision','c5c9f2442f4e4e6bbbf90e28671b14d7','Pending to Approved - ','2026-12-17 12:29:06');

/*Table structure for table `user_accounts` */

DROP TABLE IF EXISTS `user_accounts`;

CREATE TABLE `user_accounts` (
  `id` varchar(64) NOT NULL,
  `username` varchar(50) NOT NULL,
  `display_name` varchar(100) NOT NULL,
  `role` varchar(30) NOT NULL,
  `is_active` tinyint(1) NOT NULL DEFAULT 1,
  `password_salt` varchar(128) NOT NULL,
  `password_hash` varchar(128) NOT NULL,
  `created_at` datetime NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `username` (`username`),
  KEY `ix_users_role_active` (`role`,`is_active`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/*Data for the table `user_accounts` */

insert  into `user_accounts`(`id`,`username`,`display_name`,`role`,`is_active`,`password_salt`,`password_hash`,`created_at`) values 
('0c27b5e179034a5395b61685e18bdcfb','cashier','cashier','Cashier',1,'Zq7gJZZFv01+u7HINvjFTA==','dmfjmsoMR6hgXTqwYdUqG9Kbwua7xSzVJF3eXE2Eaq4=','2026-12-03 08:32:35'),
('9bafaaa6eb7742b5811042268e6a4520','DionCandel','Dion Miranda Candel','Borrower',1,'Qu3OUdj+D01MztRlppwfVg==','xz+bc+OUk14jyp9yreIt68s/OAZzItFjBIAPSkJlEk4=','2026-12-17 01:32:19'),
('a2e2f4cb7457419290bb3f78ab070ee8','Altair001','Raph Altair','Borrower',1,'W7YuIaUgELhBDfnTZafFfg==','wA4ePxfAvyHqbLZ1YFx8cGHpwjnGjZNmZBv4zCScYUA=','2026-12-01 14:53:22'),
('b546fdb12cde4bf3ae02fb26677106ab','CashAdmin','CashABay Admin','Admin',1,'S0fcQQV6qPBwi0Fs4hnniQ==','sQyxHn0YtYngiDLx7nXZ6DlxVlPns/5oPBRm2ueAsN8=','2026-12-01 10:10:17'),
('f13a61b039bd4b3091fe904ee7eec909','loanstaff','loanstaff','Loan Officer',1,'zmRHMiApvnXYUzRbOtbOqA==','ZAjfKI8gT1v5HWstJ+b0jhmqKEbRD9YvJGQz71bFKa8=','2026-12-03 08:32:17');

/*Table structure for table `installment_payments` */

DROP TABLE IF EXISTS `installment_payments`;

/*!50001 DROP VIEW IF EXISTS `installment_payments` */;
/*!50001 DROP TABLE IF EXISTS `installment_payments` */;

/*!50001 CREATE TABLE  `installment_payments`(
 `installment_id` varchar(64) ,
 `principal_paid` decimal(36,2) ,
 `interest_paid` decimal(36,2) ,
 `penalty_paid` decimal(36,2) ,
 `charges_paid` decimal(36,2) 
)*/;

/*Table structure for table `loan_application_details` */

DROP TABLE IF EXISTS `loan_application_details`;

/*!50001 DROP VIEW IF EXISTS `loan_application_details` */;
/*!50001 DROP TABLE IF EXISTS `loan_application_details` */;

/*!50001 CREATE TABLE  `loan_application_details`(
 `id` varchar(64) ,
 `reference` varchar(64) ,
 `profile_id` varchar(64) ,
 `officer_id` varchar(64) ,
 `borrower_account_id` varchar(64) ,
 `borrower_name` varchar(100) ,
 `loan_product_id` varchar(64) ,
 `loan_product` varchar(80) ,
 `requested_amount` decimal(14,2) ,
 `purpose` varchar(500) ,
 `term_months` int(11) ,
 `desired_release_date` date ,
 `co_maker` varchar(150) ,
 `collateral_notes` varchar(500) ,
 `status` varchar(30) ,
 `submitted_at` datetime ,
 `review_notes` varchar(1000) 
)*/;

/*Table structure for table `loan_installment_balances` */

DROP TABLE IF EXISTS `loan_installment_balances`;

/*!50001 DROP VIEW IF EXISTS `loan_installment_balances` */;
/*!50001 DROP TABLE IF EXISTS `loan_installment_balances` */;

/*!50001 CREATE TABLE  `loan_installment_balances`(
 `id` varchar(64) ,
 `loan_application_id` varchar(64) ,
 `installment_no` int(11) ,
 `due_date` date ,
 `principal_due` decimal(14,2) ,
 `interest_due` decimal(14,2) ,
 `penalty_due` decimal(14,2) ,
 `charges_due` decimal(14,2) ,
 `carried_penalty` decimal(14,2) ,
 `principal_paid` decimal(36,2) ,
 `interest_paid` decimal(36,2) ,
 `penalty_paid` decimal(36,2) ,
 `charges_paid` decimal(36,2) ,
 `status` varchar(14) 
)*/;

/*View structure for view installment_payments */

/*!50001 DROP TABLE IF EXISTS `installment_payments` */;
/*!50001 DROP VIEW IF EXISTS `installment_payments` */;

/*!50001 CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY INVOKER VIEW `installment_payments` AS select `loan_payment_allocations`.`installment_id` AS `installment_id`,sum(`loan_payment_allocations`.`principal_amount`) AS `principal_paid`,sum(`loan_payment_allocations`.`interest_amount`) AS `interest_paid`,sum(`loan_payment_allocations`.`penalty_amount`) AS `penalty_paid`,sum(`loan_payment_allocations`.`charges_amount`) AS `charges_paid` from `loan_payment_allocations` group by `loan_payment_allocations`.`installment_id` */;

/*View structure for view loan_application_details */

/*!50001 DROP TABLE IF EXISTS `loan_application_details` */;
/*!50001 DROP VIEW IF EXISTS `loan_application_details` */;

/*!50001 CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY INVOKER VIEW `loan_application_details` AS select `a`.`id` AS `id`,`a`.`reference` AS `reference`,`a`.`profile_id` AS `profile_id`,`a`.`officer_id` AS `officer_id`,`b`.`account_id` AS `borrower_account_id`,`a`.`name_at_submission` AS `borrower_name`,`a`.`loan_product_id` AS `loan_product_id`,`p`.`name` AS `loan_product`,`a`.`requested_amount` AS `requested_amount`,`a`.`purpose` AS `purpose`,`a`.`term_months` AS `term_months`,`a`.`desired_release_date` AS `desired_release_date`,`a`.`co_maker` AS `co_maker`,`a`.`collateral_notes` AS `collateral_notes`,`a`.`status` AS `status`,`a`.`submitted_at` AS `submitted_at`,`a`.`review_notes` AS `review_notes` from ((`loan_applications` `a` join `borrowers` `b` on(`b`.`id` = `a`.`profile_id`)) join `loan_products` `p` on(`p`.`id` = `a`.`loan_product_id`)) */;

/*View structure for view loan_installment_balances */

/*!50001 DROP TABLE IF EXISTS `loan_installment_balances` */;
/*!50001 DROP VIEW IF EXISTS `loan_installment_balances` */;

/*!50001 CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY INVOKER VIEW `loan_installment_balances` AS select `s`.`id` AS `id`,`s`.`loan_application_id` AS `loan_application_id`,`s`.`installment_no` AS `installment_no`,`s`.`due_date` AS `due_date`,`s`.`principal_due` AS `principal_due`,`s`.`interest_due` AS `interest_due`,`s`.`penalty_due` AS `penalty_due`,`s`.`charges_due` AS `charges_due`,`s`.`carried_penalty` AS `carried_penalty`,coalesce(`x`.`principal_paid`,0) AS `principal_paid`,coalesce(`x`.`interest_paid`,0) AS `interest_paid`,coalesce(`x`.`penalty_paid`,0) AS `penalty_paid`,coalesce(`x`.`charges_paid`,0) AS `charges_paid`,case when `s`.`principal_due` + `s`.`interest_due` + `s`.`penalty_due` + `s`.`charges_due` <= coalesce(`x`.`principal_paid` + `x`.`interest_paid` + `x`.`penalty_paid` + `x`.`charges_paid`,0) then 'Paid' when to_days(curdate()) - to_days(`s`.`due_date`) > if(`d`.`daily_penalty_rate` is null,`p`.`grace_period_days`,`d`.`grace_days`) then 'Overdue' when `x`.`principal_paid` + `x`.`interest_paid` + `x`.`penalty_paid` + `x`.`charges_paid` > 0 then 'Partially Paid' when curdate() >= `s`.`due_date` then 'Due' else 'Upcoming' end AS `status` from ((((`loan_payment_schedule` `s` join `loan_applications` `a` on(`a`.`id` = `s`.`loan_application_id`)) join `loan_products` `p` on(`p`.`id` = `a`.`loan_product_id`)) left join `loan_disbursements` `d` on(`d`.`application_id` = `s`.`loan_application_id`)) left join `installment_payments` `x` on(`x`.`installment_id` = `s`.`id`)) */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;
