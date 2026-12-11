using NUnit.Framework;
using EchoForest.Core;

namespace EchoForest.Tests;

[TestFixture]
public class InteriorVisibilityControllerTest
{
    private static InteriorVisibilityRegion Room(string id, float left = 100f, float top = 100f,
        float right = 300f, float bottom = 300f, float exitPadding = 32f) =>
        new(id, left, top, right, bottom, exitPadding);

    [Test]
    public void InitializeInsideSetsRoofHidden()
    {
        var controller = new InteriorVisibilityController([Room("tower")], []);

        controller.Initialize(200f, 200f);

        Assert.That(controller.IsInsideInterior, Is.True);
        Assert.That(controller.ActiveInteriorId, Is.EqualTo("tower"));
    }

    [Test]
    public void InitializeOutsideRestoresRoof()
    {
        var controller = new InteriorVisibilityController([Room("tower")], []);

        controller.Initialize(50f, 50f);

        Assert.That(controller.IsInsideInterior, Is.False);
        Assert.That(controller.ActiveInteriorId, Is.Null);
    }

    [Test]
    public void CrossingFromOutsideToInsideHidesRoof()
    {
        var controller = new InteriorVisibilityController([Room("tower")], []);

        controller.Update(50f, 50f);
        controller.Update(150f, 150f);

        Assert.That(controller.IsInsideInterior, Is.True);
    }

    [Test]
    public void CrossingBoundaryWithHysteresisDoesNotFlicker()
    {
        var controller = new InteriorVisibilityController([Room("tower", exitPadding: 32f)], []);

        controller.Initialize(290f, 290f);
        controller.Update(310f, 290f);

        Assert.That(controller.IsInsideInterior, Is.True);
        controller.Update(333f, 290f);
        Assert.That(controller.IsInsideInterior, Is.False);
    }

    [Test]
    public void AdjacentRoomsHaveOneOwner()
    {
        var controller = new InteriorVisibilityController(
            [Room("west", 100f, 100f, 200f, 300f), Room("east", 200f, 100f, 300f, 300f)],
            []);

        controller.Initialize(190f, 200f);
        Assert.That(controller.ActiveInteriorId, Is.EqualTo("west"));

        controller.Update(210f, 200f);
        Assert.That(controller.ActiveInteriorId, Is.EqualTo("east"));
    }

    [Test]
    public void WallCutawayStartsWithinEnterRadius()
    {
        var wall = new WallCutawayRegion("divider", 100f, 100f, 200f, 300f, 80f, 120f);
        var controller = new InteriorVisibilityController([Room("tower")], [wall]);

        controller.Update(250f, 200f);

        Assert.That(controller.IsWallCutAway, Is.True);
        Assert.That(controller.ActiveWallId, Is.EqualTo("divider"));
    }

    [Test]
    public void WallCutawayUsesExitHysteresis()
    {
        var wall = new WallCutawayRegion("divider", 100f, 100f, 200f, 300f, 80f, 120f);
        var controller = new InteriorVisibilityController([Room("tower")], [wall]);

        controller.Update(250f, 200f);
        controller.Update(260f, 200f);

        Assert.That(controller.IsWallCutAway, Is.True);

        controller.Update(330f, 200f);
        Assert.That(controller.IsWallCutAway, Is.False);
    }

    [Test]
    public void WallRestoresOutsideRadius()
    {
        var wall = new WallCutawayRegion("divider", 100f, 100f, 200f, 300f, 20f, 40f);
        var controller = new InteriorVisibilityController([Room("tower")], [wall]);

        controller.Update(115f, 200f);
        Assert.That(controller.IsWallCutAway, Is.True);
        controller.Update(300f, 200f);
        Assert.That(controller.IsWallCutAway, Is.False);
    }

    [Test]
    public void NearestWallOwnsCutaway()
    {
        var west = new WallCutawayRegion("west", 100f, 100f, 120f, 300f, 100f, 140f);
        var east = new WallCutawayRegion("east", 200f, 100f, 220f, 300f, 100f, 140f);
        var controller = new InteriorVisibilityController([Room("tower")], [west, east]);

        controller.Update(180f, 200f);

        Assert.That(controller.ActiveWallId, Is.EqualTo("east"));
    }

    [Test]
    public void WallAndInteriorStateAreIndependent()
    {
        var wall = new WallCutawayRegion("divider", 100f, 100f, 200f, 300f, 80f, 120f);
        var controller = new InteriorVisibilityController([Room("tower", 400f, 100f, 600f, 300f)], [wall]);

        controller.Update(250f, 200f);

        Assert.That(controller.IsWallCutAway, Is.True);
        Assert.That(controller.IsInsideInterior, Is.False);
    }

    [Test]
    public void RepeatedUpdatesAcrossBoundaryStayStable()
    {
        var wall = new WallCutawayRegion("divider", 100f, 100f, 200f, 300f, 80f, 120f);
        var controller = new InteriorVisibilityController([Room("tower")], [wall]);

        for (var i = 0; i < 20; i++)
        {
            controller.Update(i % 2 == 0 ? 250f : 251f, 200f);
            Assert.That(controller.IsWallCutAway, Is.True);
        }
    }

    [Test]
    public void ConstructorRequiresInteriorRegion()
    {
        Assert.That(
            () => new InteriorVisibilityController([], []),
            Throws.ArgumentException);
    }

    [Test]
    public void IsometricPolygonRejectsOutsideAxisAlignedBounds()
    {
        var diamond = new[]
        {
            new InteriorVisibilityPoint(200f, 100f),
            new InteriorVisibilityPoint(300f, 150f),
            new InteriorVisibilityPoint(200f, 200f),
            new InteriorVisibilityPoint(100f, 150f),
        };
        var region = new InteriorVisibilityRegion(
            "tower", 100f, 100f, 300f, 200f, 32f, diamond);
        var controller = new InteriorVisibilityController([region], []);

        controller.Initialize(130f, 100f);

        Assert.That(controller.IsInsideInterior, Is.False);
    }

    [Test]
    public void IsometricPolygonAcceptsInteriorPoint()
    {
        var diamond = new[]
        {
            new InteriorVisibilityPoint(200f, 100f),
            new InteriorVisibilityPoint(300f, 150f),
            new InteriorVisibilityPoint(200f, 200f),
            new InteriorVisibilityPoint(100f, 150f),
        };
        var region = new InteriorVisibilityRegion(
            "tower", 100f, 100f, 300f, 200f, 32f, diamond);
        var controller = new InteriorVisibilityController([region], []);

        controller.Initialize(200f, 150f);

        Assert.That(controller.IsInsideInterior, Is.True);
    }
}
