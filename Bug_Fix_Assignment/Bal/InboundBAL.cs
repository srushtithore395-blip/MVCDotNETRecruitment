using Bug_Fix_Assignment.Dal;
using Bug_Fix_Assignment.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Bug_Fix_Assignment.Bal
{
    public class InboundBAL
    {
       
            InboundDAL dal = new InboundDAL();


        public List<InboundModel> GetInboundList()
        {
            return dal.GetAll();
        }

        public InboundModel GetInboundById(int id)
            {
                return dal.GetById(id);
            }

            public bool UpdateInbound(InboundModel model)
            {
                return dal.Update(model);
            }
        
    }

}
