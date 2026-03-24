namespace 海康相机采集
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.BtnClose = new System.Windows.Forms.Button();
            this.BtnOpen = new System.Windows.Forms.Button();
            this.cbDeviceList = new System.Windows.Forms.ComboBox();
            this.BtnEnumDevice = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.BtnSetParameter = new System.Windows.Forms.Button();
            this.BtnGetParameter = new System.Windows.Forms.Button();
            this.cbPixelFormat = new System.Windows.Forms.ComboBox();
            this.txtFrameRate = new System.Windows.Forms.TextBox();
            this.txtGain = new System.Windows.Forms.TextBox();
            this.txtExposureTime = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.BtnStopRecord = new System.Windows.Forms.Button();
            this.BtnStartRecord = new System.Windows.Forms.Button();
            this.BtnStopGrab = new System.Windows.Forms.Button();
            this.BtnStartGrab = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(708, 737);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "图像显示区域";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(6, 27);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(696, 704);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.BtnClose);
            this.groupBox2.Controls.Add(this.BtnOpen);
            this.groupBox2.Controls.Add(this.cbDeviceList);
            this.groupBox2.Controls.Add(this.BtnEnumDevice);
            this.groupBox2.Location = new System.Drawing.Point(726, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(406, 175);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "相机初始化";
            // 
            // BtnClose
            // 
            this.BtnClose.Location = new System.Drawing.Point(242, 123);
            this.BtnClose.Name = "BtnClose";
            this.BtnClose.Size = new System.Drawing.Size(136, 31);
            this.BtnClose.TabIndex = 3;
            this.BtnClose.Text = "关闭设备";
            this.BtnClose.UseVisualStyleBackColor = true;
            this.BtnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // BtnOpen
            // 
            this.BtnOpen.Location = new System.Drawing.Point(31, 123);
            this.BtnOpen.Name = "BtnOpen";
            this.BtnOpen.Size = new System.Drawing.Size(136, 31);
            this.BtnOpen.TabIndex = 2;
            this.BtnOpen.Text = "打开设备";
            this.BtnOpen.UseVisualStyleBackColor = true;
            this.BtnOpen.Click += new System.EventHandler(this.BtnOpen_Click);
            // 
            // cbDeviceList
            // 
            this.cbDeviceList.FormattingEnabled = true;
            this.cbDeviceList.Location = new System.Drawing.Point(6, 70);
            this.cbDeviceList.Name = "cbDeviceList";
            this.cbDeviceList.Size = new System.Drawing.Size(394, 26);
            this.cbDeviceList.TabIndex = 1;
            // 
            // BtnEnumDevice
            // 
            this.BtnEnumDevice.Location = new System.Drawing.Point(6, 31);
            this.BtnEnumDevice.Name = "BtnEnumDevice";
            this.BtnEnumDevice.Size = new System.Drawing.Size(394, 33);
            this.BtnEnumDevice.TabIndex = 0;
            this.BtnEnumDevice.Text = "枚举可用相机";
            this.BtnEnumDevice.UseVisualStyleBackColor = true;
            this.BtnEnumDevice.Click += new System.EventHandler(this.BtnEnumDevice_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.BtnSetParameter);
            this.groupBox3.Controls.Add(this.BtnGetParameter);
            this.groupBox3.Controls.Add(this.cbPixelFormat);
            this.groupBox3.Controls.Add(this.txtFrameRate);
            this.groupBox3.Controls.Add(this.txtGain);
            this.groupBox3.Controls.Add(this.txtExposureTime);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Location = new System.Drawing.Point(726, 193);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(406, 252);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "参数数据";
            // 
            // BtnSetParameter
            // 
            this.BtnSetParameter.Location = new System.Drawing.Point(228, 202);
            this.BtnSetParameter.Name = "BtnSetParameter";
            this.BtnSetParameter.Size = new System.Drawing.Size(134, 38);
            this.BtnSetParameter.TabIndex = 9;
            this.BtnSetParameter.Text = "设置参数";
            this.BtnSetParameter.UseVisualStyleBackColor = true;
            this.BtnSetParameter.Click += new System.EventHandler(this.BtnSetParameter_Click);
            // 
            // BtnGetParameter
            // 
            this.BtnGetParameter.Location = new System.Drawing.Point(37, 203);
            this.BtnGetParameter.Name = "BtnGetParameter";
            this.BtnGetParameter.Size = new System.Drawing.Size(130, 38);
            this.BtnGetParameter.TabIndex = 8;
            this.BtnGetParameter.Text = "获取参数";
            this.BtnGetParameter.UseVisualStyleBackColor = true;
            this.BtnGetParameter.Click += new System.EventHandler(this.BtnGetParameter_Click);
            // 
            // cbPixelFormat
            // 
            this.cbPixelFormat.FormattingEnabled = true;
            this.cbPixelFormat.Location = new System.Drawing.Point(167, 152);
            this.cbPixelFormat.Name = "cbPixelFormat";
            this.cbPixelFormat.Size = new System.Drawing.Size(174, 26);
            this.cbPixelFormat.TabIndex = 7;
            // 
            // txtFrameRate
            // 
            this.txtFrameRate.Location = new System.Drawing.Point(167, 102);
            this.txtFrameRate.Name = "txtFrameRate";
            this.txtFrameRate.Size = new System.Drawing.Size(174, 28);
            this.txtFrameRate.TabIndex = 6;
            // 
            // txtGain
            // 
            this.txtGain.Location = new System.Drawing.Point(167, 66);
            this.txtGain.Name = "txtGain";
            this.txtGain.Size = new System.Drawing.Size(174, 28);
            this.txtGain.TabIndex = 5;
            // 
            // txtExposureTime
            // 
            this.txtExposureTime.Location = new System.Drawing.Point(167, 30);
            this.txtExposureTime.Name = "txtExposureTime";
            this.txtExposureTime.Size = new System.Drawing.Size(174, 28);
            this.txtExposureTime.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(28, 152);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 18);
            this.label4.TabIndex = 3;
            this.label4.Text = "像素格式";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(28, 112);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 18);
            this.label3.TabIndex = 2;
            this.label3.Text = "帧速率";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(28, 76);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "增益";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(27, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "曝光";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.BtnStopRecord);
            this.groupBox4.Controls.Add(this.BtnStartRecord);
            this.groupBox4.Controls.Add(this.BtnStopGrab);
            this.groupBox4.Controls.Add(this.BtnStartGrab);
            this.groupBox4.Location = new System.Drawing.Point(726, 451);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(406, 147);
            this.groupBox4.TabIndex = 3;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "图像采集";
            // 
            // BtnStopRecord
            // 
            this.BtnStopRecord.Location = new System.Drawing.Point(200, 93);
            this.BtnStopRecord.Name = "BtnStopRecord";
            this.BtnStopRecord.Size = new System.Drawing.Size(108, 30);
            this.BtnStopRecord.TabIndex = 3;
            this.BtnStopRecord.Text = "停止录像";
            this.BtnStopRecord.UseVisualStyleBackColor = true;
            // 
            // BtnStartRecord
            // 
            this.BtnStartRecord.Location = new System.Drawing.Point(34, 93);
            this.BtnStartRecord.Name = "BtnStartRecord";
            this.BtnStartRecord.Size = new System.Drawing.Size(108, 30);
            this.BtnStartRecord.TabIndex = 2;
            this.BtnStartRecord.Text = "开始录像";
            this.BtnStartRecord.UseVisualStyleBackColor = true;
            // 
            // BtnStopGrab
            // 
            this.BtnStopGrab.Location = new System.Drawing.Point(200, 37);
            this.BtnStopGrab.Name = "BtnStopGrab";
            this.BtnStopGrab.Size = new System.Drawing.Size(108, 30);
            this.BtnStopGrab.TabIndex = 1;
            this.BtnStopGrab.Text = "停止采集";
            this.BtnStopGrab.UseVisualStyleBackColor = true;
            this.BtnStopGrab.Click += new System.EventHandler(this.BtnStopGrab_Click);
            // 
            // BtnStartGrab
            // 
            this.BtnStartGrab.Location = new System.Drawing.Point(34, 37);
            this.BtnStartGrab.Name = "BtnStartGrab";
            this.BtnStartGrab.Size = new System.Drawing.Size(108, 30);
            this.BtnStartGrab.TabIndex = 0;
            this.BtnStartGrab.Text = "开始采集";
            this.BtnStartGrab.UseVisualStyleBackColor = true;
            this.BtnStartGrab.Click += new System.EventHandler(this.BtnStartGrab_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1144, 761);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "相机采集";
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button BtnEnumDevice;
        private System.Windows.Forms.ComboBox cbDeviceList;
        private System.Windows.Forms.Button BtnClose;
        private System.Windows.Forms.Button BtnOpen;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtFrameRate;
        private System.Windows.Forms.TextBox txtGain;
        private System.Windows.Forms.TextBox txtExposureTime;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BtnSetParameter;
        private System.Windows.Forms.Button BtnGetParameter;
        private System.Windows.Forms.ComboBox cbPixelFormat;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button BtnStopRecord;
        private System.Windows.Forms.Button BtnStartRecord;
        private System.Windows.Forms.Button BtnStopGrab;
        private System.Windows.Forms.Button BtnStartGrab;
    }
}

