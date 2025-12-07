using System;

namespace VIP
{
    [Serializable]
    public class VIPData
    {
        public int VIPHours;

        public VIPData(int vipHours = 0)
        {
            VIPHours = vipHours;
        }
    }
}