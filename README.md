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
2. Abrir `project.godot` no Godot.
3. Executar o projeto (F5).

## Como correr os testes

Os testes são em C#, com o [gdUnit4](https://github.com/godot-gdunit-labs/gdUnit4Net).
Precisam do Godot 4.7.2 .NET, de um .NET SDK e do runtime do .NET 8.

1. Definir a variável de ambiente `GODOT_BIN` com o caminho do executável do Godot. Este comando só vale para a janela do PowerShell em que é corrido:

   ```powershell
   $env:GODOT_BIN = "C:\caminho\para\Godot_v4.7.2-stable_mono_win64_console.exe"
   ```

2. Correr todos os testes, na raiz do projeto:

   ```powershell
   dotnet test Heirloom.sln --settings .runsettings
   ```

3. Para correr só uma parte, filtrar pelo nome da classe ou do teste:

   ```powershell
   dotnet test Heirloom.sln --settings .runsettings --filter "FullyQualifiedName~ExemploProjetoTest"
   ```

O comando termina com o código 0 quando todos os testes passam e com o código 1
quando algum falha ou quando não encontra nenhum.

| Pasta | Testes |
| ---- | ---- |
| `tests/unit/` | Um sistema de cada vez |
| `tests/integration/` | Vários sistemas em conjunto |

Cada sistema tem a sua subpasta e os ficheiros chamam-se
`[sistema]_[assunto]_test.cs`, por exemplo
`tests/unit/dados/dados_objeto_com_duas_mudancas_test.cs`. Um teste que use
classes do Godot, como `Node` ou `Resource`, leva o atributo
`[RequireGodotRuntime]`.

Os testes correm também no GitHub, em cada pull request e em cada push para o
`main`.

## Comandos

- WASD: andar
- Rato: examinar e usar objetos
