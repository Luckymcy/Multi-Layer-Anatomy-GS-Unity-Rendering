using GaussianSplatting.Editor;
using NUnit.Framework;
using Unity.Collections;
using UnityEngine;

public class LayerGroupingTests
{
    [Test]
    public void GroupsInterleavedLayersAndPreservesCompleteVertices()
    {
        using var splats = new NativeArray<GaussianSplatAssetCreator.InputSplatData>(6, Allocator.TempJob);
        int[] ids = { 4, 0, 7, 4, 0, 4 };
        var writableSplats = splats;
        for (int i = 0; i < ids.Length; i++)
            writableSplats[i] = new GaussianSplatAssetCreator.InputSplatData
            {
                layer = ids[i], pos = new Vector3(i, i + 1, i + 2),
                dc0 = Vector3.one * (i + 10), shF = Vector3.one * (i + 20),
                opacity = i + 30, scale = Vector3.one * (i + 40),
                rot = new Quaternion(i, i + 1, i + 2, i + 3),
                hu = i + 50, huMacro = i + 60, huDetail = i + 70
            };
        var original = splats.ToArray();
        var layers = GaussianSplatAssetCreator.GroupSplatsByLayer(splats);
        Assert.AreEqual(3, layers.Length);
        Assert.AreEqual(0, layers[0].x); Assert.AreEqual(2, layers[0].y);
        Assert.AreEqual(4, layers[1].x); Assert.AreEqual(3, layers[1].y);
        Assert.AreEqual(7, layers[2].x); Assert.AreEqual(1, layers[2].y);
        int[] expected = { 1, 4, 0, 3, 5, 2 };
        for (int i = 0; i < expected.Length; i++)
            Assert.AreEqual(original[expected[i]], splats[i]);
        GaussianSplatAssetCreator.GroupSplatsByLayer(splats);
        for (int i = 0; i < expected.Length; i++)
            Assert.AreEqual(original[expected[i]], splats[i]);
    }

    [Test]
    public void EmptyInputProducesNoLayers()
    {
        using var splats = new NativeArray<GaussianSplatAssetCreator.InputSplatData>(0, Allocator.TempJob);
        Assert.IsEmpty(GaussianSplatAssetCreator.GroupSplatsByLayer(splats));
    }
}
