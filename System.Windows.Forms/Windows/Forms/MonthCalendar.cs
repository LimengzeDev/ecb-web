using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms.Internal;
using System.Windows.Forms.Layout;
using Microsoft.Win32;

namespace System.Windows.Forms
{
	// Token: 0x020002F0 RID: 752
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultProperty("SelectionRange")]
	[DefaultEvent("DateChanged")]
	[DefaultBindingProperty("SelectionRange")]
	[Designer("System.Windows.Forms.Design.MonthCalendarDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SRDescription("DescriptionMonthCalendar")]
	public class MonthCalendar : Control
	{
		// Token: 0x06002D20 RID: 11552 RVA: 0x000D2B34 File Offset: 0x000D0D34
		public MonthCalendar()
		{
			this.PrepareForDrawing();
			this.selectionStart = this.todayDate;
			this.selectionEnd = this.todayDate;
			base.SetStyle(ControlStyles.UserPaint, false);
			base.SetStyle(ControlStyles.StandardClick, false);
			base.TabStop = true;
			if (MonthCalendar.restrictUnmanagedCode == null)
			{
				bool flag = false;
				try
				{
					IntSecurity.UnmanagedCode.Demand();
					MonthCalendar.restrictUnmanagedCode = new bool?(false);
				}
				catch
				{
					flag = true;
				}
				if (flag)
				{
					new RegistryPermission(PermissionState.Unrestricted).Assert();
					try
					{
						RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\.NETFramework");
						if (registryKey != null)
						{
							object value = registryKey.GetValue("AllowWindowsFormsReentrantDestroy");
							if (value != null && value is int && (int)value == 1)
							{
								MonthCalendar.restrictUnmanagedCode = new bool?(false);
							}
							else
							{
								MonthCalendar.restrictUnmanagedCode = new bool?(true);
							}
						}
						else
						{
							MonthCalendar.restrictUnmanagedCode = new bool?(true);
						}
					}
					catch
					{
						MonthCalendar.restrictUnmanagedCode = new bool?(true);
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
			}
		}

		// Token: 0x06002D21 RID: 11553 RVA: 0x000D2D04 File Offset: 0x000D0F04
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			if (AccessibilityImprovements.Level1)
			{
				return new MonthCalendar.MonthCalendarAccessibleObject(this);
			}
			return base.CreateAccessibilityInstance();
		}

		// Token: 0x06002D22 RID: 11554 RVA: 0x000D2D1A File Offset: 0x000D0F1A
		protected override void RescaleConstantsForDpi(int deviceDpiOld, int deviceDpiNew)
		{
			base.RescaleConstantsForDpi(deviceDpiOld, deviceDpiNew);
			this.PrepareForDrawing();
		}

		// Token: 0x06002D23 RID: 11555 RVA: 0x000D2D2A File Offset: 0x000D0F2A
		private void PrepareForDrawing()
		{
			if (DpiHelper.EnableMonthCalendarHighDpiImprovements)
			{
				this.scaledExtraPadding = base.LogicalToDeviceUnits(2);
			}
		}

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x06002D24 RID: 11556 RVA: 0x000D2D40 File Offset: 0x000D0F40
		// (set) Token: 0x06002D25 RID: 11557 RVA: 0x000D2D90 File Offset: 0x000D0F90
		[Localizable(true)]
		[SRDescription("MonthCalendarAnnuallyBoldedDatesDescr")]
		public DateTime[] AnnuallyBoldedDates
		{
			get
			{
				DateTime[] array = new DateTime[this.annualArrayOfDates.Count];
				for (int i = 0; i < this.annualArrayOfDates.Count; i++)
				{
					array[i] = (DateTime)this.annualArrayOfDates[i];
				}
				return array;
			}
			set
			{
				this.annualArrayOfDates.Clear();
				for (int i = 0; i < 12; i++)
				{
					this.monthsOfYear[i] = 0;
				}
				if (value != null && value.Length != 0)
				{
					for (int j = 0; j < value.Length; j++)
					{
						this.annualArrayOfDates.Add(value[j]);
					}
					for (int k = 0; k < value.Length; k++)
					{
						this.monthsOfYear[value[k].Month - 1] |= 1 << value[k].Day - 1;
					}
				}
				base.RecreateHandle();
			}
		}

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x06002D26 RID: 11558 RVA: 0x0001FE4B File Offset: 0x0001E04B
		// (set) Token: 0x06002D27 RID: 11559 RVA: 0x00012099 File Offset: 0x00010299
		[SRDescription("MonthCalendarMonthBackColorDescr")]
		public override Color BackColor
		{
			get
			{
				if (this.ShouldSerializeBackColor())
				{
					return base.BackColor;
				}
				return SystemColors.Window;
			}
			set
			{
				base.BackColor = value;
			}
		}

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x06002D28 RID: 11560 RVA: 0x000120A2 File Offset: 0x000102A2
		// (set) Token: 0x06002D29 RID: 11561 RVA: 0x000120AA File Offset: 0x000102AA
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Image BackgroundImage
		{
			get
			{
				return base.BackgroundImage;
			}
			set
			{
				base.BackgroundImage = value;
			}
		}

		// Token: 0x14000215 RID: 533
		// (add) Token: 0x06002D2A RID: 11562 RVA: 0x0001FE61 File Offset: 0x0001E061
		// (remove) Token: 0x06002D2B RID: 11563 RVA: 0x0001FE6A File Offset: 0x0001E06A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler BackgroundImageChanged
		{
			add
			{
				base.BackgroundImageChanged += value;
			}
			remove
			{
				base.BackgroundImageChanged -= value;
			}
		}

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x06002D2C RID: 11564 RVA: 0x000120B3 File Offset: 0x000102B3
		// (set) Token: 0x06002D2D RID: 11565 RVA: 0x000120BB File Offset: 0x000102BB
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override ImageLayout BackgroundImageLayout
		{
			get
			{
				return base.BackgroundImageLayout;
			}
			set
			{
				base.BackgroundImageLayout = value;
			}
		}

		// Token: 0x14000216 RID: 534
		// (add) Token: 0x06002D2E RID: 11566 RVA: 0x0001FE73 File Offset: 0x0001E073
		// (remove) Token: 0x06002D2F RID: 11567 RVA: 0x0001FE7C File Offset: 0x0001E07C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler BackgroundImageLayoutChanged
		{
			add
			{
				base.BackgroundImageLayoutChanged += value;
			}
			remove
			{
				base.BackgroundImageLayoutChanged -= value;
			}
		}

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x06002D30 RID: 11568 RVA: 0x000D2E30 File Offset: 0x000D1030
		// (set) Token: 0x06002D31 RID: 11569 RVA: 0x000D2E80 File Offset: 0x000D1080
		[Localizable(true)]
		public DateTime[] BoldedDates
		{
			get
			{
				DateTime[] array = new DateTime[this.arrayOfDates.Count];
				for (int i = 0; i < this.arrayOfDates.Count; i++)
				{
					array[i] = (DateTime)this.arrayOfDates[i];
				}
				return array;
			}
			set
			{
				this.arrayOfDates.Clear();
				if (value != null && value.Length != 0)
				{
					for (int i = 0; i < value.Length; i++)
					{
						this.arrayOfDates.Add(value[i]);
					}
				}
				base.RecreateHandle();
			}
		}

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x06002D32 RID: 11570 RVA: 0x000D2ECB File Offset: 0x000D10CB
		// (set) Token: 0x06002D33 RID: 11571 RVA: 0x000D2ED3 File Offset: 0x000D10D3
		[SRCategory("CatAppearance")]
		[Localizable(true)]
		[SRDescription("MonthCalendarDimensionsDescr")]
		public Size CalendarDimensions
		{
			get
			{
				return this.dimensions;
			}
			set
			{
				if (!this.dimensions.Equals(value))
				{
					this.SetCalendarDimensions(value.Width, value.Height);
				}
			}
		}

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x06002D34 RID: 11572 RVA: 0x000D2F04 File Offset: 0x000D1104
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ClassName = "SysMonthCal32";
				createParams.Style |= 3;
				if (!this.showToday)
				{
					createParams.Style |= 16;
				}
				if (!this.showTodayCircle)
				{
					createParams.Style |= 8;
				}
				if (this.showWeekNumbers)
				{
					createParams.Style |= 4;
				}
				if (this.RightToLeft == RightToLeft.Yes && this.RightToLeftLayout)
				{
					createParams.ExStyle |= 4194304;
					createParams.ExStyle &= -28673;
				}
				return createParams;
			}
		}

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x06002D35 RID: 11573 RVA: 0x0001BC73 File Offset: 0x00019E73
		protected override ImeMode DefaultImeMode
		{
			get
			{
				return ImeMode.Disable;
			}
		}

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x06002D36 RID: 11574 RVA: 0x000D2FAA File Offset: 0x000D11AA
		protected override Padding DefaultMargin
		{
			get
			{
				return new Padding(9);
			}
		}

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x06002D37 RID: 11575 RVA: 0x000D2FB3 File Offset: 0x000D11B3
		protected override Size DefaultSize
		{
			get
			{
				return this.GetMinReqRect();
			}
		}

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x06002D38 RID: 11576 RVA: 0x000A2F02 File Offset: 0x000A1102
		// (set) Token: 0x06002D39 RID: 11577 RVA: 0x000A2F0A File Offset: 0x000A110A
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected override bool DoubleBuffered
		{
			get
			{
				return base.DoubleBuffered;
			}
			set
			{
				base.DoubleBuffered = value;
			}
		}

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x06002D3A RID: 11578 RVA: 0x000D2FBB File Offset: 0x000D11BB
		// (set) Token: 0x06002D3B RID: 11579 RVA: 0x000D2FC4 File Offset: 0x000D11C4
		[SRCategory("CatBehavior")]
		[Localizable(true)]
		[DefaultValue(Day.Default)]
		[SRDescription("MonthCalendarFirstDayOfWeekDescr")]
		public Day FirstDayOfWeek
		{
			get
			{
				return this.firstDayOfWeek;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 7))
				{
					throw new InvalidEnumArgumentException("FirstDayOfWeek", (int)value, typeof(Day));
				}
				if (value != this.firstDayOfWeek)
				{
					this.firstDayOfWeek = value;
					if (base.IsHandleCreated)
					{
						if (value == Day.Default)
						{
							base.RecreateHandle();
							return;
						}
						base.SendMessage(4111, 0, (int)value);
					}
				}
			}
		}

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x06002D3C RID: 11580 RVA: 0x000202B0 File Offset: 0x0001E4B0
		// (set) Token: 0x06002D3D RID: 11581 RVA: 0x0001216A File Offset: 0x0001036A
		[SRDescription("MonthCalendarForeColorDescr")]
		public override Color ForeColor
		{
			get
			{
				if (this.ShouldSerializeForeColor())
				{
					return base.ForeColor;
				}
				return SystemColors.WindowText;
			}
			set
			{
				base.ForeColor = value;
			}
		}

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x06002D3E RID: 11582 RVA: 0x000120C4 File Offset: 0x000102C4
		// (set) Token: 0x06002D3F RID: 11583 RVA: 0x000120CC File Offset: 0x000102CC
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new ImeMode ImeMode
		{
			get
			{
				return base.ImeMode;
			}
			set
			{
				base.ImeMode = value;
			}
		}

		// Token: 0x14000217 RID: 535
		// (add) Token: 0x06002D40 RID: 11584 RVA: 0x0001C00C File Offset: 0x0001A20C
		// (remove) Token: 0x06002D41 RID: 11585 RVA: 0x0001C015 File Offset: 0x0001A215
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler ImeModeChanged
		{
			add
			{
				base.ImeModeChanged += value;
			}
			remove
			{
				base.ImeModeChanged -= value;
			}
		}

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x06002D42 RID: 11586 RVA: 0x000D3028 File Offset: 0x000D1228
		// (set) Token: 0x06002D43 RID: 11587 RVA: 0x000D3038 File Offset: 0x000D1238
		[SRCategory("CatBehavior")]
		[SRDescription("MonthCalendarMaxDateDescr")]
		public DateTime MaxDate
		{
			get
			{
				return DateTimePicker.EffectiveMaxDate(this.maxDate);
			}
			set
			{
				if (value != this.maxDate)
				{
					if (value < DateTimePicker.EffectiveMinDate(this.minDate))
					{
						throw new ArgumentOutOfRangeException("MaxDate", SR.GetString("InvalidLowBoundArgumentEx", new object[]
						{
							"MaxDate",
							MonthCalendar.FormatDate(value),
							"MinDate"
						}));
					}
					this.maxDate = value;
					this.SetRange();
				}
			}
		}

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x06002D44 RID: 11588 RVA: 0x000D30A7 File Offset: 0x000D12A7
		// (set) Token: 0x06002D45 RID: 11589 RVA: 0x000D30B0 File Offset: 0x000D12B0
		[SRCategory("CatBehavior")]
		[DefaultValue(7)]
		[SRDescription("MonthCalendarMaxSelectionCountDescr")]
		public int MaxSelectionCount
		{
			get
			{
				return this.maxSelectionCount;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("MaxSelectionCount", SR.GetString("InvalidLowBoundArgumentEx", new object[]
					{
						"MaxSelectionCount",
						value.ToString("D", CultureInfo.CurrentCulture),
						1.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (value != this.maxSelectionCount)
				{
					if (base.IsHandleCreated && (int)((long)base.SendMessage(4100, value, 0)) == 0)
					{
						throw new ArgumentException(SR.GetString("MonthCalendarMaxSelCount", new object[]
						{
							value.ToString("D", CultureInfo.CurrentCulture)
						}), "MaxSelectionCount");
					}
					this.maxSelectionCount = value;
				}
			}
		}

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x06002D46 RID: 11590 RVA: 0x000D3165 File Offset: 0x000D1365
		// (set) Token: 0x06002D47 RID: 11591 RVA: 0x000D3174 File Offset: 0x000D1374
		[SRCategory("CatBehavior")]
		[SRDescription("MonthCalendarMinDateDescr")]
		public DateTime MinDate
		{
			get
			{
				return DateTimePicker.EffectiveMinDate(this.minDate);
			}
			set
			{
				if (value != this.minDate)
				{
					if (value > DateTimePicker.EffectiveMaxDate(this.maxDate))
					{
						throw new ArgumentOutOfRangeException("MinDate", SR.GetString("InvalidHighBoundArgument", new object[]
						{
							"MinDate",
							MonthCalendar.FormatDate(value),
							"MaxDate"
						}));
					}
					if (value < DateTimePicker.MinimumDateTime)
					{
						throw new ArgumentOutOfRangeException("MinDate", SR.GetString("InvalidLowBoundArgumentEx", new object[]
						{
							"MinDate",
							MonthCalendar.FormatDate(value),
							MonthCalendar.FormatDate(DateTimePicker.MinimumDateTime)
						}));
					}
					this.minDate = value;
					this.SetRange();
				}
			}
		}

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x06002D48 RID: 11592 RVA: 0x000D322C File Offset: 0x000D142C
		// (set) Token: 0x06002D49 RID: 11593 RVA: 0x000D327C File Offset: 0x000D147C
		[Localizable(true)]
		[SRDescription("MonthCalendarMonthlyBoldedDatesDescr")]
		public DateTime[] MonthlyBoldedDates
		{
			get
			{
				DateTime[] array = new DateTime[this.monthlyArrayOfDates.Count];
				for (int i = 0; i < this.monthlyArrayOfDates.Count; i++)
				{
					array[i] = (DateTime)this.monthlyArrayOfDates[i];
				}
				return array;
			}
			set
			{
				this.monthlyArrayOfDates.Clear();
				this.datesToBoldMonthly = 0;
				if (value != null && value.Length != 0)
				{
					for (int i = 0; i < value.Length; i++)
					{
						this.monthlyArrayOfDates.Add(value[i]);
					}
					for (int j = 0; j < value.Length; j++)
					{
						this.datesToBoldMonthly |= 1 << value[j].Day - 1;
					}
				}
				base.RecreateHandle();
			}
		}

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x06002D4A RID: 11594 RVA: 0x000D32FC File Offset: 0x000D14FC
		private DateTime Now
		{
			get
			{
				return DateTime.Now.Date;
			}
		}

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x06002D4B RID: 11595 RVA: 0x0002057A File Offset: 0x0001E77A
		// (set) Token: 0x06002D4C RID: 11596 RVA: 0x00020582 File Offset: 0x0001E782
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Padding Padding
		{
			get
			{
				return base.Padding;
			}
			set
			{
				base.Padding = value;
			}
		}

		// Token: 0x14000218 RID: 536
		// (add) Token: 0x06002D4D RID: 11597 RVA: 0x0002058B File Offset: 0x0001E78B
		// (remove) Token: 0x06002D4E RID: 11598 RVA: 0x00020594 File Offset: 0x0001E794
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler PaddingChanged
		{
			add
			{
				base.PaddingChanged += value;
			}
			remove
			{
				base.PaddingChanged -= value;
			}
		}

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x06002D4F RID: 11599 RVA: 0x000D3316 File Offset: 0x000D1516
		// (set) Token: 0x06002D50 RID: 11600 RVA: 0x000D3320 File Offset: 0x000D1520
		[SRCategory("CatAppearance")]
		[Localizable(true)]
		[DefaultValue(false)]
		[SRDescription("ControlRightToLeftLayoutDescr")]
		public virtual bool RightToLeftLayout
		{
			get
			{
				return this.rightToLeftLayout;
			}
			set
			{
				if (value != this.rightToLeftLayout)
				{
					this.rightToLeftLayout = value;
					using (new LayoutTransaction(this, this, PropertyNames.RightToLeftLayout))
					{
						this.OnRightToLeftLayoutChanged(EventArgs.Empty);
					}
				}
			}
		}

		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x06002D51 RID: 11601 RVA: 0x000D3374 File Offset: 0x000D1574
		// (set) Token: 0x06002D52 RID: 11602 RVA: 0x000D337C File Offset: 0x000D157C
		[SRCategory("CatBehavior")]
		[DefaultValue(0)]
		[SRDescription("MonthCalendarScrollChangeDescr")]
		public int ScrollChange
		{
			get
			{
				return this.scrollChange;
			}
			set
			{
				if (this.scrollChange != value)
				{
					if (value < 0)
					{
						throw new ArgumentOutOfRangeException("ScrollChange", SR.GetString("InvalidLowBoundArgumentEx", new object[]
						{
							"ScrollChange",
							value.ToString("D", CultureInfo.CurrentCulture),
							0.ToString(CultureInfo.CurrentCulture)
						}));
					}
					if (value > 20000)
					{
						throw new ArgumentOutOfRangeException("ScrollChange", SR.GetString("InvalidHighBoundArgumentEx", new object[]
						{
							"ScrollChange",
							value.ToString("D", CultureInfo.CurrentCulture),
							20000.ToString("D", CultureInfo.CurrentCulture)
						}));
					}
					if (base.IsHandleCreated)
					{
						base.SendMessage(4116, value, 0);
					}
					this.scrollChange = value;
				}
			}
		}

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x06002D53 RID: 11603 RVA: 0x000D3457 File Offset: 0x000D1657
		// (set) Token: 0x06002D54 RID: 11604 RVA: 0x000D3460 File Offset: 0x000D1660
		[SRCategory("CatBehavior")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("MonthCalendarSelectionEndDescr")]
		public DateTime SelectionEnd
		{
			get
			{
				return this.selectionEnd;
			}
			set
			{
				if (this.selectionEnd != value)
				{
					if (value < this.MinDate)
					{
						throw new ArgumentOutOfRangeException("SelectionEnd", SR.GetString("InvalidLowBoundArgumentEx", new object[]
						{
							"SelectionEnd",
							MonthCalendar.FormatDate(value),
							"MinDate"
						}));
					}
					if (value > this.MaxDate)
					{
						throw new ArgumentOutOfRangeException("SelectionEnd", SR.GetString("InvalidHighBoundArgumentEx", new object[]
						{
							"SelectionEnd",
							MonthCalendar.FormatDate(value),
							"MaxDate"
						}));
					}
					if (this.selectionStart > value)
					{
						this.selectionStart = value;
					}
					if ((value - this.selectionStart).Days >= this.maxSelectionCount)
					{
						this.selectionStart = value.AddDays((double)(1 - this.maxSelectionCount));
					}
					this.SetSelRange(this.selectionStart, value);
				}
			}
		}

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x06002D55 RID: 11605 RVA: 0x000D3556 File Offset: 0x000D1756
		// (set) Token: 0x06002D56 RID: 11606 RVA: 0x000D3560 File Offset: 0x000D1760
		[SRCategory("CatBehavior")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("MonthCalendarSelectionStartDescr")]
		public DateTime SelectionStart
		{
			get
			{
				return this.selectionStart;
			}
			set
			{
				if (this.selectionStart != value)
				{
					if (value < this.minDate)
					{
						throw new ArgumentOutOfRangeException("SelectionStart", SR.GetString("InvalidLowBoundArgumentEx", new object[]
						{
							"SelectionStart",
							MonthCalendar.FormatDate(value),
							"MinDate"
						}));
					}
					if (value > this.maxDate)
					{
						throw new ArgumentOutOfRangeException("SelectionStart", SR.GetString("InvalidHighBoundArgumentEx", new object[]
						{
							"SelectionStart",
							MonthCalendar.FormatDate(value),
							"MaxDate"
						}));
					}
					if (this.selectionEnd < value)
					{
						this.selectionEnd = value;
					}
					if ((this.selectionEnd - value).Days >= this.maxSelectionCount)
					{
						this.selectionEnd = value.AddDays((double)(this.maxSelectionCount - 1));
					}
					this.SetSelRange(value, this.selectionEnd);
				}
			}
		}

		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x06002D57 RID: 11607 RVA: 0x000D3656 File Offset: 0x000D1856
		// (set) Token: 0x06002D58 RID: 11608 RVA: 0x000D3669 File Offset: 0x000D1869
		[SRCategory("CatBehavior")]
		[SRDescription("MonthCalendarSelectionRangeDescr")]
		[Bindable(true)]
		public SelectionRange SelectionRange
		{
			get
			{
				return new SelectionRange(this.SelectionStart, this.SelectionEnd);
			}
			set
			{
				this.SetSelectionRange(value.Start, value.End);
			}
		}

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x06002D59 RID: 11609 RVA: 0x000D367D File Offset: 0x000D187D
		// (set) Token: 0x06002D5A RID: 11610 RVA: 0x000D3685 File Offset: 0x000D1885
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("MonthCalendarShowTodayDescr")]
		public bool ShowToday
		{
			get
			{
				return this.showToday;
			}
			set
			{
				if (this.showToday != value)
				{
					this.showToday = value;
					base.UpdateStyles();
					this.AdjustSize();
				}
			}
		}

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x06002D5B RID: 11611 RVA: 0x000D36A3 File Offset: 0x000D18A3
		// (set) Token: 0x06002D5C RID: 11612 RVA: 0x000D36AB File Offset: 0x000D18AB
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("MonthCalendarShowTodayCircleDescr")]
		public bool ShowTodayCircle
		{
			get
			{
				return this.showTodayCircle;
			}
			set
			{
				if (this.showTodayCircle != value)
				{
					this.showTodayCircle = value;
					base.UpdateStyles();
				}
			}
		}

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x06002D5D RID: 11613 RVA: 0x000D36C3 File Offset: 0x000D18C3
		// (set) Token: 0x06002D5E RID: 11614 RVA: 0x000D36CB File Offset: 0x000D18CB
		[SRCategory("CatBehavior")]
		[Localizable(true)]
		[DefaultValue(false)]
		[SRDescription("MonthCalendarShowWeekNumbersDescr")]
		public bool ShowWeekNumbers
		{
			get
			{
				return this.showWeekNumbers;
			}
			set
			{
				if (this.showWeekNumbers != value)
				{
					this.showWeekNumbers = value;
					base.UpdateStyles();
					this.AdjustSize();
				}
			}
		}

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x06002D5F RID: 11615 RVA: 0x000D36EC File Offset: 0x000D18EC
		[SRCategory("CatAppearance")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("MonthCalendarSingleMonthSizeDescr")]
		public Size SingleMonthSize
		{
			get
			{
				NativeMethods.RECT rect = default(NativeMethods.RECT);
				if (!base.IsHandleCreated)
				{
					return MonthCalendar.DefaultSingleMonthSize;
				}
				if ((int)((long)base.SendMessage(4105, 0, ref rect)) == 0)
				{
					throw new InvalidOperationException(SR.GetString("InvalidSingleMonthSize"));
				}
				return new Size(rect.right, rect.bottom);
			}
		}

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x06002D60 RID: 11616 RVA: 0x000AA27F File Offset: 0x000A847F
		// (set) Token: 0x06002D61 RID: 11617 RVA: 0x000AA287 File Offset: 0x000A8487
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Localizable(false)]
		public new Size Size
		{
			get
			{
				return base.Size;
			}
			set
			{
				base.Size = value;
			}
		}

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x06002D62 RID: 11618 RVA: 0x0001C085 File Offset: 0x0001A285
		// (set) Token: 0x06002D63 RID: 11619 RVA: 0x0001C08D File Offset: 0x0001A28D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Bindable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				base.Text = value;
			}
		}

		// Token: 0x14000219 RID: 537
		// (add) Token: 0x06002D64 RID: 11620 RVA: 0x0003E685 File Offset: 0x0003C885
		// (remove) Token: 0x06002D65 RID: 11621 RVA: 0x0003E68E File Offset: 0x0003C88E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler TextChanged
		{
			add
			{
				base.TextChanged += value;
			}
			remove
			{
				base.TextChanged -= value;
			}
		}

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x06002D66 RID: 11622 RVA: 0x000D3748 File Offset: 0x000D1948
		// (set) Token: 0x06002D67 RID: 11623 RVA: 0x000D37B0 File Offset: 0x000D19B0
		[SRCategory("CatBehavior")]
		[SRDescription("MonthCalendarTodayDateDescr")]
		public DateTime TodayDate
		{
			get
			{
				if (this.todayDateSet)
				{
					return this.todayDate;
				}
				if (base.IsHandleCreated)
				{
					NativeMethods.SYSTEMTIME systemtime = new NativeMethods.SYSTEMTIME();
					int num = (int)UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4109, 0, systemtime);
					return DateTimePicker.SysTimeToDateTime(systemtime).Date;
				}
				return this.Now.Date;
			}
			set
			{
				if (!this.todayDateSet || DateTime.Compare(value, this.todayDate) != 0)
				{
					if (DateTime.Compare(value, this.maxDate) > 0)
					{
						throw new ArgumentOutOfRangeException("TodayDate", SR.GetString("InvalidHighBoundArgumentEx", new object[]
						{
							"TodayDate",
							MonthCalendar.FormatDate(value),
							MonthCalendar.FormatDate(this.maxDate)
						}));
					}
					if (DateTime.Compare(value, this.minDate) < 0)
					{
						throw new ArgumentOutOfRangeException("TodayDate", SR.GetString("InvalidLowBoundArgument", new object[]
						{
							"TodayDate",
							MonthCalendar.FormatDate(value),
							MonthCalendar.FormatDate(this.minDate)
						}));
					}
					this.todayDate = value.Date;
					this.todayDateSet = true;
					this.UpdateTodayDate();
				}
			}
		}

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x06002D68 RID: 11624 RVA: 0x000D3882 File Offset: 0x000D1A82
		[SRCategory("CatBehavior")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("MonthCalendarTodayDateSetDescr")]
		public bool TodayDateSet
		{
			get
			{
				return this.todayDateSet;
			}
		}

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x06002D69 RID: 11625 RVA: 0x000D388A File Offset: 0x000D1A8A
		// (set) Token: 0x06002D6A RID: 11626 RVA: 0x000D3892 File Offset: 0x000D1A92
		[SRCategory("CatAppearance")]
		[SRDescription("MonthCalendarTitleBackColorDescr")]
		public Color TitleBackColor
		{
			get
			{
				return this.titleBackColor;
			}
			set
			{
				if (value.IsEmpty)
				{
					throw new ArgumentException(SR.GetString("InvalidNullArgument", new object[]
					{
						"value"
					}));
				}
				this.titleBackColor = value;
				this.SetControlColor(2, value);
			}
		}

		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x06002D6B RID: 11627 RVA: 0x000D38CA File Offset: 0x000D1ACA
		// (set) Token: 0x06002D6C RID: 11628 RVA: 0x000D38D2 File Offset: 0x000D1AD2
		[SRCategory("CatAppearance")]
		[SRDescription("MonthCalendarTitleForeColorDescr")]
		public Color TitleForeColor
		{
			get
			{
				return this.titleForeColor;
			}
			set
			{
				if (value.IsEmpty)
				{
					throw new ArgumentException(SR.GetString("InvalidNullArgument", new object[]
					{
						"value"
					}));
				}
				this.titleForeColor = value;
				this.SetControlColor(3, value);
			}
		}

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x06002D6D RID: 11629 RVA: 0x000D390A File Offset: 0x000D1B0A
		// (set) Token: 0x06002D6E RID: 11630 RVA: 0x000D3912 File Offset: 0x000D1B12
		[SRCategory("CatAppearance")]
		[SRDescription("MonthCalendarTrailingForeColorDescr")]
		public Color TrailingForeColor
		{
			get
			{
				return this.trailingForeColor;
			}
			set
			{
				if (value.IsEmpty)
				{
					throw new ArgumentException(SR.GetString("InvalidNullArgument", new object[]
					{
						"value"
					}));
				}
				this.trailingForeColor = value;
				this.SetControlColor(5, value);
			}
		}

		// Token: 0x06002D6F RID: 11631 RVA: 0x000D394A File Offset: 0x000D1B4A
		public void AddAnnuallyBoldedDate(DateTime date)
		{
			this.annualArrayOfDates.Add(date);
			this.monthsOfYear[date.Month - 1] |= 1 << date.Day - 1;
		}

		// Token: 0x06002D70 RID: 11632 RVA: 0x000D3984 File Offset: 0x000D1B84
		public void AddBoldedDate(DateTime date)
		{
			if (!this.arrayOfDates.Contains(date))
			{
				this.arrayOfDates.Add(date);
			}
		}

		// Token: 0x06002D71 RID: 11633 RVA: 0x000D39AB File Offset: 0x000D1BAB
		public void AddMonthlyBoldedDate(DateTime date)
		{
			this.monthlyArrayOfDates.Add(date);
			this.datesToBoldMonthly |= 1 << date.Day - 1;
		}

		// Token: 0x1400021A RID: 538
		// (add) Token: 0x06002D72 RID: 11634 RVA: 0x000A2DC2 File Offset: 0x000A0FC2
		// (remove) Token: 0x06002D73 RID: 11635 RVA: 0x000A2DCB File Offset: 0x000A0FCB
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler Click
		{
			add
			{
				base.Click += value;
			}
			remove
			{
				base.Click -= value;
			}
		}

		// Token: 0x1400021B RID: 539
		// (add) Token: 0x06002D74 RID: 11636 RVA: 0x000D39DA File Offset: 0x000D1BDA
		// (remove) Token: 0x06002D75 RID: 11637 RVA: 0x000D39F3 File Offset: 0x000D1BF3
		[SRCategory("CatAction")]
		[SRDescription("MonthCalendarOnDateChangedDescr")]
		public event DateRangeEventHandler DateChanged
		{
			add
			{
				this.onDateChanged = (DateRangeEventHandler)Delegate.Combine(this.onDateChanged, value);
			}
			remove
			{
				this.onDateChanged = (DateRangeEventHandler)Delegate.Remove(this.onDateChanged, value);
			}
		}

		// Token: 0x1400021C RID: 540
		// (add) Token: 0x06002D76 RID: 11638 RVA: 0x000D3A0C File Offset: 0x000D1C0C
		// (remove) Token: 0x06002D77 RID: 11639 RVA: 0x000D3A25 File Offset: 0x000D1C25
		[SRCategory("CatAction")]
		[SRDescription("MonthCalendarOnDateSelectedDescr")]
		public event DateRangeEventHandler DateSelected
		{
			add
			{
				this.onDateSelected = (DateRangeEventHandler)Delegate.Combine(this.onDateSelected, value);
			}
			remove
			{
				this.onDateSelected = (DateRangeEventHandler)Delegate.Remove(this.onDateSelected, value);
			}
		}

		// Token: 0x1400021D RID: 541
		// (add) Token: 0x06002D78 RID: 11640 RVA: 0x0001B7DB File Offset: 0x000199DB
		// (remove) Token: 0x06002D79 RID: 11641 RVA: 0x0001B7E4 File Offset: 0x000199E4
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler DoubleClick
		{
			add
			{
				base.DoubleClick += value;
			}
			remove
			{
				base.DoubleClick -= value;
			}
		}

		// Token: 0x1400021E RID: 542
		// (add) Token: 0x06002D7A RID: 11642 RVA: 0x000A3239 File Offset: 0x000A1439
		// (remove) Token: 0x06002D7B RID: 11643 RVA: 0x000A3242 File Offset: 0x000A1442
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event MouseEventHandler MouseClick
		{
			add
			{
				base.MouseClick += value;
			}
			remove
			{
				base.MouseClick -= value;
			}
		}

		// Token: 0x1400021F RID: 543
		// (add) Token: 0x06002D7C RID: 11644 RVA: 0x0001B7ED File Offset: 0x000199ED
		// (remove) Token: 0x06002D7D RID: 11645 RVA: 0x0001B7F6 File Offset: 0x000199F6
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event MouseEventHandler MouseDoubleClick
		{
			add
			{
				base.MouseDoubleClick += value;
			}
			remove
			{
				base.MouseDoubleClick -= value;
			}
		}

		// Token: 0x14000220 RID: 544
		// (add) Token: 0x06002D7E RID: 11646 RVA: 0x00020E17 File Offset: 0x0001F017
		// (remove) Token: 0x06002D7F RID: 11647 RVA: 0x00020E20 File Offset: 0x0001F020
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event PaintEventHandler Paint
		{
			add
			{
				base.Paint += value;
			}
			remove
			{
				base.Paint -= value;
			}
		}

		// Token: 0x14000221 RID: 545
		// (add) Token: 0x06002D80 RID: 11648 RVA: 0x000D3A3E File Offset: 0x000D1C3E
		// (remove) Token: 0x06002D81 RID: 11649 RVA: 0x000D3A57 File Offset: 0x000D1C57
		[SRCategory("CatPropertyChanged")]
		[SRDescription("ControlOnRightToLeftLayoutChangedDescr")]
		public event EventHandler RightToLeftLayoutChanged
		{
			add
			{
				this.onRightToLeftLayoutChanged = (EventHandler)Delegate.Combine(this.onRightToLeftLayoutChanged, value);
			}
			remove
			{
				this.onRightToLeftLayoutChanged = (EventHandler)Delegate.Remove(this.onRightToLeftLayoutChanged, value);
			}
		}

		// Token: 0x06002D82 RID: 11650 RVA: 0x000D3A70 File Offset: 0x000D1C70
		private void AdjustSize()
		{
			Size minReqRect = this.GetMinReqRect();
			this.Size = minReqRect;
		}

		// Token: 0x06002D83 RID: 11651 RVA: 0x000D3A8C File Offset: 0x000D1C8C
		private void BoldDates(DateBoldEventArgs e)
		{
			int size = e.Size;
			e.DaysToBold = new int[size];
			SelectionRange displayRange = this.GetDisplayRange(false);
			int num = displayRange.Start.Month;
			int year = displayRange.Start.Year;
			int count = this.arrayOfDates.Count;
			for (int i = 0; i < count; i++)
			{
				DateTime t = (DateTime)this.arrayOfDates[i];
				if (DateTime.Compare(t, displayRange.Start) >= 0 && DateTime.Compare(t, displayRange.End) <= 0)
				{
					int month = t.Month;
					int year2 = t.Year;
					int num2 = (year2 == year) ? (month - num) : (month + year2 * 12 - year * 12 - num);
					e.DaysToBold[num2] |= 1 << t.Day - 1;
				}
			}
			num--;
			int j = 0;
			while (j < size)
			{
				e.DaysToBold[j] |= (this.monthsOfYear[num % 12] | this.datesToBoldMonthly);
				j++;
				num++;
			}
		}

		// Token: 0x06002D84 RID: 11652 RVA: 0x000D3BB4 File Offset: 0x000D1DB4
		private bool CompareDayAndMonth(DateTime t1, DateTime t2)
		{
			return t1.Day == t2.Day && t1.Month == t2.Month;
		}

		// Token: 0x06002D85 RID: 11653 RVA: 0x000D3BD8 File Offset: 0x000D1DD8
		protected override void CreateHandle()
		{
			if (!base.RecreatingHandle)
			{
				IntPtr userCookie = UnsafeNativeMethods.ThemingScope.Activate();
				try
				{
					SafeNativeMethods.InitCommonControlsEx(new NativeMethods.INITCOMMONCONTROLSEX
					{
						dwICC = 256
					});
				}
				finally
				{
					UnsafeNativeMethods.ThemingScope.Deactivate(userCookie);
				}
			}
			base.CreateHandle();
		}

		// Token: 0x06002D86 RID: 11654 RVA: 0x000D3C2C File Offset: 0x000D1E2C
		protected override void Dispose(bool disposing)
		{
			if (this.mdsBuffer != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(this.mdsBuffer);
				this.mdsBuffer = IntPtr.Zero;
			}
			base.Dispose(disposing);
		}

		// Token: 0x06002D87 RID: 11655 RVA: 0x000D3C5D File Offset: 0x000D1E5D
		private static string FormatDate(DateTime value)
		{
			return value.ToString("d", CultureInfo.CurrentCulture);
		}

		// Token: 0x06002D88 RID: 11656 RVA: 0x000D3C70 File Offset: 0x000D1E70
		public SelectionRange GetDisplayRange(bool visible)
		{
			if (visible)
			{
				return this.GetMonthRange(0);
			}
			return this.GetMonthRange(1);
		}

		// Token: 0x06002D89 RID: 11657 RVA: 0x000D3C84 File Offset: 0x000D1E84
		private MonthCalendar.HitArea GetHitArea(int hit)
		{
			if (hit <= 196608)
			{
				switch (hit)
				{
				case 65536:
					return MonthCalendar.HitArea.TitleBackground;
				case 65537:
					return MonthCalendar.HitArea.TitleMonth;
				case 65538:
					return MonthCalendar.HitArea.TitleYear;
				default:
					switch (hit)
					{
					case 131072:
						return MonthCalendar.HitArea.CalendarBackground;
					case 131073:
						return MonthCalendar.HitArea.Date;
					case 131074:
						return MonthCalendar.HitArea.DayOfWeek;
					case 131075:
						return MonthCalendar.HitArea.WeekNumbers;
					default:
						if (hit == 196608)
						{
							return MonthCalendar.HitArea.TodayLink;
						}
						break;
					}
					break;
				}
			}
			else if (hit <= 16908289)
			{
				if (hit == 16842755)
				{
					return MonthCalendar.HitArea.NextMonthButton;
				}
				if (hit == 16908289)
				{
					return MonthCalendar.HitArea.NextMonthDate;
				}
			}
			else
			{
				if (hit == 33619971)
				{
					return MonthCalendar.HitArea.PrevMonthButton;
				}
				if (hit == 33685505)
				{
					return MonthCalendar.HitArea.PrevMonthDate;
				}
			}
			return MonthCalendar.HitArea.Nowhere;
		}

		// Token: 0x06002D8A RID: 11658 RVA: 0x000D3D20 File Offset: 0x000D1F20
		private Size GetMinReqRect()
		{
			return this.GetMinReqRect(0, false, false);
		}

		// Token: 0x06002D8B RID: 11659 RVA: 0x000D3D2C File Offset: 0x000D1F2C
		private Size GetMinReqRect(int newDimensionLength, bool updateRows, bool updateCols)
		{
			Size singleMonthSize = this.SingleMonthSize;
			Size textExtent;
			using (WindowsFont windowsFont = WindowsFont.FromFont(this.Font))
			{
				textExtent = WindowsGraphicsCacheManager.MeasurementGraphics.GetTextExtent(DateTime.Now.ToShortDateString(), windowsFont);
			}
			int num = textExtent.Height + 4;
			int num2 = singleMonthSize.Height;
			if (this.ShowToday)
			{
				num2 -= num;
			}
			if (updateRows)
			{
				int num3 = (newDimensionLength - num + 6) / (num2 + 6);
				this.dimensions.Height = ((num3 < 1) ? 1 : num3);
			}
			if (updateCols)
			{
				int num4 = (newDimensionLength - this.scaledExtraPadding) / singleMonthSize.Width;
				this.dimensions.Width = ((num4 < 1) ? 1 : num4);
			}
			singleMonthSize.Width = (singleMonthSize.Width + 6) * this.dimensions.Width - 6;
			singleMonthSize.Height = (num2 + 6) * this.dimensions.Height - 6 + num;
			if (base.IsHandleCreated)
			{
				int num5 = (int)((long)base.SendMessage(4117, 0, 0));
				if (num5 > singleMonthSize.Width)
				{
					singleMonthSize.Width = num5;
				}
			}
			singleMonthSize.Width += this.scaledExtraPadding;
			singleMonthSize.Height += this.scaledExtraPadding;
			return singleMonthSize;
		}

		// Token: 0x06002D8C RID: 11660 RVA: 0x000D3E84 File Offset: 0x000D2084
		private SelectionRange GetMonthRange(int flag)
		{
			NativeMethods.SYSTEMTIMEARRAY systemtimearray = new NativeMethods.SYSTEMTIMEARRAY();
			SelectionRange selectionRange = new SelectionRange();
			UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4103, flag, systemtimearray);
			NativeMethods.SYSTEMTIME systemtime = new NativeMethods.SYSTEMTIME();
			systemtime.wYear = systemtimearray.wYear1;
			systemtime.wMonth = systemtimearray.wMonth1;
			systemtime.wDayOfWeek = systemtimearray.wDayOfWeek1;
			systemtime.wDay = systemtimearray.wDay1;
			selectionRange.Start = DateTimePicker.SysTimeToDateTime(systemtime);
			systemtime.wYear = systemtimearray.wYear2;
			systemtime.wMonth = systemtimearray.wMonth2;
			systemtime.wDayOfWeek = systemtimearray.wDayOfWeek2;
			systemtime.wDay = systemtimearray.wDay2;
			selectionRange.End = DateTimePicker.SysTimeToDateTime(systemtime);
			return selectionRange;
		}

		// Token: 0x06002D8D RID: 11661 RVA: 0x000D3F38 File Offset: 0x000D2138
		private int GetPreferredHeight(int height, bool updateRows)
		{
			return this.GetMinReqRect(height, updateRows, false).Height;
		}

		// Token: 0x06002D8E RID: 11662 RVA: 0x000D3F58 File Offset: 0x000D2158
		private int GetPreferredWidth(int width, bool updateCols)
		{
			return this.GetMinReqRect(width, false, updateCols).Width;
		}

		// Token: 0x06002D8F RID: 11663 RVA: 0x000D3F78 File Offset: 0x000D2178
		public MonthCalendar.HitTestInfo HitTest(int x, int y)
		{
			NativeMethods.MCHITTESTINFO mchittestinfo = new NativeMethods.MCHITTESTINFO();
			mchittestinfo.pt_x = x;
			mchittestinfo.pt_y = y;
			mchittestinfo.cbSize = Marshal.SizeOf(typeof(NativeMethods.MCHITTESTINFO));
			UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4110, 0, mchittestinfo);
			MonthCalendar.HitArea hitArea = this.GetHitArea(mchittestinfo.uHit);
			if (MonthCalendar.HitTestInfo.HitAreaHasValidDateTime(hitArea))
			{
				NativeMethods.SYSTEMTIME systemtime = new NativeMethods.SYSTEMTIME();
				systemtime.wYear = mchittestinfo.st_wYear;
				systemtime.wMonth = mchittestinfo.st_wMonth;
				systemtime.wDayOfWeek = mchittestinfo.st_wDayOfWeek;
				systemtime.wDay = mchittestinfo.st_wDay;
				systemtime.wHour = mchittestinfo.st_wHour;
				systemtime.wMinute = mchittestinfo.st_wMinute;
				systemtime.wSecond = mchittestinfo.st_wSecond;
				systemtime.wMilliseconds = mchittestinfo.st_wMilliseconds;
				return new MonthCalendar.HitTestInfo(new Point(mchittestinfo.pt_x, mchittestinfo.pt_y), hitArea, DateTimePicker.SysTimeToDateTime(systemtime));
			}
			return new MonthCalendar.HitTestInfo(new Point(mchittestinfo.pt_x, mchittestinfo.pt_y), hitArea);
		}

		// Token: 0x06002D90 RID: 11664 RVA: 0x000D407A File Offset: 0x000D227A
		public MonthCalendar.HitTestInfo HitTest(Point point)
		{
			return this.HitTest(point.X, point.Y);
		}

		// Token: 0x06002D91 RID: 11665 RVA: 0x000D4090 File Offset: 0x000D2290
		protected override bool IsInputKey(Keys keyData)
		{
			if ((keyData & Keys.Alt) == Keys.Alt)
			{
				return false;
			}
			Keys keys = keyData & Keys.KeyCode;
			return keys - Keys.Prior <= 3 || base.IsInputKey(keyData);
		}

		// Token: 0x06002D92 RID: 11666 RVA: 0x000D40C8 File Offset: 0x000D22C8
		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			this.SetSelRange(this.selectionStart, this.selectionEnd);
			if (this.maxSelectionCount != 7)
			{
				base.SendMessage(4100, this.maxSelectionCount, 0);
			}
			this.AdjustSize();
			if (this.todayDateSet)
			{
				NativeMethods.SYSTEMTIME lParam = DateTimePicker.DateTimeToSysTime(this.todayDate);
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4108, 0, lParam);
			}
			this.SetControlColor(1, this.ForeColor);
			this.SetControlColor(4, this.BackColor);
			this.SetControlColor(2, this.titleBackColor);
			this.SetControlColor(3, this.titleForeColor);
			this.SetControlColor(5, this.trailingForeColor);
			int lparam;
			if (this.firstDayOfWeek == Day.Default)
			{
				lparam = 4108;
			}
			else
			{
				lparam = (int)this.firstDayOfWeek;
			}
			base.SendMessage(4111, 0, lparam);
			this.SetRange();
			if (this.scrollChange != 0)
			{
				base.SendMessage(4116, this.scrollChange, 0);
			}
			SystemEvents.UserPreferenceChanged += this.MarshaledUserPreferenceChanged;
		}

		// Token: 0x06002D93 RID: 11667 RVA: 0x000D41D6 File Offset: 0x000D23D6
		protected override void OnHandleDestroyed(EventArgs e)
		{
			SystemEvents.UserPreferenceChanged -= this.MarshaledUserPreferenceChanged;
			base.OnHandleDestroyed(e);
		}

		// Token: 0x06002D94 RID: 11668 RVA: 0x000D41F0 File Offset: 0x000D23F0
		protected virtual void OnDateChanged(DateRangeEventArgs drevent)
		{
			if (this.onDateChanged != null)
			{
				this.onDateChanged(this, drevent);
			}
		}

		// Token: 0x06002D95 RID: 11669 RVA: 0x000D4207 File Offset: 0x000D2407
		protected virtual void OnDateSelected(DateRangeEventArgs drevent)
		{
			if (this.onDateSelected != null)
			{
				this.onDateSelected(this, drevent);
			}
		}

		// Token: 0x06002D96 RID: 11670 RVA: 0x000D421E File Offset: 0x000D241E
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.AdjustSize();
		}

		// Token: 0x06002D97 RID: 11671 RVA: 0x000D422D File Offset: 0x000D242D
		protected override void OnForeColorChanged(EventArgs e)
		{
			base.OnForeColorChanged(e);
			this.SetControlColor(1, this.ForeColor);
		}

		// Token: 0x06002D98 RID: 11672 RVA: 0x000D4243 File Offset: 0x000D2443
		protected override void OnBackColorChanged(EventArgs e)
		{
			base.OnBackColorChanged(e);
			this.SetControlColor(4, this.BackColor);
		}

		// Token: 0x06002D99 RID: 11673 RVA: 0x000D4259 File Offset: 0x000D2459
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void OnRightToLeftLayoutChanged(EventArgs e)
		{
			if (base.GetAnyDisposingInHierarchy())
			{
				return;
			}
			if (this.RightToLeft == RightToLeft.Yes)
			{
				base.RecreateHandle();
			}
			if (this.onRightToLeftLayoutChanged != null)
			{
				this.onRightToLeftLayoutChanged(this, e);
			}
		}

		// Token: 0x06002D9A RID: 11674 RVA: 0x000D4288 File Offset: 0x000D2488
		public void RemoveAllAnnuallyBoldedDates()
		{
			this.annualArrayOfDates.Clear();
			for (int i = 0; i < 12; i++)
			{
				this.monthsOfYear[i] = 0;
			}
		}

		// Token: 0x06002D9B RID: 11675 RVA: 0x000D42B6 File Offset: 0x000D24B6
		public void RemoveAllBoldedDates()
		{
			this.arrayOfDates.Clear();
		}

		// Token: 0x06002D9C RID: 11676 RVA: 0x000D42C3 File Offset: 0x000D24C3
		public void RemoveAllMonthlyBoldedDates()
		{
			this.monthlyArrayOfDates.Clear();
			this.datesToBoldMonthly = 0;
		}

		// Token: 0x06002D9D RID: 11677 RVA: 0x000D42D8 File Offset: 0x000D24D8
		public void RemoveAnnuallyBoldedDate(DateTime date)
		{
			int num = this.annualArrayOfDates.Count;
			int i;
			for (i = 0; i < num; i++)
			{
				if (this.CompareDayAndMonth((DateTime)this.annualArrayOfDates[i], date))
				{
					this.annualArrayOfDates.RemoveAt(i);
					break;
				}
			}
			num--;
			for (int j = i; j < num; j++)
			{
				if (this.CompareDayAndMonth((DateTime)this.annualArrayOfDates[j], date))
				{
					return;
				}
			}
			this.monthsOfYear[date.Month - 1] &= ~(1 << date.Day - 1);
		}

		// Token: 0x06002D9E RID: 11678 RVA: 0x000D4378 File Offset: 0x000D2578
		public void RemoveBoldedDate(DateTime date)
		{
			int count = this.arrayOfDates.Count;
			for (int i = 0; i < count; i++)
			{
				if (DateTime.Compare(((DateTime)this.arrayOfDates[i]).Date, date.Date) == 0)
				{
					this.arrayOfDates.RemoveAt(i);
					base.Invalidate();
					return;
				}
			}
		}

		// Token: 0x06002D9F RID: 11679 RVA: 0x000D43D8 File Offset: 0x000D25D8
		public void RemoveMonthlyBoldedDate(DateTime date)
		{
			int num = this.monthlyArrayOfDates.Count;
			int i;
			for (i = 0; i < num; i++)
			{
				if (this.CompareDayAndMonth((DateTime)this.monthlyArrayOfDates[i], date))
				{
					this.monthlyArrayOfDates.RemoveAt(i);
					break;
				}
			}
			num--;
			for (int j = i; j < num; j++)
			{
				if (this.CompareDayAndMonth((DateTime)this.monthlyArrayOfDates[j], date))
				{
					return;
				}
			}
			this.datesToBoldMonthly &= ~(1 << date.Day - 1);
		}

		// Token: 0x06002DA0 RID: 11680 RVA: 0x000D446C File Offset: 0x000D266C
		private void ResetAnnuallyBoldedDates()
		{
			this.annualArrayOfDates.Clear();
		}

		// Token: 0x06002DA1 RID: 11681 RVA: 0x000D42B6 File Offset: 0x000D24B6
		private void ResetBoldedDates()
		{
			this.arrayOfDates.Clear();
		}

		// Token: 0x06002DA2 RID: 11682 RVA: 0x000D4479 File Offset: 0x000D2679
		private void ResetCalendarDimensions()
		{
			this.CalendarDimensions = new Size(1, 1);
		}

		// Token: 0x06002DA3 RID: 11683 RVA: 0x000D4488 File Offset: 0x000D2688
		private void ResetMaxDate()
		{
			this.MaxDate = DateTime.MaxValue;
		}

		// Token: 0x06002DA4 RID: 11684 RVA: 0x000D4495 File Offset: 0x000D2695
		private void ResetMinDate()
		{
			this.MinDate = DateTime.MinValue;
		}

		// Token: 0x06002DA5 RID: 11685 RVA: 0x000D44A2 File Offset: 0x000D26A2
		private void ResetMonthlyBoldedDates()
		{
			this.monthlyArrayOfDates.Clear();
		}

		// Token: 0x06002DA6 RID: 11686 RVA: 0x000D44AF File Offset: 0x000D26AF
		private void ResetSelectionRange()
		{
			this.SetSelectionRange(this.Now, this.Now);
		}

		// Token: 0x06002DA7 RID: 11687 RVA: 0x000D44C3 File Offset: 0x000D26C3
		private void ResetTrailingForeColor()
		{
			this.TrailingForeColor = MonthCalendar.DEFAULT_TRAILING_FORE_COLOR;
		}

		// Token: 0x06002DA8 RID: 11688 RVA: 0x000D44D0 File Offset: 0x000D26D0
		private void ResetTitleForeColor()
		{
			this.TitleForeColor = MonthCalendar.DEFAULT_TITLE_FORE_COLOR;
		}

		// Token: 0x06002DA9 RID: 11689 RVA: 0x000D44DD File Offset: 0x000D26DD
		private void ResetTitleBackColor()
		{
			this.TitleBackColor = MonthCalendar.DEFAULT_TITLE_BACK_COLOR;
		}

		// Token: 0x06002DAA RID: 11690 RVA: 0x000D44EA File Offset: 0x000D26EA
		private void ResetTodayDate()
		{
			this.todayDateSet = false;
			this.UpdateTodayDate();
		}

		// Token: 0x06002DAB RID: 11691 RVA: 0x000D44FC File Offset: 0x000D26FC
		private IntPtr RequestBuffer(int reqSize)
		{
			int num = 4;
			if (reqSize * num > this.mdsBufferSize)
			{
				if (this.mdsBuffer != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(this.mdsBuffer);
					this.mdsBuffer = IntPtr.Zero;
				}
				float num2 = (float)(reqSize - 1) / 12f;
				int num3 = (int)(num2 + 1f) * 12;
				this.mdsBufferSize = num3 * num;
				this.mdsBuffer = Marshal.AllocHGlobal(this.mdsBufferSize);
				return this.mdsBuffer;
			}
			return this.mdsBuffer;
		}

		// Token: 0x06002DAC RID: 11692 RVA: 0x000D457C File Offset: 0x000D277C
		protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
		{
			Rectangle bounds = base.Bounds;
			Size maxWindowTrackSize = SystemInformation.MaxWindowTrackSize;
			bool flag = !DpiHelper.EnableMonthCalendarHighDpiImprovements || !base.IsCurrentlyBeingScaled;
			if (width != bounds.Width)
			{
				if (width > maxWindowTrackSize.Width)
				{
					width = maxWindowTrackSize.Width;
				}
				width = this.GetPreferredWidth(width, flag);
			}
			if (height != bounds.Height)
			{
				if (height > maxWindowTrackSize.Height)
				{
					height = maxWindowTrackSize.Height;
				}
				height = this.GetPreferredHeight(height, flag);
			}
			base.SetBoundsCore(x, y, width, height, specified);
		}

		// Token: 0x06002DAD RID: 11693 RVA: 0x000D4608 File Offset: 0x000D2808
		private void SetControlColor(int colorIndex, Color value)
		{
			if (base.IsHandleCreated)
			{
				base.SendMessage(4106, colorIndex, ColorTranslator.ToWin32(value));
			}
		}

		// Token: 0x06002DAE RID: 11694 RVA: 0x000D4625 File Offset: 0x000D2825
		private void SetRange()
		{
			this.SetRange(DateTimePicker.EffectiveMinDate(this.minDate), DateTimePicker.EffectiveMaxDate(this.maxDate));
		}

		// Token: 0x06002DAF RID: 11695 RVA: 0x000D4644 File Offset: 0x000D2844
		private void SetRange(DateTime minDate, DateTime maxDate)
		{
			if (this.selectionStart < minDate)
			{
				this.selectionStart = minDate;
			}
			if (this.selectionStart > maxDate)
			{
				this.selectionStart = maxDate;
			}
			if (this.selectionEnd < minDate)
			{
				this.selectionEnd = minDate;
			}
			if (this.selectionEnd > maxDate)
			{
				this.selectionEnd = maxDate;
			}
			this.SetSelRange(this.selectionStart, this.selectionEnd);
			if (base.IsHandleCreated)
			{
				int num = 0;
				NativeMethods.SYSTEMTIMEARRAY systemtimearray = new NativeMethods.SYSTEMTIMEARRAY();
				num |= 3;
				NativeMethods.SYSTEMTIME systemtime = DateTimePicker.DateTimeToSysTime(minDate);
				systemtimearray.wYear1 = systemtime.wYear;
				systemtimearray.wMonth1 = systemtime.wMonth;
				systemtimearray.wDayOfWeek1 = systemtime.wDayOfWeek;
				systemtimearray.wDay1 = systemtime.wDay;
				systemtime = DateTimePicker.DateTimeToSysTime(maxDate);
				systemtimearray.wYear2 = systemtime.wYear;
				systemtimearray.wMonth2 = systemtime.wMonth;
				systemtimearray.wDayOfWeek2 = systemtime.wDayOfWeek;
				systemtimearray.wDay2 = systemtime.wDay;
				if ((int)UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4114, num, systemtimearray) == 0)
				{
					throw new InvalidOperationException(SR.GetString("MonthCalendarRange", new object[]
					{
						minDate.ToShortDateString(),
						maxDate.ToShortDateString()
					}));
				}
			}
		}

		// Token: 0x06002DB0 RID: 11696 RVA: 0x000D4788 File Offset: 0x000D2988
		public void SetCalendarDimensions(int x, int y)
		{
			if (x < 1)
			{
				throw new ArgumentOutOfRangeException("x", SR.GetString("MonthCalendarInvalidDimensions", new object[]
				{
					x.ToString("D", CultureInfo.CurrentCulture),
					y.ToString("D", CultureInfo.CurrentCulture)
				}));
			}
			if (y < 1)
			{
				throw new ArgumentOutOfRangeException("y", SR.GetString("MonthCalendarInvalidDimensions", new object[]
				{
					x.ToString("D", CultureInfo.CurrentCulture),
					y.ToString("D", CultureInfo.CurrentCulture)
				}));
			}
			while (x * y > 12)
			{
				if (x > y)
				{
					x--;
				}
				else
				{
					y--;
				}
			}
			if (this.dimensions.Width != x || this.dimensions.Height != y)
			{
				this.dimensions.Width = x;
				this.dimensions.Height = y;
				this.AdjustSize();
			}
		}

		// Token: 0x06002DB1 RID: 11697 RVA: 0x000D4874 File Offset: 0x000D2A74
		public void SetDate(DateTime date)
		{
			if (date.Ticks < this.minDate.Ticks)
			{
				throw new ArgumentOutOfRangeException("date", SR.GetString("InvalidLowBoundArgumentEx", new object[]
				{
					"date",
					MonthCalendar.FormatDate(date),
					"MinDate"
				}));
			}
			if (date.Ticks > this.maxDate.Ticks)
			{
				throw new ArgumentOutOfRangeException("date", SR.GetString("InvalidHighBoundArgumentEx", new object[]
				{
					"date",
					MonthCalendar.FormatDate(date),
					"MaxDate"
				}));
			}
			this.SetSelectionRange(date, date);
		}

		// Token: 0x06002DB2 RID: 11698 RVA: 0x000D491C File Offset: 0x000D2B1C
		public void SetSelectionRange(DateTime date1, DateTime date2)
		{
			if (date1.Ticks < this.minDate.Ticks)
			{
				throw new ArgumentOutOfRangeException("date1", SR.GetString("InvalidLowBoundArgumentEx", new object[]
				{
					"SelectionStart",
					MonthCalendar.FormatDate(date1),
					"MinDate"
				}));
			}
			if (date1.Ticks > this.maxDate.Ticks)
			{
				throw new ArgumentOutOfRangeException("date1", SR.GetString("InvalidHighBoundArgumentEx", new object[]
				{
					"SelectionEnd",
					MonthCalendar.FormatDate(date1),
					"MaxDate"
				}));
			}
			if (date2.Ticks < this.minDate.Ticks)
			{
				throw new ArgumentOutOfRangeException("date2", SR.GetString("InvalidLowBoundArgumentEx", new object[]
				{
					"SelectionStart",
					MonthCalendar.FormatDate(date2),
					"MinDate"
				}));
			}
			if (date2.Ticks > this.maxDate.Ticks)
			{
				throw new ArgumentOutOfRangeException("date2", SR.GetString("InvalidHighBoundArgumentEx", new object[]
				{
					"SelectionEnd",
					MonthCalendar.FormatDate(date2),
					"MaxDate"
				}));
			}
			if (date1 > date2)
			{
				date2 = date1;
			}
			if ((date2 - date1).Days >= this.maxSelectionCount)
			{
				if (date1.Ticks == this.selectionStart.Ticks)
				{
					date1 = date2.AddDays((double)(1 - this.maxSelectionCount));
				}
				else
				{
					date2 = date1.AddDays((double)(this.maxSelectionCount - 1));
				}
			}
			this.SetSelRange(date1, date2);
		}

		// Token: 0x06002DB3 RID: 11699 RVA: 0x000D4AB0 File Offset: 0x000D2CB0
		private void SetSelRange(DateTime lower, DateTime upper)
		{
			bool flag = false;
			if (this.selectionStart != lower || this.selectionEnd != upper)
			{
				flag = true;
				this.selectionStart = lower;
				this.selectionEnd = upper;
			}
			if (base.IsHandleCreated)
			{
				NativeMethods.SYSTEMTIMEARRAY systemtimearray = new NativeMethods.SYSTEMTIMEARRAY();
				NativeMethods.SYSTEMTIME systemtime = DateTimePicker.DateTimeToSysTime(lower);
				systemtimearray.wYear1 = systemtime.wYear;
				systemtimearray.wMonth1 = systemtime.wMonth;
				systemtimearray.wDayOfWeek1 = systemtime.wDayOfWeek;
				systemtimearray.wDay1 = systemtime.wDay;
				systemtime = DateTimePicker.DateTimeToSysTime(upper);
				systemtimearray.wYear2 = systemtime.wYear;
				systemtimearray.wMonth2 = systemtime.wMonth;
				systemtimearray.wDayOfWeek2 = systemtime.wDayOfWeek;
				systemtimearray.wDay2 = systemtime.wDay;
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4102, 0, systemtimearray);
			}
			if (flag)
			{
				this.OnDateChanged(new DateRangeEventArgs(lower, upper));
			}
		}

		// Token: 0x06002DB4 RID: 11700 RVA: 0x000D4B93 File Offset: 0x000D2D93
		private bool ShouldSerializeAnnuallyBoldedDates()
		{
			return this.annualArrayOfDates.Count > 0;
		}

		// Token: 0x06002DB5 RID: 11701 RVA: 0x000D4BA3 File Offset: 0x000D2DA3
		private bool ShouldSerializeBoldedDates()
		{
			return this.arrayOfDates.Count > 0;
		}

		// Token: 0x06002DB6 RID: 11702 RVA: 0x000D4BB3 File Offset: 0x000D2DB3
		private bool ShouldSerializeCalendarDimensions()
		{
			return !this.dimensions.Equals(new Size(1, 1));
		}

		// Token: 0x06002DB7 RID: 11703 RVA: 0x000D4BD8 File Offset: 0x000D2DD8
		private bool ShouldSerializeTrailingForeColor()
		{
			return !this.TrailingForeColor.Equals(MonthCalendar.DEFAULT_TRAILING_FORE_COLOR);
		}

		// Token: 0x06002DB8 RID: 11704 RVA: 0x000D4C08 File Offset: 0x000D2E08
		private bool ShouldSerializeTitleForeColor()
		{
			return !this.TitleForeColor.Equals(MonthCalendar.DEFAULT_TITLE_FORE_COLOR);
		}

		// Token: 0x06002DB9 RID: 11705 RVA: 0x000D4C38 File Offset: 0x000D2E38
		private bool ShouldSerializeTitleBackColor()
		{
			return !this.TitleBackColor.Equals(MonthCalendar.DEFAULT_TITLE_BACK_COLOR);
		}

		// Token: 0x06002DBA RID: 11706 RVA: 0x000D4C66 File Offset: 0x000D2E66
		private bool ShouldSerializeMonthlyBoldedDates()
		{
			return this.monthlyArrayOfDates.Count > 0;
		}

		// Token: 0x06002DBB RID: 11707 RVA: 0x000D4C76 File Offset: 0x000D2E76
		private bool ShouldSerializeMaxDate()
		{
			return this.maxDate != DateTimePicker.MaximumDateTime && this.maxDate != DateTime.MaxValue;
		}

		// Token: 0x06002DBC RID: 11708 RVA: 0x000D4C9C File Offset: 0x000D2E9C
		private bool ShouldSerializeMinDate()
		{
			return this.minDate != DateTimePicker.MinimumDateTime && this.minDate != DateTime.MinValue;
		}

		// Token: 0x06002DBD RID: 11709 RVA: 0x000D4CC2 File Offset: 0x000D2EC2
		private bool ShouldSerializeSelectionRange()
		{
			return !DateTime.Equals(this.selectionEnd, this.selectionStart);
		}

		// Token: 0x06002DBE RID: 11710 RVA: 0x000D3882 File Offset: 0x000D1A82
		private bool ShouldSerializeTodayDate()
		{
			return this.todayDateSet;
		}

		// Token: 0x06002DBF RID: 11711 RVA: 0x000D4CD8 File Offset: 0x000D2ED8
		public override string ToString()
		{
			string str = base.ToString();
			return str + ", " + this.SelectionRange.ToString();
		}

		// Token: 0x06002DC0 RID: 11712 RVA: 0x000D4D02 File Offset: 0x000D2F02
		public void UpdateBoldedDates()
		{
			base.RecreateHandle();
		}

		// Token: 0x06002DC1 RID: 11713 RVA: 0x000D4D0C File Offset: 0x000D2F0C
		private void UpdateTodayDate()
		{
			if (base.IsHandleCreated)
			{
				NativeMethods.SYSTEMTIME lParam = null;
				if (this.todayDateSet)
				{
					lParam = DateTimePicker.DateTimeToSysTime(this.todayDate);
				}
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4108, 0, lParam);
			}
		}

		// Token: 0x06002DC2 RID: 11714 RVA: 0x000D4D50 File Offset: 0x000D2F50
		private void MarshaledUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs pref)
		{
			try
			{
				base.BeginInvoke(new UserPreferenceChangedEventHandler(this.UserPreferenceChanged), new object[]
				{
					sender,
					pref
				});
			}
			catch (InvalidOperationException)
			{
			}
		}

		// Token: 0x06002DC3 RID: 11715 RVA: 0x000A3CA8 File Offset: 0x000A1EA8
		private void UserPreferenceChanged(object sender, UserPreferenceChangedEventArgs pref)
		{
			if (pref.Category == UserPreferenceCategory.Locale)
			{
				base.RecreateHandle();
			}
		}

		// Token: 0x06002DC4 RID: 11716 RVA: 0x000D4D94 File Offset: 0x000D2F94
		private void WmDateChanged(ref Message m)
		{
			NativeMethods.NMSELCHANGE nmselchange = (NativeMethods.NMSELCHANGE)m.GetLParam(typeof(NativeMethods.NMSELCHANGE));
			DateTime start = this.selectionStart = DateTimePicker.SysTimeToDateTime(nmselchange.stSelStart);
			DateTime end = this.selectionEnd = DateTimePicker.SysTimeToDateTime(nmselchange.stSelEnd);
			if (AccessibilityImprovements.Level1)
			{
				base.AccessibilityNotifyClients(AccessibleEvents.NameChange, -1);
				base.AccessibilityNotifyClients(AccessibleEvents.ValueChange, -1);
			}
			if (start.Ticks < this.minDate.Ticks || end.Ticks < this.minDate.Ticks)
			{
				this.SetSelRange(this.minDate, this.minDate);
			}
			else if (start.Ticks > this.maxDate.Ticks || end.Ticks > this.maxDate.Ticks)
			{
				this.SetSelRange(this.maxDate, this.maxDate);
			}
			this.OnDateChanged(new DateRangeEventArgs(start, end));
		}

		// Token: 0x06002DC5 RID: 11717 RVA: 0x000D4E84 File Offset: 0x000D3084
		private void WmDateBold(ref Message m)
		{
			NativeMethods.NMDAYSTATE nmdaystate = (NativeMethods.NMDAYSTATE)m.GetLParam(typeof(NativeMethods.NMDAYSTATE));
			DateTime start = DateTimePicker.SysTimeToDateTime(nmdaystate.stStart);
			DateBoldEventArgs dateBoldEventArgs = new DateBoldEventArgs(start, nmdaystate.cDayState);
			this.BoldDates(dateBoldEventArgs);
			this.mdsBuffer = this.RequestBuffer(dateBoldEventArgs.Size);
			Marshal.Copy(dateBoldEventArgs.DaysToBold, 0, this.mdsBuffer, dateBoldEventArgs.Size);
			nmdaystate.prgDayState = this.mdsBuffer;
			Marshal.StructureToPtr(nmdaystate, m.LParam, false);
		}

		// Token: 0x06002DC6 RID: 11718 RVA: 0x000D4F0C File Offset: 0x000D310C
		private void WmCalViewChanged(ref Message m)
		{
			NativeMethods.NMVIEWCHANGE nmviewchange = (NativeMethods.NMVIEWCHANGE)m.GetLParam(typeof(NativeMethods.NMVIEWCHANGE));
			if (this.mcCurView != (NativeMethods.MONTCALENDAR_VIEW_MODE)nmviewchange.uNewView)
			{
				this.mcOldView = this.mcCurView;
				this.mcCurView = (NativeMethods.MONTCALENDAR_VIEW_MODE)nmviewchange.uNewView;
				if (AccessibilityImprovements.Level1)
				{
					base.AccessibilityNotifyClients(AccessibleEvents.ValueChange, -1);
					base.AccessibilityNotifyClients(AccessibleEvents.NameChange, -1);
				}
			}
		}

		// Token: 0x06002DC7 RID: 11719 RVA: 0x000D4F74 File Offset: 0x000D3174
		private void WmDateSelected(ref Message m)
		{
			NativeMethods.NMSELCHANGE nmselchange = (NativeMethods.NMSELCHANGE)m.GetLParam(typeof(NativeMethods.NMSELCHANGE));
			DateTime start = this.selectionStart = DateTimePicker.SysTimeToDateTime(nmselchange.stSelStart);
			DateTime end = this.selectionEnd = DateTimePicker.SysTimeToDateTime(nmselchange.stSelEnd);
			if (AccessibilityImprovements.Level1)
			{
				base.AccessibilityNotifyClients(AccessibleEvents.NameChange, -1);
				base.AccessibilityNotifyClients(AccessibleEvents.ValueChange, -1);
			}
			if (start.Ticks < this.minDate.Ticks || end.Ticks < this.minDate.Ticks)
			{
				this.SetSelRange(this.minDate, this.minDate);
			}
			else if (start.Ticks > this.maxDate.Ticks || end.Ticks > this.maxDate.Ticks)
			{
				this.SetSelRange(this.maxDate, this.maxDate);
			}
			this.OnDateSelected(new DateRangeEventArgs(start, end));
		}

		// Token: 0x06002DC8 RID: 11720 RVA: 0x000D5063 File Offset: 0x000D3263
		private void WmGetDlgCode(ref Message m)
		{
			m.Result = (IntPtr)1;
		}

		// Token: 0x06002DC9 RID: 11721 RVA: 0x000D5074 File Offset: 0x000D3274
		private void WmReflectCommand(ref Message m)
		{
			if (m.HWnd == base.Handle)
			{
				NativeMethods.NMHDR nmhdr = (NativeMethods.NMHDR)m.GetLParam(typeof(NativeMethods.NMHDR));
				switch (nmhdr.code)
				{
				case -750:
					if (AccessibilityImprovements.Level1)
					{
						this.WmCalViewChanged(ref m);
					}
					break;
				case -749:
					this.WmDateChanged(ref m);
					return;
				case -748:
					break;
				case -747:
					this.WmDateBold(ref m);
					return;
				case -746:
					this.WmDateSelected(ref m);
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x06002DCA RID: 11722 RVA: 0x000D50F8 File Offset: 0x000D32F8
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg <= 135)
			{
				if (msg != 2)
				{
					if (msg == 135)
					{
						this.WmGetDlgCode(ref m);
						return;
					}
				}
				else
				{
					if (MonthCalendar.restrictUnmanagedCode == true && this.nativeWndProcCount > 0)
					{
						throw new InvalidOperationException();
					}
					base.WndProc(ref m);
					return;
				}
			}
			else if (msg != 513)
			{
				if (msg == 8270)
				{
					this.WmReflectCommand(ref m);
					base.WndProc(ref m);
					return;
				}
			}
			else
			{
				this.FocusInternal();
				if (!base.ValidationCancelled)
				{
					base.WndProc(ref m);
					return;
				}
				return;
			}
			base.WndProc(ref m);
		}

		// Token: 0x06002DCB RID: 11723 RVA: 0x000D51A0 File Offset: 0x000D33A0
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void DefWndProc(ref Message m)
		{
			if (MonthCalendar.restrictUnmanagedCode == true)
			{
				this.nativeWndProcCount++;
				try
				{
					base.DefWndProc(ref m);
				}
				finally
				{
					this.nativeWndProcCount--;
				}
				return;
			}
			base.DefWndProc(ref m);
		}

		// Token: 0x04001353 RID: 4947
		private const long DAYS_TO_1601 = 548229L;

		// Token: 0x04001354 RID: 4948
		private const long DAYS_TO_10000 = 3615900L;

		// Token: 0x04001355 RID: 4949
		private static readonly Color DEFAULT_TITLE_BACK_COLOR = SystemColors.ActiveCaption;

		// Token: 0x04001356 RID: 4950
		private static readonly Color DEFAULT_TITLE_FORE_COLOR = SystemColors.ActiveCaptionText;

		// Token: 0x04001357 RID: 4951
		private static readonly Color DEFAULT_TRAILING_FORE_COLOR = SystemColors.GrayText;

		// Token: 0x04001358 RID: 4952
		private const int MINIMUM_ALLOC_SIZE = 12;

		// Token: 0x04001359 RID: 4953
		private const int MONTHS_IN_YEAR = 12;

		// Token: 0x0400135A RID: 4954
		private const int INSERT_WIDTH_SIZE = 6;

		// Token: 0x0400135B RID: 4955
		private const int INSERT_HEIGHT_SIZE = 6;

		// Token: 0x0400135C RID: 4956
		private const Day DEFAULT_FIRST_DAY_OF_WEEK = Day.Default;

		// Token: 0x0400135D RID: 4957
		private const int DEFAULT_MAX_SELECTION_COUNT = 7;

		// Token: 0x0400135E RID: 4958
		private const int DEFAULT_SCROLL_CHANGE = 0;

		// Token: 0x0400135F RID: 4959
		private const int UNIQUE_DATE = 0;

		// Token: 0x04001360 RID: 4960
		private const int ANNUAL_DATE = 1;

		// Token: 0x04001361 RID: 4961
		private const int MONTHLY_DATE = 2;

		// Token: 0x04001362 RID: 4962
		private static readonly Size DefaultSingleMonthSize = new Size(176, 153);

		// Token: 0x04001363 RID: 4963
		private const int MaxScrollChange = 20000;

		// Token: 0x04001364 RID: 4964
		private const int ExtraPadding = 2;

		// Token: 0x04001365 RID: 4965
		private int scaledExtraPadding = 2;

		// Token: 0x04001366 RID: 4966
		private IntPtr mdsBuffer = IntPtr.Zero;

		// Token: 0x04001367 RID: 4967
		private int mdsBufferSize;

		// Token: 0x04001368 RID: 4968
		private Color titleBackColor = MonthCalendar.DEFAULT_TITLE_BACK_COLOR;

		// Token: 0x04001369 RID: 4969
		private Color titleForeColor = MonthCalendar.DEFAULT_TITLE_FORE_COLOR;

		// Token: 0x0400136A RID: 4970
		private Color trailingForeColor = MonthCalendar.DEFAULT_TRAILING_FORE_COLOR;

		// Token: 0x0400136B RID: 4971
		private bool showToday = true;

		// Token: 0x0400136C RID: 4972
		private bool showTodayCircle = true;

		// Token: 0x0400136D RID: 4973
		private bool showWeekNumbers;

		// Token: 0x0400136E RID: 4974
		private bool rightToLeftLayout;

		// Token: 0x0400136F RID: 4975
		private Size dimensions = new Size(1, 1);

		// Token: 0x04001370 RID: 4976
		private int maxSelectionCount = 7;

		// Token: 0x04001371 RID: 4977
		private DateTime maxDate = DateTime.MaxValue;

		// Token: 0x04001372 RID: 4978
		private DateTime minDate = DateTime.MinValue;

		// Token: 0x04001373 RID: 4979
		private int scrollChange;

		// Token: 0x04001374 RID: 4980
		private bool todayDateSet;

		// Token: 0x04001375 RID: 4981
		private DateTime todayDate = DateTime.Now.Date;

		// Token: 0x04001376 RID: 4982
		private DateTime selectionStart;

		// Token: 0x04001377 RID: 4983
		private DateTime selectionEnd;

		// Token: 0x04001378 RID: 4984
		private Day firstDayOfWeek = Day.Default;

		// Token: 0x04001379 RID: 4985
		private NativeMethods.MONTCALENDAR_VIEW_MODE mcCurView;

		// Token: 0x0400137A RID: 4986
		private NativeMethods.MONTCALENDAR_VIEW_MODE mcOldView;

		// Token: 0x0400137B RID: 4987
		private int[] monthsOfYear = new int[12];

		// Token: 0x0400137C RID: 4988
		private int datesToBoldMonthly;

		// Token: 0x0400137D RID: 4989
		private ArrayList arrayOfDates = new ArrayList();

		// Token: 0x0400137E RID: 4990
		private ArrayList annualArrayOfDates = new ArrayList();

		// Token: 0x0400137F RID: 4991
		private ArrayList monthlyArrayOfDates = new ArrayList();

		// Token: 0x04001380 RID: 4992
		private DateRangeEventHandler onDateChanged;

		// Token: 0x04001381 RID: 4993
		private DateRangeEventHandler onDateSelected;

		// Token: 0x04001382 RID: 4994
		private EventHandler onRightToLeftLayoutChanged;

		// Token: 0x04001383 RID: 4995
		private int nativeWndProcCount;

		// Token: 0x04001384 RID: 4996
		private static bool? restrictUnmanagedCode;

		// Token: 0x02000621 RID: 1569
		public sealed class HitTestInfo
		{
			// Token: 0x06005E38 RID: 24120 RVA: 0x00186FFB File Offset: 0x001851FB
			internal HitTestInfo(Point pt, MonthCalendar.HitArea area, DateTime time)
			{
				this.point = pt;
				this.hitArea = area;
				this.time = time;
			}

			// Token: 0x06005E39 RID: 24121 RVA: 0x00187018 File Offset: 0x00185218
			internal HitTestInfo(Point pt, MonthCalendar.HitArea area)
			{
				this.point = pt;
				this.hitArea = area;
			}

			// Token: 0x1700169E RID: 5790
			// (get) Token: 0x06005E3A RID: 24122 RVA: 0x0018702E File Offset: 0x0018522E
			public Point Point
			{
				get
				{
					return this.point;
				}
			}

			// Token: 0x1700169F RID: 5791
			// (get) Token: 0x06005E3B RID: 24123 RVA: 0x00187036 File Offset: 0x00185236
			public MonthCalendar.HitArea HitArea
			{
				get
				{
					return this.hitArea;
				}
			}

			// Token: 0x170016A0 RID: 5792
			// (get) Token: 0x06005E3C RID: 24124 RVA: 0x0018703E File Offset: 0x0018523E
			public DateTime Time
			{
				get
				{
					return this.time;
				}
			}

			// Token: 0x06005E3D RID: 24125 RVA: 0x00187046 File Offset: 0x00185246
			internal static bool HitAreaHasValidDateTime(MonthCalendar.HitArea hitArea)
			{
				return hitArea == MonthCalendar.HitArea.Date || hitArea == MonthCalendar.HitArea.WeekNumbers;
			}

			// Token: 0x04003A30 RID: 14896
			private readonly Point point;

			// Token: 0x04003A31 RID: 14897
			private readonly MonthCalendar.HitArea hitArea;

			// Token: 0x04003A32 RID: 14898
			private readonly DateTime time;
		}

		// Token: 0x02000622 RID: 1570
		public enum HitArea
		{
			// Token: 0x04003A34 RID: 14900
			Nowhere,
			// Token: 0x04003A35 RID: 14901
			TitleBackground,
			// Token: 0x04003A36 RID: 14902
			TitleMonth,
			// Token: 0x04003A37 RID: 14903
			TitleYear,
			// Token: 0x04003A38 RID: 14904
			NextMonthButton,
			// Token: 0x04003A39 RID: 14905
			PrevMonthButton,
			// Token: 0x04003A3A RID: 14906
			CalendarBackground,
			// Token: 0x04003A3B RID: 14907
			Date,
			// Token: 0x04003A3C RID: 14908
			NextMonthDate,
			// Token: 0x04003A3D RID: 14909
			PrevMonthDate,
			// Token: 0x04003A3E RID: 14910
			DayOfWeek,
			// Token: 0x04003A3F RID: 14911
			WeekNumbers,
			// Token: 0x04003A40 RID: 14912
			TodayLink
		}

		// Token: 0x02000623 RID: 1571
		[ComVisible(true)]
		internal class MonthCalendarAccessibleObject : Control.ControlAccessibleObject
		{
			// Token: 0x06005E3E RID: 24126 RVA: 0x00187054 File Offset: 0x00185254
			public MonthCalendarAccessibleObject(Control owner) : base(owner)
			{
				this.calendar = (owner as MonthCalendar);
			}

			// Token: 0x170016A1 RID: 5793
			// (get) Token: 0x06005E3F RID: 24127 RVA: 0x0018706C File Offset: 0x0018526C
			public override AccessibleRole Role
			{
				get
				{
					if (this.calendar != null)
					{
						AccessibleRole accessibleRole = this.calendar.AccessibleRole;
						if (accessibleRole != AccessibleRole.Default)
						{
							return accessibleRole;
						}
					}
					return AccessibleRole.Table;
				}
			}

			// Token: 0x170016A2 RID: 5794
			// (get) Token: 0x06005E40 RID: 24128 RVA: 0x00187098 File Offset: 0x00185298
			public override string Help
			{
				get
				{
					string help = base.Help;
					if (help != null)
					{
						return help;
					}
					if (this.calendar != null)
					{
						return this.calendar.GetType().Name + "(" + this.calendar.GetType().BaseType.Name + ")";
					}
					return string.Empty;
				}
			}

			// Token: 0x170016A3 RID: 5795
			// (get) Token: 0x06005E41 RID: 24129 RVA: 0x001870F4 File Offset: 0x001852F4
			public override string Name
			{
				get
				{
					string text = base.Name;
					if (text != null)
					{
						return text;
					}
					if (this.calendar != null)
					{
						if (this.calendar.mcCurView == NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_MONTH)
						{
							if (DateTime.Equals(this.calendar.SelectionStart.Date, this.calendar.SelectionEnd.Date))
							{
								text = SR.GetString("MonthCalendarSingleDateSelected", new object[]
								{
									this.calendar.SelectionStart.ToLongDateString()
								});
							}
							else
							{
								text = SR.GetString("MonthCalendarRangeSelected", new object[]
								{
									this.calendar.SelectionStart.ToLongDateString(),
									this.calendar.SelectionEnd.ToLongDateString()
								});
							}
						}
						else if (this.calendar.mcCurView == NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_YEAR)
						{
							if (object.Equals(this.calendar.SelectionStart.Month, this.calendar.SelectionEnd.Month))
							{
								text = SR.GetString("MonthCalendarSingleDateSelected", new object[]
								{
									this.calendar.SelectionStart.ToString("y")
								});
							}
							else
							{
								text = SR.GetString("MonthCalendarRangeSelected", new object[]
								{
									this.calendar.SelectionStart.ToString("y"),
									this.calendar.SelectionEnd.ToString("y")
								});
							}
						}
						else if (this.calendar.mcCurView == NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_DECADE)
						{
							if (object.Equals(this.calendar.SelectionStart.Year, this.calendar.SelectionEnd.Year))
							{
								text = SR.GetString("MonthCalendarSingleYearSelected", new object[]
								{
									this.calendar.SelectionStart.ToString("yyyy")
								});
							}
							else
							{
								text = SR.GetString("MonthCalendarYearRangeSelected", new object[]
								{
									this.calendar.SelectionStart.ToString("yyyy"),
									this.calendar.SelectionEnd.ToString("yyyy")
								});
							}
						}
						else if (this.calendar.mcCurView == NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_CENTURY)
						{
							text = SR.GetString("MonthCalendarSingleDecadeSelected", new object[]
							{
								this.calendar.SelectionStart.ToString("yyyy")
							});
						}
					}
					return text;
				}
			}

			// Token: 0x170016A4 RID: 5796
			// (get) Token: 0x06005E42 RID: 24130 RVA: 0x00187388 File Offset: 0x00185588
			// (set) Token: 0x06005E43 RID: 24131 RVA: 0x00187534 File Offset: 0x00185734
			public override string Value
			{
				get
				{
					string result = string.Empty;
					try
					{
						if (this.calendar != null)
						{
							if (this.calendar.mcCurView == NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_MONTH)
							{
								if (DateTime.Equals(this.calendar.SelectionStart.Date, this.calendar.SelectionEnd.Date))
								{
									result = this.calendar.SelectionStart.ToLongDateString();
								}
								else
								{
									result = string.Format("{0} - {1}", this.calendar.SelectionStart.ToLongDateString(), this.calendar.SelectionEnd.ToLongDateString());
								}
							}
							else if (this.calendar.mcCurView == NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_YEAR)
							{
								if (object.Equals(this.calendar.SelectionStart.Month, this.calendar.SelectionEnd.Month))
								{
									result = this.calendar.SelectionStart.ToString("y");
								}
								else
								{
									result = string.Format("{0} - {1}", this.calendar.SelectionStart.ToString("y"), this.calendar.SelectionEnd.ToString("y"));
								}
							}
							else
							{
								result = string.Format("{0} - {1}", this.calendar.SelectionRange.Start.ToString(), this.calendar.SelectionRange.End.ToString());
							}
						}
					}
					catch
					{
						result = base.Value;
					}
					return result;
				}
				set
				{
					base.Value = value;
				}
			}

			// Token: 0x04003A41 RID: 14913
			private MonthCalendar calendar;
		}
	}
}
