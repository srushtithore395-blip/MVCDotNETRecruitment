using Bug_Fix_Assignment.Dal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Bug_Fix_Assignment.Bal
{
    public class MarksNOSBAL
    {
        MarksNOSDAL dal = new MarksNOSDAL();

        public List<Models.MarksNOSModel> GetMarksNOS()
        {
            return dal.GetAll();
        }
    }
}