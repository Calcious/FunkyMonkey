using System;

namespace FunkyMonkey
{
    /// <summary>One Star Spin on the parade.</summary>
    [Serializable]
    public struct ParadeSpin
    {
        /// <summary>Where Funky is when she sets off, and where she stands then.</summary>
        public float at, from;
        /// <summary>High goes over his head as long as he stays on the ground.</summary>
        public bool high;
    }
}
