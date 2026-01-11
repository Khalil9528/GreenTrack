using System.Diagnostics;

namespace GreenTrack.Telemetry
{
    public static class Tracing
    {
        public static readonly ActivitySource ActivitySource =
            new("GreenTrack");
    }
}

