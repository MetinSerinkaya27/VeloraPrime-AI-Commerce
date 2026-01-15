using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace Ecommerce.API.Models
{
    public class LogEntity
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string Level { get; set; }
        public string Message { get; set; }
        public string UserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string IpAddress { get; set; }
    }
}