
namespace DemoProject
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnClickThis = new System.Windows.Forms.Button();
            this.lblHelloWorld = new System.Windows.Forms.Label();
            this.labelButtonCount = new System.Windows.Forms.Label();
            this.ButtonClickCount = new System.Windows.Forms.Button();
            this.changeColor = new System.Windows.Forms.Button();
            this.btnCloseApplication = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnClickThis
            // 
            this.btnClickThis.BackColor = System.Drawing.Color.Chartreuse;
            this.btnClickThis.Location = new System.Drawing.Point(18, 92);
            this.btnClickThis.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnClickThis.Name = "btnClickThis";
            this.btnClickThis.Size = new System.Drawing.Size(122, 38);
            this.btnClickThis.TabIndex = 0;
            this.btnClickThis.Text = "Click this";
            this.btnClickThis.UseVisualStyleBackColor = false;
            this.btnClickThis.Click += new System.EventHandler(this.btnClickThis_Click);
            // 
            // lblHelloWorld
            // 
            this.lblHelloWorld.AutoSize = true;
            this.lblHelloWorld.Location = new System.Drawing.Point(164, 102);
            this.lblHelloWorld.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHelloWorld.Name = "lblHelloWorld";
            this.lblHelloWorld.Size = new System.Drawing.Size(0, 20);
            this.lblHelloWorld.TabIndex = 1;
            // 
            // labelButtonCount
            // 
            this.labelButtonCount.AutoSize = true;
            this.labelButtonCount.Location = new System.Drawing.Point(351, 146);
            this.labelButtonCount.Name = "labelButtonCount";
            this.labelButtonCount.Size = new System.Drawing.Size(93, 20);
            this.labelButtonCount.TabIndex = 4;
            this.labelButtonCount.Text = "Click Count:";
            // 
            // ButtonClickCount
            // 
            this.ButtonClickCount.BackColor = System.Drawing.Color.Red;
            this.ButtonClickCount.Location = new System.Drawing.Point(337, 106);
            this.ButtonClickCount.Margin = new System.Windows.Forms.Padding(0);
            this.ButtonClickCount.Name = "ButtonClickCount";
            this.ButtonClickCount.Size = new System.Drawing.Size(125, 40);
            this.ButtonClickCount.TabIndex = 5;
            this.ButtonClickCount.Text = "Increase count";
            this.ButtonClickCount.UseVisualStyleBackColor = false;
            this.ButtonClickCount.Click += new System.EventHandler(this.ButtonClickCount_Click);
            // 
            // changeColor
            // 
            this.changeColor.BackColor = System.Drawing.Color.Yellow;
            this.changeColor.Location = new System.Drawing.Point(265, 33);
            this.changeColor.Name = "changeColor";
            this.changeColor.Size = new System.Drawing.Size(128, 50);
            this.changeColor.TabIndex = 6;
            this.changeColor.Text = "Change my color";
            this.changeColor.UseVisualStyleBackColor = false;
            this.changeColor.Click += new System.EventHandler(this.changeColor_Click);
            // 
            // MainForm
            // btnCloseApplication
            // 
            this.btnCloseApplication.Location = new System.Drawing.Point(186, 108);
            this.btnCloseApplication.Name = "btnCloseApplication";
            this.btnCloseApplication.Size = new System.Drawing.Size(127, 25);
            this.btnCloseApplication.TabIndex = 2;
            this.btnCloseApplication.Text = "Close Application";
            this.btnCloseApplication.UseVisualStyleBackColor = true;
            this.btnCloseApplication.Click += new System.EventHandler(this.btnCloseApplication_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(325, 145);
            this.Controls.Add(this.btnCloseApplication);
            this.ClientSize = new System.Drawing.Size(488, 223);
            this.Controls.Add(this.changeColor);
            this.Controls.Add(this.ButtonClickCount);
            this.Controls.Add(this.labelButtonCount);
            this.Controls.Add(this.lblHelloWorld);
            this.Controls.Add(this.btnClickThis);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "MainForm";
            this.ShowIcon = false;
            this.Text = "Demo Project";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClickThis;
        private System.Windows.Forms.Label lblHelloWorld;
        private System.Windows.Forms.Button btnCloseApplication;
        private System.Windows.Forms.Label labelButtonCount;
        private System.Windows.Forms.Button ButtonClickCount;
        private System.Windows.Forms.Button changeColor;
    }
}

