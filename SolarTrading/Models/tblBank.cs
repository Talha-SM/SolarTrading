using SolarTrading.Helpers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarTrading.Models
{
    [Table("Bank")]
    public class tblBank
    {
        [Key]
        public int BankId { get; set; }
        public string BankCode { get; set; } = string.Empty;
        public string BankName { get; set; }
        public string BankType{ get; set; }
        public EStatus1 IsActive { get; set; } = EStatus1.Active;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? UpdatedBy { get; set; }

    }
}
