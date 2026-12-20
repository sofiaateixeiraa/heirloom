-- Percentagem de jogadores que escolheu cada opção de uma escolha.
-- Se alguém jogar várias vezes, só conta a primeira partida em que respondeu a essa escolha.

USE Heirloom;
GO

DECLARE @IdEscolha INT = 1;

WITH RespostaOrdenada AS (
    SELECT
        r.NumOpcao,
        ROW_NUMBER() OVER (
            PARTITION BY p.IdJogador
            ORDER BY p.DataInicio, p.IdPartida
        ) AS Ordem
    FROM Resposta AS r
    INNER JOIN Partida AS p ON p.IdPartida = r.IdPartida
    WHERE r.IdEscolha = @IdEscolha
)
SELECT
    o.NumOpcao,
    o.Descricao,
    COUNT(r.NumOpcao) AS Jogadores,
    -- NULLIF evita a divisão por zero quando ainda ninguém respondeu
    CAST(ISNULL(
        100.0 * COUNT(r.NumOpcao) / NULLIF(SUM(COUNT(r.NumOpcao)) OVER (), 0),
        0) AS DECIMAL(4, 1)) AS Percentagem
FROM Opcao AS o
LEFT JOIN RespostaOrdenada AS r ON r.NumOpcao = o.NumOpcao AND r.Ordem = 1
WHERE o.IdEscolha = @IdEscolha
GROUP BY o.NumOpcao, o.Descricao
ORDER BY o.NumOpcao;
GO
