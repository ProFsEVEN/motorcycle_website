using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace web2site.Models
{
    public class Motorcycle
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string Brand { get; set; } = null!;
        public string Model { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = null!;
        public bool IsFeatured { get; set; }



        public int Year { get; set; }
        public int EngineCC { get; set; }
        public int HorsePower { get; set; }
        public int Weight { get; set; }
        public string Category { get; set; } = "Naked";

        public string PurchaseUrl { get; set; } = "https://www.google.com"; 
    }
}