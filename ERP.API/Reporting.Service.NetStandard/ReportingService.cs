using System;
using System.Data;
using System.Configuration;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using Base.DataAccess.ADO.NetFramework;
using Reporting.Domain;

namespace Reporting.Service.NetStandard
{
    public class ReportingService
    {
        public byte[] GenerateAndReturnReportBase64()
        {
            ReportDocument report = new ReportDocument();

            try
            {
                DateTime debut = Convert.ToDateTime("2020/01/10");
                DateTime fin = Convert.ToDateTime("2020/12/11");

                DataTable dtMenus = new DataTable();
                dtMenus = loadMenus(debut, fin);

                GC.Collect();
                GC.WaitForPendingFinalizers();

                int nb = 0;
                nb = dtMenus.Rows.Count;

                if (nb > 0)
                {

                    report.Load("C:\\Restauges\\etats\\menu\\rpt_menu_resto.rpt");
                    //report.Load(Server.MapPath("~/menus/rpt_menu_resto.rpt"));
                    report.SetDataSource(dtMenus);
                    setReportParameters(report, debut, fin);
                    //dynamic ParameterFieldInfo = getViewerParameters(debut, fin);
                    SetReportLoginInfo(report);

                }

                // Set up database connections, parameters, and other report settings as needed

                // Generate the report and export it to a PDF file
                // string pdfFilePath = "temp_report.pdf"; // Provide a temporary file path
                string pdfFilePath = @"C:\Restauges\pdf\temp_report.pdf"; // Provide a temporary file path
                report.ExportToDisk(ExportFormatType.PortableDocFormat, pdfFilePath);

                // Read the PDF file as bytes
                byte[] pdfBytes = File.ReadAllBytes(pdfFilePath);

                //// Convert the PDF bytes to a base64 string
                //string base64Pdf = Convert.ToBase64String(pdfBytes);

                // Clean up the temporary PDF file (optional)
                File.Delete(pdfFilePath);

                return pdfBytes; // base64Pdf;
            }
            catch (Exception ex)
            {
                // Handle any exceptions that may occur during report generation
                Console.WriteLine("Error generating and returning the report: " + ex.Message);
                return null;
            }
        }

        public DataTable loadMenus(DateTime debut, DateTime fin)
        {
            var repository = new RepositoryBase<Member>("Members", "Id");

            return repository.ExecuteQueryAsDataTable("SELECT TOP 1 * FROM Students", "Students");
        }

        protected void setReportParameters(ReportDocument report, DateTime debut, DateTime fin)
        {
            ParameterFieldDefinitions crParameterFieldDefinitions;
            ParameterFieldDefinition crParameterFieldDefinition;
            ParameterValues crParameterValues = new ParameterValues();
            ParameterDiscreteValue crParameterDiscreteValue = new ParameterDiscreteValue();

            crParameterDiscreteValue.Value = debut;
            crParameterFieldDefinitions = report.DataDefinition.ParameterFields;
            crParameterFieldDefinition = crParameterFieldDefinitions["debut"];
            crParameterValues = crParameterFieldDefinition.CurrentValues;

            crParameterValues.Clear();
            crParameterValues.Add(crParameterDiscreteValue);
            crParameterFieldDefinition.ApplyCurrentValues(crParameterValues);

            crParameterDiscreteValue = new ParameterDiscreteValue();
            crParameterDiscreteValue = new ParameterDiscreteValue();
            crParameterDiscreteValue.Value = fin;
            crParameterFieldDefinitions = report.DataDefinition.ParameterFields;
            crParameterFieldDefinition = crParameterFieldDefinitions["fin"];
            crParameterValues = crParameterFieldDefinition.CurrentValues;


            crParameterValues.Clear();
            crParameterValues.Add(crParameterDiscreteValue);
            crParameterFieldDefinition.ApplyCurrentValues(crParameterValues);
        }

        public static void SetReportLoginInfo(ReportDocument report)
        {
            TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
            TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
            ConnectionInfo crConnectionInfo = new ConnectionInfo();
            Tables CrTables;

            crConnectionInfo.ServerName = ConfigurationManager.AppSettings["SERVER"];
            crConnectionInfo.DatabaseName = ConfigurationManager.AppSettings["DATABASE"];
            crConnectionInfo.UserID = ConfigurationManager.AppSettings["USERID"];
            crConnectionInfo.Password = ConfigurationManager.AppSettings["PASSWORD"];


            CrTables = report.Database.Tables;
            foreach (Table CrTable in CrTables)
            {
                crtableLogoninfo = CrTable.LogOnInfo;
                crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                CrTable.ApplyLogOnInfo(crtableLogoninfo);
            }
        }
    }
}
