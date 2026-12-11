using System;
using System.Collections.Generic;
using System.Linq;

namespace EchoForest.Core;

public readonly record struct InteriorVisibilityRegion(
    string Id,
    float Left,
    float Top,
    float Right,
    float Bottom,
    float ExitPadding = 32f)
{
    public bool Contains(float x, float y) =>
        x >= Left && x <= Right && y >= Top && y <= Bottom;

    public bool ContainsWithExitHysteresis(float x, float y) =>
        x >= Left - ExitPadding &&
        x <= Right + ExitPadding &&
        y >= Top - ExitPadding &&
        y <= Bottom + ExitPadding;
}

public readonly record struct WallCutawayRegion(
    string Id,
    float Left,
    float Top,
    float Right,
    float Bottom,
    float EnterDistance,
    float ExitDistance)
{
    public float DistanceTo(float x, float y)
    {
        var dx = x < Left ? Left - x : x > Right ? x - Right : 0f;
        var dy = y < Top ? Top - y : y > Bottom ? y - Bottom : 0f;
        return (float)Math.Sqrt(dx * dx + dy * dy);
    }
}

public sealed class InteriorVisibilityController
{
    private readonly IReadOnlyList<InteriorVisibilityRegion> _interiors;
    private readonly IReadOnlyList<WallCutawayRegion> _walls;

    public string? ActiveInteriorId { get; private set; }
    public string? ActiveWallId { get; private set; }
    public bool IsInsideInterior => ActiveInteriorId is not null;
    public bool IsWallCutAway => ActiveWallId is not null;

    public InteriorVisibilityController(
        IEnumerable<InteriorVisibilityRegion> interiors,
        IEnumerable<WallCutawayRegion> walls)
    {
        _interiors = (interiors ?? throw new ArgumentNullException(nameof(interiors))).ToArray();
        _walls = (walls ?? throw new ArgumentNullException(nameof(walls))).ToArray();

        if (_interiors.Count == 0)
            throw new ArgumentException("At least one interior region is required.", nameof(interiors));

        foreach (var region in _interiors)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(region.Id);
        }
    }

    public void Initialize(float x, float y) => Update(x, y);

    public void Update(float x, float y)
    {
        UpdateInterior(x, y);
        UpdateWall(x, y);
    }

    private void UpdateInterior(float x, float y)
    {
        foreach (var region in _interiors.OrderBy(region => region.Id, StringComparer.Ordinal))
        {
            if (region.Contains(x, y))
            {
                if (ActiveInteriorId != region.Id)
                    ActiveInteriorId = region.Id;
                return;
            }
        }

        if (ActiveInteriorId is not null)
        {
            var active = _interiors.First(region => region.Id == ActiveInteriorId);
            if (active.ContainsWithExitHysteresis(x, y))
                return;

            ActiveInteriorId = null;
        }
    }

    private void UpdateWall(float x, float y)
    {
        if (ActiveWallId is not null)
        {
            var active = _walls.FirstOrDefault(region => region.Id == ActiveWallId);
            if (active.Id is not null && active.DistanceTo(x, y) <= active.ExitDistance)
                return;

            ActiveWallId = null;
        }

        WallCutawayRegion? nearest = null;
        var nearestDistance = float.MaxValue;

        foreach (var wall in _walls)
        {
            var distance = wall.DistanceTo(x, y);
            if (distance <= wall.EnterDistance && distance < nearestDistance)
            {
                nearest = wall;
                nearestDistance = distance;
            }
        }

        ActiveWallId = nearest?.Id;
    }
}
