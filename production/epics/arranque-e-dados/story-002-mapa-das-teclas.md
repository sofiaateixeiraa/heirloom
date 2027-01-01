# Story 002: Mapa das teclas

> **Epic**: Arranque do jogo e dados de jogo\
> **Status**: Complete\
> **Layer**: Foundation\
> **Estimate**: S\
> **Manifest Version**: 2027-01-01\
> **Criado**: 2026-12-28\
> **Last Updated**: 2027-01-01\
> **Type**: Integration

## Context

O movimento, o inventário, a interação e a interface usam as mesmas teclas. O
mapa de entrada fica feito antes deles, para cada um ler as suas ações sem criar
teclas próprias. Quem trata cada tecla fica para o épico de cada sistema.

- GDD: `design/gdd/movimento.md` (regra 1: a Inês anda com WASD ou com as setas, e conta a posição das teclas), `design/gdd/inventario.md` (regra 5: I ou Tab abre e fecha o inventário, e o Esc também o fecha) e `design/gdd/interface-e-menus.md` (regra 5: o Esc abre a pausa quando nenhum outro sistema o usa)
- Requirement: não há um requisito próprio no `architecture.md`. O épico pede o mapa das teclas a partir do ADR-0004
- ADR Governing Implementation: ADR-0004: Entrada, foco, pausa e camadas de desenho
- ADR Decision Summary: as teclas de andar identificam-se pela posição física e as outras pela tecla. As folhas têm ações próprias e nunca usam as `ui_*` do Godot
- ADR Version: 2026-12-28
- Engine: Godot 4.7.2
- Risk: HIGH
- Engine Notes: no 4.7 o teclado e o rato deixaram de ter o dispositivo `0`. As teclas pela posição física já foram vistas no 4.7.2 com eventos criados no código

### Regras a seguir

Valem as regras de implementação do ADR-0004.

## Acceptance Criteria

Vêm do ADR-0004, só com a parte desta história:

- [x] Cada uma das quatro ações de andar tem a tecla do WASD e a seta da mesma direção, as duas com `PhysicalKeycode`
- [x] As ações do I, do Tab, do Enter e do Esc identificam-se por `Keycode`
- [x] As folhas têm ações próprias para as setas, o Enter e o Esc, e nenhuma ação do jogo é uma `ui_*`

## Implementation Notes

Do ADR-0004:

- O mapa fica no `project.godot`, feito no editor.
- As setas estão nas ações de andar e também nas ações próprias das folhas. O WASD só está nas de andar, porque não faz nada numa folha.
- O I fica pela letra, porque a folha da introdução diz ao jogador para carregar no I.
- O ADR não dá nomes às ações. São os da tabela em baixo e ficam em constantes num só ficheiro, para nenhum sistema os escrever à mão.
- As ações devem aceitar qualquer dispositivo. O código distingue os eventos pelo tipo, como `InputEventKey`, e nunca por `Device == 0`.
- O Esc está em duas ações. Uma folha aberta trata-o primeiro, com `folha_cancelar`, e só sem nenhuma aberta é que chega à `pausa`. No MVP a `pausa` fica definida, mas ainda ninguém a usa.

| Ação | Teclas |
| ---- | ---- |
| `andar_cima` | W e seta para cima |
| `andar_baixo` | S e seta para baixo |
| `andar_esquerda` | A e seta para a esquerda |
| `andar_direita` | D e seta para a direita |
| `inventario` | I e Tab |
| `pausa` | Esc |
| `folha_cima` | Seta para cima |
| `folha_baixo` | Seta para baixo |
| `folha_esquerda` | Seta para a esquerda |
| `folha_direita` | Seta para a direita |
| `folha_confirmar` | Enter |
| `folha_cancelar` | Esc |

## Out of Scope

- Épico do movimento: ler as teclas de andar e os bloqueios
- Épico do inventário: tratar o I e o Tab
- Épico da interação: a confirmação e os cliques na casa
- Interface: a pausa
- Teste num teclado AZERTY verdadeiro, que se faz com o movimento pronto

## Files

- `project.godot`
- `src/Jogo/Acoes.cs`
- `src/Jogo/Acoes.cs.uid`
- `tests/integration/jogo/jogo_mapa_das_teclas_test.cs`
- `tests/integration/jogo/jogo_mapa_das_teclas_test.cs.uid`

## QA Test Cases

Cerca de 5 testes, que leem o mapa de entrada do projeto.

- Cada ação de andar tem a tecla do WASD e a seta da mesma direção, com `PhysicalKeycode`
- I, Tab, Enter e Esc usam `Keycode`
- As folhas têm ações próprias para as setas, o Enter e o Esc
- Cada nome em `Acoes` existe no mapa de entrada, e nenhum é uma `ui_*`
- As ações aceitam qualquer dispositivo

## Test Evidence

- Story Type: Integration
- Required evidence: `tests/integration/jogo/jogo_mapa_das_teclas_test.cs`, que tem de existir e passar
- Status: [x] Criado a 2027-01-01, com os 56 testes do projeto a passar

## Dependencies

- Depends on: `production/epics/arranque-e-dados/story-001-cena-janela-escala-e-camadas.md`
- Unlocks: os épicos do movimento, do inventário e da interação

## Completion Notes

- Completed: 2027-01-01
- Criteria: 3/3 passaram, nenhum adiado
- Deviations: o mapa foi gerado pelo Godot com um script e posto no `project.godot`, em vez de feito à mão no editor. Antes de programar, a verificação à mão foi trocada por um teste automático, e o tipo passou a Integration
- Test Evidence: `tests/integration/jogo/jogo_mapa_das_teclas_test.cs`, com os 56 testes do projeto a passar
- Reviewed by: `/code-review`, aprovado sem correções nem sugestões

## Calls beyond the design

Mantidas a 2027-01-01:

- A ação `folha_confirmar` só aceita o Enter principal e deixa de fora o do teclado numérico, em `project.godot`
- O teste dos nomes exige 12 ações e falha com qualquer ação do jogo sem constante em `Acoes`, em `tests/integration/jogo/jogo_mapa_das_teclas_test.cs`
