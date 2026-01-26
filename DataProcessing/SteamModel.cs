using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataProcessing
{
    public class SteamModel
    {
        // app_id,app_name,review_text,review_score,review_votes
        public int app_id { get; set; }
        public string app_name { get; set; }
        public string review_text { get; set; }
        public int review_score { get; set; }
        public int review_votes { get; set; }
    }
}
