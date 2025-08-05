-- Script para criação das tabelas do contexto GestaoOrcamentaria

CREATE TABLE Atividades (
    Id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    NomeAtividade VARCHAR(255) NOT NULL,
    Descricao VARCHAR(500) NOT NULL,
    Ficha VARCHAR(255) NOT NULL,
    OrcamentoInicial DECIMAL(18,2) NOT NULL,
    OrcamentoAtualizado DECIMAL(18,2) NOT NULL,
    PrevisaoGastosAno DECIMAL(18,2) NOT NULL,
    DiferencaPrevista DECIMAL(18,2) NOT NULL,
    Classificacao VARCHAR(50) NOT NULL,
    Historico VARCHAR(500) NOT NULL,
    Fornecedor VARCHAR(255) NOT NULL,
    GastoTotalAno DECIMAL(18,2) NOT NULL,
    DataCriacao DATETIME NOT NULL,
    DataAtualizacao DATETIME NULL
);

CREATE TABLE Elemento (
    Id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    AtividadeId INT NOT NULL,
    Elemento VARCHAR(255) NOT NULL,
    Descricao VARCHAR(500) NOT NULL,
    Ficha VARCHAR(255) NOT NULL,
    Recurso VARCHAR(255) NOT NULL,
    OrcamentoInicial DECIMAL(18,2) NOT NULL,
    OrcamentoAtualizado DECIMAL(18,2) NOT NULL,
    PrevisaoGastosAno DECIMAL(18,2) NOT NULL,
    DiferencaPrevistaAno DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_Elemento_Atividades FOREIGN KEY (AtividadeId) REFERENCES Atividades(Id) ON DELETE CASCADE
);

CREATE TABLE Itens (
    Id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    IdElemento INT NOT NULL,
    Descricao VARCHAR(500) NOT NULL,
    TipoGasto VARCHAR(50) NOT NULL,
    Classificacao VARCHAR(50) NOT NULL,
    Historico VARCHAR(500) NOT NULL,
    Fornecedor VARCHAR(255) NOT NULL,
    Fonte VARCHAR(255) NOT NULL,
    ValorTotal DECIMAL(18,2) NOT NULL,
    ValorPeriodosAnteriores DECIMAL(18,2) NOT NULL,
    ValorJaneiro DECIMAL(18,2) NOT NULL,
    ValorFevereiro DECIMAL(18,2) NOT NULL,
    ValorMarco DECIMAL(18,2) NOT NULL,
    ValorAbril DECIMAL(18,2) NOT NULL,
    ValorMaio DECIMAL(18,2) NOT NULL,
    ValorJunho DECIMAL(18,2) NOT NULL,
    ValorJulho DECIMAL(18,2) NOT NULL,
    ValorAgosto DECIMAL(18,2) NOT NULL,
    ValorSetembro DECIMAL(18,2) NOT NULL,
    ValorOutubro DECIMAL(18,2) NOT NULL,
    ValorNovembro DECIMAL(18,2) NOT NULL,
    ValorDezembro DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_Itens_Elemento FOREIGN KEY (IdElemento) REFERENCES Elemento(Id) ON DELETE CASCADE
);