using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1___Программирование__Повторение__11._09_
{
  public partial class MainForm : Form
  {
    public MainForm()
    {
      InitializeComponent();
    }

    private void btnCalculate_Click(object sender, EventArgs e)
    {
      // 1) Читаем a
      if (!double.TryParse(txtA.Text.Trim(), NumberStyles.Float, CultureInfo.CurrentCulture, out double a) || a <= 0)
      {
        MessageBox.Show("Введите положительное число для a (ребро куба).", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        txtA.Focus();
        return;
      }

      // 2) Читаем R
      if (!double.TryParse(txtR.Text.Trim(), NumberStyles.Float, CultureInfo.CurrentCulture, out double R) || R <= 0)
      {
        MessageBox.Show("Введите положительное число для R (радиус шара).", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        txtR.Focus();
        return;
      }

      // 3) Проверка условия: R ≤ a/2
      if (R > a / 2.0)
      {
        MessageBox.Show($"Радиус R не должен превышать a/2 = {(a / 2.0).ToString("F4", CultureInfo.CurrentCulture)}", "Неверный радиус", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        txtR.Focus();
        return;
      }

      // 4) Вычисления
      double vCube = ComputeCubeVolume(a);          // a^3
      double vSphere = ComputeSphereVolume(R);     // 4/3 pi R^3

      double wasteVolume = vCube - vSphere;        // остаток (отходы)
      double wastePercent = (wasteVolume / vCube) * 100.0;

      // 5) Вывод результатов
      txtVcube.Text = vCube.ToString("F4", CultureInfo.CurrentCulture);
      txtVsphere.Text = vSphere.ToString("F4", CultureInfo.CurrentCulture);
      txtWaste.Text = wastePercent.ToString("F2", CultureInfo.CurrentCulture) + " %";
    }

    private static double ComputeCubeVolume(double a)
    {
      return a * a * a;
    }

    private static double ComputeSphereVolume(double r)
    {
      return (4.0 / 3.0) * Math.PI * r * r * r;
    }
  }
}