using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace EchoForest.Core;

public enum WorldObjectRepresentation
{
    GroundPlane,
    UprightSprite,
    LayeredStructure,
}

public sealed class DimensionalWorldObjectLayout
{
    public string FileName { get; }
    public WorldObjectRepresentation Representation { get; }
    public float ColliderWidthRatio { get; }
    public float ColliderHeightRatio { get; }
    public bool IsBlocking { get; }
    public float VerticalOffset { get; }

    public DimensionalWorldObjectLayout(
        string fileName,
        WorldObjectRepresentation representation,
        float colliderWidthRatio,
        float colliderHeightRatio,
        bool isBlocking,
        float verticalOffset = 0f)
    {
        FileName = fileName ?? throw new ArgumentNullException(nameof(fileName));
        Representation = representation;
        ColliderWidthRatio = colliderWidthRatio;
        ColliderHeightRatio = colliderHeightRatio;
        IsBlocking = isBlocking;
        VerticalOffset = verticalOffset;
    }

    public float GetColliderWidth(int sourceWidth) =>
        Representation == WorldObjectRepresentation.GroundPlane
            ? 0f
            : sourceWidth * ColliderWidthRatio;

    public float GetColliderHeight(int sourceHeight) =>
        Representation == WorldObjectRepresentation.GroundPlane
            ? 0f
            : sourceHeight * ColliderHeightRatio;
}

