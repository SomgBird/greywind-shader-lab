using System;
using System.Collections.Generic;
using UnityEngine;

namespace Greywind
{
    public sealed class ExperimentClock
    {
        public const int Hertz = 60;
        public const int Seed = 1701;
        public int Tick { get; private set; }
        public double Seconds => Tick / (double)Hertz;
        public bool Paused { get; set; }
        public void Step() => Tick++;
        public void Reset() { Tick = 0; Paused = false; }
    }

    public enum Contact { None, Takeoff, Landing }

    [Serializable]
    public struct TrackFrame
    {
        public int tick;
        public Vector3 hero, eye;
        public Quaternion facing, rotation;
        public float fov;
        public Vector2 viewport;
        public Contact contact;
    }

    [Serializable]
    public sealed class CameraTrack
    {
        public int seed = ExperimentClock.Seed, hz = ExperimentClock.Hertz;
        public List<TrackFrame> frames = new();
    }
}
