# Plano de testes: Sprint 1

> **Estado**: Planeado\
> **Criado**: 2026-12-31\
> **Atualizado**: 2027-01-01\
> **Sprint**: `production/sprints/sprint-001.md`

## Âmbito

Nove histórias de dois épicos, `arranque-e-dados` (1-x) e `estado-do-mundo`
(2-x). O motor é o Godot 4.7.2 com C#. A 1-7 e a 2-3 ficam fora deste plano.

## Resumo

| ID | História | Tipo | Prioridade | Teste automático | Verificação manual |
| ---- | ---- | ---- | ---- | ---- | ---- |
| 1-1 | Cena, janela, escala e camadas | Visual/Feel | Obrigatória | Nenhum | Capturas e aprovação |
| 1-3 | Objeto com duas mudanças | Logic | Obrigatória | `tests/unit/dados/dados_objeto_com_duas_mudancas_test.cs` | Nenhuma |
| 1-4 | Restantes regras da tabela | Logic | Obrigatória | `tests/unit/dados/dados_regras_da_tabela_test.cs` | Nenhuma |
| 1-5 | DadosDeJogo e tabela real | Integration | Obrigatória | `tests/integration/dados/dados_tabela_real_test.cs` | Consola e pesquisa no código |
| 2-1 | Estado inicial e partida nova | Logic | Obrigatória | `tests/unit/mundo/mundo_estado_inicial_test.cs` | Nenhuma |
| 1-6 | Ordem do arranque | Integration | Obrigatória | `tests/integration/jogo/jogo_arranque_test.cs` | Arranque e pesquisa no código |
| 1-2 | Mapa das teclas | Config/Data | Desejável | Nenhum obrigatório | Verificação rápida |
| 2-2 | Mudanças ativas e fixar mudou | Logic | Desejável | `tests/unit/mundo/mundo_fixar_mudou_test.cs` | Nenhuma |
| 2-4 | Marcos de progresso | Integration | Desejável | `tests/integration/mundo/mundo_marcos_test.cs` | Nenhuma |

Os tipos são os declarados em cada história.

## Testes automáticos

Correm com `dotnet test Heirloom.sln --settings .runsettings`. Os testes que
criam um `Resource` ou um `Node` precisam de `[RequireGodotRuntime]`. Os nomes
seguem o teste de exemplo, no formato `Cenario_ResultadoEsperado`.

### 1-3: Validador recusa um objeto com duas mudanças

Cerca de 5 testes.

- Um objeto com linhas de duas mudanças é recusado e o erro tem o nome do objeto
- Um objeto com várias linhas da mesma mudança é aceite
- Uma tabela e uma linha sem valores são assinaladas
- Dois problemas diferentes dão dois erros, cada um com ficheiro, elemento, campo e valor
- Os recursos recebidos ficam iguais depois de validar

### 1-4: Restantes regras da tabela

Cerca de 14 testes. Cada caso inválido dá um erro.

- Mudança 0 e 5 recusadas, 1 e 4 aceites
- Época -1 e 3 recusadas
- Nome vazio e nome `null`
- Duas linhas iguais para o mesmo objeto e época
- Linha `null`, lista de linhas vazia e lista de mudanças ativas vazia, sem exceção
- Mudança ativa sem linha no passado
- Mudança ativa com duas linhas no passado, incluindo uma em 1994 e outra em 1962
- Mudança ativa sem linhas no presente, em que fica um erro registado e a tabela é aceite

### 1-5: DadosDeJogo e tabela real

Cerca de 5 testes.

- A tabela do MVP carrega sem erros nem avisos e o `Carregar` devolve `true`
- Ficheiro em falta devolve `false` sem exceção
- Ficheiro com a classe errada devolve `false` sem exceção
- Uma tabela de teste com um recurso de outra classe em `Linhas` devolve `false` sem exceção
- Cada mudança da tabela existe em `database/dados_iniciais.sql` como `IdEscolha`, com as opções 1 e 2 iguais às de `ValorMudanca`

Os testes de ficheiro em falta ou errado não podem alterar a tabela real.

### 2-1: Estado inicial, época e partida nova

Cerca de 6 testes.

- Numa partida nova a época é presente, as quatro mudanças estão por decidir, não há visitas nem exames e os dois marcos estão por atingir
- Pedir 1962 guarda 1962 e emite um `EpocaMudou`
- Pedir 1994 e voltar ao presente também é aceite
- Um valor que não existe devolve `false`, não muda a época e não emite sinal
- Partida nova com a época em 1962 volta ao presente e emite um só `PartidaNova`
- A partida nova não emite `EpocaMudou`

