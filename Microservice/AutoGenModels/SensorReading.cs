using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Microservice.EntityModels.AutoGen;

[Table("SensorReading")]
public partial class SensorReading
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("sensorId")]
    public int SensorId { get; set; }

    [Column("timestamp", TypeName = "DATETIME")]
    public DateTime Timestamp { get; set; }

    [Column("value")]
    public double Value { get; set; }

    [ForeignKey("SensorId")]
    [InverseProperty("SensorReadings")]
    public virtual Sensor Sensor { get; set; } = null!;
}
