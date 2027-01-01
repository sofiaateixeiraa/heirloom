# Story 001: Cena Jogo.tscn, janela, escala e camadas

> **Epic**: Arranque do jogo e dados de jogo\
> **Status**: Complete\
> **Layer**: Foundation\
> **Estimate**: M\
> **Manifest Version**: 2027-01-01\
> **Criado**: 2026-12-28\
> **Last Updated**: 2027-01-01\
> **Type**: Visual/Feel

## Context

Todos os sistemas vivem dentro de `Jogo.tscn` e desenham-se numa camada com
número fixo. Esta história cria a cena e as definições da janela, para as
seguintes terem onde entrar.

- GDD: não tem. O requisito vem de `design/gdd/interface-e-menus.md`
- Requirement: TR-interface-004 (resolução base de 640x360 com escala inteira)
- ADR Governing Implementation: ADR-0004: Entrada, foco, pausa e camadas de desenho
- ADR secundário: ADR-0002: Cena raiz fixa, arranque e troca de divisões
- ADR Decision Summary: o jogo desenha-se a 640x360 e amplia-se por um número inteiro. A casa fica na camada 0, com ordenação por Y, e tudo o resto em `CanvasLayer` de 1 a 8
- ADR Version: 2026-12-28 (os dois)
- Engine: Godot 4.7.2
- Risk: HIGH
- Engine Notes: não usa nenhuma API criada depois do Godot 4.3. A ordem das camadas, a ordenação por Y e a faixa de 8 px já foram vistas no 4.7.2, num projeto à parte. Falta vê-las neste

### Regras a seguir

Valem as regras de implementação do ADR-0002 e do ADR-0004.

## Acceptance Criteria

Vêm do ADR-0004, só com a parte desta história:

- [x] Com uma imagem de teste, uma captura a 1280x720 mostra cada pixel com 2x2, e a 1920x1080 com 3x3
- [x] Por baixo de uma divisão de teste com 352 px de altura, encostada ao topo, há uma faixa de 8 px em `#3a2c35`
- [x] Na `Casa`, um nó que está mais acima no ecrã fica atrás de outro que está mais abaixo, mesmo com um deles dentro do nó da divisão aberta e o outro fora
- [x] `CamadasDeDesenho` tem uma constante para cada camada de 0 a 8, com os números da tabela "Ordem de desenho" do ADR-0004

## Implementation Notes

Do ADR-0004 e do ADR-0002:

- O projeto C# (`Heirloom.csproj` e a solução) é criado antes, na issue #18, com o nome do assembly que está no `project.godot`, `Heirloom`.
- `Jogo.tscn` é a cena principal do projeto.
- As definições da janela ficam escritas no `project.godot`. Sem elas, o Godot usa 1152x648 e não amplia a imagem.
- A `Casa` e o nó da divisão aberta são `Node2D` com `YSortEnabled`, sem nenhum `Node` simples pelo meio.
- O nó da Inês entra com o épico do movimento, também como filho da `Casa`.
- Os números das camadas ficam só em `CamadasDeDesenho`. Cada `CanvasLayer` é criado com o sistema que é dono dela.
- A imagem, a divisão e os nós de teste ficam numa cena à parte e nunca em `Jogo.tscn`.
- Desempenho: sem impacto esperado. São definições da janela, a cena base e a ordem de desenho. O ADR-0004 conta o CPU como irrelevante e, na memória, oito nós `CanvasLayer` e os fundos transparentes das folhas.

| Definição do projeto | Valor |
| ---- | ---- |
| `display/window/size/viewport_width` e `viewport_height` | 640 e 360 |
| `display/window/size/window_width_override` e `window_height_override` | 1280 e 720 |
| `display/window/stretch/mode` | `viewport` |
| `display/window/stretch/aspect` | `keep` |
| `display/window/stretch/scale_mode` | `integer` |
| `rendering/textures/canvas_textures/default_texture_filter` | `Nearest` |
| `rendering/environment/defaults/default_clear_color` | `#3a2c35` |

## Out of Scope

- Story 002: o mapa das teclas
- Story 006: a ordem do arranque e a partida nova
- Story 007: a mensagem de erro na camada 8
- Épicos do movimento e das divisões: a Inês, as divisões reais e as colisões
- Épico da interação: o cursor ampliado pela escala da janela

## Files

- `project.godot`
- `src/Jogo/Jogo.tscn`
- `src/Jogo/Jogo.cs`
- `src/Jogo/Jogo.cs.uid`
- `src/Jogo/CamadasDeDesenho.cs`
- `src/Jogo/CamadasDeDesenho.cs.uid`
- `tests/integration/jogo/CenaDeEscala.tscn`
- `tests/integration/jogo/CenaDeEscala.cs`
- `tests/integration/jogo/CenaDeEscala.cs.uid`

## QA Test Cases

Verificação manual.

- [x] Captura a 1280x720 em que cada pixel da imagem de teste ocupa 2x2
- [x] Captura a 1920x1080 em que cada pixel ocupa 3x3
- [x] Por baixo da divisão de teste de 352 px há uma faixa de 8 px em `#3a2c35`, que são 16 px na captura 2x e 24 px na 3x
- [x] Um nó mais acima fica atrás de um nó mais abaixo, com um dentro da divisão aberta e o outro fora
- [x] `CamadasDeDesenho` tem as constantes de 0 a 8 iguais à tabela do ADR-0004
- [x] A imagem e os nós de teste não estão em `Jogo.tscn`

## Test Evidence

- Story Type: Visual/Feel
- Required evidence: capturas a 1280x720 e a 1920x1080 e a minha aprovação em `production/qa/evidence/story-001-cena-janela-escala-e-camadas-evidence.md`
- Status: [x] Criada e aprovada a 2027-01-01

## Dependencies

- Depends on: issue #18, que cria o projeto C# e os testes
- Unlocks: `production/epics/arranque-e-dados/story-002-mapa-das-teclas.md`, `production/epics/arranque-e-dados/story-003-validador-objeto-com-duas-mudancas.md` e `production/epics/arranque-e-dados/story-006-ordem-do-arranque-e-partida-nova.md`

## Completion Notes

- Completed: 2027-01-01
- Criteria: 4/4 passaram, nenhum adiado
- Deviations: nenhum
- Test Evidence: `production/qa/evidence/story-001-cena-janela-escala-e-camadas-evidence.md` e as capturas na pasta com o mesmo nome
- Reviewed by: sem revisão de código independente

## Calls beyond the design

- Nenhuma decisão fora do que estava planeado
