using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace APIjan21.Models

{
    public class manager
    {
        [Key]
        public int mid { get; set; }
        public string mname { get; set; }

        public string memail { get; set; }
        public string mpass { get; set; }
    }
}