namespace MISReports_Api.Models
{
    /// <summary>Check List (Error) → "Error in GLVOCHTT_INTRHMT" row.</summary>
    public class ErrorGlvochttIntrhmtModel
    {
        public string DeptId { get; set; }
        public string TrxDt { get; set; }      // yyyy-MM-dd
        public string DocPf { get; set; }
        public string DocNo { get; set; }
        public string InvStatus { get; set; }  // intrhmt.status
        public string GlStatus { get; set; }   // glvochtt.status
    }
}
