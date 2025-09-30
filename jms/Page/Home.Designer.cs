namespace jms.Page
{
    partial class Home
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Home));
            timer1 = new System.Windows.Forms.Timer(components);
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            gaugeControl1 = new DevExpress.XtraGauges.Win.GaugeControl();
            digitalGauge1 = new DevExpress.XtraGauges.Win.Gauges.Digital.DigitalGauge();
            digitalBackgroundLayerComponent1 = new DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent();
            gaugeControl2 = new DevExpress.XtraGauges.Win.GaugeControl();
            Clock = new DevExpress.XtraGauges.Win.Gauges.Circular.CircularGauge();
            arcScaleBackgroundLayerComponent1 = new DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleBackgroundLayerComponent();
            arcScaleComponent1 = new DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleComponent();
            arcScaleEffectLayerComponent1 = new DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleEffectLayerComponent();
            arcScaleNeedleComponent1 = new DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleNeedleComponent();
            arcScaleNeedleComponent2 = new DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleNeedleComponent();
            arcScaleComponent2 = new DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleComponent();
            arcScaleNeedleComponent3 = new DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleNeedleComponent();
            arcScaleComponent3 = new DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleComponent();
            arcScaleSpindleCapComponent1 = new DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleSpindleCapComponent();
            tableLayoutPanel3 = new TableLayoutPanel();
            stackPanel1 = new DevExpress.Utils.Layout.StackPanel();
            btn_memoAdd = new DevExpress.XtraEditors.SimpleButton();
            memoPanel = new DevExpress.XtraEditors.XtraScrollableControl();
            p_memoList = new DevExpress.Utils.Layout.StackPanel();
            schedulerDataStorage1 = new DevExpress.XtraScheduler.SchedulerDataStorage(components);
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)digitalGauge1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)digitalBackgroundLayerComponent1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Clock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)arcScaleBackgroundLayerComponent1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)arcScaleComponent1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)arcScaleEffectLayerComponent1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)arcScaleNeedleComponent1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)arcScaleNeedleComponent2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)arcScaleComponent2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)arcScaleNeedleComponent3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)arcScaleComponent3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)arcScaleSpindleCapComponent1).BeginInit();
            tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)stackPanel1).BeginInit();
            stackPanel1.SuspendLayout();
            memoPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)p_memoList).BeginInit();
            ((System.ComponentModel.ISupportInitialize)schedulerDataStorage1).BeginInit();
            SuspendLayout();
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += Timer1_Tick;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel3, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1024, 768);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(gaugeControl1, 0, 0);
            tableLayoutPanel2.Controls.Add(gaugeControl2, 0, 1);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(506, 762);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // gaugeControl1
            // 
            gaugeControl1.Dock = DockStyle.Fill;
            gaugeControl1.Gauges.AddRange(new DevExpress.XtraGauges.Base.IGauge[] { digitalGauge1 });
            gaugeControl1.Location = new Point(3, 3);
            gaugeControl1.Name = "gaugeControl1";
            gaugeControl1.Size = new Size(500, 375);
            gaugeControl1.TabIndex = 0;
            // 
            // digitalGauge1
            // 
            digitalGauge1.AppearanceOff.ContentBrush = new DevExpress.XtraGauges.Core.Drawing.SolidBrushObject("Color:#00FFFFFF");
            digitalGauge1.AppearanceOn.ContentBrush = new DevExpress.XtraGauges.Core.Drawing.SolidBrushObject("Color:WhiteSmoke");
            digitalGauge1.BackgroundLayers.AddRange(new DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent[] { digitalBackgroundLayerComponent1 });
            digitalGauge1.Bounds = new Rectangle(6, 6, 488, 363);
            digitalGauge1.DigitCount = 6;
            digitalGauge1.Name = "digitalGauge1";
            digitalGauge1.Text = "00,000";
            // 
            // digitalBackgroundLayerComponent1
            // 
            digitalBackgroundLayerComponent1.BottomRight = new DevExpress.XtraGauges.Core.Base.PointF2D(307.775F, 99.9625F);
            digitalBackgroundLayerComponent1.Name = "digitalBackgroundLayerComponent6";
            digitalBackgroundLayerComponent1.ShapeType = DevExpress.XtraGauges.Core.Model.DigitalBackgroundShapeSetType.Style6;
            digitalBackgroundLayerComponent1.TopLeft = new DevExpress.XtraGauges.Core.Base.PointF2D(20F, 0F);
            digitalBackgroundLayerComponent1.ZOrder = 1000;
            // 
            // gaugeControl2
            // 
            gaugeControl2.Dock = DockStyle.Fill;
            gaugeControl2.Gauges.AddRange(new DevExpress.XtraGauges.Base.IGauge[] { Clock });
            gaugeControl2.LayoutInterval = 12;
            gaugeControl2.LayoutPadding = new DevExpress.XtraGauges.Core.Base.Thickness(12);
            gaugeControl2.Location = new Point(3, 384);
            gaugeControl2.Name = "gaugeControl2";
            gaugeControl2.Size = new Size(500, 375);
            gaugeControl2.TabIndex = 1;
            // 
            // Clock
            // 
            Clock.BackgroundLayers.AddRange(new DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleBackgroundLayerComponent[] { arcScaleBackgroundLayerComponent1 });
            Clock.Bounds = new Rectangle(12, 12, 476, 351);
            Clock.EffectLayers.AddRange(new DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleEffectLayerComponent[] { arcScaleEffectLayerComponent1 });
            Clock.Name = "Clock";
            Clock.Needles.AddRange(new DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleNeedleComponent[] { arcScaleNeedleComponent1, arcScaleNeedleComponent2, arcScaleNeedleComponent3 });
            Clock.Scales.AddRange(new DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleComponent[] { arcScaleComponent1, arcScaleComponent2, arcScaleComponent3 });
            Clock.SpindleCaps.AddRange(new DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleSpindleCapComponent[] { arcScaleSpindleCapComponent1 });
            // 
            // arcScaleBackgroundLayerComponent1
            // 
            arcScaleBackgroundLayerComponent1.ArcScale = arcScaleComponent1;
            arcScaleBackgroundLayerComponent1.Name = "bg";
            arcScaleBackgroundLayerComponent1.ShapeType = DevExpress.XtraGauges.Core.Model.BackgroundLayerShapeType.CircularFull_Clock;
            arcScaleBackgroundLayerComponent1.ZOrder = 1000;
            // 
            // arcScaleComponent1
            // 
            arcScaleComponent1.AppearanceMajorTickmark.BorderBrush = new DevExpress.XtraGauges.Core.Drawing.SolidBrushObject("Color:Black");
            arcScaleComponent1.AppearanceMajorTickmark.ContentBrush = new DevExpress.XtraGauges.Core.Drawing.SolidBrushObject("Color:Black");
            arcScaleComponent1.AppearanceMinorTickmark.BorderBrush = new DevExpress.XtraGauges.Core.Drawing.SolidBrushObject("Color:Black");
            arcScaleComponent1.AppearanceMinorTickmark.ContentBrush = new DevExpress.XtraGauges.Core.Drawing.SolidBrushObject("Color:Black");
            arcScaleComponent1.AppearanceTickmarkText.DXFont = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            arcScaleComponent1.AppearanceTickmarkText.TextBrush = new DevExpress.XtraGauges.Core.Drawing.SolidBrushObject("Color:Black");
            arcScaleComponent1.Center = new DevExpress.XtraGauges.Core.Base.PointF2D(0F, 0F);
            arcScaleComponent1.EndAngle = 270F;
            arcScaleComponent1.MajorTickCount = 13;
            arcScaleComponent1.MajorTickmark.FormatString = "{0:F0}";
            arcScaleComponent1.MajorTickmark.ShapeType = DevExpress.XtraGauges.Core.Model.TickmarkShapeType.Line;
            arcScaleComponent1.MajorTickmark.ShowFirst = false;
            arcScaleComponent1.MajorTickmark.TextOrientation = DevExpress.XtraGauges.Core.Model.LabelOrientation.LeftToRight;
            arcScaleComponent1.MaxValue = 12F;
            arcScaleComponent1.MinorTickCount = 0;
            arcScaleComponent1.Name = "hours";
            arcScaleComponent1.RadiusX = 98F;
            arcScaleComponent1.RadiusY = 98F;
            arcScaleComponent1.StartAngle = -90F;
            // 
            // arcScaleEffectLayerComponent1
            // 
            arcScaleEffectLayerComponent1.ArcScale = arcScaleComponent1;
            arcScaleEffectLayerComponent1.Name = "glass";
            arcScaleEffectLayerComponent1.ShapeType = DevExpress.XtraGauges.Core.Model.EffectLayerShapeType.CircularFull_Clock;
            arcScaleEffectLayerComponent1.Size = new SizeF(196F, 98F);
            arcScaleEffectLayerComponent1.ZOrder = -1000;
            // 
            // arcScaleNeedleComponent1
            // 
            arcScaleNeedleComponent1.ArcScale = arcScaleComponent1;
            arcScaleNeedleComponent1.EndOffset = 10F;
            arcScaleNeedleComponent1.Name = "hourNeedle";
            arcScaleNeedleComponent1.ShapeType = DevExpress.XtraGauges.Core.Model.NeedleShapeType.CircularFull_ClockHour;
            arcScaleNeedleComponent1.ZOrder = -50;
            // 
            // arcScaleNeedleComponent2
            // 
            arcScaleNeedleComponent2.ArcScale = arcScaleComponent2;
            arcScaleNeedleComponent2.EndOffset = 10F;
            arcScaleNeedleComponent2.Name = "minuteNeedle";
            arcScaleNeedleComponent2.ShapeType = DevExpress.XtraGauges.Core.Model.NeedleShapeType.CircularFull_ClockMinute;
            arcScaleNeedleComponent2.ZOrder = -50;
            // 
            // arcScaleComponent2
            // 
            arcScaleComponent2.AppearanceMajorTickmark.BorderBrush = new DevExpress.XtraGauges.Core.Drawing.SolidBrushObject("Color:White");
            arcScaleComponent2.AppearanceMajorTickmark.ContentBrush = new DevExpress.XtraGauges.Core.Drawing.SolidBrushObject("Color:White");
            arcScaleComponent2.AppearanceMinorTickmark.BorderBrush = new DevExpress.XtraGauges.Core.Drawing.SolidBrushObject("Color:White");
            arcScaleComponent2.AppearanceMinorTickmark.ContentBrush = new DevExpress.XtraGauges.Core.Drawing.SolidBrushObject("Color:White");
            arcScaleComponent2.AppearanceTickmarkText.DXFont = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            arcScaleComponent2.Center = new DevExpress.XtraGauges.Core.Base.PointF2D(0F, 0F);
            arcScaleComponent2.EndAngle = 270F;
            arcScaleComponent2.MajorTickCount = 13;
            arcScaleComponent2.MajorTickmark.FormatString = "{0:F0}";
            arcScaleComponent2.MajorTickmark.ShowFirst = false;
            arcScaleComponent2.MajorTickmark.ShowText = false;
            arcScaleComponent2.MajorTickmark.ShowTick = false;
            arcScaleComponent2.MajorTickmark.TextOrientation = DevExpress.XtraGauges.Core.Model.LabelOrientation.LeftToRight;
            arcScaleComponent2.MaxValue = 60F;
            arcScaleComponent2.MinorTickCount = 0;
            arcScaleComponent2.Name = "minutes";
            arcScaleComponent2.RadiusX = 98F;
            arcScaleComponent2.RadiusY = 98F;
            arcScaleComponent2.StartAngle = -90F;
            arcScaleComponent2.Value = 10F;
            arcScaleComponent2.ZOrder = 1001;
            // 
            // arcScaleNeedleComponent3
            // 
            arcScaleNeedleComponent3.ArcScale = arcScaleComponent3;
            arcScaleNeedleComponent3.Name = "secondNeedle";
            arcScaleNeedleComponent3.ShapeType = DevExpress.XtraGauges.Core.Model.NeedleShapeType.CircularFull_ClockSecond;
            arcScaleNeedleComponent3.ZOrder = -50;
            // 
            // arcScaleComponent3
            // 
            arcScaleComponent3.AppearanceMajorTickmark.BorderBrush = new DevExpress.XtraGauges.Core.Drawing.SolidBrushObject("Color:White");
            arcScaleComponent3.AppearanceMajorTickmark.ContentBrush = new DevExpress.XtraGauges.Core.Drawing.SolidBrushObject("Color:White");
            arcScaleComponent3.AppearanceMinorTickmark.BorderBrush = new DevExpress.XtraGauges.Core.Drawing.SolidBrushObject("Color:White");
            arcScaleComponent3.AppearanceMinorTickmark.ContentBrush = new DevExpress.XtraGauges.Core.Drawing.SolidBrushObject("Color:White");
            arcScaleComponent3.AppearanceTickmarkText.DXFont = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            arcScaleComponent3.Center = new DevExpress.XtraGauges.Core.Base.PointF2D(0F, 0F);
            arcScaleComponent3.EndAngle = 270F;
            arcScaleComponent3.MajorTickCount = 13;
            arcScaleComponent3.MajorTickmark.FormatString = "{0:F0}";
            arcScaleComponent3.MajorTickmark.ShowFirst = false;
            arcScaleComponent3.MajorTickmark.ShowText = false;
            arcScaleComponent3.MajorTickmark.ShowTick = false;
            arcScaleComponent3.MajorTickmark.TextOrientation = DevExpress.XtraGauges.Core.Model.LabelOrientation.LeftToRight;
            arcScaleComponent3.MaxValue = 60F;
            arcScaleComponent3.MinorTickCount = 0;
            arcScaleComponent3.Name = "seconds";
            arcScaleComponent3.RadiusX = 98F;
            arcScaleComponent3.RadiusY = 98F;
            arcScaleComponent3.StartAngle = -90F;
            arcScaleComponent3.Value = 20F;
            arcScaleComponent3.ZOrder = 1001;
            // 
            // arcScaleSpindleCapComponent1
            // 
            arcScaleSpindleCapComponent1.ArcScale = arcScaleComponent1;
            arcScaleSpindleCapComponent1.Name = "cap";
            arcScaleSpindleCapComponent1.ShapeType = DevExpress.XtraGauges.Core.Model.SpindleCapShapeType.CircularFull_Clock;
            arcScaleSpindleCapComponent1.Size = new SizeF(20F, 20F);
            arcScaleSpindleCapComponent1.ZOrder = -100;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Controls.Add(stackPanel1, 0, 0);
            tableLayoutPanel3.Controls.Add(memoPanel, 0, 1);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(515, 3);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Size = new Size(506, 762);
            tableLayoutPanel3.TabIndex = 1;
            // 
            // stackPanel1
            // 
            stackPanel1.Controls.Add(btn_memoAdd);
            stackPanel1.Dock = DockStyle.Fill;
            stackPanel1.Location = new Point(0, 0);
            stackPanel1.Margin = new Padding(0);
            stackPanel1.Name = "stackPanel1";
            stackPanel1.Size = new Size(506, 50);
            stackPanel1.TabIndex = 0;
            stackPanel1.UseSkinIndents = true;
            // 
            // btn_memoAdd
            // 
            btn_memoAdd.Appearance.BackColor = Color.FromArgb(192, 255, 192);
            btn_memoAdd.Appearance.Font = new Font("맑은 고딕", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_memoAdd.Appearance.Options.UseBackColor = true;
            btn_memoAdd.Appearance.Options.UseFont = true;
            btn_memoAdd.Dock = DockStyle.Left;
            btn_memoAdd.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btn_memoAdd.ImageOptions.SvgImage");
            btn_memoAdd.Location = new Point(13, 0);
            btn_memoAdd.Name = "btn_memoAdd";
            btn_memoAdd.Size = new Size(159, 50);
            btn_memoAdd.TabIndex = 0;
            btn_memoAdd.Text = "메모 추가";
            btn_memoAdd.Click += btn_memoAdd_Click;
            // 
            // memoPanel
            // 
            memoPanel.Controls.Add(p_memoList);
            memoPanel.Dock = DockStyle.Fill;
            memoPanel.Location = new Point(3, 53);
            memoPanel.Name = "memoPanel";
            memoPanel.Size = new Size(500, 706);
            memoPanel.TabIndex = 1;
            // 
            // p_memoList
            // 
            p_memoList.AutoScroll = true;
            p_memoList.Dock = DockStyle.Fill;
            p_memoList.LayoutDirection = DevExpress.Utils.Layout.StackPanelLayoutDirection.TopDown;
            p_memoList.Location = new Point(0, 0);
            p_memoList.Name = "p_memoList";
            p_memoList.Size = new Size(500, 706);
            p_memoList.TabIndex = 0;
            p_memoList.UseSkinIndents = true;
            // 
            // schedulerDataStorage1
            // 
            // 
            // 
            // 
            schedulerDataStorage1.AppointmentDependencies.AutoReload = false;
            // 
            // 
            // 
            schedulerDataStorage1.Appointments.Labels.CreateNewLabel(0, "None", "&None", SystemColors.Window);
            schedulerDataStorage1.Appointments.Labels.CreateNewLabel(1, "Important", "&Important", Color.FromArgb(255, 194, 190));
            schedulerDataStorage1.Appointments.Labels.CreateNewLabel(2, "Business", "&Business", Color.FromArgb(168, 213, 255));
            schedulerDataStorage1.Appointments.Labels.CreateNewLabel(3, "Personal", "&Personal", Color.FromArgb(193, 244, 156));
            schedulerDataStorage1.Appointments.Labels.CreateNewLabel(4, "Vacation", "&Vacation", Color.FromArgb(243, 228, 199));
            schedulerDataStorage1.Appointments.Labels.CreateNewLabel(5, "Must Attend", "Must &Attend", Color.FromArgb(244, 206, 147));
            schedulerDataStorage1.Appointments.Labels.CreateNewLabel(6, "Travel Required", "&Travel Required", Color.FromArgb(199, 244, 255));
            schedulerDataStorage1.Appointments.Labels.CreateNewLabel(7, "Needs Preparation", "&Needs Preparation", Color.FromArgb(207, 219, 152));
            schedulerDataStorage1.Appointments.Labels.CreateNewLabel(8, "Birthday", "&Birthday", Color.FromArgb(224, 207, 233));
            schedulerDataStorage1.Appointments.Labels.CreateNewLabel(9, "Anniversary", "&Anniversary", Color.FromArgb(141, 233, 223));
            schedulerDataStorage1.Appointments.Labels.CreateNewLabel(10, "Phone Call", "Phone &Call", Color.FromArgb(255, 247, 165));
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(33, 33, 33);
            Controls.Add(tableLayoutPanel1);
            Name = "Home";
            Size = new Size(1024, 768);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)digitalGauge1).EndInit();
            ((System.ComponentModel.ISupportInitialize)digitalBackgroundLayerComponent1).EndInit();
            ((System.ComponentModel.ISupportInitialize)Clock).EndInit();
            ((System.ComponentModel.ISupportInitialize)arcScaleBackgroundLayerComponent1).EndInit();
            ((System.ComponentModel.ISupportInitialize)arcScaleComponent1).EndInit();
            ((System.ComponentModel.ISupportInitialize)arcScaleEffectLayerComponent1).EndInit();
            ((System.ComponentModel.ISupportInitialize)arcScaleNeedleComponent1).EndInit();
            ((System.ComponentModel.ISupportInitialize)arcScaleNeedleComponent2).EndInit();
            ((System.ComponentModel.ISupportInitialize)arcScaleComponent2).EndInit();
            ((System.ComponentModel.ISupportInitialize)arcScaleNeedleComponent3).EndInit();
            ((System.ComponentModel.ISupportInitialize)arcScaleComponent3).EndInit();
            ((System.ComponentModel.ISupportInitialize)arcScaleSpindleCapComponent1).EndInit();
            tableLayoutPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)stackPanel1).EndInit();
            stackPanel1.ResumeLayout(false);
            memoPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)p_memoList).EndInit();
            ((System.ComponentModel.ISupportInitialize)schedulerDataStorage1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.Timer timer1;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private DevExpress.XtraGauges.Win.GaugeControl gaugeControl1;
        private DevExpress.XtraGauges.Win.Gauges.Digital.DigitalGauge digitalGauge1;
        private DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent digitalBackgroundLayerComponent1;
        private DevExpress.XtraGauges.Win.GaugeControl gaugeControl2;
        private DevExpress.XtraGauges.Win.Gauges.Circular.CircularGauge Clock;
        private DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleBackgroundLayerComponent arcScaleBackgroundLayerComponent1;
        private DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleComponent arcScaleComponent1;
        private DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleEffectLayerComponent arcScaleEffectLayerComponent1;
        private DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleNeedleComponent arcScaleNeedleComponent1;
        private DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleNeedleComponent arcScaleNeedleComponent2;
        private DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleComponent arcScaleComponent2;
        private DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleNeedleComponent arcScaleNeedleComponent3;
        private DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleComponent arcScaleComponent3;
        private DevExpress.XtraGauges.Win.Gauges.Circular.ArcScaleSpindleCapComponent arcScaleSpindleCapComponent1;
        private DevExpress.XtraScheduler.SchedulerDataStorage schedulerDataStorage1;
        private TableLayoutPanel tableLayoutPanel3;
        private DevExpress.Utils.Layout.StackPanel stackPanel1;
        private DevExpress.XtraEditors.SimpleButton btn_memoAdd;
        private DevExpress.XtraEditors.XtraScrollableControl memoPanel;
        private DevExpress.Utils.Layout.StackPanel p_memoList;
    }
}
