using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Godot;

namespace EchoForest.Core;

[ExcludeFromCodeCoverage(Justification = "Godot Node wrapper - requires scene tree")]
public partial class InteriorVisibilityNode : Node
{
    private readonly List<CanvasItem> _roofLayers = new();
    private readonly List<CanvasItem> _wallLayers = new();
    private InteriorVisibilityController _controller = null!;
    private Node2D _player = null!;

    public void Configure(
        Node2D player,
        InteriorVisibilityController controller)
    {
        _player = player;
        _controller = controller;
        _controller.Initialize(_player.GlobalPosition.X, _player.GlobalPosition.Y);
    }

    public void AddRoofLayer(CanvasItem layer) => _roofLayers.Add(layer);

    public void AddWallLayer(CanvasItem layer) => _wallLayers.Add(layer);

    public override void _Process(double delta)
    {
        if (_controller is null || !GodotObject.IsInstanceValid(_player))
            return;

        _controller.Update(_player.GlobalPosition.X, _player.GlobalPosition.Y);

        foreach (var roof in _roofLayers)
            roof.Visible = !_controller.IsInsideInterior;

        foreach (var wall in _wallLayers)
            wall.Modulate = _controller.IsWallCutAway
                ? new Color(1f, 1f, 1f, 0.18f)
                : Colors.White;
    }
}
