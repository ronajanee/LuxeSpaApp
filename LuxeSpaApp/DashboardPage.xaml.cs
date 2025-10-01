using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Maui;
using Microsoft.Maui.Controls;

namespace LuxeSpaApp
{
    public class PieChartModel
    {
        public string Category { get; set; }
        public double Value { get; set; }
    }

    public class LineChartModel
    {
        public string Day { get; set; }
        public double Revenue { get; set; }
    }

    public partial class DashboardPage : ContentPage
    {
        public ObservableCollection<PieChartModel> PieData { get; set; } = new();
        public ObservableCollection<LineChartModel> LineData { get; set; } = new();

        // LiveCharts properties
        public ISeries[] PieSeries { get; set; }
        public ISeries[] LineSeries { get; set; }
        public Axis[] LineXAxes { get; set; }
        public Axis[] LineYAxes { get; set; }

        public DashboardPage()
        {
            InitializeComponent();
            BindingContext = this;
            try
            {
                LoadChartData();
                SetupLiveCharts();
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await DisplayAlert("Dashboard Error", ex.Message, "OK");
                });
            }
        }

        private void LoadChartData()
        {
            PieData.Clear();
            PieData.Add(new PieChartModel { Category = "Massage", Value = 40 });
            PieData.Add(new PieChartModel { Category = "Facial", Value = 25 });
            PieData.Add(new PieChartModel { Category = "Hair Spa", Value = 20 });
            PieData.Add(new PieChartModel { Category = "Others", Value = 15 });

            LineData.Clear();
            LineData.Add(new LineChartModel { Day = "Mon", Revenue = 200 });
            LineData.Add(new LineChartModel { Day = "Tue", Revenue = 400 });
            LineData.Add(new LineChartModel { Day = "Wed", Revenue = 300 });
            LineData.Add(new LineChartModel { Day = "Thu", Revenue = 500 });
            LineData.Add(new LineChartModel { Day = "Fri", Revenue = 250 });
        }

        private void SetupLiveCharts()
        {
            PieSeries = new ISeries[]
            {
                new PieSeries<double> { Values = new double[] { 40 }, Name = "Massage" },
                new PieSeries<double> { Values = new double[] { 25 }, Name = "Facial" },
                new PieSeries<double> { Values = new double[] { 20 }, Name = "Hair Spa" },
                new PieSeries<double> { Values = new double[] { 15 }, Name = "Others" }
            };

            LineSeries = new ISeries[]
            {
                new LineSeries<double>
                {
                    Values = new double[] { 200, 400, 300, 500, 250 },
                    Name = "Revenue",
                    Fill = null
                }
            };

            LineXAxes = new Axis[]
            {
                new Axis
                {
                    Labels = new[] { "Mon", "Tue", "Wed", "Thu", "Fri" },
                    Name = "Day"
                }
            };
            LineYAxes = new Axis[]
            {
                new Axis { Name = "Revenue" }
            };
        }
    }
}
