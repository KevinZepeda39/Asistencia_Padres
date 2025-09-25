-- phpMyAdmin SQL Dump
-- version 5.2.0
-- https://www.phpmyadmin.net/
--
-- Servidor: 127.0.0.1:3306
-- Tiempo de generación: 25-09-2025 a las 02:36:50
-- Versión del servidor: 8.0.42
-- Versión de PHP: 8.0.26

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Base de datos: `sistema_escolar`
--

DELIMITER $$
--
-- Procedimientos
--
DROP PROCEDURE IF EXISTS `RegistrarAsistencia`$$
CREATE DEFINER=`root`@`localhost` PROCEDURE `RegistrarAsistencia` (IN `p_IdEvento` INT, IN `p_IdPadre` INT, IN `p_IdAlumno` INT, IN `p_Estado` ENUM('Presente','Ausente','Justificado'), IN `p_Observaciones` TEXT)   BEGIN
    INSERT INTO Asistencias (IdEvento, IdPadre, IdAlumno, Estado, Observaciones)
    VALUES (p_IdEvento, p_IdPadre, p_IdAlumno, p_Estado, p_Observaciones)
    ON DUPLICATE KEY UPDATE 
        Estado = p_Estado,
        Observaciones = p_Observaciones,
        FechaRegistro = CURRENT_TIMESTAMP;
END$$

DELIMITER ;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `alumnos`
--

