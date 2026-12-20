-- Preenche o catálogo com os capítulos, as escolhas e as opções da história.
-- Corre-se uma vez, depois de criar_tabelas.sql

USE Heirloom;
GO

INSERT INTO Capitulo (IdCapitulo, Titulo) VALUES
    (1, N'A jarra'),
    (2, N'A carta'),
    (3, N'O telefone'),
    (4, N'A fotografia'),
    (5, N'Final');

INSERT INTO Escolha (IdEscolha, IdCapitulo, Descricao) VALUES
    (1, 1, N'A jarra na ponta da mesa'),
    (2, 2, N'A carta do Henrique'),
    (3, 3, N'O telefone da cozinha'),
    (4, 4, N'A fotografia da desconhecida'),
    (5, 5, N'A escolha final');

INSERT INTO Opcao (IdEscolha, NumOpcao, Descricao) VALUES
    (1, 1, N'Tirar a jarra da ponta da mesa'),
    (1, 2, N'Deixar a jarra onde estava'),
    (2, 1, N'Deixar a carta onde a Amélia a encontra'),
    (2, 2, N'Manter a carta escondida'),
    (3, 1, N'Pousar o telefone no descanso'),
    (3, 2, N'Deixar o telefone fora do descanso'),
    (4, 1, N'Tirar a fotografia do álbum'),
    (4, 2, N'Deixar a fotografia no álbum'),
    (5, 1, N'Apagar o candeeiro'),
    (5, 2, N'Contar a verdade'),
    (5, 3, N'Guardar o segredo');
GO
