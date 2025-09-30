using Azure;
using Azure.Data.Tables;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Tracing;

namespace MVC_ICE2.Models
{
    public class Birder : ITableEntity
    {
        [Key]
        public int Birder_Id { get; set; }
        public string? Birder_Name { get; set; }
        public string? email { get; set; }
        public string? password { get; set; }

        //ITable implementation

        public string PartitionKey { get; set; }
        public string RowKey { get; set; }
        public ETag ETag { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
    }
}
