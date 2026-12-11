using System.Collections.Generic;
using NUnit.Framework;
using EchoForest.Core;

namespace EchoForest.Tests;

[TestFixture]
public class DimensionalWorldObjectLayoutTest
{
    [Test]
    public void GroundPlaneLayoutsHaveNoCollider()
    {
        foreach (var fileName in new[]
        {
            "tile_grass.png",
            "tile_dirt.png",
            "tile_city_roof.png",
            "tile_rune_floor.png",
        })
        {
            if (DimensionalWorldObjectLayoutRegistry.TryGet(fileName, out var layout))
            {
                Assert.That(layout!.Representation, Is.EqualTo(WorldObjectRepresentation.GroundPlane)
                    .Or.EqualTo(WorldObjectRepresentation.LayeredStructure));
                if (layout.Representation == WorldObjectRepresentation.GroundPlane)
                    Assert.That(layout.IsBlocking, Is.False);
            }
        }
    }

    [Test]
    public void CottageRoofAndWallAreLayeredStructures()
    {
        var roof = DimensionalWorldObjectLayoutRegistry.Get("tile_roof.png");
        var wall = DimensionalWorldObjectLayoutRegistry.Get("tile_wall_front.png");

        Assert.That(roof.Representation, Is.EqualTo(WorldObjectRepresentation.LayeredStructure));
        Assert.That(wall.Representation, Is.EqualTo(WorldObjectRepresentation.LayeredStructure));
        Assert.That(roof.VerticalOffset, Is.GreaterThan(wall.VerticalOffset));
    }

    [Test]
    public void BuildingPropsRemainBlockingWithBaseFootprints()
    {
        var barn = DimensionalWorldObjectLayoutRegistry.Get("prop_barn.png");
        var towerWall = DimensionalWorldObjectLayoutRegistry.Get("prop_tower_wall.png");

        Assert.That(barn.Representation, Is.EqualTo(WorldObjectRepresentation.LayeredStructure));
        Assert.That(barn.IsBlocking, Is.True);
        Assert.That(towerWall.Representation, Is.EqualTo(WorldObjectRepresentation.LayeredStructure));
        Assert.That(towerWall.IsBlocking, Is.True);
    }

    [Test]
    public void FarmColliderRatiosMatchVisibleBase()
    {
        var barn = DimensionalWorldObjectLayoutRegistry.Get("prop_barn.png");

        Assert.That(barn.GetColliderWidth(192), Is.EqualTo(57.6f).Within(0.01f));
        Assert.That(barn.GetColliderHeight(160), Is.EqualTo(19.2f).Within(0.01f));
    }

    [Test]
    public void DenseTreeUsesGroundFootprintCollider()
    {
        var tree = DimensionalWorldObjectLayoutRegistry.Get("prop_dense_tree.png");

        Assert.That(tree.IsBlocking, Is.True);
        Assert.That(tree.GetColliderWidth(64), Is.EqualTo(64f));
        Assert.That(tree.GetColliderHeight(96), Is.EqualTo(32f).Within(0.01f));
    }

    [Test]
    public void DecorativePropsRemainNonBlocking()
    {
        Assert.That(DimensionalWorldObjectLayoutRegistry.Get("prop_mushrooms.png").IsBlocking, Is.False);
        Assert.That(DimensionalWorldObjectLayoutRegistry.Get("prop_lamppost.png").IsBlocking, Is.False);
        Assert.That(DimensionalWorldObjectLayoutRegistry.Get("prop_chains.png").IsBlocking, Is.False);
        Assert.That(DimensionalWorldObjectLayoutRegistry.Get("prop_portal_inactive.png").IsBlocking, Is.False);
    }

    [Test]
    public void PortalAndChamberSolidPropsAreRegistered()
    {
        Assert.That(DimensionalWorldObjectLayoutRegistry.Get("prop_magic_pillar.png").IsBlocking, Is.True);
        Assert.That(DimensionalWorldObjectLayoutRegistry.Get("prop_child_cage.png").IsBlocking, Is.True);
        Assert.That(DimensionalWorldObjectLayoutRegistry.Get("prop_chains.png").Representation,
            Is.EqualTo(WorldObjectRepresentation.UprightSprite));
    }

    [Test]
    public void AuthoredBuildingSpritesAreLayeredAndBlocking()
    {
        var cottage = DimensionalWorldObjectLayoutRegistry.Get("prop_cottage_house.png");
        var city = DimensionalWorldObjectLayoutRegistry.Get("prop_city_building.png");

        Assert.That(cottage.Representation, Is.EqualTo(WorldObjectRepresentation.LayeredStructure));
        Assert.That(cottage.IsBlocking, Is.True);
        Assert.That(cottage.VerticalOffset, Is.EqualTo(160f));
        Assert.That(city.Representation, Is.EqualTo(WorldObjectRepresentation.LayeredStructure));
        Assert.That(city.IsBlocking, Is.True);
        Assert.That(city.VerticalOffset, Is.EqualTo(160f));
    }

    [Test]
    public void AllRegisteredPropLayoutsUseExistingPropDimensions()
    {
        foreach (var prop in PropRegistry.All)
        {
            Assert.That(
                DimensionalWorldObjectLayoutRegistry.TryGet(prop.FileName, out _),
                Is.True,
                $"Missing dimensional layout for {prop.FileName}");
        }
    }

    [Test]
    public void UnknownLayoutThrowsKeyNotFound()
    {
        Assert.That(
            () => DimensionalWorldObjectLayoutRegistry.Get("missing_prop.png"),
            Throws.TypeOf<System.Collections.Generic.KeyNotFoundException>());
    }
}
