-- Create database if it doesn't exist
CREATE DATABASE IF NOT EXISTS portalev6;

-- Use the database
USE portalev6;

-- Create Usuarios table
CREATE TABLE IF NOT EXISTS Usuarios (
    Id INT NOT NULL AUTO_INCREMENT,
    Nome VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL,
    Senha VARCHAR(255) NOT NULL,
    Perfil VARCHAR(20) NOT NULL,
    DataCriacao DATETIME NOT NULL,
    DataAtualizacao DATETIME NULL,
    PRIMARY KEY (Id),
    UNIQUE INDEX UQ_Usuarios_Email (Email)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
