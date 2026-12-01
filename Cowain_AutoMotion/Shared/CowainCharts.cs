using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using Charting = System.Windows.Forms.DataVisualization.Charting;

namespace Cowain_AutoMotion.Shared
{
    /// <summary>
    /// Lightweight adapter used by the migrated screens. It keeps the old
    /// Series/SeriesPoint mutation style while rendering with the built-in
    /// System.Windows.Forms.DataVisualization chart.
    /// </summary>
    public class SeriesPoint
    {
        private readonly Charting.DataPoint dataPoint;
        private object argument;
        private readonly object[] rawValues;

        public SeriesPoint(object argument, object[] values)
        {
            this.argument = argument;
            this.rawValues = values ?? new object[0];
            this.Values = new PointValues(null, this.rawValues);
        }

        public System.Drawing.Color Color
        {
            get
            {
                return dataPoint != null ? dataPoint.Color : System.Drawing.Color.Empty;
            }
            set
            {
                if (dataPoint != null)
                {
                    dataPoint.Color = value;
                }
                else
                {
                    this.pointColor = value;
                }
            }
        }

        internal System.Drawing.Color pointColor = System.Drawing.Color.Empty;

        public string ColorSerializable
        {
            set
            {
                try
                {
                    Color = System.Drawing.ColorTranslator.FromHtml(value);
                }
                catch
                {
                    Color = System.Drawing.Color.Empty;
                }
            }
        }

        internal SeriesPoint(Charting.DataPoint point)
        {
            this.dataPoint = point;
            this.Values = new PointValues(point, null);
        }

        public object Argument
        {
            get { return dataPoint != null ? (object)dataPoint.AxisLabel : argument; }
            set
            {
                if (dataPoint != null)
                {
                    dataPoint.AxisLabel = Convert.ToString(value);
                }
                else
                {
                    argument = value;
                }
            }
        }

        public PointValues Values { get; private set; }
    }

    public class PointValues
    {
        private readonly Charting.DataPoint dataPoint;
        private readonly object[] values;

        internal PointValues(Charting.DataPoint point, object[] rawValues)
        {
            dataPoint = point;
            values = rawValues;
        }

        public object this[int index]
        {
            get
            {
                return dataPoint != null ? (object)dataPoint.YValues[index] : values[index];
            }
            set
            {
                if (dataPoint != null)
                {
                    dataPoint.YValues[index] = Convert.ToDouble(value);
                }
                else
                {
                    values[index] = value;
                }
            }
        }

        public int Length
        {
            get { return dataPoint != null ? dataPoint.YValues.Length : values.Length; }
        }
    }

    public class SeriesPointCollection
    {
        private readonly Charting.DataPointCollection points;

        internal SeriesPointCollection(Charting.DataPointCollection points)
        {
            this.points = points;
        }

        public int Count
        {
            get { return points.Count; }
        }

        public SeriesPoint this[int index]
        {
            get { return new SeriesPoint(points[index]); }
        }

        public void Clear()
        {
            points.Clear();
        }

        public void AddRange(SeriesPoint[] newPoints)
        {
            if (newPoints == null)
            {
                return;
            }
            foreach (SeriesPoint point in newPoints)
            {
                if (point == null)
                {
                    continue;
                }
                double value = 0;
                if (point.Values.Length > 0)
                {
                    try
                    {
                        value = Convert.ToDouble(point.Values[0]);
                    }
                    catch
                    {
                        value = 0;
                    }
                }

                object argument = point.Argument;
                if (argument is DateTime)
                {
                    DateTime date = (DateTime)argument;
                    int index = points.AddXY(date.ToOADate(), value);
                    points[index].AxisLabel = date.ToString("MM-dd");
                }
                else
                {
                    int index = points.AddXY(0, value);
                    points[index].AxisLabel = Convert.ToString(argument);
                }

                if (point.pointColor != System.Drawing.Color.Empty)
                {
                    points[points.Count - 1].Color = point.pointColor;
                }
            }
        }
    }

    public class Series
    {
        private readonly Charting.Series series;

        internal Series(Charting.Series series)
        {
            this.series = series;
            this.Points = new SeriesPointCollection(series.Points);
        }

        public SeriesPointCollection Points { get; private set; }

        public string Name
        {
            get { return series.Name; }
        }
    }

    public class CowainChart : Charting.Chart
    {
        public CowainChart()
        {
            this.ChartAreas.Add(new Charting.ChartArea("ChartArea1"));
            this.Legends.Add(new Charting.Legend("Legend1"));
        }

        public Series[] SeriesSerializable
        {
            get { return this.Series.Select(item => new Series(item)).ToArray(); }
        }

        public Charting.Series AddSeries(string name, Charting.SeriesChartType chartType)
        {
            Charting.Series series = new Charting.Series(name);
            series.ChartType = chartType;
            series.ChartArea = "ChartArea1";
            series.Legend = "Legend1";
            this.Series.Add(series);
            return series;
        }

        public static void SeedPoints(Charting.Series series, int count)
        {
            for (int i = 0; i < count; i++)
            {
                series.Points.AddXY(0, 0);
            }
        }
    }
}
