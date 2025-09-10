namespace _1___Программирование__Повторение__11._09_
{
  partial class MainForm
  {
    /// <summary>
    /// Обязательная переменная конструктора.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Освободить все используемые ресурсы.
    /// </summary>
    /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
    protected override void Dispose(bool disposing)
    {
      if (disposing && (components != null))
      {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Код, автоматически созданный конструктором форм Windows

    /// <summary>
    /// Требуемый метод для поддержки конструктора — не изменяйте 
    /// содержимое этого метода с помощью редактора кода.
    /// </summary>
    private void InitializeComponent()
    {
      this.label1 = new System.Windows.Forms.Label();
      this.label2 = new System.Windows.Forms.Label();
      this.txtA = new System.Windows.Forms.TextBox();
      this.txtR = new System.Windows.Forms.TextBox();
      this.btnCalculate = new System.Windows.Forms.Button();
      this.label3 = new System.Windows.Forms.Label();
      this.txtVcube = new System.Windows.Forms.TextBox();
      this.label4 = new System.Windows.Forms.Label();
      this.txtVsphere = new System.Windows.Forms.TextBox();
      this.label5 = new System.Windows.Forms.Label();
      this.txtWaste = new System.Windows.Forms.TextBox();
      this.SuspendLayout();
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(59, 33);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(76, 13);
      this.label1.TabIndex = 0;
      this.label1.Text = "Ребро куба а:";
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Location = new System.Drawing.Point(271, 36);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(86, 13);
      this.label2.TabIndex = 1;
      this.label2.Text = "Радиус шара R:";
      // 
      // txtA
      // 
      this.txtA.Location = new System.Drawing.Point(151, 30);
      this.txtA.Name = "txtA";
      this.txtA.Size = new System.Drawing.Size(100, 20);
      this.txtA.TabIndex = 2;
      // 
      // txtR
      // 
      this.txtR.Location = new System.Drawing.Point(363, 33);
      this.txtR.Name = "txtR";
      this.txtR.Size = new System.Drawing.Size(100, 20);
      this.txtR.TabIndex = 3;
      // 
      // btnCalculate
      // 
      this.btnCalculate.Location = new System.Drawing.Point(62, 84);
      this.btnCalculate.Name = "btnCalculate";
      this.btnCalculate.Size = new System.Drawing.Size(78, 37);
      this.btnCalculate.TabIndex = 4;
      this.btnCalculate.Text = "Вычислить";
      this.btnCalculate.UseVisualStyleBackColor = true;
      this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
      // 
      // label3
      // 
      this.label3.AutoSize = true;
      this.label3.Location = new System.Drawing.Point(69, 154);
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size(71, 13);
      this.label3.TabIndex = 5;
      this.label3.Text = "Объём куба:";
      // 
      // txtVcube
      // 
      this.txtVcube.Location = new System.Drawing.Point(164, 151);
      this.txtVcube.Name = "txtVcube";
      this.txtVcube.ReadOnly = true;
      this.txtVcube.Size = new System.Drawing.Size(100, 20);
      this.txtVcube.TabIndex = 6;
      // 
      // label4
      // 
      this.label4.AutoSize = true;
      this.label4.Location = new System.Drawing.Point(69, 204);
      this.label4.Name = "label4";
      this.label4.Size = new System.Drawing.Size(74, 13);
      this.label4.TabIndex = 7;
      this.label4.Text = "Объём шара:";
      // 
      // txtVsphere
      // 
      this.txtVsphere.Location = new System.Drawing.Point(164, 201);
      this.txtVsphere.Name = "txtVsphere";
      this.txtVsphere.ReadOnly = true;
      this.txtVsphere.Size = new System.Drawing.Size(100, 20);
      this.txtVsphere.TabIndex = 8;
      // 
      // label5
      // 
      this.label5.AutoSize = true;
      this.label5.Location = new System.Drawing.Point(59, 254);
      this.label5.Name = "label5";
      this.label5.Size = new System.Drawing.Size(96, 13);
      this.label5.TabIndex = 9;
      this.label5.Text = "Процент отходов:";
      // 
      // txtWaste
      // 
      this.txtWaste.Location = new System.Drawing.Point(164, 251);
      this.txtWaste.Name = "txtWaste";
      this.txtWaste.ReadOnly = true;
      this.txtWaste.Size = new System.Drawing.Size(100, 20);
      this.txtWaste.TabIndex = 10;
      // 
      // MainForm
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(790, 603);
      this.Controls.Add(this.txtWaste);
      this.Controls.Add(this.label5);
      this.Controls.Add(this.txtVsphere);
      this.Controls.Add(this.label4);
      this.Controls.Add(this.txtVcube);
      this.Controls.Add(this.label3);
      this.Controls.Add(this.btnCalculate);
      this.Controls.Add(this.txtR);
      this.Controls.Add(this.txtA);
      this.Controls.Add(this.label2);
      this.Controls.Add(this.label1);
      this.Name = "MainForm";
      this.Text = "Form1";
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.TextBox txtA;
    private System.Windows.Forms.TextBox txtR;
    private System.Windows.Forms.Button btnCalculate;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.TextBox txtVcube;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.TextBox txtVsphere;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.TextBox txtWaste;
  }
}

