using DMS.CORE.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DMS.CORE.Entities.PO
{
    [Table("T_PO_HHK")]
    public class TblPoHhk : BaseEntity
    {
        [Key]
        [Column("CODE")]
        public string Code { get; set; }

        [Column("CUSTOMER_CODE")]
        public string? CustomerCode { get; set; }

        [Column("CUSTOMER_NAME")]
        public string? CustomerName { get; set; }

        [Column("ORDER_DATE")]
        public DateTime? OrderDate { get; set; }

        [Column("DELIVERY_DATE")]
        public DateTime? DeliveryDate { get; set; }

        [Column("RECEIPT_DATE")]
        public DateTime? ReceiptDate { get; set; }

        [Column("TRANSPORT_TYPE")]
        public string? TransportType { get; set; }

        [Column("VEHICLE_CODE")]
        public string? VehicleCode { get; set; }

        [Column("VEHICLE_INFO")]
        public string? VehicleInfo { get; set; }

        [Column("VEHICLE_UNIT")]
        public string? VehicleUnit { get; set; }

        [Column("STORAGE_CODE")]
        public string? StorageCode { get; set; }

        [Column("STORAGE_NAME")]
        public string? StorageName { get; set; }

        [Column("REPRESENTATIVE")]
        public string? Representative { get; set; }

        [Column("EMAIL")]
        public string? Email { get; set; }

        [Column("PHONE")]
        public string? Phone { get; set; }

        [Column("NOTE")]
        public string? Note { get; set; }

        [Column("STATUS")]
        public string? Status { get; set; }


    }
}
