namespace Lecture15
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            higher = new RadioButton();
            same = new RadioButton();
            lower = new RadioButton();
            rollButton = new Button();
            label1 = new Label();
            label2 = new Label();
            numericUpDown1 = new NumericUpDown();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(250, 350);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BorderStyle = BorderStyle.FixedSingle;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(551, 12);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(250, 350);
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // higher
            // 
            higher.AutoSize = true;
            higher.Font = new Font("Rockwell", 12F);
            higher.Location = new Point(353, 200);
            higher.Name = "higher";
            higher.Size = new Size(111, 23);
            higher.TabIndex = 2;
            higher.TabStop = true;
            higher.Text = "Higher (2x)";
            higher.UseVisualStyleBackColor = true;
            higher.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // same
            // 
            same.AutoSize = true;
            same.Font = new Font("Rockwell", 12F);
            same.Location = new Point(353, 250);
            same.Name = "same";
            same.Size = new Size(111, 23);
            same.TabIndex = 3;
            same.TabStop = true;
            same.Text = "Same (10x)";
            same.UseVisualStyleBackColor = true;
            same.CheckedChanged += same_CheckedChanged;
            // 
            // lower
            // 
            lower.AutoSize = true;
            lower.Font = new Font("Rockwell", 12F);
            lower.Location = new Point(353, 225);
            lower.Name = "lower";
            lower.Size = new Size(106, 23);
            lower.TabIndex = 4;
            lower.TabStop = true;
            lower.Text = "Lower (2x)";
            lower.UseVisualStyleBackColor = true;
            lower.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // rollButton
            // 
            rollButton.BackColor = SystemColors.Control;
            rollButton.Font = new Font("Rockwell", 16F, FontStyle.Bold);
            rollButton.ForeColor = Color.DarkRed;
            rollButton.Location = new Point(307, 321);
            rollButton.Name = "rollButton";
            rollButton.Size = new Size(203, 41);
            rollButton.TabIndex = 5;
            rollButton.Text = "ROLL!";
            rollButton.UseVisualStyleBackColor = false;
            rollButton.Click += rollButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Rockwell", 24F, FontStyle.Bold);
            label1.Location = new Point(311, 12);
            label1.Name = "label1";
            label1.Size = new Size(199, 39);
            label1.TabIndex = 6;
            label1.Text = "Card Game";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Rockwell", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 238);
            label2.Location = new Point(353, 51);
            label2.Name = "label2";
            label2.Size = new Size(115, 20);
            label2.TabIndex = 7;
            label2.Text = "Balance: $100";
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(389, 292);
            numericUpDown1.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(121, 23);
            numericUpDown1.TabIndex = 8;
            numericUpDown1.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown1.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Rockwell", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label3.Location = new Point(311, 295);
            label3.Name = "label3";
            label3.Size = new Size(34, 20);
            label3.TabIndex = 9;
            label3.Text = "Bet";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(813, 379);
            Controls.Add(label3);
            Controls.Add(numericUpDown1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(rollButton);
            Controls.Add(lower);
            Controls.Add(same);
            Controls.Add(higher);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private RadioButton higher;
        private RadioButton same;
        private RadioButton lower;
        private Button rollButton;
        private Label label1;
        private Label label2;
        private NumericUpDown numericUpDown1;
        private Label label3;
    }
}
