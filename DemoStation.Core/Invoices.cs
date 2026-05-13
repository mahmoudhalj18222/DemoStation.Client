using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace DemoStation.Core
{
    public class Invoices
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int number_invoice { get; set; } = 0;

        [Required]
        [MaxLength(50)]
        public string UniqueCode { get; set; } = string.Empty;
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        public string number_counter { get; set; } = string.Empty;
        public decimal amount_fule {  get; set; }
        [Required]
        public int PriceFuelID { get; set; } 
        public String CustomerName { get; set; } = string.Empty;

        [Required]
        public int StationId { get; set; }  // FK to GasStation

        [Required]
        public string Status { get; set; } = "Pending";
        
        [Column(TypeName = "decimal(10,3)")]
        public decimal? FuelLiters { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        

        [ForeignKey(nameof(StationId))]
        public virtual GasStations? Station { get; set; }

        [ForeignKey(nameof(PriceFuelID))]
        public virtual PriceFule? PriceFuel { get; set; }

    }
}
