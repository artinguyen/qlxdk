using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace QLXDK.Models.Entities
{
    public class PortOfLoading
    {
        [Key]
        public int ID { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập tên cảng lấy")]
        public string Name { get; set; }
        public string Address { get; set; }
    }
}