### 1-6: Ordem do arranque e partida nova

Cerca de 4 testes.

- Os dados carregam primeiro, cada sistema recebe um só `Iniciar` e a `NovaPartida` é a última chamada
- Quem está à escuta antes de a cena entrar na árvore recebe um só `PartidaNova`
- Com o `Carregar` a devolver `false`, nenhum `Iniciar` é chamado
- Com o `Carregar` a devolver `false`, o `PartidaNova` não sai

### 2-2: Mudanças ativas e fixar mudou

Cerca de 7 testes, com os dados entregues por `Usar`.

- Fixar a mudança 2, 3 ou 4 é recusado e continua por decidir
- `EstaAtiva` é verdadeiro para a 1 e falso para a 2, 3 e 4
- Fixar a mudança 1 passa a mudou e emite `MudancaFixada` com o número 1
- Fixar a mudança 1 outra vez é recusado, sem sinal
- Os números 0 e 5 são recusados, sem sinal

### 2-4: Marcos de progresso

Cerca de 5 testes, com um sistema simples no lugar da viagem.

- Cada marco passa a atingido uma só vez e emite um `MarcoAtingido`
- Atingir outra vez é recusado, sem sinal
- `TemMarco` do primeiro regresso é falso antes e verdadeiro depois
- Um marco que não existe é recusado
- Uma partida nova repõe os dois marcos

## Verificação manual

As aprovações são da Sofia.

### 1-1: Cena, janela, escala e camadas

Prova em `production/qa/evidence/`, com as capturas e o ficheiro
`story-001-cena-janela-escala-e-camadas-evidence.md`.

- [ ] Captura a 1280x720 em que cada pixel da imagem de teste ocupa 2x2
- [ ] Captura a 1920x1080 em que cada pixel ocupa 3x3
- [ ] Por baixo da divisão de teste de 352 px há uma faixa de 8 px em `#3a2c35`, que são 16 px na captura 2x e 24 px na 3x
- [ ] Um nó mais acima fica atrás de um nó mais abaixo, com um dentro da divisão aberta e o outro fora
- [ ] `CamadasDeDesenho` tem as constantes de 0 a 8 iguais à tabela do ADR-0004
- [ ] A imagem e os nós de teste não estão em `Jogo.tscn`

### 1-2: Mapa das teclas

Registo em `production/qa/smoke-[data].md`.

- [ ] Cada ação de andar tem a tecla do WASD e a seta da mesma direção, com `PhysicalKeycode`
- [ ] I, Tab, Enter e Esc usam `Keycode`
- [ ] As folhas têm ações próprias para as setas, o Enter e o Esc
- [ ] Nenhuma ação do jogo é uma `ui_*`
- [ ] As ações aceitam qualquer dispositivo

### 1-5 e 1-6: Consola e pesquisas

- [ ] Com o ficheiro da tabela em falta aparece um erro na consola
- [ ] Uma pesquisa no código e nas cenas do jogo só encontra `assets/data/` no `DadosDeJogo`
- [ ] Não há autoloads, `Instance` estática nem chamadas para mudar de cena
- [ ] O jogo abre `Jogo.tscn` sem erros nem avisos na consola

## Verificação rápida antes da entrega

1. `dotnet test` passa no computador local e no CI
2. O jogo abre em `Jogo.tscn` numa janela de 1280x720, sem erros
3. A tabela de consequências carrega sem erros nem avisos
4. A partida nova acontece uma só vez, no fim do arranque
5. Com uma tabela recusada a partida não começa

Sem a história 1-7, o jogador não vê mensagem quando os dados são recusados.
Neste sprint isso é esperado. Não há menu principal nem gravação para testar.

## Testes com jogadores

Este sprint não precisa de nenhum.

## Pontos a resolver

- Na 1-6, é preciso decidir como os testes observam a ordem das chamadas e simulam uma recusa sem mexer no ficheiro real
- Na 1-5, confirmar o texto na consola por um teste pode não ser simples, por isso fica na verificação manual
- Na 2-1, nem a história nem o GDD dizem se pedir a época atual emite aviso
- As histórias 1-x não têm GDD próprio, por isso os casos limite vêm dos critérios e do ADR-0003

## Definição de concluído

- [ ] Critérios de aceitação verificados por teste ou por prova guardada
- [ ] Os testes das histórias de lógica e de integração existem e passam
- [ ] A 1-1 tem as capturas e a aprovação em `production/qa/evidence/`
- [ ] A verificação rápida passou
- [ ] Sem regressões
- [ ] Código revisto
- [ ] História marcada como `Complete`
