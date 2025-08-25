using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Bashkent_Api.Models
{
    public class ResponseModel
    {        

        public int Success { get; set; }

        public int Error { get; set; }

        public List<Items> ErrorList { get; set; }

        public class Items
        {
            public string item_code { get; set; }
            public string Error_result { get; set; }            
        }
    }
}