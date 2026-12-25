using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

namespace JipperResourcePack.KeyViewerContents;

public class RawRain {
    public const float RainTickUnit = 3000000f; // 300ms to tick
    private static readonly ConcurrentBag<RawRain> Pool = [];
    public Key Key;
    public ulong StartTime;
    public float XSize;
    public bool IsGhost;
    public float FinalSizeY;
    public volatile bool FinishSize;
    public bool FinishSizeSetup;
    public bool SizeOver;

    private RawRain(Key key, ulong startTime, bool isGhost) => Init(key, startTime, isGhost);

    private void Init(Key key, ulong startTime, bool isGhost) {
        Key = key;
        StartTime = startTime;
        XSize = key.Color switch {
            1 => 50,
            3 => 30,
            _ => 40
        };
        IsGhost = isGhost;
    }

    private void Reset() {
        FinalSizeY = 0;
        FinishSize = FinishSizeSetup = SizeOver = false;
    }

    public void Finish(ulong time) {
        ulong elapsed = time > StartTime ? time - StartTime : 0;
        FinalSizeY = elapsed / RainTickUnit * KeyViewer.Settings.rainSpeed;
        FinishSize = true;
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddPool(RawRain rain) => Pool.Add(rain);

    public static RawRain GetOrNewRawRain(Key key, ulong startTime, bool isGhost) {
        if(!Pool.TryTake(out RawRain rain)) return new RawRain(key, startTime, isGhost);
        rain.Init(key, startTime, isGhost);
        rain.Reset();
        return rain;
    }
}