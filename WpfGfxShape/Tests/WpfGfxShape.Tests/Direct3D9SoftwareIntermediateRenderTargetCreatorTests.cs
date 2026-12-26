using System.Collections.Immutable;
using WpfGfxShape.Core;

namespace WpfGfxShape.Tests;

[TestClass]
public class Direct3D9SoftwareIntermediateRenderTargetCreatorTests
{
    [TestMethod]
    public void WhenNoDisplayIsAssociatedThenAllCurrentDisplaysAreDisabled()
    {
        using Direct3D9DisplaySet displaySet = CreateDisplaySet(10, 20, 30);
        using Direct3D9SoftwareIntermediateRenderTargetCreator creator = CreateCreator(null, displaySet);
        bool[] enabledDisplays = [true, true, true];

        int result = creator.ReadEnabledDisplays(enabledDisplays);

        CollectionAssert.AreEqual(new[] { false, false, false }, enabledDisplays);
        Assert.AreEqual(Direct3D9Factory.SuccessHResult, result);
    }

    [TestMethod]
    [DataRow(10u, 0)]
    [DataRow(20u, 1)]
    [DataRow(30u, 2)]
    public void WhenDisplayIsAssociatedThenItsCurrentIndexIsEnabled(uint displayId, int expectedIndex)
    {
        using Direct3D9DisplaySet displaySet = CreateDisplaySet(10, 20, 30);
        using Direct3D9SoftwareIntermediateRenderTargetCreator creator = CreateCreator(displayId, displaySet);
        bool[] enabledDisplays = new bool[3];

        int result = creator.ReadEnabledDisplays(enabledDisplays);

        Assert.AreEqual((Direct3D9Factory.SuccessHResult, expectedIndex), (result, Array.IndexOf(enabledDisplays, true)));
    }

    [TestMethod]
    public void WhenDisplayIdIsUnknownThenFirstErrorIsReturnedWithoutChangingOutput()
    {
        using Direct3D9DisplaySet displaySet = CreateDisplaySet(10, 20, 30);
        using var creator = CreateCreator(99, displaySet);
        bool[] enabledDisplays = [true, false, true];

        int result = creator.ReadEnabledDisplays(enabledDisplays);

        CollectionAssert.AreEqual(new[] { true, false, true }, enabledDisplays);
        Assert.AreEqual(Direct3D9Factory.InvalidArgumentHResult, result);
    }

    [TestMethod]
    public void WhenReadingEnabledDisplaysThenOnlyTheSuppliedSpanIsWritten()
    {
        using Direct3D9DisplaySet displaySet = CreateDisplaySet(10, 20, 30);
        using Direct3D9SoftwareIntermediateRenderTargetCreator creator = CreateCreator(20, displaySet);
        bool[] enabledDisplays = [true, false, true, true];

        int result = creator.ReadEnabledDisplays(enabledDisplays.AsSpan(0, 3));

        CollectionAssert.AreEqual(new[] { false, true, false, true }, enabledDisplays);
        Assert.AreEqual(Direct3D9Factory.SuccessHResult, result);
    }

    [TestMethod]
    public void WhenCurrentDisplaySetIsEmptyThenEmptyOutputSucceeds()
    {
        using Direct3D9DisplaySet displaySet = CreateDisplaySet();
        using Direct3D9SoftwareIntermediateRenderTargetCreator creator = CreateCreator(null, displaySet);

        int result = creator.ReadEnabledDisplays([]);

        Assert.AreEqual(Direct3D9Factory.SuccessHResult, result);
    }

    [TestMethod]
    public void WhenDisplayStateChangesDuringRenderingThenTheCurrentFrameIsNotRefreshed()
    {
        uint uniqueness = 0;
        using var initial = CreateDisplaySet(10);
        using var current = new Direct3D9DisplaySet(initial.Characteristics, 0, 0, () => uniqueness, () => 0);
        using var next = CreateDisplaySet(20);
        Direct3D9DisplaySetManager manager = new(() => uniqueness, () => 0, (id, _) => id == 0 ? current : next);
        Assert.AreSame(current, manager.DangerousGetLatestDisplaySet());
        using var creator = new Direct3D9SoftwareIntermediateRenderTargetCreator(10, manager);
        uniqueness++;
        bool[] enabledDisplays = [false];

        int result = creator.ReadEnabledDisplays(enabledDisplays);

        Assert.AreEqual((0, true), (result, enabledDisplays[0]));
    }

    [TestMethod]
    public void WhenDisposedThenEnabledDisplayQueryThrowsObjectDisposedException()
    {
        using Direct3D9DisplaySet displaySet = CreateDisplaySet(10);
        Direct3D9SoftwareIntermediateRenderTargetCreator creator = CreateCreator(10, displaySet);
        creator.Dispose();

        Assert.ThrowsExactly<ObjectDisposedException>(() => creator.ReadEnabledDisplays(new bool[1]));
    }

    [TestMethod]
    public void WhenSurfaceReadsEnabledDisplaysThenItUsesItsIntermediateCreatorDisplayState()
    {
        using Direct3D9DisplaySet displaySet = CreateDisplaySet(10, 20, 30);
        var manager = CreateManager(displaySet);
        using Direct3D9SoftwareRenderTargetSurface surface = new(
            1, 1, new(new byte[4], 4), associatedDisplayIndex: 20, displayManager: manager);
        bool[] enabledDisplays = new bool[3];

        int result = surface.ReadEnabledDisplays(enabledDisplays);

        Assert.AreEqual((Direct3D9Factory.SuccessHResult, 1), (result, Array.IndexOf(enabledDisplays, true)));
        Assert.AreSame(displaySet, manager.GetCurrentDisplaySet());
    }

    private static Direct3D9SoftwareIntermediateRenderTargetCreator CreateCreator(
        uint? associatedDisplayId,
        Direct3D9DisplaySet displaySet)
    {
        return new Direct3D9SoftwareIntermediateRenderTargetCreator(associatedDisplayId, CreateManager(displaySet));
    }

    private static Direct3D9DisplaySetManager CreateManager(Direct3D9DisplaySet displaySet)
    {
        Direct3D9DisplaySetManager manager = new(() => 0, () => 0, (_, _) => displaySet);
        manager.DangerousGetLatestDisplaySet();
        return manager;
    }

    private static Direct3D9DisplaySet CreateDisplaySet(params uint[] displayIds)
    {
        ImmutableArray<Direct3D9Display>.Builder displays = ImmutableArray.CreateBuilder<Direct3D9Display>(displayIds.Length);
        foreach (uint displayId in displayIds)
        {
            displays.Add(default(Direct3D9Display) with { DisplayIndex = displayId });
        }

        return new Direct3D9DisplaySet(
            new Direct3D9DisplaySetCharacteristics(0, 0, false, [], displays.MoveToImmutable()),
            0,
            0,
            () => 0,
            () => 0);
    }
}
