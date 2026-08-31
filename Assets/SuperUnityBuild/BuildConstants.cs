using System;

// This file is auto-generated. Do not modify or move this file.

namespace SuperUnityBuild.Generated
{
    public enum ReleaseType
    {
        None,
        Release,
    }

    public enum Platform
    {
        None,
        Linux,
        macOS,
        PC,
        Android,
        WebGL,
    }

    public enum ScriptingBackend
    {
        None,
        Mono,
        IL2CPP,
    }

    public enum Architecture
    {
        None,
        Linux_x64,
        macOS,
        Windows_x64,
        Android,
        WebGL,
    }

    public enum Distribution
    {
        None,
    }

    public static class BuildConstants
    {
        public static readonly DateTime buildDate = new DateTime(639002035337350213);
        public const string version = "0.1";
        public const ReleaseType releaseType = ReleaseType.Release;
        public const Platform platform = Platform.Android;
        public const ScriptingBackend scriptingBackend = ScriptingBackend.IL2CPP;
        public const Architecture architecture = Architecture.Android;
        public const Distribution distribution = Distribution.None;
    }
}

