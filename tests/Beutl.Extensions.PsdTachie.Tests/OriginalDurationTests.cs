using Beutl.Engine;
using Beutl.Extensions.PsdTachie.Graphics;
using Beutl.Media.Source;
using Beutl.ProjectSystem;

namespace Beutl.Extensions.PsdTachie.Tests;

// The timeline's "オリジナルの長さに変更" and the clamp-to-original-length setting ask each of the element's objects for
// these values.
public class OriginalDurationTests
{
    private static bool TryGetElementDuration(Element element, out MediaTime duration)
    {
        foreach (EngineObject obj in element.Objects)
        {
            if (obj is IOriginalDurationProvider provider && provider.HasOriginalDuration()
                && provider.TryGetOriginalDuration(out duration, TestWaveDecoder.Registry))
                return true;
        }

        duration = default;
        return false;
    }

    private static SoundSource WriteSilence(double seconds)
    {
        string path = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"voice-{Guid.NewGuid():N}.wav");
        TestWaveDecoder.Write(path, 44100, Enumerable.Repeat(0f, (int)(44100 * seconds)));
        var source = new SoundSource();
        source.ReadFrom(new Uri(path));
        return source;
    }

    [Test]
    public void FollowsTheLipSyncAudioAndItsOffset()
    {
        var drawable = new PsdTachieDrawable();
        drawable.LipSyncAudio.Value = WriteSilence(2);
        drawable.LipSyncOffset.Value = MediaTime.FromSeconds(0.5);
        var element = new Element { Length = { Value = MediaTime.FromSeconds(10) } };
        element.AddObject(drawable);

        Assert.That(TryGetElementDuration(element, out MediaTime duration), Is.True);
        Assert.That(duration, Is.EqualTo(MediaTime.FromSeconds(2.5)));
    }

    [Test]
    public void HasNoOriginalDurationWithoutAudio()
    {
        var drawable = new PsdTachieDrawable();

        Assert.That(drawable.HasOriginalDuration(), Is.False);
        Assert.That(drawable.TryGetOriginalDuration(out _, TestWaveDecoder.Registry), Is.False);
    }

    [Test]
    public void ReportsNoDurationWithoutDecoders()
    {
        var drawable = new PsdTachieDrawable();
        drawable.LipSyncAudio.Value = WriteSilence(2);

        // Beutl's sound source refuses to open a file without a decoder registry; the query must not throw.
        Assert.That(drawable.TryGetOriginalDuration(out MediaTime duration), Is.False);
        Assert.That(duration, Is.EqualTo(MediaTime.Zero));
    }
}
