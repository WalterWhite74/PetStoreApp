using System;
using System.Collections.Generic;
using System.Text;

namespace PetStoreApp.Models
{
    public class Animal
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Species { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}