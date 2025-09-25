namespace SadDay911
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            plane = new PictureBox();
            building2 = new PictureBox();
            building1 = new PictureBox();
            button1 = new Button();
            label1 = new Label();
            task = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)plane).BeginInit();
            ((System.ComponentModel.ISupportInitialize)building2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)building1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.SkyBlue;
            panel1.Controls.Add(plane);
            panel1.Controls.Add(building2);
            panel1.Controls.Add(building1);
            panel1.Location = new Point(12, 68);
            panel1.Name = "panel1";
            panel1.Size = new Size(1386, 1007);
            panel1.TabIndex = 0;
            // 
            // plane
            // 
            plane.BackgroundImage = (Image)resources.GetObject("plane.BackgroundImage");
            plane.BackgroundImageLayout = ImageLayout.Zoom;
            plane.BorderStyle = BorderStyle.FixedSingle;
            plane.Location = new Point(912, 603);
            plane.Name = "plane";
            plane.Size = new Size(340, 318);
            plane.TabIndex = 2;
            plane.TabStop = false;
            // 
            // building2
            // 
            building2.BackgroundImage = (Image)resources.GetObject("building2.BackgroundImage");
            building2.BackgroundImageLayout = ImageLayout.Zoom;
            building2.Location = new Point(339, 154);
            building2.Name = "building2";
            building2.Size = new Size(103, 343);
            building2.TabIndex = 1;
            building2.TabStop = false;
            // 
            // building1
            // 
            building1.BackgroundImage = (Image)resources.GetObject("building1.BackgroundImage");
            building1.BackgroundImageLayout = ImageLayout.Zoom;
            building1.Location = new Point(201, 154);
            building1.Name = "building1";
            building1.Size = new Size(103, 343);
            building1.TabIndex = 0;
            building1.TabStop = false;
            // 
            // button1
            // 
            button1.Location = new Point(1347, 12);
            button1.Name = "button1";
            button1.Size = new Size(51, 19);
            button1.TabIndex = 1;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            button1.KeyDown += button1_KeyDown;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label1.Location = new Point(658, 12);
            label1.Name = "label1";
            label1.Size = new Size(104, 48);
            label1.TabIndex = 2;
            label1.Text = "00:00";
            // 
            // task
            // 
            task.AutoSize = true;
            task.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 238);
            task.Location = new Point(12, 9);
            task.Name = "task";
            task.Size = new Size(235, 45);
            task.TabIndex = 3;
            task.Text = "Cíl: nenabourat";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 17;
            timer1.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1410, 1087);
            Controls.Add(task);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)plane).EndInit();
            ((System.ComponentModel.ISupportInitialize)building2).EndInit();
            ((System.ComponentModel.ISupportInitialize)building1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button button1;
        private Label label1;
        private PictureBox building1;
        private PictureBox plane;
        private PictureBox building2;
        private Label task;
        private System.Windows.Forms.Timer timer1;
    }
}
