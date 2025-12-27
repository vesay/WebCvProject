using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Skill_CodeFirstProject.Models
{
    public class YETENEK2
    {
        [Key]
        public int ID { get; set; }
        public string Acıklama { get; set; }
    }
}