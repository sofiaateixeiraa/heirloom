-- Cria a base de dados do Heirloom e as suas tabelas
-- O diagrama está em docs/architecture/modelo-dados.png

CREATE DATABASE Heirloom;
GO

USE Heirloom;
GO

-- Catálogo preenchido com o script dados_iniciais.sql

CREATE TABLE Capitulo (
    IdCapitulo INT          NOT NULL,
    Titulo     NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_Capitulo PRIMARY KEY (IdCapitulo)
);

CREATE TABLE Escolha (
    IdEscolha  INT           NOT NULL,
    IdCapitulo INT           NOT NULL,
    Descricao  NVARCHAR(200) NOT NULL,
    CONSTRAINT PK_Escolha PRIMARY KEY (IdEscolha),
    CONSTRAINT FK_Escolha_Capitulo FOREIGN KEY (IdCapitulo)
        REFERENCES Capitulo (IdCapitulo)
);

CREATE TABLE Opcao (
    IdEscolha INT           NOT NULL,
    NumOpcao  TINYINT       NOT NULL,
    Descricao NVARCHAR(200) NOT NULL,
    CONSTRAINT PK_Opcao PRIMARY KEY (IdEscolha, NumOpcao),
    CONSTRAINT FK_Opcao_Escolha FOREIGN KEY (IdEscolha)
        REFERENCES Escolha (IdEscolha)
);

-- Dados recolhidos, o jogo envia-os através da API

-- O identificador é aleatório e não há mais nada que identifique a pessoa (RGPD)
CREATE TABLE Jogador (
    IdJogador   UNIQUEIDENTIFIER NOT NULL,
    DataCriacao DATETIME2        NOT NULL
        CONSTRAINT DF_Jogador_DataCriacao DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Jogador PRIMARY KEY (IdJogador)
);

-- Ao apagar um jogador apagam-se também as suas partidas e respostas
CREATE TABLE Partida (
    IdPartida  UNIQUEIDENTIFIER NOT NULL,
    IdJogador  UNIQUEIDENTIFIER NOT NULL,
    DataInicio DATETIME2        NOT NULL
        CONSTRAINT DF_Partida_DataInicio DEFAULT SYSUTCDATETIME(),
    DataFim    DATETIME2        NULL, -- fica a NULL enquanto a partida não acaba
    CONSTRAINT PK_Partida PRIMARY KEY (IdPartida),
    CONSTRAINT FK_Partida_Jogador FOREIGN KEY (IdJogador)
        REFERENCES Jogador (IdJogador) ON DELETE CASCADE,
    CONSTRAINT CK_Partida_Datas CHECK (DataFim >= DataInicio)
);

-- A chave primária só deixa responder uma vez a cada escolha em cada partida
-- A chave estrangeira para Opcao garante que a opção pertence a essa escolha
CREATE TABLE Resposta (
    IdPartida    UNIQUEIDENTIFIER NOT NULL,
    IdEscolha    INT              NOT NULL,
    NumOpcao     TINYINT          NOT NULL,
    DataResposta DATETIME2        NOT NULL
        CONSTRAINT DF_Resposta_DataResposta DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Resposta PRIMARY KEY (IdPartida, IdEscolha),
    CONSTRAINT FK_Resposta_Partida FOREIGN KEY (IdPartida)
        REFERENCES Partida (IdPartida) ON DELETE CASCADE,
    CONSTRAINT FK_Resposta_Opcao FOREIGN KEY (IdEscolha, NumOpcao)
        REFERENCES Opcao (IdEscolha, NumOpcao)
);

-- Índices para a consulta das percentagens
CREATE INDEX IX_Partida_IdJogador ON Partida (IdJogador);
CREATE INDEX IX_Resposta_Escolha_Opcao ON Resposta (IdEscolha, NumOpcao);
GO
