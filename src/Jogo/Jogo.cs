using Godot;

namespace Heirloom;

/// <summary>
/// Raiz de <c>Jogo.tscn</c>, a cena principal e a única permanente. Os sistemas
/// são nós filhos dela. A <c>Casa</c> e o nó da divisão aberta são
/// <c>Node2D</c> ordenados por Y, sem nenhum <c>Node</c> simples pelo meio.
/// Como qualquer <c>Node</c>, só pode ser usada na thread principal.
/// </summary>
/// <example>
/// <code>
/// var jogo = GD.Load&lt;PackedScene&gt;("res://src/Jogo/Jogo.tscn").Instantiate&lt;Jogo&gt;();
/// AddChild(jogo);
/// </code>
/// </example>
public partial class Jogo : Node
{
}
