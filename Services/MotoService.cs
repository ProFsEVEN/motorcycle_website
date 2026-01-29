using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using web2site.Models;

namespace web2site.Services
{
    public class MotoService
    {
        private readonly IMongoCollection<Motorcycle> _motorcycles;

        public MotoService(IConfiguration config)
        {
            var client = new MongoClient(config.GetValue<string>("MongoDbSettings:ConnectionString"));
            var database = client.GetDatabase(config.GetValue<string>("MongoDbSettings:DatabaseName"));
            _motorcycles = database.GetCollection<Motorcycle>(config.GetValue<string>("MongoDbSettings:CollectionName"));

            // Veritabanı boşsa başlangıç verilerini ekle
            if (!_motorcycles.Find(_ => true).Any())
            {
                SeedData();
            }
        }

        // Tüm motorları veya markaya göre filtreli getir
        public List<Motorcycle> GetAll(string? brand = null)
        {
            if (string.IsNullOrEmpty(brand))
                return _motorcycles.Find(_ => true).ToList();
            
            return _motorcycles.Find(m => m.Brand == brand).ToList();
        }

        // ID'ye göre tek motor getir
        public Motorcycle? GetById(string id) => _motorcycles.Find(m => m.Id == id).FirstOrDefault();

        // Yeni motor ekle
        public void Create(Motorcycle moto) => _motorcycles.InsertOne(moto);

        // Motor sil
        public void Remove(string id) => _motorcycles.DeleteOne(m => m.Id == id);

        // Motor güncelle (Edit işlemi için)
        public void Update(string id, Motorcycle updatedMoto)
        {
            updatedMoto.Id = id;
            _motorcycles.ReplaceOne(m => m.Id == id, updatedMoto);
        }

        // Markaları alfabetik getir
        public List<string> GetBrands() => _motorcycles.AsQueryable().Select(m => m.Brand).Distinct().ToList().OrderBy(x => x).ToList();

        // --- BAŞLANGIÇ VERİLERİ (DETAYLI) ---
        private void SeedData()
{
    var initialData = new List<Motorcycle>
    {
        new Motorcycle { 
            Brand="Yamaha", Model="MT-07", Price=380000, 
            Description="CP2 bloğunun torklu yapısı ve hafifliği.", 
            ImageUrl="https://images.unsplash.com/photo-1568772585407-9361f9bf3a87?auto=format&fit=crop&w=800&q=80", 
            IsFeatured=true, Year=2024, EngineCC=689, HorsePower=73, Weight=184, Category="Naked",
            PurchaseUrl="https://www.yamaha-motor.eu/tr/tr/motorcycles/hyper-naked/mt-07-2024/" // Gerçek Link
        },
        new Motorcycle { 
            Brand="Honda", Model="CBR 650R", Price=450000, 
            Description="4 silindirli motor sesi ve konfor.", 
            ImageUrl="https://images.unsplash.com/photo-1558981403-c5f9899a28bc?auto=format&fit=crop&w=800&q=80", 
            IsFeatured=true, Year=2023, EngineCC=649, HorsePower=95, Weight=208, Category="Racing",
            PurchaseUrl="https://www.honda.com.tr/motosiklet/modeller/supersport/cbr650r" // Gerçek Link
        }
    };
    _motorcycles.InsertMany(initialData);
}
    }
}