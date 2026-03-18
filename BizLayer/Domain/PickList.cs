using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PickList
    {
        public string LIS_PICKLIST_NAME { get; set;}
        public PickListTestMappings[] pickListTestMappings { get; set;}
        public string LIS_PICKLIST_CONTENT { get; set;}
        public bool IsActive { get; set;}
        public long LIS_PICKLIST_TESTID { get; set;}
        public string  TestAliasNames { get; set;}
        public string  TestName { get; set;}
        public long LIS_PICKLIST_ID { get; set;}
        public string LIS_RESULT_PARAGRAPH { get; set; }
        public int TypeSeqID { get; set; }
    }
}
