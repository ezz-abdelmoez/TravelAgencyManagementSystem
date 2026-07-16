using System;
using System.Windows;
using System.Windows.Controls.DataVisualization.Charting;
using Microsoft.Reporting.WinForms;
using Travel_Company.classses;
using DisplayMode = Microsoft.Reporting.WinForms.DisplayMode;


namespace Travel_Company
{
    /// <summary>
    /// Interaction logic for TestWindow.xaml
    /// </summary>
    public partial class TestWindow : Window
    {
        public TestWindow()
        {
            InitializeComponent();

           
        }

        private void loadArrivalReport()
        {
            //reportViewer.Reset();
            ReportDataSource bookDs = new ReportDataSource(
                "Booking", 
                CommonMethods.getBookings());
            ReportDataSource fileDs = new ReportDataSource(
                "Files", 
                CommonMethods.getFiles());
            ReportDataSource progDs = new ReportDataSource(
                "Programes", 
                CommonMethods.getPrograms());
            
            ReportDataSource roomDs = new ReportDataSource(
                "RoomList", 
                CommonMethods.getRoomlist());
            ReportDataSource avDs = new ReportDataSource(
                "Aviation", 
                CommonMethods.getAviations());
            ReportDataSource transportDs = new ReportDataSource(
                "Transport", 
                CommonMethods.getTransports());
            ReportDataSource serviceDs = new ReportDataSource(
                "Service", 
                CommonMethods.getServices());
            ReportDataSource hotelDs = new ReportDataSource(
                "Hotel", 
                CommonMethods.getHotelCruise());

            // paramters
            // ReportParameter forDate =
            //     new ReportParameter("forDate", DateTime.Now.ToString());

            // reportViewer.LocalReport.ReportPath = "E:\\desktop_apps\\Travel_Company\\reports\\rdlc_reports\\ArrivalReport.rdlc";
            reportViewer.LocalReport.ReportEmbeddedResource = "Travel_Company.reports.rdlc_reports.ArrivalReport.rdlc";
            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(bookDs);
            reportViewer.LocalReport.DataSources.Add(fileDs);
            reportViewer.LocalReport.DataSources.Add(progDs);
            reportViewer.LocalReport.DataSources.Add(roomDs);
            reportViewer.LocalReport.DataSources.Add(avDs);
            reportViewer.LocalReport.DataSources.Add(transportDs);
            reportViewer.LocalReport.DataSources.Add(serviceDs);
            reportViewer.LocalReport.DataSources.Add(hotelDs);
            // reportViewer.LocalReport.SetParameters(new ReportParameter[] {forDate});
            reportViewer.RefreshReport();
            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            // reportViewer.ZoomMode=ZoomMode.PageWidth;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            loadArrivalReport();
        }

        private void exampleRdlcReport()
        {
            //reportViewer.Reset();
            
            ReportDataSource ds = new ReportDataSource(
                "DataSet1", 
                CommonMethods.getAviations());
            // reportViewer.LocalReport.ReportPath = "E:\\desktop_apps\\Travel_Company\\Report1.rdlc";
            reportViewer.LocalReport.ReportEmbeddedResource = "Travel_Company.Report1.rdlc";
            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(ds);
            reportViewer.RefreshReport();
            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
        }
    }
}
