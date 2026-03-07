using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LethalTracker.Patches;


namespace LethalTracker
{
    public class ItemTracker
    {
        public static List<GatheredItem> PlayerGatheredItems = new List<GatheredItem>();
    }
    public class ShipTracker
    {
        public static List<GatheredItem> ShipGatheredItems = new List<GatheredItem>();
    }
}
