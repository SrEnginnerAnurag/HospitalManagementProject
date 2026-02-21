using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalAllModel
{
    public class AdminModel
    {
        [Key]
        public int A_id { get; set; }
        public string HospitalLicense { get; set; }
        public string HospitalName { get; set; }
        public string Owner { get; set; }

        public string AuthUserId { get; set; }
        [ForeignKey("AuthUserId")]
        public AuthUserModel authuserModel { get; set; }
    }
}
