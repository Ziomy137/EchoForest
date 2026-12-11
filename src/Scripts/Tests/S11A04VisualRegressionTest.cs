using System;
using System.Collections.Generic;
using System.IO;
using System.Buffers.Binary;
using NUnit.Framework;

namespace EchoForest.Tests;

[TestFixture]
public class S11A04VisualRegressionTest
{
    private static readonly string[] AuditedAreas =
    [
        "cottage",
        "farm",
        "forest_path",
        "city",
        "mages_tower",
        "portal_chamber",
    ];

    [Test]
    public void BeforeAndAfterEvidenceExistsForEveryAuditedArea()
    {
        var root = FindRepositoryRoot();
        var evidenceDirectory = Path.Combine(root, "docs", "audit", "s11a01");

        foreach (var area in AuditedAreas)
        {
            Assert.Multiple(() =>
            {
                Assert.That(
                    File.Exists(Path.Combine(evidenceDirectory, $"s11a01_{area}_before.png")),
                    $"Missing before screenshot for {area}");
                Assert.That(
                    File.Exists(Path.Combine(evidenceDirectory, $"s11a01_{area}_after.png")),
                    $"Missing after screenshot for {area}");
            });
        }
    }

    [Test]
    public void BeforeAndAfterScreenshotsHaveComparableDimensions()
    {
        var root = FindRepositoryRoot();
        var evidenceDirectory = Path.Combine(root, "docs", "audit", "s11a01");

        foreach (var area in AuditedAreas)
        {
            var before = ReadPngDimensions(Path.Combine(evidenceDirectory, $"s11a01_{area}_before.png"));
            var after = ReadPngDimensions(Path.Combine(evidenceDirectory, $"s11a01_{area}_after.png"));
            Assert.That(after, Is.EqualTo(before), $"Screenshot dimensions differ for {area}");
        }
    }

    [Test]
    public void NormalGameplayViewportIsDocumented()
    {
        var root = FindRepositoryRoot();
        var evidenceDirectory = Path.Combine(root, "docs", "audit", "s11a01");

        foreach (var area in AuditedAreas)
        {
            var dimensions = ReadPngDimensions(Path.Combine(evidenceDirectory, $"s11a01_{area}_after.png"));
            Assert.That(dimensions, Is.EqualTo((1280, 720)), $"Unexpected viewport for {area}");
        }
    }

    [Test]
    public void SprintPlanMarksS11A04AcceptanceEvidence()
    {
        var root = FindRepositoryRoot();
        var plan = File.ReadAllText(Path.Combine(root, "docs", "sprint-plan-full.md"));

        Assert.That(plan, Does.Contain("S11A-04 — In-Game Visual & Navigation Regression"));
        Assert.That(plan, Does.Contain("S11A-04 Visual Regression Evidence"));
    }

    [Test]
    public void AuditedAreasAreDistinct()
    {
        Assert.That(AuditedAreas, Has.Length.EqualTo(6));
        Assert.That(new HashSet<string>(AuditedAreas), Has.Count.EqualTo(6));
    }

    private static (int Width, int Height) ReadPngDimensions(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException("Missing screenshot evidence", path);

        using var stream = File.OpenRead(path);
        Span<byte> signatureAndDimensions = stackalloc byte[24];
        Assert.That(stream.Read(signatureAndDimensions) >= 24, Is.True);

        if (signatureAndDimensions[0] != 0x89 ||
            signatureAndDimensions[1] != 0x50 ||
            signatureAndDimensions[2] != 0x4E ||
            signatureAndDimensions[3] != 0x47)
        {
            throw new InvalidDataException($"{path} is not a PNG.");
        }

        var width = BinaryPrimitives.ReadInt32BigEndian(signatureAndDimensions.Slice(16, 4));
        var height = BinaryPrimitives.ReadInt32BigEndian(signatureAndDimensions.Slice(20, 4));
        return (width, height);
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "EchoForest.sln")))
                return directory.FullName;
            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate the repository root.");
    }
}
