using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Microservice.EntityModels 
{
    [Table("Sensor")] 
    public class Sensor

    {
        
        [Key] 
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] 
        public int Id { get; set; } 

        [Required] 
        [MaxLength(255)] 
        public string Name { get; set; }
    }
}
