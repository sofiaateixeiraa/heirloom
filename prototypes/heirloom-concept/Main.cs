using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class Main : Node2D
{
    enum Era { Present, Past }

    class Obj
    {
        public string Id;
        public string Name;
        public Rect2 R;
    }

    Era _era = Era.Present;
    bool _windowClosed;   // fechou a janela em 1962
    bool _vaseSafe;       // pôs a jarra na estante em 1962
    bool _holdingVase;

    Vector2 _player = new(640, 580);
    static readonly Vector2 PlayerSize = new(30, 44);
    const float Speed = 240f;
    const float Reach = 110f;

    string _message = "";
    bool _thought;
    float _messageTime;
    float _fade;
    int _fadeDir;          // 1 = a escurecer, -1 = a clarear, 0 = parado
    string _hover;
    bool _noHover;         // ignora a posição do rato

    double _clock;
    double _returnTime = -1;
    readonly HashSet<string> _noticedSinceReturn = new();
    FileAccess _log;
    Font _font;

    static readonly Rect2 Wall = new(140, 40, 1000, 110);
    static readonly Rect2 Floor = new(140, 150, 1000, 520);

    static readonly Rect2 Shelf = new(190, 52, 240, 90);
    static readonly Rect2 ShelfVase = new(300, 74, 30, 46);
    static readonly Rect2 Clock = new(520, 60, 66, 66);
    static readonly Rect2 Stain = new(660, 62, 120, 80);
    static readonly Rect2 Window = new(820, 52, 170, 88);
    static readonly Rect2 Table = new(500, 330, 260, 120);
    static readonly Rect2 Photo = new(540, 362, 46, 36);
    static readonly Rect2 TableVase = new(728, 340, 28, 42);
    static readonly Rect2 Sofa = new(180, 480, 280, 120);
    static readonly Rect2 SideTable = new(960, 290, 120, 80);
    static readonly Rect2 Radio = new(985, 302, 70, 50);
    static readonly Rect2[] Boxes = { new(880, 470, 100, 80), new(1000, 500, 100, 90), new(930, 390, 80, 66) };

    Rect2[] Solids => _era == Era.Present
        ? new[] { Table, Sofa, SideTable }.Concat(Boxes).ToArray()
        : new[] { Table, Sofa, SideTable };

    public override void _Ready()
    {
        _font = ThemeDB.FallbackFont;
        _log = FileAccess.Open("user://playtest_log.txt", FileAccess.ModeFlags.Write);
        Log($"inicio. registo em {ProjectSettings.GlobalizePath("user://playtest_log.txt")}");

        // Argumentos para abrir num estado específico: -- --era=past --window --vase --nohover --player=x,y
        foreach (var a in OS.GetCmdlineUserArgs())
        {
            if (a == "--era=past") _era = Era.Past;
            if (a == "--window") _windowClosed = true;
            if (a == "--vase") _vaseSafe = true;
            if (a == "--nohover") _noHover = true;
            if (a.StartsWith("--player=")) { var xy = a[9..].Split(','); _player = new Vector2(float.Parse(xy[0]), float.Parse(xy[1])); }
        }
        // -- --examine=<id> examina esse objeto logo ao abrir
        foreach (var a in OS.GetCmdlineUserArgs())
            if (a.StartsWith("--examine=")) { var o = Objects().Find(x => x.Id == a[10..]); if (o != null) Act(o); }
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        _clock += delta;
        if (_messageTime > 0) _messageTime -= dt;

        UpdateFade(dt);
        if (_fadeDir == 0) MovePlayer(dt);

        _hover = _noHover ? null : ObjectAt(GetGlobalMousePosition())?.Id;
        QueueRedraw();
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (_fadeDir != 0) return;
        if (e is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Left)
        {
            var o = ObjectAt(mb.Position);
            if (o == null) return;
            if (DistanceToRect(_player, o.R) > Reach)
            {
                Say("Aproxima-te mais.");
                return;
            }
            Act(o);
        }
    }

    void MovePlayer(float dt)
    {
        var dir = Vector2.Zero;
        if (Input.IsPhysicalKeyPressed(Key.W) || Input.IsPhysicalKeyPressed(Key.Up)) dir.Y -= 1;
        if (Input.IsPhysicalKeyPressed(Key.S) || Input.IsPhysicalKeyPressed(Key.Down)) dir.Y += 1;
        if (Input.IsPhysicalKeyPressed(Key.A) || Input.IsPhysicalKeyPressed(Key.Left)) dir.X -= 1;
        if (Input.IsPhysicalKeyPressed(Key.D) || Input.IsPhysicalKeyPressed(Key.Right)) dir.X += 1;
        if (dir == Vector2.Zero) return;
        var step = dir.Normalized() * Speed * dt;

        TryMove(new Vector2(step.X, 0));
        TryMove(new Vector2(0, step.Y));
    }

    void TryMove(Vector2 step)
    {
        var next = _player + step;
        var box = new Rect2(next - PlayerSize / 2, PlayerSize);
        if (!Floor.Encloses(box)) return;
        foreach (var s in Solids)
            if (s.Intersects(box)) return;
        _player = next;
    }

    static float DistanceToRect(Vector2 p, Rect2 r)
    {
        var cx = Mathf.Clamp(p.X, r.Position.X, r.End.X);
        var cy = Mathf.Clamp(p.Y, r.Position.Y, r.End.Y);
        return p.DistanceTo(new Vector2(cx, cy));
    }

    List<Obj> Objects()
    {
        // Os objetos pequenos vêm primeiro para terem prioridade no rato.
        var list = new List<Obj>();
        void Add(string id, string name, Rect2 r) => list.Add(new Obj { Id = id, Name = name, R = r });

        Add("foto", "Fotografia", Photo);
        if (_era == Era.Present)
        {
            Add("jarra_estante", "Jarra", ShelfVase);
            if (!_windowClosed) Add("mancha", "Mancha", Stain);
            else Add("parede", "Parede", Stain);
            Add("caixas", "Caixas", Boxes[0]);
            Add("caixas", "Caixas", Boxes[1]);
            Add("caixas", "Caixas", Boxes[2]);
        }
        else
        {
            if (!_vaseSafe && !_holdingVase) Add("jarra_mesa", "Jarra", TableVase);
            if (_vaseSafe) Add("jarra_estante", "Jarra", ShelfVase);
            Add("radio", "Rádio", Radio);
        }
        Add("relogio", "Relógio", Clock);
        Add("janela", "Janela", Window);
        Add("estante", "Estante", Shelf);
        Add("mesa", "Mesa", Table);
        Add("sofa", "Sofá", Sofa);
        Add("mesinha", "Mesinha", SideTable);
        return list;
    }

    Obj ObjectAt(Vector2 p) => Objects().FirstOrDefault(o => o.R.HasPoint(p));

    void Act(Obj o)
    {
        Log($"clique {o.Id}");
        if (_era == Era.Present)
        {
            NoteIfChangedObject(o.Id);
            switch (o.Id)
            {
                case "foto": Travel(); return;
                case "jarra_estante":
                    if (_vaseSafe) Think("Tinha a certeza de que esta jarra estava partida.");
                    else Say("Uma jarra azul, colada aos bocados. Falta-lhe um pedaço.");
                    return;
                case "mancha": Say("Uma mancha escura de humidade. A tinta está a descascar."); return;
                case "parede": Think("Não havia aqui uma mancha?"); return;
                case "caixas": Say("Caixas para levar as coisas da avó."); return;
                case "relogio": Say("O relógio parou há muitos anos."); return;
                case "janela": Say("A janela está fechada. O vidro está baço."); return;
                case "estante": Say("Uma estante quase vazia."); return;
                case "mesa": Say("A mesa da sala. Tem uma fotografia de 1962."); return;
                case "sofa": Say("O sofá está tapado com um lençol."); return;
                case "mesinha": Say("Uma mesinha vazia."); return;
            }
        }
        else
        {
            switch (o.Id)
            {
                case "foto":
                    if (_holdingVase) { Say("Tens as mãos ocupadas."); return; }
                    Travel();
                    return;
                case "jarra_mesa":
                    _holdingVase = true;
                    Log("pegou na jarra");
                    Say("Pegas na jarra. Estava mesmo na ponta da mesa.");
                    return;
                case "jarra_estante":
                    if (_holdingVase) return;
                    _vaseSafe = false; _holdingVase = true;
                    Log("tirou a jarra da estante");
                    Say("Voltas a pegar na jarra.");
                    return;
                case "estante":
                    if (_holdingVase)
                    {
                        _holdingVase = false; _vaseSafe = true;
                        Log("MUDANCA: jarra na estante");
                        Say("Pousas a jarra na estante, longe da borda.");
                    }
                    else Say("Uma estante cheia de livros.");
                    return;
                case "mesa":
                    if (_holdingVase)
                    {
                        _holdingVase = false; _vaseSafe = false;
                        Log("jarra devolvida a mesa");
                        Say("Pousas a jarra onde estava.");
                    }
                    else Say("Uma mesa de madeira, nova. Ainda cheira a verniz.");
                    return;
                case "janela":
                    _windowClosed = !_windowClosed;
                    Log(_windowClosed ? "MUDANCA: janela fechada" : "janela aberta outra vez");
                    Say(_windowClosed ? "Fechas a janela. Lá fora está a começar a chover." : "Abres a janela.");
                    return;
                case "relogio": Say("O relógio faz tic-tac."); return;
                case "radio": Say("O rádio toca uma canção que nunca ouviste."); return;
                case "sofa": Say("Um sofá verde, novo."); return;
                case "mesinha": Say("Uma mesinha com um rádio."); return;
            }
        }
    }

    void NoteIfChangedObject(string id)
    {
        if (_returnTime < 0) return;
        if (id is "jarra_estante" or "mancha" or "parede" or "janela")
        {
            if (_noticedSinceReturn.Add(id))
                Log($"examinou {id} {_clock - _returnTime:0.0}s depois de voltar");
        }
    }

    void Travel()
    {
        _fadeDir = 1;
        Log(_era == Era.Present ? "viagem para 1962" : "viagem para o presente");
    }

    void UpdateFade(float dt)
    {
        if (_fadeDir == 0) return;
        _fade += _fadeDir * dt / 0.4f;
        if (_fadeDir == 1 && _fade >= 1f)
        {
            _fade = 1f;
            _era = _era == Era.Present ? Era.Past : Era.Present;
            if (_era == Era.Present)
            {
                _returnTime = _clock;
                _noticedSinceReturn.Clear();
                Log($"chegou ao presente. janela fechada={_windowClosed} jarra a salvo={_vaseSafe}");
            }
            _fadeDir = -1;
        }
        else if (_fadeDir == -1 && _fade <= 0f)
        {
            _fade = 0f;
            _fadeDir = 0;
        }
    }

    void Say(string text)
    {
        _message = text;
        _messageTime = 4f;
        _thought = false;
    }

    // Pensamento da personagem. Só aparece depois de examinar um objeto que mudou.
    void Think(string text)
    {
        Say($"\"{text}\"");
        _thought = true;
        Log($"reacao: {text}");
    }

    void Log(string text)
    {
        var line = $"[{_clock,7:0.0}s] {text}";
        GD.Print(line);
        _log?.StoreLine(line);
        _log?.Flush();
    }

    bool Past => _era == Era.Past;

    public override void _Draw()
    {
        // Fundo, parede e chão
        DrawRect(new Rect2(0, 0, 1280, 720), Past ? new Color("2a1d12") : new Color("17181b"));
        DrawRect(Wall, Past ? new Color("c9a46a") : new Color("8d8f94"));
        DrawRect(Floor, Past ? new Color("8a6a45") : new Color("5e5e62"));
        for (int x = 140; x < 1140; x += 50)
            DrawLine(new Vector2(x, 150), new Vector2(x, 670), Past ? new Color("7a5c3a") : new Color("545458"), 1);

        // Estante
        DrawBox(Shelf, Past ? "7b4a26" : "5a4a3e");
        if (Past)
            for (int i = 0; i < 5; i++)
                DrawRect(new Rect2(345 + i * 16, 70, 12, 50), new Color(i % 2 == 0 ? "6d2f2f" : "2f4d6d"));
        else
            DrawRect(new Rect2(345, 104, 40, 16), new Color("4a4038"));

        // Jarra na estante
        if (!Past && !_vaseSafe) DrawVase(ShelfVase, true);
        if (!Past && _vaseSafe) DrawVase(ShelfVase, false);
        if (Past && _vaseSafe) DrawVase(ShelfVase, false);

        // Relógio
        DrawCircle(Clock.GetCenter(), 31, Past ? new Color("f1e2c2") : new Color("b9b5ab"));
        DrawArc(Clock.GetCenter(), 31, 0, Mathf.Tau, 32, new Color("3a2a1a"), 3);
        float a = Past ? (float)_clock * 1.2f : 2.1f;
        DrawLine(Clock.GetCenter(), Clock.GetCenter() + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 24, new Color("1a1a1a"), 2);
        DrawLine(Clock.GetCenter(), Clock.GetCenter() + new Vector2(0, -16), new Color("1a1a1a"), 3);

        // Mancha de humidade (só no presente, se a janela ficou aberta em 1962)
        if (!Past && !_windowClosed)
        {
            DrawCircle(new Vector2(700, 100), 34, new Color(0.22f, 0.27f, 0.18f, 0.75f));
            DrawCircle(new Vector2(742, 112), 28, new Color(0.22f, 0.27f, 0.18f, 0.7f));
            DrawCircle(new Vector2(720, 78), 20, new Color(0.25f, 0.3f, 0.2f, 0.6f));
        }

        // Janela
        DrawBox(Window, Past ? "6b4a2a" : "4a4a4a");
        var glass = Window.Grow(-8);
        bool open = Past && !_windowClosed;
        if (open)
        {
            DrawRect(new Rect2(glass.Position, new Vector2(glass.Size.X, glass.Size.Y)), new Color("9fd3f0"));
            DrawRect(new Rect2(glass.Position.X - 30, glass.Position.Y, 30, glass.Size.Y), new Color("c8e6f5"));
            DrawRect(new Rect2(glass.End.X, glass.Position.Y, 30, glass.Size.Y), new Color("c8e6f5"));
        }
        else
        {
            DrawRect(glass, Past ? new Color("7fb6d6") : new Color("8a9399"));
            DrawLine(new Vector2(glass.GetCenter().X, glass.Position.Y), new Vector2(glass.GetCenter().X, glass.End.Y), new Color("2a2a2a"), 3);
        }

        // Mesa, fotografia e jarra
        DrawBox(Table, Past ? "a0682f" : "6e5644");
        DrawRect(Photo, new Color("eee4cc"));
        DrawRect(Photo.Grow(-5), Past ? new Color("8a6a45") : new Color("6f6458"));
        if (Past && !_vaseSafe && !_holdingVase) DrawVase(TableVase, false);

        // Sofá
        if (Past)
        {
            DrawBox(Sofa, "3f6b45");
            DrawRect(new Rect2(Sofa.Position.X + 10, Sofa.Position.Y + 10, Sofa.Size.X - 20, 30), new Color("335a39"));
        }
        else
        {
            DrawBox(Sofa, "d9d6cf");
            DrawLine(Sofa.Position + new Vector2(30, 20), Sofa.End - new Vector2(40, 30), new Color("bdb9b0"), 2);
        }

        // Mesinha e rádio
        DrawBox(SideTable, Past ? "8c5a2b" : "5c5048");
        if (Past)
        {
            DrawBox(Radio, "5b3a1e");
            DrawCircle(Radio.Position + new Vector2(20, 25), 12, new Color("d8c49a"));
        }

        // Caixas (só no presente)
        if (!Past)
            foreach (var b in Boxes)
            {
                DrawBox(b, "b08a5a");
                DrawLine(new Vector2(b.Position.X, b.GetCenter().Y), new Vector2(b.End.X, b.GetCenter().Y), new Color("8a6a40"), 3);
            }

        // Personagem
        var pr = new Rect2(_player - PlayerSize / 2, PlayerSize);
        DrawRect(pr, new Color("d9534f"));
        DrawCircle(_player + new Vector2(0, -PlayerSize.Y / 2 - 8), 11, new Color("f0c8a0"));
        if (_holdingVase) DrawVase(new Rect2(_player + new Vector2(14, -20), new Vector2(20, 30)), false);

        // Contorno e nome do objeto debaixo do rato
        var hov = _noHover ? null : ObjectAt(GetGlobalMousePosition());
        if (hov != null && _fadeDir == 0)
        {
            bool near = DistanceToRect(_player, hov.R) <= Reach;
            DrawRect(hov.R.Grow(3), near ? new Color("ffd84a") : new Color(1, 1, 1, 0.45f), false, 2);
            var mp = GetGlobalMousePosition() + new Vector2(16, -10);
            DrawString(_font, mp + new Vector2(1, 1), hov.Name, HorizontalAlignment.Left, -1, 18, new Color(0, 0, 0, 0.8f));
            DrawString(_font, mp, hov.Name, HorizontalAlignment.Left, -1, 18, near ? new Color("ffd84a") : Colors.White);
        }

        // Interface
        DrawString(_font, new Vector2(150, 30), Past ? "1962" : "Hoje", HorizontalAlignment.Left, -1, 24, Colors.White);
        DrawString(_font, new Vector2(840, 30), "WASD para andar, rato para interagir", HorizontalAlignment.Left, -1, 16, new Color(1, 1, 1, 0.5f));
        if (_holdingVase)
            DrawString(_font, new Vector2(300, 30), "Tens a jarra na mão", HorizontalAlignment.Left, -1, 18, new Color("ffd84a"));
        if (_messageTime > 0)
        {
            DrawRect(new Rect2(140, 676, 1000, 40), new Color(0, 0, 0, 0.7f));
            DrawString(_font, new Vector2(156, 703), _message, HorizontalAlignment.Left, -1, 20, _thought ? new Color("f5d98b") : Colors.White);
        }

        // Fade da viagem
        if (_fade > 0) DrawRect(new Rect2(0, 0, 1280, 720), new Color(1, 0.97f, 0.9f, _fade));
    }

    void DrawBox(Rect2 r, string hex)
    {
        DrawRect(r, new Color(hex));
        DrawRect(r, new Color(0, 0, 0, 0.35f), false, 2);
    }

    void DrawVase(Rect2 r, bool glued)
    {
        var c = new Color("3b6fb6");
        DrawRect(new Rect2(r.Position.X + r.Size.X * 0.25f, r.Position.Y, r.Size.X * 0.5f, r.Size.Y * 0.3f), c);
        DrawRect(new Rect2(r.Position.X, r.Position.Y + r.Size.Y * 0.3f, r.Size.X, r.Size.Y * 0.7f), c);
        if (!glued) return;
        var k = new Color("e8dcc0");
        DrawLine(r.Position + new Vector2(4, 16), r.Position + new Vector2(14, 26), k, 2);
        DrawLine(r.Position + new Vector2(14, 26), r.Position + new Vector2(8, 38), k, 2);
        DrawLine(r.Position + new Vector2(20, 14), r.Position + new Vector2(26, 30), k, 2);
        DrawRect(new Rect2(r.End.X - 10, r.Position.Y + r.Size.Y * 0.3f, 10, 10), new Color("2a1d12"));
    }
}
