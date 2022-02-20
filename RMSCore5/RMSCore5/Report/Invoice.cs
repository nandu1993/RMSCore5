using System;
using System.Data;
using DevExpress.XtraReports.UI;
using RMSCore5.Helper;

namespace RMSCore5.Report
{
    public partial class Invoice
    {
        public Invoice(XtraReport report)
        {
            InitializeComponent();
            //report.PaperKind = System.Drawing.Printing.PaperKind.A6;
        }
    }
}
