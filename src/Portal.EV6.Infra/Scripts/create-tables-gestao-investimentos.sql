-- Criar tabela de Categorias
CREATE TABLE IF NOT EXISTS Categorias (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Nome VARCHAR(100) NOT NULL,
    Descricao VARCHAR(500) NOT NULL,
    TipoValor VARCHAR(20) NOT NULL,
    DataCriacao DATETIME NOT NULL,
    DataAtualizacao DATETIME NULL,
    CONSTRAINT UQ_Categorias_Nome UNIQUE (Nome)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Criar tabela de Investimentos
CREATE TABLE IF NOT EXISTS Investimentos (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    CategoriaId INT NOT NULL,
    Valor DECIMAL(18,2) NOT NULL,
    ValorCorrigido DECIMAL(18,2) NULL,
    Ano INT NOT NULL,
    Descricao VARCHAR(500) NOT NULL,
    DataCriacao DATETIME NOT NULL,
    DataAtualizacao DATETIME NULL,
    CONSTRAINT FK_Investimentos_Categorias FOREIGN KEY (CategoriaId) 
        REFERENCES Categorias(Id) ON DELETE RESTRICT,
    INDEX IX_Investimentos_CategoriaId_Ano (CategoriaId, Ano)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Inserir dados iniciais de Categorias
INSERT INTO Categorias (Nome, Descricao, TipoValor, DataCriacao) VALUES
('Saúde', 'Investimentos em saúde pública', 'Financeiro', UTC_TIMESTAMP()),
('Academia', 'Investimentos em academias ao ar livre', 'Financeiro', UTC_TIMESTAMP()),
('Custo HGL', 'Custos hospitalares gerais', 'Financeiro', UTC_TIMESTAMP());

-- Inserir dados iniciais de Investimentos
INSERT INTO Investimentos (CategoriaId, Valor, Ano, Descricao, DataCriacao) VALUES
(1, 100.00, 2020, 'Investimento em equipamentos hospitalares', UTC_TIMESTAMP()),
(1, 150.00, 2021, 'Ampliação do centro cirúrgico', UTC_TIMESTAMP()),
(1, 200.00, 2022, 'Reforma da ala pediátrica', UTC_TIMESTAMP()),
(1, 2000.00, 2025, 'Construção de novo hospital', UTC_TIMESTAMP()),
(2, 800.00, 2020, 'Instalação de academias ao ar livre', UTC_TIMESTAMP()),
(3, 300.00, 2022, 'Manutenção de equipamentos HGL', UTC_TIMESTAMP()),
(3, 500.00, 2025, 'Modernização sistemas HGL', UTC_TIMESTAMP());
