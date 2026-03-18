using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class SampleCollectionInfo
    {
        public long OrderID { get; set; }
        public int TotalCount { get; set; }
        public string? StoreName { get; set; }

        public int LIS_TESTID { get; set; }
        public string? TestName { get; set; }

        public int IsSampleCollected { get; set; }  

        public TestSampleCollectionInfo[] testSampleCollectionInfos { get; set; }
    }
}