DROP TABLE IF EXISTS `alumnos`;
CREATE TABLE IF NOT EXISTS `alumnos` (
  `IdAlumno` int NOT NULL AUTO_INCREMENT,
  `Carnet` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
  `NombreCompleto` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `FechaNacimiento` date NOT NULL,
  `IdNivelActual` int DEFAULT NULL,
  `FechaRegistro` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `Estado` tinyint(1) DEFAULT '1',
  PRIMARY KEY (`IdAlumno`),
  UNIQUE KEY `Carnet` (`Carnet`),
  KEY `IdNivelActual` (`IdNivelActual`),
  KEY `idx_alumnos_carnet` (`Carnet`),
  KEY `idx_alumnos_nombre` (`NombreCompleto`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Volcado de datos para la tabla `alumnos`
--

INSERT INTO `alumnos` (`IdAlumno`, `Carnet`, `NombreCompleto`, `FechaNacimiento`, `IdNivelActual`, `FechaRegistro`, `Estado`) VALUES
(1, 'ALU001', 'María José Pérez García', '2010-05-15', 1, '2025-09-25 02:36:07', 1);

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `asistencias`
--

DROP TABLE IF EXISTS `asistencias`;
CREATE TABLE IF NOT EXISTS `asistencias` (
  `IdAsistencia` int NOT NULL AUTO_INCREMENT,
  `IdEvento` int NOT NULL,
  `IdPadre` int NOT NULL,
  `IdAlumno` int NOT NULL,
  `FechaRegistro` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `Estado` enum('Presente','Ausente','Justificado') COLLATE utf8mb4_unicode_ci NOT NULL,
  `Observaciones` text COLLATE utf8mb4_unicode_ci,
  PRIMARY KEY (`IdAsistencia`),
  UNIQUE KEY `unique_asistencia` (`IdEvento`,`IdPadre`,`IdAlumno`),
  KEY `IdPadre` (`IdPadre`),
  KEY `IdAlumno` (`IdAlumno`),
  KEY `idx_asistencias_evento` (`IdEvento`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `bitacoraconsultas`
--

DROP TABLE IF EXISTS `bitacoraconsultas`;
CREATE TABLE IF NOT EXISTS `bitacoraconsultas` (
  `IdConsulta` int NOT NULL AUTO_INCREMENT,
  `IdUsuario` int NOT NULL,
  `FechaHora` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `DescripcionConsulta` text COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`IdConsulta`),
  KEY `idx_bitacora_consultas_usuario_fecha` (`IdUsuario`,`FechaHora`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `bitacorasesiones`
--

DROP TABLE IF EXISTS `bitacorasesiones`;
CREATE TABLE IF NOT EXISTS `bitacorasesiones` (
  `IdSesion` int NOT NULL AUTO_INCREMENT,
  `IdUsuario` int NOT NULL,
  `FechaHoraInicio` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `DireccionIP` varchar(45) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `FechaHoraFin` timestamp NULL DEFAULT NULL,
  PRIMARY KEY (`IdSesion`),
  KEY `idx_bitacora_sesiones_usuario_fecha` (`IdUsuario`,`FechaHoraInicio`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `eventos`
--

DROP TABLE IF EXISTS `eventos`;
CREATE TABLE IF NOT EXISTS `eventos` (
  `IdEvento` int NOT NULL AUTO_INCREMENT,
  `NombreEvento` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Fecha` date NOT NULL,
  `HoraInicio` time DEFAULT NULL,
  `HoraFin` time DEFAULT NULL,
  `Lugar` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Descripcion` text COLLATE utf8mb4_unicode_ci,
  `TipoEvento` enum('Reunión','Ceremonia','Actividad','Otro') COLLATE utf8mb4_unicode_ci DEFAULT 'Reunión',
  `Estado` enum('Programado','En Curso','Finalizado','Cancelado') COLLATE utf8mb4_unicode_ci DEFAULT 'Programado',
  `FechaCreacion` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`IdEvento`),
  KEY `idx_eventos_fecha` (`Fecha`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Volcado de datos para la tabla `eventos`
--

INSERT INTO `eventos` (`IdEvento`, `NombreEvento`, `Fecha`, `HoraInicio`, `HoraFin`, `Lugar`, `Descripcion`, `TipoEvento`, `Estado`, `FechaCreacion`) VALUES
(1, 'Reunión de Padres de Familia', '2024-10-15', NULL, NULL, 'Salón Principal', 'Reunión trimestral para discutir el progreso académico', 'Reunión', 'Programado', '2025-09-25 02:36:07');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `historialniveles`
--

DROP TABLE IF EXISTS `historialniveles`;
CREATE TABLE IF NOT EXISTS `historialniveles` (
  `IdHistorial` int NOT NULL AUTO_INCREMENT,
  `IdAlumno` int NOT NULL,
  `IdNivel` int NOT NULL,
  `AñoLectivo` year NOT NULL,
  `FechaInicio` date DEFAULT NULL,
  `FechaFin` date DEFAULT NULL,
  `Estado` enum('Activo','Completado','Retirado') COLLATE utf8mb4_unicode_ci DEFAULT 'Activo',
  PRIMARY KEY (`IdHistorial`),
  UNIQUE KEY `unique_alumno_nivel_año` (`IdAlumno`,`IdNivel`,`AñoLectivo`),
  KEY `IdNivel` (`IdNivel`),
  KEY `idx_historial_alumno_año` (`IdAlumno`,`AñoLectivo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `niveleseducativos`
--

DROP TABLE IF EXISTS `niveleseducativos`;
CREATE TABLE IF NOT EXISTS `niveleseducativos` (
  `IdNivel` int NOT NULL AUTO_INCREMENT,
  `NombreNivel` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Seccion` varchar(10) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `AñoLectivo` year NOT NULL,
  `Estado` tinyint(1) DEFAULT '1',
  PRIMARY KEY (`IdNivel`),
  UNIQUE KEY `unique_nivel_seccion_año` (`NombreNivel`,`Seccion`,`AñoLectivo`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Volcado de datos para la tabla `niveleseducativos`
--

INSERT INTO `niveleseducativos` (`IdNivel`, `NombreNivel`, `Seccion`, `AñoLectivo`, `Estado`) VALUES
(1, '1° Grado', 'A', 2024, 1),
(2, '1° Grado', 'B', 2024, 1),
(3, '2° Grado', 'A', 2024, 1),
(4, '3° Grado', 'A', 2024, 1),
(5, '1° Año Bachillerato', 'A', 2024, 1),
(6, '2° Año Bachillerato', 'A', 2024, 1);

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `padres`
--

DROP TABLE IF EXISTS `padres`;
CREATE TABLE IF NOT EXISTS `padres` (
  `IdPadre` int NOT NULL AUTO_INCREMENT,
  `NombreCompleto` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `DUI` varchar(20) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `DocumentoIdentidad` varchar(30) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Telefono` varchar(15) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Correo` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `FechaRegistro` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `Estado` tinyint(1) DEFAULT '1',
  PRIMARY KEY (`IdPadre`),
  UNIQUE KEY `DUI` (`DUI`),
  KEY `idx_padres_dui` (`DUI`),
  KEY `idx_padres_nombre` (`NombreCompleto`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Volcado de datos para la tabla `padres`
--

INSERT INTO `padres` (`IdPadre`, `NombreCompleto`, `DUI`, `DocumentoIdentidad`, `Telefono`, `Correo`, `FechaRegistro`, `Estado`) VALUES
(1, 'Juan Carlos Pérez', '12345678-9', NULL, '2234-5678', 'juan.perez@email.com', '2025-09-25 02:36:07', 1);

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `relpadresalumnos`
--

DROP TABLE IF EXISTS `relpadresalumnos`;
CREATE TABLE IF NOT EXISTS `relpadresalumnos` (
  `IdRelacion` int NOT NULL AUTO_INCREMENT,
  `IdPadre` int NOT NULL,
  `IdAlumno` int NOT NULL,
  `TipoRelacion` enum('Padre','Madre','Tutor','Encargado') COLLATE utf8mb4_unicode_ci DEFAULT 'Encargado',
  `FechaRegistro` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `Estado` tinyint(1) DEFAULT '1',
  PRIMARY KEY (`IdRelacion`),
  UNIQUE KEY `unique_padre_alumno` (`IdPadre`,`IdAlumno`),
  KEY `IdAlumno` (`IdAlumno`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Volcado de datos para la tabla `relpadresalumnos`
--

INSERT INTO `relpadresalumnos` (`IdRelacion`, `IdPadre`, `IdAlumno`, `TipoRelacion`, `FechaRegistro`, `Estado`) VALUES
(1, 1, 1, 'Padre', '2025-09-25 02:36:07', 1);

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `usuarios`
--

DROP TABLE IF EXISTS `usuarios`;
CREATE TABLE IF NOT EXISTS `usuarios` (
  `IdUsuario` int NOT NULL AUTO_INCREMENT,
  `NombreUsuario` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `ContraseñaHash` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Rol` enum('Administrador','Usuario') COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Usuario',
  `FechaCreacion` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `Estado` tinyint(1) DEFAULT '1',
  PRIMARY KEY (`IdUsuario`),
  UNIQUE KEY `NombreUsuario` (`NombreUsuario`),
  KEY `idx_usuarios_nombre` (`NombreUsuario`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Volcado de datos para la tabla `usuarios`
--

INSERT INTO `usuarios` (`IdUsuario`, `NombreUsuario`, `ContraseñaHash`, `Rol`, `FechaCreacion`, `Estado`) VALUES
(1, 'admin', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Administrador', '2025-09-25 02:36:06', 1),
(2, 'usuario1', 'e606e38b0d8c19b24cf0ee3808183162ea7cd63ff7912dbb22b5e803286b4446', 'Usuario', '2025-09-25 02:36:06', 1);

-- --------------------------------------------------------

--
-- Estructura Stand-in para la vista `vista_alumnosniveles`
-- (Véase abajo para la vista actual)
--
DROP VIEW IF EXISTS `vista_alumnosniveles`;
CREATE TABLE IF NOT EXISTS `vista_alumnosniveles` (
`AñoLectivo` year
,`Carnet` varchar(20)
,`FechaNacimiento` date
,`IdAlumno` int
,`NombreAlumno` varchar(100)
,`NombreNivel` varchar(50)
,`Seccion` varchar(10)
);

-- --------------------------------------------------------

--
-- Estructura Stand-in para la vista `vista_padresalumnos`
-- (Véase abajo para la vista actual)
--
DROP VIEW IF EXISTS `vista_padresalumnos`;
CREATE TABLE IF NOT EXISTS `vista_padresalumnos` (
`Carnet` varchar(20)
,`Correo` varchar(100)
,`IdAlumno` int
,`IdPadre` int
,`NombreAlumno` varchar(100)
,`NombrePadre` varchar(100)
,`Telefono` varchar(15)
,`TipoRelacion` enum('Padre','Madre','Tutor','Encargado')
);

-- --------------------------------------------------------

--
-- Estructura para la vista `vista_alumnosniveles`
--
DROP TABLE IF EXISTS `vista_alumnosniveles`;

DROP VIEW IF EXISTS `vista_alumnosniveles`;
CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `vista_alumnosniveles`  AS SELECT `a`.`IdAlumno` AS `IdAlumno`, `a`.`Carnet` AS `Carnet`, `a`.`NombreCompleto` AS `NombreAlumno`, `a`.`FechaNacimiento` AS `FechaNacimiento`, `n`.`NombreNivel` AS `NombreNivel`, `n`.`Seccion` AS `Seccion`, `n`.`AñoLectivo` AS `AñoLectivo` FROM (`alumnos` `a` left join `niveleseducativos` `n` on((`a`.`IdNivelActual` = `n`.`IdNivel`))) WHERE (`a`.`Estado` = true)  ;

-- --------------------------------------------------------

--
-- Estructura para la vista `vista_padresalumnos`
--
DROP TABLE IF EXISTS `vista_padresalumnos`;

DROP VIEW IF EXISTS `vista_padresalumnos`;
CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `vista_padresalumnos`  AS SELECT `p`.`IdPadre` AS `IdPadre`, `p`.`NombreCompleto` AS `NombrePadre`, `p`.`Telefono` AS `Telefono`, `p`.`Correo` AS `Correo`, `a`.`IdAlumno` AS `IdAlumno`, `a`.`NombreCompleto` AS `NombreAlumno`, `a`.`Carnet` AS `Carnet`, `r`.`TipoRelacion` AS `TipoRelacion` FROM ((`padres` `p` join `relpadresalumnos` `r` on((`p`.`IdPadre` = `r`.`IdPadre`))) join `alumnos` `a` on((`r`.`IdAlumno` = `a`.`IdAlumno`))) WHERE ((`p`.`Estado` = true) AND (`a`.`Estado` = true) AND (`r`.`Estado` = true))  ;

--
-- Restricciones para tablas volcadas
--

--
-- Filtros para la tabla `alumnos`
--
ALTER TABLE `alumnos`
  ADD CONSTRAINT `alumnos_ibfk_1` FOREIGN KEY (`IdNivelActual`) REFERENCES `niveleseducativos` (`IdNivel`) ON DELETE SET NULL;

--
-- Filtros para la tabla `asistencias`
--
ALTER TABLE `asistencias`
  ADD CONSTRAINT `asistencias_ibfk_1` FOREIGN KEY (`IdEvento`) REFERENCES `eventos` (`IdEvento`) ON DELETE CASCADE,
  ADD CONSTRAINT `asistencias_ibfk_2` FOREIGN KEY (`IdPadre`) REFERENCES `padres` (`IdPadre`) ON DELETE CASCADE,
  ADD CONSTRAINT `asistencias_ibfk_3` FOREIGN KEY (`IdAlumno`) REFERENCES `alumnos` (`IdAlumno`) ON DELETE CASCADE;

--
-- Filtros para la tabla `bitacoraconsultas`
--
ALTER TABLE `bitacoraconsultas`
  ADD CONSTRAINT `bitacoraconsultas_ibfk_1` FOREIGN KEY (`IdUsuario`) REFERENCES `usuarios` (`IdUsuario`) ON DELETE CASCADE;

--
-- Filtros para la tabla `bitacorasesiones`
--
ALTER TABLE `bitacorasesiones`
  ADD CONSTRAINT `bitacorasesiones_ibfk_1` FOREIGN KEY (`IdUsuario`) REFERENCES `usuarios` (`IdUsuario`) ON DELETE CASCADE;

--
-- Filtros para la tabla `historialniveles`
--
ALTER TABLE `historialniveles`
  ADD CONSTRAINT `historialniveles_ibfk_1` FOREIGN KEY (`IdAlumno`) REFERENCES `alumnos` (`IdAlumno`) ON DELETE CASCADE,
  ADD CONSTRAINT `historialniveles_ibfk_2` FOREIGN KEY (`IdNivel`) REFERENCES `niveleseducativos` (`IdNivel`) ON DELETE CASCADE;

--
-- Filtros para la tabla `relpadresalumnos`
--
ALTER TABLE `relpadresalumnos`
  ADD CONSTRAINT `relpadresalumnos_ibfk_1` FOREIGN KEY (`IdPadre`) REFERENCES `padres` (`IdPadre`) ON DELETE CASCADE,
  ADD CONSTRAINT `relpadresalumnos_ibfk_2` FOREIGN KEY (`IdAlumno`) REFERENCES `alumnos` (`IdAlumno`) ON DELETE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
