using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Bashkent_Api.Models
{
    public class SalesInvoicesModel
    {
        public DateTime Date { get; set; }

        public string AUXIL_CODE { get; set; }
        
        public int SOURCE_WH { get; set; }

        /*public int SOURCE_COST_GRP { get; set; }*/

        public Transaction Transactions { get; set; }

        public class Transaction
        {
            public List<Item> Items { get; set; } = new List<Item>();
        }
    }

    public class Item
    {
        public string MASTER_CODE { get; set; }
        /*public int SOURCEINDEX { get; set; }
        public int SOURCECOSTGRP { get; set; }  */      

        public double QUANTITY { get; set; }
        public double PRICE { get; set; }
        /*public string UNIT_CODE { get; set; }*/
    }
}