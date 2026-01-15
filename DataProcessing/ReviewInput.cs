using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataProcessing
{
    public class ReviewInput
    {
        [LoadColumn(0)]
        public string Review { get; set; }

        [LoadColumn(1)]
        public bool Label { get; set; }
    }
}
