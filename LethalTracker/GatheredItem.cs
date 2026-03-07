using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LethalTracker
{
    public class GatheredItem
    {
        public int Id { get; set; } = 0;
        public string ItemName { get; set; } = "";
        public int ItemValue { get; set; } = 0;
        public int ScrapWorth { get; set; } = 0;
        public DateTime CollectedAt { get; set; }
    }
}
