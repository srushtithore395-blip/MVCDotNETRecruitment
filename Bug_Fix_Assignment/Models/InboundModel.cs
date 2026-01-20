using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Bug_Fix_Assignment.Models
{
    public class InboundModel
    {
     
            public int InboundId { get; set; }
        
            [Display(Name = "Port Call ID")]
            public string PortCallId { get; set; }

            [Display(Name = "Vessel Name")]
            public string VesselName { get; set; }

            [Display(Name = "Port of Discharge")]
            public string PortOfDischarge { get; set; }

            [Display(Name = "ETA")]
            [DataType(DataType.DateTime)]
            public DateTime ETA { get; set; }

            [Display(Name = "Reference No")]
            public string RefNo { get; set; }

            [Display(Name = "RCN No")]
            public string RcnNo { get; set; }

            [Display(Name = "Load Port")]
            public string LoadPort { get; set; }

            // ---------- Other Information ----------

            [Display(Name = "Voyage No")]
            public string VoyageNo { get; set; }

            [Display(Name = "Last Port of Call")]
            public string LastPortOfCall { get; set; }

            [Display(Name = "Master Name")]
            public string MasterName { get; set; }

            [Display(Name = "Contact Number")]
            public string ContactNumber { get; set; }

            [Display(Name = "Email")]
            [EmailAddress]
            public string Email { get; set; }

            [Display(Name = "Checker Details")]
            public string CheckerDetails { get; set; }

            [Display(Name = "Owner Details")]
            public string OwnerDetails { get; set; }

            [Display(Name = "Receiver Details")]
            public string ReceiverDetails { get; set; }

            [Display(Name = "Surveyor Details")]
            public string SurveyorDetails { get; set; }

            [Display(Name = "Shipping Details")]
            public string ShippingDetails { get; set; }

            [Display(Name = "Lightering Operations")]
            public string LighteringOperations { get; set; }

            [Display(Name = "Stevedore Operations")]
            public string StevedoreOperations { get; set; }
        
    }


}