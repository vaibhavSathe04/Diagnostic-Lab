
using Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("TestStandardValueTbl")]
    public  class TestStandardValue
    {
        [Key]
        public Int64 TestStandardValueID {  get; set; }
        public ValueTypeEnum  ValueType { get; set; }
        public decimal FirstValue {  get; set; }
        public decimal LastValue {  get; set; }
        [ForeignKey("Test")]
        public Int64 TestID {  get; set; }
        public virtual Test Test {  get; set; }
        
    }
}
