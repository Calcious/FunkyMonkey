namespace FunkyMonkey
{
    /// <summary>Lets one large hit effect through and asks for small ones until it has faded.</summary>
    public class ImpactCap
    {
        private readonly float seconds;
        private float last = float.NegativeInfinity;

        public ImpactCap(float seconds) { this.seconds = seconds; }

        /// <param name="always">For the last, heavy blow, which is never small.</param>
        public bool Allow(float now, bool always = false)
        {
            if (!always && now - last < seconds && now >= last) return false;
            last = now;
            return true;
        }
    }
}
