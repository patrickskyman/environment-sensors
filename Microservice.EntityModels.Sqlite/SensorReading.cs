using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Microservice.EntityModels 
{
    [Table("SensorReading")] 
    public class SensorReading
    {
        [Key] 
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int SensorId { get; set; }

        [Required] 
        public DateTime Timestamp { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")] // Adjust precision as needed
        public decimal Value { get; set; }
    }
}
