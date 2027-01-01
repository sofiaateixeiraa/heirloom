# Story 007: Mensagem de erro dos dados

> **Epic**: Arranque do jogo e dados de jogo\
> **Status**: Ready\
> **Layer**: Foundation\
> **Estimate**: S\
> **Manifest Version**: 2027-01-01\
> **Criado**: 2026-12-28\
> **Last Updated**: 2027-01-01\
> **Type**: UI

## Context

Quando um ficheiro essencial é recusado, a partida não começa. O jogador precisa
de saber porquê em vez de ver uma janela vazia, e os detalhes ficam na consola
para quem está a desenvolver.

Esta história faz-se depois do teste do MVP, para o jogo chegar mais cedo aos
jogadores. Até lá, os erros veem-se só na consola.

- GDD: `design/gdd/divisoes-e-variantes-por-epoca.md` (caso limite: se os dados apontam para um ficheiro de desenho que já não existe, os dados são recusados e a partida não começa). O texto da mensagem vem do ADR-0003 e do épico
- Requirement: não há um requisito próprio no `architecture.md`. O épico pede a mensagem a partir do ADR-0003
- ADR Governing Implementation: ADR-0003: Formato dos ficheiros de dados e validação ao carregar
- ADR secundário: ADR-0004: Entrada, foco, pausa e camadas de desenho
- ADR Decision Summary: a mensagem é um nó simples de `Jogo.tscn` que funciona sem nenhum sistema iniciado e fica na camada 8, por cima de tudo
- ADR Version: 2026-12-28 (os dois)
- Engine: Godot 4.7.2
- Risk: HIGH
- Engine Notes: não usa nenhuma API criada depois do Godot 4.3. A ordem das camadas já foi vista no 4.7.2

### Regras a seguir

Valem as regras de implementação do ADR-0003 e do ADR-0004.

## Acceptance Criteria

Vêm do ADR-0003 e do ADR-0004, só com a parte desta história:

- [ ] Sem um ficheiro essencial, aparece "Não foi possível abrir os dados do jogo.", e os detalhes do erro ficam só na consola
- [ ] Com os dados aceites, a mensagem nunca aparece
- [ ] A mensagem está na camada 8, fica com os cliques e não usa o `estilo.tres`

## Implementation Notes

Do ADR-0003 e do ADR-0004:

- É um `CanvasLayer` de `Jogo.tscn`, escondido, com o número de `CamadasDeDesenho`. O Jogo mostra-o quando `Carregar` devolve `false`.
- Não usa o `estilo.tres`, porque esse ficheiro também pode ter falhado.
- O fundo é do tamanho do ecrã, com `MouseFilter` a `Stop`.
- Todos os `Control` têm `FocusMode` a `None`. O jogador fecha o jogo pela janela, e não há botões.
- Para a captura, o ficheiro essencial tira-se da pasta só durante o teste e repõe-se logo a seguir.

## Out of Scope

- Story 005: os erros escritos na consola
- Story 006: parar o arranque quando os dados são recusados
- Interface: o tema e o aspeto das folhas

## Files

Lista prevista, a corrigir no fim com os ficheiros alterados:

- `src/Jogo/Jogo.tscn`
- `src/Jogo/Jogo.cs`

## QA Test Cases

N/A. Não há casos de teste escritos à parte. A história testa-se pelos critérios
de aceitação acima.

## Test Evidence

- Story Type: UI
- Required evidence: captura de ecrã da mensagem a 1280x720, guardada em `production/qa/evidence/story-007-mensagem-de-erro-dos-dados.png`
- Status: [ ] Por criar

## Dependencies

- Depends on: `production/epics/arranque-e-dados/story-006-ordem-do-arranque-e-partida-nova.md`
- Unlocks: None
