namespace FunkyMonkey
{
    /// <summary>What there is to hear about the off-hand beyond single events: when a charge came back, and which hit already has its sound. Engine-free.</summary>
    public sealed class HandEars
    {
        private bool fighting, returned;
        private int charges = -1;       // -1: not known yet
        private string burstId;
        private int burstFrame = -1;

        /// <summary>A fight begins or ends. The refill that comes with it is not something he earned.</summary>
        public void Fight(bool on)
        {
            if (on == fighting) return;
            fighting = on;
            Forget();
        }

        /// <summary>Another scene, perhaps another off-hand.</summary>
        public void Forget()
        {
            charges = -1;
            returned = false;
        }

        public void Charges(int left)
        {
            if (fighting && charges >= 0 && left > charges) returned = true;
            charges = left;
        }

        /// <summary>The record in his hand has a sound of its own; it comes right after the charge.</summary>
        public void Caught() => returned = false;

        /// <summary>True once for every charge that came back. Ask at the end of the frame's events.</summary>
        public bool TakeReturned()
        {
            bool heard = returned;
            returned = false;
            return heard;
        }

        public void Burst(string handId, int frame)
        {
            burstId = handId;
            burstFrame = frame;
        }

        /// <summary>The second blow of the pick is its burst; the hit that follows at once stays silent.</summary>
        public bool HitIsBurst(string handId, int frame) => handId == OffHands.GuitarPick && burstId == handId && burstFrame == frame;
    }
}
