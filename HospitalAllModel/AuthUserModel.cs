using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace HospitalAllModel
{
    [Table("AspNetUsers")]
    public class AuthUserModel:IdentityUser
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string AdharNo { get; set; }
        public string PhoneNumber { get; set; }
    }
}