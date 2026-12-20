# Heirloom

> Depois da morte da avó, uma jovem regressa à casa onde ela viveu a vida
> inteira para a esvaziar. Entre caixas e molduras, descobre que algumas
> fotografias a levam ao momento em que foram tiradas, em 1962 e em 1994. Cada
> coisa que muda no passado deixa marcas no presente, e nem todas são as que
> esperava.

Projeto final de curso, desenvolvido individualmente.

## Estado

Em desenvolvimento, na fase de pré-produção.

## Tecnologia

- Motor: Godot 4.7.2 (versão .NET)
- Linguagem: C#
- Estatísticas de escolhas: ASP.NET Core Web API e base de dados SQL Server (em desenvolvimento)

## Estrutura

| Pasta | Conteúdo |
| ---- | ---- |
| `design/gdd/` | Conceito do jogo e documentos de design (GDD) |
| `assets/art/` | Arte do jogo, incluindo os packs de terceiros (ver `CREDITS.md`) |
| `src/` | Código do jogo |
| `database/` | Scripts SQL da base de dados das estatísticas |
| `prototypes/` | Protótipos descartáveis usados para validar ideias |
| `tests/` | Testes automáticos |
| `docs/architecture/` | Decisões de arquitetura (ADR) e modelo de dados |
| `production/` | Planeamento, sprints e evidências de testes |

## Como correr

1. Instalar o [Godot 4.7.2 .NET](https://godotengine.org/download) e o [.NET SDK 8+](https://dotnet.microsoft.com/download).
2. Fazer o download do ficheiro `InteriorTilesLITE.png` do [House Interior Tileset 32x32](https://graduation-cat.itch.io/house-interior-tileset-32x32) (versão gratuita) e guardá-lo em `assets/art/packs/graduation-cat/original/`. Este pack não está no repositório porque a licença não deixa redistribuí-lo.
3. Abrir `project.godot` no Godot.
4. Executar o projeto (F5).

## Comandos

- WASD: andar
- Rato: examinar e usar objetos
