using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataProcessing
{
    public class SteamInput
    {
        [LoadColumn(0)]
        public int app_id { get; set; }
        [LoadColumn(1)]
        public string app_name { get; set; }
        [LoadColumn(2)]
        public string review_text { get; set; }
        [LoadColumn(3)]
        public bool review_score { get; set; }
        [LoadColumn(4)]
        [ColumnName("Label")]
        public bool review_votes { get; set; }
    }
}

//[LoadColumn(0)]
//public string Review { get; set; }

//[LoadColumn(1)]
//public bool Label { get; set; }