using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace QuanLyThuVien.UI.Controls
{
    public class ChartSeries
    {
        public string Name { get; set; } = string.Empty;
        public List<double> Values { get; set; } = new();
        public Color StrokeColor { get; set; } = Color.FromRgb(16, 185, 129);
        public string Unit { get; set; } = string.Empty;
    }

    public class SmoothLineChart : Grid
    {
        private readonly Canvas _canvas = new();
        private readonly StackPanel _legendPanel = new()
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(0, 0, 8, 4)
        };

        private List<string> _labels = new();
        private List<ChartSeries> _series = new();

        public SmoothLineChart()
        {
            RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            SetRow(_legendPanel, 0);
            SetRow(_canvas, 1);

            Children.Add(_legendPanel);
            Children.Add(_canvas);

            _canvas.SizeChanged += (_, _) => Redraw();
        }

        public void SetData(List<string> labels, List<ChartSeries> series)
        {
            _labels = labels ?? new List<string>();
            _series = series ?? new List<ChartSeries>();
            BuildLegend();
            Redraw();
        }

        private void BuildLegend()
        {
            _legendPanel.Children.Clear();
            foreach (var s in _series)
            {
                var item = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Margin = new Thickness(14, 0, 0, 4),
                    VerticalAlignment = VerticalAlignment.Center
                };
                item.Children.Add(new Ellipse
                {
                    Width = 9,
                    Height = 9,
                    Fill = new SolidColorBrush(s.StrokeColor),
                    Margin = new Thickness(0, 0, 6, 0),
                    VerticalAlignment = VerticalAlignment.Center
                });
                item.Children.Add(new TextBlock
                {
                    Text = s.Name,
                    FontSize = 12,
                    Foreground = new SolidColorBrush(Color.FromRgb(75, 85, 99)),
                    VerticalAlignment = VerticalAlignment.Center
                });
                _legendPanel.Children.Add(item);
            }
        }

        private void Redraw()
        {
            _canvas.Children.Clear();
            double width = _canvas.ActualWidth;
            double height = _canvas.ActualHeight;

            if (width < 60 || height < 60 || _labels.Count == 0 || _series.Count == 0)
                return;

            double padLeft = 44;
            double padRight = 18;
            double padTop = 14;
            double padBottom = 28;

            double plotW = width - padLeft - padRight;
            double plotH = height - padTop - padBottom;
            if (plotW <= 0 || plotH <= 0) return;

            double maxVal = _series.SelectMany(s => s.Values).DefaultIfEmpty(0).Max();
            if (maxVal <= 0) maxVal = 10;
            // Làm tròn lên bội số đẹp
            double niceMax = Math.Ceiling(maxVal / 5.0) * 5.0;
            if (niceMax < 5) niceMax = 5;

            // Vẽ lưới ngang & nhãn trục Y
            int gridLines = 4;
            for (int i = 0; i <= gridLines; i++)
            {
                double ratio = (double)i / gridLines;
                double y = padTop + plotH * (1 - ratio);
                double val = niceMax * ratio;

                var line = new Line
                {
                    X1 = padLeft,
                    X2 = width - padRight,
                    Y1 = y,
                    Y2 = y,
                    Stroke = new SolidColorBrush(Color.FromRgb(238, 240, 244)),
                    StrokeThickness = 1
                };
                _canvas.Children.Add(line);

                var lbl = new TextBlock
                {
                    Text = val.ToString("0"),
                    FontSize = 11,
                    Foreground = new SolidColorBrush(Color.FromRgb(156, 163, 175))
                };
                Canvas.SetLeft(lbl, 4);
                Canvas.SetTop(lbl, y - 8);
                _canvas.Children.Add(lbl);
            }

            int count = _labels.Count;
            double stepX = count > 1 ? plotW / (count - 1) : 0;

            // Nhãn trục X
            for (int i = 0; i < count; i++)
            {
                double x = count > 1 ? padLeft + i * stepX : padLeft + plotW / 2;
                var lbl = new TextBlock
                {
                    Text = _labels[i],
                    FontSize = 11,
                    Foreground = new SolidColorBrush(Color.FromRgb(107, 114, 128)),
                    TextAlignment = TextAlignment.Center,
                    Width = 56
                };
                Canvas.SetLeft(lbl, x - 28);
                Canvas.SetTop(lbl, padTop + plotH + 8);
                _canvas.Children.Add(lbl);
            }

            // Vẽ từng đường cong mượt + vùng gradient phía dưới
            foreach (var s in _series)
            {
                var points = new List<Point>();
                for (int i = 0; i < count; i++)
                {
                    double val = i < s.Values.Count ? s.Values[i] : 0;
                    double x = count > 1 ? padLeft + i * stepX : padLeft + plotW / 2;
                    double y = padTop + plotH - (val / niceMax) * plotH;
                    points.Add(new Point(x, y));
                }

                if (points.Count >= 2)
                {
                    var smoothGeometry = CreateSmoothCurveGeometry(points);
                    var areaGeometry = CreateAreaGeometry(points, padTop + plotH);

                    var areaPath = new Path
                    {
                        Data = areaGeometry,
                        Fill = new LinearGradientBrush
                        {
                            StartPoint = new Point(0, 0),
                            EndPoint = new Point(0, 1),
                            GradientStops = new GradientStopCollection
                            {
                                new GradientStop(Color.FromArgb(75, s.StrokeColor.R, s.StrokeColor.G, s.StrokeColor.B), 0),
                                new GradientStop(Color.FromArgb(5, s.StrokeColor.R, s.StrokeColor.G, s.StrokeColor.B), 1)
                            }
                        }
                    };
                    _canvas.Children.Add(areaPath);

                    var linePath = new Path
                    {
                        Data = smoothGeometry,
                        Stroke = new SolidColorBrush(s.StrokeColor),
                        StrokeThickness = 2.6,
                        StrokeLineJoin = PenLineJoin.Round
                    };
                    _canvas.Children.Add(linePath);
                }

                // Vẽ điểm dữ liệu kèm ToolTip
                for (int i = 0; i < points.Count; i++)
                {
                    double val = i < s.Values.Count ? s.Values[i] : 0;
                    var dot = new Ellipse
                    {
                        Width = 8,
                        Height = 8,
                        Fill = Brushes.White,
                        Stroke = new SolidColorBrush(s.StrokeColor),
                        StrokeThickness = 2.2,
                        ToolTip = $"{_labels[i]} - {s.Name}: {val:N0} {s.Unit}".Trim()
                    };
                    Canvas.SetLeft(dot, points[i].X - 4);
                    Canvas.SetTop(dot, points[i].Y - 4);
                    _canvas.Children.Add(dot);
                }
            }
        }

        private static PathGeometry CreateSmoothCurveGeometry(List<Point> pts)
        {
            var figure = new PathFigure { StartPoint = pts[0], IsClosed = false };
            for (int i = 0; i < pts.Count - 1; i++)
            {
                Point p0 = i > 0 ? pts[i - 1] : pts[i];
                Point p1 = pts[i];
                Point p2 = pts[i + 1];
                Point p3 = i + 2 < pts.Count ? pts[i + 2] : pts[i + 1];

                var cp1 = new Point(p1.X + (p2.X - p0.X) / 6.0, p1.Y + (p2.Y - p0.Y) / 6.0);
                var cp2 = new Point(p2.X - (p3.X - p1.X) / 6.0, p2.Y - (p3.Y - p1.Y) / 6.0);
                figure.Segments.Add(new BezierSegment(cp1, cp2, p2, true));
            }
            return new PathGeometry(new[] { figure });
        }

        private static PathGeometry CreateAreaGeometry(List<Point> pts, double baseY)
        {
            var figure = new PathFigure { StartPoint = new Point(pts[0].X, baseY), IsClosed = true };
            figure.Segments.Add(new LineSegment(pts[0], false));

            for (int i = 0; i < pts.Count - 1; i++)
            {
                Point p0 = i > 0 ? pts[i - 1] : pts[i];
                Point p1 = pts[i];
                Point p2 = pts[i + 1];
                Point p3 = i + 2 < pts.Count ? pts[i + 2] : pts[i + 1];

                var cp1 = new Point(p1.X + (p2.X - p0.X) / 6.0, p1.Y + (p2.Y - p0.Y) / 6.0);
                var cp2 = new Point(p2.X - (p3.X - p1.X) / 6.0, p2.Y - (p3.Y - p1.Y) / 6.0);
                figure.Segments.Add(new BezierSegment(cp1, cp2, p2, false));
            }

            figure.Segments.Add(new LineSegment(new Point(pts[^1].X, baseY), false));
            return new PathGeometry(new[] { figure });
        }
    }
}