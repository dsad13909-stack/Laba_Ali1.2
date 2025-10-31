using System;
using System.Collections.Generic;
using System.Windows;

namespace GeometryShapes
{
    public partial class MainWindow : Window
    {
        private Rhombus currentRhombus;
        private Parallelepiped currentParallelepiped;
        private Ellipse currentEllipse;

        public MainWindow()
        {
            InitializeComponent();
            CalculateAllShapes();
        }

        private void CalculateAllShapes()
        {
            btnCalculateRhombus_Click(null, null);
            btnCalculateParallelepiped_Click(null, null);
            btnCalculateEllipse_Click(null, null);
        }

        private void btnCalculateRhombus_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double side = double.Parse(txtRhombusSide.Text);
                double height = double.Parse(txtRhombusHeight.Text);
                double diag1 = double.Parse(txtRhombusDiag1.Text);
                double diag2 = double.Parse(txtRhombusDiag2.Text);

                currentRhombus = new Rhombus("Ромб", side, height);

                string result = $"Фигура: {currentRhombus.Name}\n" +
                              $"Сторона: {side}\n" +
                              $"Высота: {height}\n" +
                              $"Площадь (через сторону и высоту): {currentRhombus.Area():F2}\n" +
                              $"Площадь (через диагонали): {currentRhombus.Area(diag1, diag2):F2}\n" +
                              $"Периметр: {currentRhombus.Perimeter():F2}";

                txtRhombusResult.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка в данных ромба: {ex.Message}");
            }
        }

        private void btnCalculateParallelepiped_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double length = double.Parse(txtParallelepipedLength.Text);
                double width = double.Parse(txtParallelepipedWidth.Text);
                double height = double.Parse(txtParallelepipedHeight.Text);

                currentParallelepiped = new Parallelepiped("Параллелепипед", length, width, height);

                string result = $"Фигура: {currentParallelepiped.Name}\n" +
                              $"Длина: {length}, Ширина: {width}, Высота: {height}\n" +
                              $"Площадь поверхности: {currentParallelepiped.Area():F2}\n" +
                              $"Сумма длин рёбер: {currentParallelepiped.Perimeter():F2}\n" +
                              $"Объём: {currentParallelepiped.Volume():F2}";

                txtParallelepipedResult.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка в данных параллелепипеда: {ex.Message}");
            }
        }

        private void btnCalculateEllipse_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double major = double.Parse(txtEllipseMajor.Text);
                double minor = double.Parse(txtEllipseMinor.Text);

                currentEllipse = new Ellipse("Эллипс", major, minor);

                string result = $"Фигура: {currentEllipse.Name}\n" +
                              $"Большая ось: {major}, Малая ось: {minor}\n" +
                              $"Площадь: {currentEllipse.Area():F2}\n" +
                              $"Периметр: {currentEllipse.Perimeter():F2}";

                txtEllipseResult.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка в данных эллипса: {ex.Message}");
            }
        }

        private void btnCompareShapes_Click(object sender, RoutedEventArgs e)
        {
            if (currentRhombus == null || currentParallelepiped == null || currentEllipse == null)
            {
                MessageBox.Show("Сначала рассчитайте все фигуры!");
                return;
            }

            var shapes = new List<Shape> { currentRhombus, currentParallelepiped, currentEllipse };
            shapes.Sort();

            string comparison = "Фигуры отсортированы по площади:\n\n";
            for (int i = 0; i < shapes.Count; i++)
            {
                comparison += $"{i + 1}. {shapes[i].Name}: {shapes[i].Area():F2}\n";
            }

            txtComparisonResult.Text = comparison;
        }

        private void btnShowAllInfo_Click(object sender, RoutedEventArgs e)
        {
            if (currentRhombus == null || currentParallelepiped == null || currentEllipse == null)
            {
                MessageBox.Show("Сначала рассчитайте все фигуры!");
                return;
            }

            string allInfo = "ПОЛНАЯ ИНФОРМАЦИЯ О ВСЕХ ФИГУРАХ:\n\n";

            allInfo += "РОМБ:\n";
            allInfo += $"Название: {currentRhombus.Name}\n";
            allInfo += $"Площадь: {currentRhombus.Area():F2}\n";
            allInfo += $"Периметр: {currentRhombus.Perimeter():F2}\n\n";

            allInfo += "ПАРАЛЛЕЛЕПИПЕД:\n";
            allInfo += $"Название: {currentParallelepiped.Name}\n";
            allInfo += $"Площадь поверхности: {currentParallelepiped.Area():F2}\n";
            allInfo += $"Сумма длин рёбер: {currentParallelepiped.Perimeter():F2}\n";
            allInfo += $"Объём: {currentParallelepiped.Volume():F2}\n\n";

            allInfo += "ЭЛЛИПС:\n";
            allInfo += $"Название: {currentEllipse.Name}\n";
            allInfo += $"Площадь: {currentEllipse.Area():F2}\n";
            allInfo += $"Периметр: {currentEllipse.Perimeter():F2}\n\n";

            allInfo += "ДЕМОНСТРАЦИЯ ВИРТУАЛЬНЫХ МЕТОДОВ:\n";
            allInfo += "Метод PrintInfo() для ромба:\n";

            // Для демонстрации вывода в интерфейс
            allInfo += $"Фигура: {currentRhombus.Name}\n";
            allInfo += $"Сторона: {currentRhombus.Side}, Высота: {currentRhombus.Height}\n";
            allInfo += $"Площадь: {currentRhombus.Area():F2}, Периметр: {currentRhombus.Perimeter():F2}";

            txtComparisonResult.Text = allInfo;
        }
    }
}