namespace Lights
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的元件。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 釋放使用中的資源。
        /// </summary>
        /// <param name="disposing">若為 true，則釋放受控資源。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 設計工具支援所需的方法，請勿使用程式碼編輯器修改內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.lightOffPictureBox = new System.Windows.Forms.PictureBox();
            this.lightOnPictureBox = new System.Windows.Forms.PictureBox();
            this.lightStateLabel = new System.Windows.Forms.Label();
            this.switchButton = new System.Windows.Forms.Button();
            this.exitButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.lightOffPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lightOnPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // lightOffPictureBox
            // 
            this.lightOffPictureBox.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lightOffPictureBox.Image = global::Lights.Properties.Resources.LightOff;
            this.lightOffPictureBox.Location = new System.Drawing.Point(40, 20);
            this.lightOffPictureBox.Name = "lightOffPictureBox";
            this.lightOffPictureBox.Size = new System.Drawing.Size(220, 230);
            this.lightOffPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.lightOffPictureBox.TabIndex = 1;
            this.lightOffPictureBox.TabStop = false;
            this.lightOffPictureBox.Visible = false;
            this.lightOffPictureBox.Click += new System.EventHandler(this.lightOffPictureBox_Click);
            // 
            // lightOnPictureBox
            // 
            this.lightOnPictureBox.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lightOnPictureBox.Image = global::Lights.Properties.Resources.LightOn;
            this.lightOnPictureBox.Location = new System.Drawing.Point(40, 20);
            this.lightOnPictureBox.Name = "lightOnPictureBox";
            this.lightOnPictureBox.Size = new System.Drawing.Size(220, 230);
            this.lightOnPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.lightOnPictureBox.TabIndex = 0;
            this.lightOnPictureBox.TabStop = false;
            this.lightOnPictureBox.Click += new System.EventHandler(this.lightOnPictureBox_Click);
            // 
            // lightStateLabel
            // 
            this.lightStateLabel.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lightStateLabel.Location = new System.Drawing.Point(40, 260);
            this.lightStateLabel.Name = "lightStateLabel";
            this.lightStateLabel.Size = new System.Drawing.Size(220, 38);
            this.lightStateLabel.TabIndex = 2;
            this.lightStateLabel.Text = "開啟";
            this.lightStateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // switchButton
            // 
            this.switchButton.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.switchButton.Location = new System.Drawing.Point(40, 320);
            this.switchButton.Name = "switchButton";
            this.switchButton.Size = new System.Drawing.Size(105, 48);
            this.switchButton.TabIndex = 3;
            this.switchButton.Text = "切換燈光";
            this.switchButton.UseVisualStyleBackColor = true;
            this.switchButton.Click += new System.EventHandler(this.switchButton_Click);
            // 
            // exitButton
            // 
            this.exitButton.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.exitButton.Location = new System.Drawing.Point(155, 320);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(105, 48);
            this.exitButton.TabIndex = 4;
            this.exitButton.Text = "離開";
            this.exitButton.UseVisualStyleBackColor = true;
            this.exitButton.Click += new System.EventHandler(this.exitButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(21F, 45F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(709, 390);
            this.Controls.Add(this.lightOnPictureBox);
            this.Controls.Add(this.exitButton);
            this.Controls.Add(this.switchButton);
            this.Controls.Add(this.lightStateLabel);
            this.Controls.Add(this.lightOffPictureBox);
            this.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Name = "Form1";
            this.Text = "燈光控制";
            ((System.ComponentModel.ISupportInitialize)(this.lightOffPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lightOnPictureBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox lightOnPictureBox;
        private System.Windows.Forms.PictureBox lightOffPictureBox;
        private System.Windows.Forms.Label lightStateLabel;
        private System.Windows.Forms.Button switchButton;
        private System.Windows.Forms.Button exitButton;
    }
}

