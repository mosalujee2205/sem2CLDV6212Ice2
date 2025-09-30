using Azure.Data.Tables;
using MVC_ICE2.Models;

namespace MVC_ICE2.Services
{
    public class TableStorageService
    {
        public readonly TableClient _BirderTableClient;
        public TableStorageService(string connectionString)
        {
            _BirderTableClient = new TableClient(connectionString, "Birders");
        }

        public async Task<List<Birder>> GetAllBirdersAsync()
        {
            var birders = new List<Birder>();
            await foreach (var birder in _BirderTableClient.QueryAsync<Birder>())
            {
                birders.Add(birder);
            }
            return birders;
        }

        public async Task AddBirderAsync(Birder birder)
        {
            if (string.IsNullOrEmpty(birder.PartitionKey) || string.IsNullOrEmpty(birder.RowKey))
            {
                throw new ArgumentException("PartitionKey and RowKey must be set.");
            }

            try
            {
                await _BirderTableClient.AddEntityAsync(birder);
            }
            catch (Azure.RequestFailedException ex) when (ex.Status == 409)
            {
                throw new InvalidOperationException("A birder with the same PartitionKey and RowKey already exists.", ex);
            }
        }
        public async Task DeleteBirderAsync (string partitionKey, string rowKey)
        {
            await _BirderTableClient.DeleteEntityAsync(partitionKey, rowKey);
        }
    }
}