public static class DimensionalWorldObjectLayoutRegistry
{
    private static readonly IReadOnlyDictionary<string, DimensionalWorldObjectLayout> Layouts =
        new ReadOnlyDictionary<string, DimensionalWorldObjectLayout>(
            new Dictionary<string, DimensionalWorldObjectLayout>(StringComparer.Ordinal)
            {
                ["tile_grass.png"] = Ground("tile_grass.png"),
                ["tile_grass_var.png"] = Ground("tile_grass_var.png"),
                ["tile_dirt.png"] = Ground("tile_dirt.png"),
                ["tile_farm.png"] = Ground("tile_farm.png"),
                ["tile_soil_dry.png"] = Ground("tile_soil_dry.png"),
                ["tile_irrigation.png"] = Ground("tile_irrigation.png"),
                ["tile_hay.png"] = Ground("tile_hay.png"),
                ["tile_water.png"] = Ground("tile_water.png"),
                ["tile_forest_floor.png"] = Ground("tile_forest_floor.png"),
                ["tile_forest_shadow.png"] = Ground("tile_forest_shadow.png"),
                ["tile_mud.png"] = Ground("tile_mud.png"),
                ["tile_rock_small.png"] = Ground("tile_rock_small.png"),
                ["tile_cobble.png"] = Ground("tile_cobble.png"),
                ["tile_cobble_var.png"] = Ground("tile_cobble_var.png"),
                ["tile_city_stone.png"] = Ground("tile_city_stone.png"),
                ["tile_stall_top.png"] = Ground("tile_stall_top.png"),
                ["tile_void_floor.png"] = Ground("tile_void_floor.png"),
                ["tile_rune_floor.png"] = Ground("tile_rune_floor.png"),
                ["tile_shadow.png"] = Ground("tile_shadow.png"),
                ["tile_stone.png"] = Ground("tile_stone.png"),
                ["tile_roof.png"] = Layered("tile_roof.png", 0f, 0f, false, 48f),
                ["tile_wall_front.png"] = Layered("tile_wall_front.png", 0f, 0f, false, 32f),
                ["tile_city_roof.png"] = Layered("tile_city_roof.png", 0f, 0f, false, 48f),
                ["tile_city_wall.png"] = Layered("tile_city_wall.png", 0f, 0f, true, 32f),
                ["tile_fence_h.png"] = Upright("tile_fence_h.png", 1f, 0.5f, false, 16f),
                ["tile_fence_v.png"] = Upright("tile_fence_v.png", 0.5f, 1f, false, 16f),
                ["prop_door.png"] = Upright("prop_door.png", 0f, 0f, false, 64f),
                ["prop_well.png"] = Upright("prop_well.png", 0.25f, 0.12f, true, 48f),
                ["prop_tree.png"] = Upright("prop_tree.png", 0.25f, 0.12f, true, 64f),
                ["prop_haybale.png"] = Upright("prop_haybale.png", 0.32f, 0.14f, false, 32f),
                ["prop_fencepost.png"] = Upright("prop_fencepost.png", 0.25f, 0.25f, true, 32f),
                ["prop_barn.png"] = Layered("prop_barn.png", 0.30f, 0.12f, true, 160f),
                ["prop_scarecrow.png"] = Upright("prop_scarecrow.png", 0.30f, 0.12f, true, 64f),
                ["prop_plow.png"] = Upright("prop_plow.png", 0.30f, 0.12f, true, 32f),
                ["prop_dense_tree.png"] = Upright("prop_dense_tree.png", 1f, 1f / 3f, true, 96f),
                ["prop_fallen_log.png"] = Upright("prop_fallen_log.png", 0.32f, 0.14f, true, 48f),
                ["prop_mushrooms.png"] = Upright("prop_mushrooms.png", 0f, 0f, false, 24f),
                ["prop_boulder.png"] = Upright("prop_boulder.png", 0.32f, 0.14f, true, 64f),
                ["prop_lamppost.png"] = Upright("prop_lamppost.png", 0f, 0f, false, 80f),
                ["prop_fountain.png"] = Upright("prop_fountain.png", 0.32f, 0.12f, true, 80f),
                ["prop_market_stall.png"] = Upright("prop_market_stall.png", 0.32f, 0.12f, true, 80f),
                ["prop_notice_board.png"] = Upright("prop_notice_board.png", 0f, 0f, false, 64f),
                ["prop_city_gate.png"] = Layered("prop_city_gate.png", 0f, 0f, false, 128f),
                ["prop_tower_wall.png"] = Layered("prop_tower_wall.png", 0.38f, 0.14f, true, 224f),
                ["prop_tower_door.png"] = Upright("prop_tower_door.png", 0f, 0f, false, 96f),
                ["prop_portal_inactive.png"] = Upright("prop_portal_inactive.png", 0f, 0f, false, 64f),
                ["prop_bookshelf.png"] = Upright("prop_bookshelf.png", 0.38f, 0.14f, true, 96f),
                ["prop_alchemy_table.png"] = Upright("prop_alchemy_table.png", 0.38f, 0.14f, true, 48f),
                ["prop_fireplace.png"] = Upright("prop_fireplace.png", 0.38f, 0.14f, true, 64f),
                ["prop_magic_pillar.png"] = Upright("prop_magic_pillar.png", 0.38f, 0.14f, true, 112f),
                ["prop_chains.png"] = Upright("prop_chains.png", 0f, 0f, false, 96f),
                ["prop_child_cage.png"] = Upright("prop_child_cage.png", 0.38f, 0.14f, true, 96f),
                ["prop_cottage_house.png"] = Layered("prop_cottage_house.png", 0.75f, 0.18f, true, 160f),
                ["prop_city_building.png"] = Layered("prop_city_building.png", 0.75f, 0.18f, true, 160f),
            });

    public static DimensionalWorldObjectLayout Get(string fileName)
    {
        if (Layouts.TryGetValue(fileName, out var layout))
            return layout;

        throw new KeyNotFoundException($"No dimensional layout registered for '{fileName}'.");
    }

    public static bool TryGet(string fileName, out DimensionalWorldObjectLayout? layout) =>
        Layouts.TryGetValue(fileName, out layout);

    public static IReadOnlyCollection<string> RegisteredFileNames => Layouts.Keys.ToArray();

    private static DimensionalWorldObjectLayout Ground(string fileName) =>
        new(fileName, WorldObjectRepresentation.GroundPlane, 0f, 0f, false);

    private static DimensionalWorldObjectLayout Upright(
        string fileName,
        float widthRatio,
        float heightRatio,
        bool isBlocking,
        float verticalOffset) =>
        new(fileName, WorldObjectRepresentation.UprightSprite, widthRatio, heightRatio, isBlocking, verticalOffset);

    private static DimensionalWorldObjectLayout Layered(
        string fileName,
        float widthRatio,
        float heightRatio,
        bool isBlocking,
        float verticalOffset) =>
        new(fileName, WorldObjectRepresentation.LayeredStructure, widthRatio, heightRatio, isBlocking, verticalOffset);
}
