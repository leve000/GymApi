-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Gép: 127.0.0.1
-- Létrehozás ideje: 2026. Dec 02. 09:26
-- Kiszolgáló verziója: 10.4.32-MariaDB
-- PHP verzió: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Adatbázis: `gymdb`
--

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `lessons`
--

DROP TABLE IF EXISTS `lessons`;
CREATE TABLE `lessons` (
  `Id` char(36) NOT NULL,
  `Name` varchar(50) DEFAULT NULL,
  `Trainer` varchar(50) DEFAULT NULL,
  `DurationMinutes` int(11) DEFAULT NULL,
  `Level` int(11) DEFAULT NULL,
  `RegTime` datetime DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- A tábla adatainak kiíratása `lessons`
--

INSERT INTO `lessons` (`Id`, `Name`, `Trainer`, `DurationMinutes`, `Level`, `RegTime`) VALUES
('21ce0b1d-f619-4b32-a073-43c80df608e3', 'MMA', 'Charlie Kirk', 45, 3, '2026-12-02 09:21:50'),
('f0145df8-ee1c-11f1-8df4-3024a98cfb00', 'Yoga', 'Peter', 60, 1, '2026-12-02 07:52:27'),
('f0147ff1-ee1c-11f1-8df4-3024a98cfb00', 'Fitness', 'David', 45, 2, '2026-12-02 07:52:27'),
('f014809e-ee1c-11f1-8df4-3024a98cfb00', 'Boxing', 'John', 90, 3, '2026-12-02 07:52:27'),
('f01480c9-ee1c-11f1-8df4-3024a98cfb00', 'Pilates', 'Anna', 50, 1, '2026-12-02 07:52:27'),
('f01480e6-ee1c-11f1-8df4-3024a98cfb00', 'Crossfit', 'Mark', 60, 3, '2026-12-02 07:52:27');

--
-- Indexek a kiírt táblákhoz
--

--
-- A tábla indexei `lessons`
--
ALTER TABLE `lessons`
  ADD PRIMARY KEY (`Id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
