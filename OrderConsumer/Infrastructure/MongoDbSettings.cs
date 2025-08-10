
using System.Threading.Tasks;

namespace Infrastructure
{
    public class MongoDbSettings
    {
        public string ConnectionString { get; set; }
        public string DatabaseName { get; set; }
        public int Port { get; set; }
    }
}
