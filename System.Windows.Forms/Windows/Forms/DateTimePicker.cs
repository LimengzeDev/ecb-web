using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Forms.Layout;
using Microsoft.Win32;

namespace System.Windows.Forms
{
	// Token: 0x0200021A RID: 538
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultProperty("Value")]
	[DefaultEvent("ValueChanged")]
	[DefaultBindingProperty("Value")]
	[Designer("System.Windows.Forms.Design.DateTimePickerDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SRDescription("DescriptionDateTimePicker")]
	public class DateTimePicker : Control
	{
		// Token: 0x0600208A RID: 8330 RVA: 0x000A29BC File Offset: 0x000A0BBC
		public DateTimePicker()
		{
			base.SetState2(2048, true);
			base.SetStyle(ControlStyles.FixedHeight, true);
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.StandardClick, false);
			this.format = DateTimePickerFormat.Long;
			if (AccessibilityImprovements.Level3)
			{
				base.SetStyle(ControlStyles.UseTextForAccessibility, false);
			}
		}

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x0600208B RID: 8331 RVA: 0x0001FE4B File Offset: 0x0001E04B
		// (set) Token: 0x0600208C RID: 8332 RVA: 0x00012099 File Offset: 0x00010299
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x1400016C RID: 364
		// (add) Token: 0x0600208D RID: 8333 RVA: 0x00050CCA File Offset: 0x0004EECA
		// (remove) Token: 0x0600208E RID: 8334 RVA: 0x00050CD3 File Offset: 0x0004EED3
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler BackColorChanged
		{
			add
			{
				base.BackColorChanged += value;
			}
			remove
			{
				base.BackColorChanged -= value;
			}
		}

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x0600208F RID: 8335 RVA: 0x000120A2 File Offset: 0x000102A2
		// (set) Token: 0x06002090 RID: 8336 RVA: 0x000120AA File Offset: 0x000102AA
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

		// Token: 0x1400016D RID: 365
		// (add) Token: 0x06002091 RID: 8337 RVA: 0x0001FE61 File Offset: 0x0001E061
		// (remove) Token: 0x06002092 RID: 8338 RVA: 0x0001FE6A File Offset: 0x0001E06A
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

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06002093 RID: 8339 RVA: 0x000120B3 File Offset: 0x000102B3
		// (set) Token: 0x06002094 RID: 8340 RVA: 0x000120BB File Offset: 0x000102BB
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

		// Token: 0x1400016E RID: 366
		// (add) Token: 0x06002095 RID: 8341 RVA: 0x0001FE73 File Offset: 0x0001E073
		// (remove) Token: 0x06002096 RID: 8342 RVA: 0x0001FE7C File Offset: 0x0001E07C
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

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06002097 RID: 8343 RVA: 0x000A2A7B File Offset: 0x000A0C7B
		// (set) Token: 0x06002098 RID: 8344 RVA: 0x000A2A84 File Offset: 0x000A0C84
		[SRCategory("CatAppearance")]
		[SRDescription("DateTimePickerCalendarForeColorDescr")]
		public Color CalendarForeColor
		{
			get
			{
				return this.calendarForeColor;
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
				if (!value.Equals(this.calendarForeColor))
				{
					this.calendarForeColor = value;
					this.SetControlColor(1, value);
				}
			}
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06002099 RID: 8345 RVA: 0x000A2AE1 File Offset: 0x000A0CE1
		// (set) Token: 0x0600209A RID: 8346 RVA: 0x000A2AF8 File Offset: 0x000A0CF8
		[SRCategory("CatAppearance")]
		[Localizable(true)]
		[AmbientValue(null)]
		[SRDescription("DateTimePickerCalendarFontDescr")]
		public Font CalendarFont
		{
			get
			{
				if (this.calendarFont == null)
				{
					return this.Font;
				}
				return this.calendarFont;
			}
			set
			{
				if ((value == null && this.calendarFont != null) || (value != null && !value.Equals(this.calendarFont)))
				{
					this.calendarFont = value;
					this.calendarFontHandleWrapper = null;
					this.SetControlCalendarFont();
				}
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x0600209B RID: 8347 RVA: 0x000A2B2A File Offset: 0x000A0D2A
		private IntPtr CalendarFontHandle
		{
			get
			{
				if (this.calendarFont == null)
				{
					return base.FontHandle;
				}
				if (this.calendarFontHandleWrapper == null)
				{
					this.calendarFontHandleWrapper = new Control.FontHandleWrapper(this.CalendarFont);
				}
				return this.calendarFontHandleWrapper.Handle;
			}
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x0600209C RID: 8348 RVA: 0x000A2B5F File Offset: 0x000A0D5F
		// (set) Token: 0x0600209D RID: 8349 RVA: 0x000A2B68 File Offset: 0x000A0D68
		[SRCategory("CatAppearance")]
		[SRDescription("DateTimePickerCalendarTitleBackColorDescr")]
		public Color CalendarTitleBackColor
		{
			get
			{
				return this.calendarTitleBackColor;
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
				if (!value.Equals(this.calendarTitleBackColor))
				{
					this.calendarTitleBackColor = value;
					this.SetControlColor(2, value);
				}
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x0600209E RID: 8350 RVA: 0x000A2BC5 File Offset: 0x000A0DC5
		// (set) Token: 0x0600209F RID: 8351 RVA: 0x000A2BD0 File Offset: 0x000A0DD0
		[SRCategory("CatAppearance")]
		[SRDescription("DateTimePickerCalendarTitleForeColorDescr")]
		public Color CalendarTitleForeColor
		{
			get
			{
				return this.calendarTitleForeColor;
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
				if (!value.Equals(this.calendarTitleForeColor))
				{
					this.calendarTitleForeColor = value;
					this.SetControlColor(3, value);
				}
			}
		}

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x060020A0 RID: 8352 RVA: 0x000A2C2D File Offset: 0x000A0E2D
		// (set) Token: 0x060020A1 RID: 8353 RVA: 0x000A2C38 File Offset: 0x000A0E38
		[SRCategory("CatAppearance")]
		[SRDescription("DateTimePickerCalendarTrailingForeColorDescr")]
		public Color CalendarTrailingForeColor
		{
			get
			{
				return this.calendarTrailingText;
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
				if (!value.Equals(this.calendarTrailingText))
				{
					this.calendarTrailingText = value;
					this.SetControlColor(5, value);
				}
			}
		}

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x060020A2 RID: 8354 RVA: 0x000A2C95 File Offset: 0x000A0E95
		// (set) Token: 0x060020A3 RID: 8355 RVA: 0x000A2CA0 File Offset: 0x000A0EA0
		[SRCategory("CatAppearance")]
		[SRDescription("DateTimePickerCalendarMonthBackgroundDescr")]
		public Color CalendarMonthBackground
		{
			get
			{
				return this.calendarMonthBackground;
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
				if (!value.Equals(this.calendarMonthBackground))
				{
					this.calendarMonthBackground = value;
					this.SetControlColor(4, value);
				}
			}
		}

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x060020A4 RID: 8356 RVA: 0x000A2D00 File Offset: 0x000A0F00
		// (set) Token: 0x060020A5 RID: 8357 RVA: 0x000A2D4C File Offset: 0x000A0F4C
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[Bindable(true)]
		[SRDescription("DateTimePickerCheckedDescr")]
		public bool Checked
		{
			get
			{
				if (this.ShowCheckBox && base.IsHandleCreated)
				{
					NativeMethods.SYSTEMTIME lParam = new NativeMethods.SYSTEMTIME();
					int num = (int)UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4097, 0, lParam);
					return num == 0;
				}
				return this.validTime;
			}
			set
			{
				if (this.Checked != value)
				{
					if (this.ShowCheckBox && base.IsHandleCreated)
					{
						if (value)
						{
							int wParam = 0;
							NativeMethods.SYSTEMTIME lParam = DateTimePicker.DateTimeToSysTime(this.Value);
							UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4098, wParam, lParam);
						}
						else
						{
							int wParam2 = 1;
							NativeMethods.SYSTEMTIME lParam2 = null;
							UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4098, wParam2, lParam2);
						}
					}
					this.validTime = value;
				}
			}
		}

		// Token: 0x1400016F RID: 367
		// (add) Token: 0x060020A6 RID: 8358 RVA: 0x000A2DC2 File Offset: 0x000A0FC2
		// (remove) Token: 0x060020A7 RID: 8359 RVA: 0x000A2DCB File Offset: 0x000A0FCB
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

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x060020A8 RID: 8360 RVA: 0x000A2DD4 File Offset: 0x000A0FD4
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ClassName = "SysDateTimePick32";
				createParams.Style |= this.style;
				DateTimePickerFormat dateTimePickerFormat = this.format;
				switch (dateTimePickerFormat)
				{
				case DateTimePickerFormat.Long:
					createParams.Style |= 4;
					break;
				case DateTimePickerFormat.Short:
				case (DateTimePickerFormat)3:
					break;
				case DateTimePickerFormat.Time:
					createParams.Style |= 8;
					break;
				default:
					if (dateTimePickerFormat != DateTimePickerFormat.Custom)
					{
					}
					break;
				}
				createParams.ExStyle |= 512;
				if (this.RightToLeft == RightToLeft.Yes && this.RightToLeftLayout)
				{
					createParams.ExStyle |= 4194304;
					createParams.ExStyle &= -28673;
				}
				return createParams;
			}
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x060020A9 RID: 8361 RVA: 0x000A2E91 File Offset: 0x000A1091
		// (set) Token: 0x060020AA RID: 8362 RVA: 0x000A2E9C File Offset: 0x000A109C
		[DefaultValue(null)]
		[Localizable(true)]
		[RefreshProperties(RefreshProperties.Repaint)]
		[SRCategory("CatBehavior")]
		[SRDescription("DateTimePickerCustomFormatDescr")]
		public string CustomFormat
		{
			get
			{
				return this.customFormat;
			}
			set
			{
				if ((value != null && !value.Equals(this.customFormat)) || (value == null && this.customFormat != null))
				{
					this.customFormat = value;
					if (base.IsHandleCreated && this.format == DateTimePickerFormat.Custom)
					{
						base.SendMessage(NativeMethods.DTM_SETFORMAT, 0, this.customFormat);
					}
				}
			}
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x060020AB RID: 8363 RVA: 0x000A2EF0 File Offset: 0x000A10F0
		protected override Size DefaultSize
		{
			get
			{
				return new Size(200, this.PreferredHeight);
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x060020AC RID: 8364 RVA: 0x000A2F02 File Offset: 0x000A1102
		// (set) Token: 0x060020AD RID: 8365 RVA: 0x000A2F0A File Offset: 0x000A110A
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

		// Token: 0x14000170 RID: 368
		// (add) Token: 0x060020AE RID: 8366 RVA: 0x0001B7DB File Offset: 0x000199DB
		// (remove) Token: 0x060020AF RID: 8367 RVA: 0x0001B7E4 File Offset: 0x000199E4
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

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x060020B0 RID: 8368 RVA: 0x000A2F13 File Offset: 0x000A1113
		// (set) Token: 0x060020B1 RID: 8369 RVA: 0x000A2F23 File Offset: 0x000A1123
		[DefaultValue(LeftRightAlignment.Left)]
		[SRCategory("CatAppearance")]
		[Localizable(true)]
		[SRDescription("DateTimePickerDropDownAlignDescr")]
		public LeftRightAlignment DropDownAlign
		{
			get
			{
				if ((this.style & 32) == 0)
				{
					return LeftRightAlignment.Left;
				}
				return LeftRightAlignment.Right;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 1))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(LeftRightAlignment));
				}
				this.SetStyleBit(value == LeftRightAlignment.Right, 32);
			}
		}

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x060020B2 RID: 8370 RVA: 0x000202B0 File Offset: 0x0001E4B0
		// (set) Token: 0x060020B3 RID: 8371 RVA: 0x0001216A File Offset: 0x0001036A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x14000171 RID: 369
		// (add) Token: 0x060020B4 RID: 8372 RVA: 0x000529B6 File Offset: 0x00050BB6
		// (remove) Token: 0x060020B5 RID: 8373 RVA: 0x000529BF File Offset: 0x00050BBF
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler ForeColorChanged
		{
			add
			{
				base.ForeColorChanged += value;
			}
			remove
			{
				base.ForeColorChanged -= value;
			}
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x060020B6 RID: 8374 RVA: 0x000A2F57 File Offset: 0x000A1157
		// (set) Token: 0x060020B7 RID: 8375 RVA: 0x000A2F60 File Offset: 0x000A1160
		[SRCategory("CatAppearance")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[SRDescription("DateTimePickerFormatDescr")]
		public DateTimePickerFormat Format
		{
			get
			{
				return this.format;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 1, 8, 1))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(DateTimePickerFormat));
				}
				if (this.format != value)
				{
					this.format = value;
					base.RecreateHandle();
					this.OnFormatChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x14000172 RID: 370
		// (add) Token: 0x060020B8 RID: 8376 RVA: 0x000A2FB5 File Offset: 0x000A11B5
		// (remove) Token: 0x060020B9 RID: 8377 RVA: 0x000A2FC8 File Offset: 0x000A11C8
		[SRCategory("CatPropertyChanged")]
		[SRDescription("DateTimePickerOnFormatChangedDescr")]
		public event EventHandler FormatChanged
		{
			add
			{
				base.Events.AddHandler(DateTimePicker.EVENT_FORMATCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(DateTimePicker.EVENT_FORMATCHANGED, value);
			}
		}

		// Token: 0x14000173 RID: 371
		// (add) Token: 0x060020BA RID: 8378 RVA: 0x00020E17 File Offset: 0x0001F017
		// (remove) Token: 0x060020BB RID: 8379 RVA: 0x00020E20 File Offset: 0x0001F020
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

		// Token: 0x060020BC RID: 8380 RVA: 0x000A2FDC File Offset: 0x000A11DC
		internal static DateTime EffectiveMinDate(DateTime minDate)
		{
			DateTime minimumDateTime = DateTimePicker.MinimumDateTime;
			if (minDate < minimumDateTime)
			{
				return minimumDateTime;
			}
			return minDate;
		}

		// Token: 0x060020BD RID: 8381 RVA: 0x000A2FFC File Offset: 0x000A11FC
		internal static DateTime EffectiveMaxDate(DateTime maxDate)
		{
			DateTime maximumDateTime = DateTimePicker.MaximumDateTime;
			if (maxDate > maximumDateTime)
			{
				return maximumDateTime;
			}
			return maxDate;
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x060020BE RID: 8382 RVA: 0x000A301B File Offset: 0x000A121B
		// (set) Token: 0x060020BF RID: 8383 RVA: 0x000A3028 File Offset: 0x000A1228
		[SRCategory("CatBehavior")]
		[SRDescription("DateTimePickerMaxDateDescr")]
		public DateTime MaxDate
		{
			get
			{
				return DateTimePicker.EffectiveMaxDate(this.max);
			}
			set
			{
				if (value != this.max)
				{
					if (value < DateTimePicker.EffectiveMinDate(this.min))
					{
						throw new ArgumentOutOfRangeException("MaxDate", SR.GetString("InvalidLowBoundArgumentEx", new object[]
						{
							"MaxDate",
							DateTimePicker.FormatDateTime(value),
							"MinDate"
						}));
					}
					if (value > DateTimePicker.MaximumDateTime)
					{
						throw new ArgumentOutOfRangeException("MaxDate", SR.GetString("DateTimePickerMaxDate", new object[]
						{
							DateTimePicker.FormatDateTime(DateTimePicker.MaxDateTime)
						}));
					}
					this.max = value;
					this.SetRange();
					if (this.Value > this.max)
					{
						this.Value = this.max;
					}
				}
			}
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x060020C0 RID: 8384 RVA: 0x000A30F0 File Offset: 0x000A12F0
		public static DateTime MaximumDateTime
		{
			get
			{
				DateTime maxSupportedDateTime = CultureInfo.CurrentCulture.Calendar.MaxSupportedDateTime;
				if (maxSupportedDateTime.Year > DateTimePicker.MaxDateTime.Year)
				{
					return DateTimePicker.MaxDateTime;
				}
				return maxSupportedDateTime;
			}
		}

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x060020C1 RID: 8385 RVA: 0x000A312A File Offset: 0x000A132A
		// (set) Token: 0x060020C2 RID: 8386 RVA: 0x000A3138 File Offset: 0x000A1338
		[SRCategory("CatBehavior")]
		[SRDescription("DateTimePickerMinDateDescr")]
		public DateTime MinDate
		{
			get
			{
				return DateTimePicker.EffectiveMinDate(this.min);
			}
			set
			{
				if (value != this.min)
				{
					if (value > DateTimePicker.EffectiveMaxDate(this.max))
					{
						throw new ArgumentOutOfRangeException("MinDate", SR.GetString("InvalidHighBoundArgument", new object[]
						{
							"MinDate",
							DateTimePicker.FormatDateTime(value),
							"MaxDate"
						}));
					}
					if (value < DateTimePicker.MinimumDateTime)
					{
						throw new ArgumentOutOfRangeException("MinDate", SR.GetString("DateTimePickerMinDate", new object[]
						{
							DateTimePicker.FormatDateTime(DateTimePicker.MinimumDateTime)
						}));
					}
					this.min = value;
					this.SetRange();
					if (this.Value < this.min)
					{
						this.Value = this.min;
					}
				}
			}
		}

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x060020C3 RID: 8387 RVA: 0x000A3200 File Offset: 0x000A1400
		public static DateTime MinimumDateTime
		{
			get
			{
				DateTime minSupportedDateTime = CultureInfo.CurrentCulture.Calendar.MinSupportedDateTime;
				if (minSupportedDateTime.Year < 1753)
				{
					return new DateTime(1753, 1, 1);
				}
				return minSupportedDateTime;
			}
		}

		// Token: 0x14000174 RID: 372
		// (add) Token: 0x060020C4 RID: 8388 RVA: 0x000A3239 File Offset: 0x000A1439
		// (remove) Token: 0x060020C5 RID: 8389 RVA: 0x000A3242 File Offset: 0x000A1442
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

		// Token: 0x14000175 RID: 373
		// (add) Token: 0x060020C6 RID: 8390 RVA: 0x0001B7ED File Offset: 0x000199ED
		// (remove) Token: 0x060020C7 RID: 8391 RVA: 0x0001B7F6 File Offset: 0x000199F6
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

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x060020C8 RID: 8392 RVA: 0x0002057A File Offset: 0x0001E77A
		// (set) Token: 0x060020C9 RID: 8393 RVA: 0x00020582 File Offset: 0x0001E782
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

		// Token: 0x14000176 RID: 374
		// (add) Token: 0x060020CA RID: 8394 RVA: 0x0002058B File Offset: 0x0001E78B
		// (remove) Token: 0x060020CB RID: 8395 RVA: 0x00020594 File Offset: 0x0001E794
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

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x060020CC RID: 8396 RVA: 0x000A324C File Offset: 0x000A144C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int PreferredHeight
		{
			get
			{
				if (this.prefHeightCache > -1)
				{
					return (int)this.prefHeightCache;
				}
				int num = base.FontHeight;
				num += SystemInformation.BorderSize.Height * 4 + 3;
				this.prefHeightCache = (short)num;
				return num;
			}
		}

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x060020CD RID: 8397 RVA: 0x000A328D File Offset: 0x000A148D
		// (set) Token: 0x060020CE RID: 8398 RVA: 0x000A3298 File Offset: 0x000A1498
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

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x060020CF RID: 8399 RVA: 0x000A32EC File Offset: 0x000A14EC
		// (set) Token: 0x060020D0 RID: 8400 RVA: 0x000A32F9 File Offset: 0x000A14F9
		[DefaultValue(false)]
		[SRCategory("CatAppearance")]
		[SRDescription("DateTimePickerShowNoneDescr")]
		public bool ShowCheckBox
		{
			get
			{
				return (this.style & 2) != 0;
			}
			set
			{
				this.SetStyleBit(value, 2);
			}
		}

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x060020D1 RID: 8401 RVA: 0x000A3303 File Offset: 0x000A1503
		// (set) Token: 0x060020D2 RID: 8402 RVA: 0x000A3310 File Offset: 0x000A1510
		[DefaultValue(false)]
		[SRCategory("CatAppearance")]
		[SRDescription("DateTimePickerShowUpDownDescr")]
		public bool ShowUpDown
		{
			get
			{
				return (this.style & 1) != 0;
			}
			set
			{
				if (this.ShowUpDown != value)
				{
					this.SetStyleBit(value, 1);
				}
			}
		}

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x060020D3 RID: 8403 RVA: 0x0001C085 File Offset: 0x0001A285
		// (set) Token: 0x060020D4 RID: 8404 RVA: 0x000A3323 File Offset: 0x000A1523
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				if (value == null || value.Length == 0)
				{
					this.ResetValue();
					return;
				}
				this.Value = DateTime.Parse(value, CultureInfo.CurrentCulture);
			}
		}

		// Token: 0x14000177 RID: 375
		// (add) Token: 0x060020D5 RID: 8405 RVA: 0x0003E685 File Offset: 0x0003C885
		// (remove) Token: 0x060020D6 RID: 8406 RVA: 0x0003E68E File Offset: 0x0003C88E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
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

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x060020D7 RID: 8407 RVA: 0x000A3348 File Offset: 0x000A1548
		// (set) Token: 0x060020D8 RID: 8408 RVA: 0x000A3368 File Offset: 0x000A1568
		[SRCategory("CatBehavior")]
		[Bindable(true)]
		[RefreshProperties(RefreshProperties.All)]
		[SRDescription("DateTimePickerValueDescr")]
		public DateTime Value
		{
			get
			{
				if (!this.userHasSetValue && this.validTime)
				{
					return this.creationTime;
				}
				return this.value;
			}
			set
			{
				bool flag = !DateTime.Equals(this.Value, value);
				if (!this.userHasSetValue || flag)
				{
					if (value < this.MinDate || value > this.MaxDate)
					{
						throw new ArgumentOutOfRangeException("Value", SR.GetString("InvalidBoundArgument", new object[]
						{
							"Value",
							DateTimePicker.FormatDateTime(value),
							"'MinDate'",
							"'MaxDate'"
						}));
					}
					string text = this.Text;
					this.value = value;
					this.userHasSetValue = true;
					if (base.IsHandleCreated)
					{
						int wParam = 0;
						NativeMethods.SYSTEMTIME lParam = DateTimePicker.DateTimeToSysTime(value);
						UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4098, wParam, lParam);
					}
					if (flag)
					{
						this.OnValueChanged(EventArgs.Empty);
					}
					if (!text.Equals(this.Text))
					{
						this.OnTextChanged(EventArgs.Empty);
					}
				}
			}
		}

		// Token: 0x14000178 RID: 376
		// (add) Token: 0x060020D9 RID: 8409 RVA: 0x000A3453 File Offset: 0x000A1653
		// (remove) Token: 0x060020DA RID: 8410 RVA: 0x000A346C File Offset: 0x000A166C
		[SRCategory("CatAction")]
		[SRDescription("DateTimePickerOnCloseUpDescr")]
		public event EventHandler CloseUp
		{
			add
			{
				this.onCloseUp = (EventHandler)Delegate.Combine(this.onCloseUp, value);
			}
			remove
			{
				this.onCloseUp = (EventHandler)Delegate.Remove(this.onCloseUp, value);
			}
		}

		// Token: 0x14000179 RID: 377
		// (add) Token: 0x060020DB RID: 8411 RVA: 0x000A3485 File Offset: 0x000A1685
		// (remove) Token: 0x060020DC RID: 8412 RVA: 0x000A349E File Offset: 0x000A169E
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

		// Token: 0x1400017A RID: 378
		// (add) Token: 0x060020DD RID: 8413 RVA: 0x000A34B7 File Offset: 0x000A16B7
		// (remove) Token: 0x060020DE RID: 8414 RVA: 0x000A34D0 File Offset: 0x000A16D0
		[SRCategory("CatAction")]
		[SRDescription("valueChangedEventDescr")]
		public event EventHandler ValueChanged
		{
			add
			{
				this.onValueChanged = (EventHandler)Delegate.Combine(this.onValueChanged, value);
			}
			remove
			{
				this.onValueChanged = (EventHandler)Delegate.Remove(this.onValueChanged, value);
			}
		}

		// Token: 0x1400017B RID: 379
		// (add) Token: 0x060020DF RID: 8415 RVA: 0x000A34E9 File Offset: 0x000A16E9
		// (remove) Token: 0x060020E0 RID: 8416 RVA: 0x000A3502 File Offset: 0x000A1702
		[SRCategory("CatAction")]
		[SRDescription("DateTimePickerOnDropDownDescr")]
		public event EventHandler DropDown
		{
			add
			{
				this.onDropDown = (EventHandler)Delegate.Combine(this.onDropDown, value);
			}
			remove
			{
				this.onDropDown = (EventHandler)Delegate.Remove(this.onDropDown, value);
			}
		}

		// Token: 0x060020E1 RID: 8417 RVA: 0x000A351B File Offset: 0x000A171B
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new DateTimePicker.DateTimePickerAccessibleObject(this);
		}

		// Token: 0x060020E2 RID: 8418 RVA: 0x000A3524 File Offset: 0x000A1724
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
			this.creationTime = DateTime.Now;
			base.CreateHandle();
			if (this.userHasSetValue && this.validTime)
			{
				int wParam = 0;
				NativeMethods.SYSTEMTIME lParam = DateTimePicker.DateTimeToSysTime(this.Value);
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4098, wParam, lParam);
			}
			else if (!this.validTime)
			{
				int wParam2 = 1;
				NativeMethods.SYSTEMTIME lParam2 = null;
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4098, wParam2, lParam2);
			}
			if (this.format == DateTimePickerFormat.Custom)
			{
				base.SendMessage(NativeMethods.DTM_SETFORMAT, 0, this.customFormat);
			}
			this.UpdateUpDown();
			this.SetAllControlColors();
			this.SetControlCalendarFont();
			this.SetRange();
		}

		// Token: 0x060020E3 RID: 8419 RVA: 0x000A3618 File Offset: 0x000A1818
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override void DestroyHandle()
		{
			this.value = this.Value;
			base.DestroyHandle();
		}

		// Token: 0x060020E4 RID: 8420 RVA: 0x000A362C File Offset: 0x000A182C
		private static string FormatDateTime(DateTime value)
		{
			return value.ToString("G", CultureInfo.CurrentCulture);
		}

		// Token: 0x060020E5 RID: 8421 RVA: 0x000A363F File Offset: 0x000A183F
		internal override Rectangle ApplyBoundsConstraints(int suggestedX, int suggestedY, int proposedWidth, int proposedHeight)
		{
			return base.ApplyBoundsConstraints(suggestedX, suggestedY, proposedWidth, this.PreferredHeight);
		}

		// Token: 0x060020E6 RID: 8422 RVA: 0x000A3650 File Offset: 0x000A1850
		internal override Size GetPreferredSizeCore(Size proposedConstraints)
		{
			int preferredHeight = this.PreferredHeight;
			int width = CommonProperties.GetSpecifiedBounds(this).Width;
			return new Size(width, preferredHeight);
		}

		// Token: 0x060020E7 RID: 8423 RVA: 0x000A367C File Offset: 0x000A187C
		protected override bool IsInputKey(Keys keyData)
		{
			if ((keyData & Keys.Alt) == Keys.Alt)
			{
				return false;
			}
			Keys keys = keyData & Keys.KeyCode;
			return keys - Keys.Prior <= 3 || base.IsInputKey(keyData);
		}

		// Token: 0x060020E8 RID: 8424 RVA: 0x000A36B1 File Offset: 0x000A18B1
		protected virtual void OnCloseUp(EventArgs eventargs)
		{
			if (this.onCloseUp != null)
			{
				this.onCloseUp(this, eventargs);
			}
		}

		// Token: 0x060020E9 RID: 8425 RVA: 0x000A36C8 File Offset: 0x000A18C8
		protected virtual void OnDropDown(EventArgs eventargs)
		{
			if (this.onDropDown != null)
			{
				this.onDropDown(this, eventargs);
			}
		}

		// Token: 0x060020EA RID: 8426 RVA: 0x000A36E0 File Offset: 0x000A18E0
		protected virtual void OnFormatChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DateTimePicker.EVENT_FORMATCHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060020EB RID: 8427 RVA: 0x000A370E File Offset: 0x000A190E
		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			SystemEvents.UserPreferenceChanged += this.MarshaledUserPreferenceChanged;
		}

		// Token: 0x060020EC RID: 8428 RVA: 0x000A3728 File Offset: 0x000A1928
		protected override void OnHandleDestroyed(EventArgs e)
		{
			SystemEvents.UserPreferenceChanged -= this.MarshaledUserPreferenceChanged;
			base.OnHandleDestroyed(e);
		}

		// Token: 0x060020ED RID: 8429 RVA: 0x000A3742 File Offset: 0x000A1942
		protected virtual void OnValueChanged(EventArgs eventargs)
		{
			if (this.onValueChanged != null)
			{
				this.onValueChanged(this, eventargs);
			}
		}

		// Token: 0x060020EE RID: 8430 RVA: 0x000A3759 File Offset: 0x000A1959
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

		// Token: 0x060020EF RID: 8431 RVA: 0x000A3788 File Offset: 0x000A1988
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.prefHeightCache = -1;
			base.Height = this.PreferredHeight;
			if (this.calendarFont == null)
			{
				this.calendarFontHandleWrapper = null;
				this.SetControlCalendarFont();
			}
		}

		// Token: 0x060020F0 RID: 8432 RVA: 0x000A37B9 File Offset: 0x000A19B9
		private void ResetCalendarForeColor()
		{
			this.CalendarForeColor = Control.DefaultForeColor;
		}

		// Token: 0x060020F1 RID: 8433 RVA: 0x000A37C6 File Offset: 0x000A19C6
		private void ResetCalendarFont()
		{
			this.CalendarFont = null;
		}

		// Token: 0x060020F2 RID: 8434 RVA: 0x000A37CF File Offset: 0x000A19CF
		private void ResetCalendarMonthBackground()
		{
			this.CalendarMonthBackground = DateTimePicker.DefaultMonthBackColor;
		}

		// Token: 0x060020F3 RID: 8435 RVA: 0x000A37DC File Offset: 0x000A19DC
		private void ResetCalendarTitleBackColor()
		{
			this.CalendarTitleBackColor = DateTimePicker.DefaultTitleBackColor;
		}

		// Token: 0x060020F4 RID: 8436 RVA: 0x000A37E9 File Offset: 0x000A19E9
		private void ResetCalendarTitleForeColor()
		{
			this.CalendarTitleBackColor = Control.DefaultForeColor;
		}

		// Token: 0x060020F5 RID: 8437 RVA: 0x000A37F6 File Offset: 0x000A19F6
		private void ResetCalendarTrailingForeColor()
		{
			this.CalendarTrailingForeColor = DateTimePicker.DefaultTrailingForeColor;
		}

		// Token: 0x060020F6 RID: 8438 RVA: 0x000A3803 File Offset: 0x000A1A03
		private void ResetFormat()
		{
			this.Format = DateTimePickerFormat.Long;
		}

		// Token: 0x060020F7 RID: 8439 RVA: 0x000A380C File Offset: 0x000A1A0C
		private void ResetMaxDate()
		{
			this.MaxDate = DateTimePicker.MaximumDateTime;
		}

		// Token: 0x060020F8 RID: 8440 RVA: 0x000A3819 File Offset: 0x000A1A19
		private void ResetMinDate()
		{
			this.MinDate = DateTimePicker.MinimumDateTime;
		}

		// Token: 0x060020F9 RID: 8441 RVA: 0x000A3828 File Offset: 0x000A1A28
		private void ResetValue()
		{
			this.value = DateTime.Now;
			this.userHasSetValue = false;
			if (base.IsHandleCreated)
			{
				int wParam = 0;
				NativeMethods.SYSTEMTIME lParam = DateTimePicker.DateTimeToSysTime(this.value);
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4098, wParam, lParam);
			}
			this.Checked = false;
			this.OnValueChanged(EventArgs.Empty);
			this.OnTextChanged(EventArgs.Empty);
		}

		// Token: 0x060020FA RID: 8442 RVA: 0x000A3893 File Offset: 0x000A1A93
		private void SetControlColor(int colorIndex, Color value)
		{
			if (base.IsHandleCreated)
			{
				base.SendMessage(4102, colorIndex, ColorTranslator.ToWin32(value));
			}
		}

		// Token: 0x060020FB RID: 8443 RVA: 0x000A38B0 File Offset: 0x000A1AB0
		private void SetControlCalendarFont()
		{
			if (base.IsHandleCreated)
			{
				base.SendMessage(4105, this.CalendarFontHandle, NativeMethods.InvalidIntPtr);
			}
		}

		// Token: 0x060020FC RID: 8444 RVA: 0x000A38D4 File Offset: 0x000A1AD4
		private void SetAllControlColors()
		{
			this.SetControlColor(4, this.calendarMonthBackground);
			this.SetControlColor(1, this.calendarForeColor);
			this.SetControlColor(2, this.calendarTitleBackColor);
			this.SetControlColor(3, this.calendarTitleForeColor);
			this.SetControlColor(5, this.calendarTrailingText);
		}

		// Token: 0x060020FD RID: 8445 RVA: 0x000A3922 File Offset: 0x000A1B22
		private void SetRange()
		{
			this.SetRange(DateTimePicker.EffectiveMinDate(this.min), DateTimePicker.EffectiveMaxDate(this.max));
		}

		// Token: 0x060020FE RID: 8446 RVA: 0x000A3940 File Offset: 0x000A1B40
		private void SetRange(DateTime min, DateTime max)
		{
			if (base.IsHandleCreated)
			{
				int num = 0;
				NativeMethods.SYSTEMTIMEARRAY systemtimearray = new NativeMethods.SYSTEMTIMEARRAY();
				num |= 3;
				NativeMethods.SYSTEMTIME systemtime = DateTimePicker.DateTimeToSysTime(min);
				systemtimearray.wYear1 = systemtime.wYear;
				systemtimearray.wMonth1 = systemtime.wMonth;
				systemtimearray.wDayOfWeek1 = systemtime.wDayOfWeek;
				systemtimearray.wDay1 = systemtime.wDay;
				systemtimearray.wHour1 = systemtime.wHour;
				systemtimearray.wMinute1 = systemtime.wMinute;
				systemtimearray.wSecond1 = systemtime.wSecond;
				systemtimearray.wMilliseconds1 = systemtime.wMilliseconds;
				systemtime = DateTimePicker.DateTimeToSysTime(max);
				systemtimearray.wYear2 = systemtime.wYear;
				systemtimearray.wMonth2 = systemtime.wMonth;
				systemtimearray.wDayOfWeek2 = systemtime.wDayOfWeek;
				systemtimearray.wDay2 = systemtime.wDay;
				systemtimearray.wHour2 = systemtime.wHour;
				systemtimearray.wMinute2 = systemtime.wMinute;
				systemtimearray.wSecond2 = systemtime.wSecond;
				systemtimearray.wMilliseconds2 = systemtime.wMilliseconds;
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4100, num, systemtimearray);
			}
		}

		// Token: 0x060020FF RID: 8447 RVA: 0x000A3A4C File Offset: 0x000A1C4C
		private void SetStyleBit(bool flag, int bit)
		{
			if ((this.style & bit) != 0 == flag)
			{
				return;
			}
			if (flag)
			{
				this.style |= bit;
			}
			else
			{
				this.style &= ~bit;
			}
			if (base.IsHandleCreated)
			{
				base.RecreateHandle();
				base.Invalidate();
				base.Update();
			}
		}

		// Token: 0x06002100 RID: 8448 RVA: 0x000A3AA4 File Offset: 0x000A1CA4
		private bool ShouldSerializeCalendarForeColor()
		{
			return !this.CalendarForeColor.Equals(Control.DefaultForeColor);
		}

		// Token: 0x06002101 RID: 8449 RVA: 0x000A3AD2 File Offset: 0x000A1CD2
		private bool ShouldSerializeCalendarFont()
		{
			return this.calendarFont != null;
		}

		// Token: 0x06002102 RID: 8450 RVA: 0x000A3ADD File Offset: 0x000A1CDD
		private bool ShouldSerializeCalendarTitleBackColor()
		{
			return !this.calendarTitleBackColor.Equals(DateTimePicker.DefaultTitleBackColor);
		}

		// Token: 0x06002103 RID: 8451 RVA: 0x000A3AFD File Offset: 0x000A1CFD
		private bool ShouldSerializeCalendarTitleForeColor()
		{
			return !this.calendarTitleForeColor.Equals(DateTimePicker.DefaultTitleForeColor);
		}

		// Token: 0x06002104 RID: 8452 RVA: 0x000A3B1D File Offset: 0x000A1D1D
		private bool ShouldSerializeCalendarTrailingForeColor()
		{
			return !this.calendarTrailingText.Equals(DateTimePicker.DefaultTrailingForeColor);
		}

		// Token: 0x06002105 RID: 8453 RVA: 0x000A3B3D File Offset: 0x000A1D3D
		private bool ShouldSerializeCalendarMonthBackground()
		{
			return !this.calendarMonthBackground.Equals(DateTimePicker.DefaultMonthBackColor);
		}

		// Token: 0x06002106 RID: 8454 RVA: 0x000A3B5D File Offset: 0x000A1D5D
		private bool ShouldSerializeMaxDate()
		{
			return this.max != DateTimePicker.MaximumDateTime && this.max != DateTime.MaxValue;
		}

		// Token: 0x06002107 RID: 8455 RVA: 0x000A3B83 File Offset: 0x000A1D83
		private bool ShouldSerializeMinDate()
		{
			return this.min != DateTimePicker.MinimumDateTime && this.min != DateTime.MinValue;
		}

		// Token: 0x06002108 RID: 8456 RVA: 0x000A3BA9 File Offset: 0x000A1DA9
		private bool ShouldSerializeValue()
		{
			return this.userHasSetValue;
		}

		// Token: 0x06002109 RID: 8457 RVA: 0x000A3BB1 File Offset: 0x000A1DB1
		private bool ShouldSerializeFormat()
		{
			return this.Format != DateTimePickerFormat.Long;
		}

		// Token: 0x0600210A RID: 8458 RVA: 0x000A3BC0 File Offset: 0x000A1DC0
		public override string ToString()
		{
			string str = base.ToString();
			return str + ", Value: " + DateTimePicker.FormatDateTime(this.Value);
		}

		// Token: 0x0600210B RID: 8459 RVA: 0x000A3BEC File Offset: 0x000A1DEC
		private void UpdateUpDown()
		{
			if (this.ShowUpDown)
			{
				DateTimePicker.EnumChildren enumChildren = new DateTimePicker.EnumChildren();
				NativeMethods.EnumChildrenCallback lpEnumFunc = new NativeMethods.EnumChildrenCallback(enumChildren.enumChildren);
				UnsafeNativeMethods.EnumChildWindows(new HandleRef(this, base.Handle), lpEnumFunc, NativeMethods.NullHandleRef);
				if (enumChildren.hwndFound != IntPtr.Zero)
				{
					SafeNativeMethods.InvalidateRect(new HandleRef(enumChildren, enumChildren.hwndFound), null, true);
					SafeNativeMethods.UpdateWindow(new HandleRef(enumChildren, enumChildren.hwndFound));
				}
			}
		}

		// Token: 0x0600210C RID: 8460 RVA: 0x000A3C64 File Offset: 0x000A1E64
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

		// Token: 0x0600210D RID: 8461 RVA: 0x000A3CA8 File Offset: 0x000A1EA8
		private void UserPreferenceChanged(object sender, UserPreferenceChangedEventArgs pref)
		{
			if (pref.Category == UserPreferenceCategory.Locale)
			{
				base.RecreateHandle();
			}
		}

		// Token: 0x0600210E RID: 8462 RVA: 0x000A3CBA File Offset: 0x000A1EBA
		private void WmCloseUp(ref Message m)
		{
			this.OnCloseUp(EventArgs.Empty);
		}

		// Token: 0x0600210F RID: 8463 RVA: 0x000A3CC8 File Offset: 0x000A1EC8
		private void WmDateTimeChange(ref Message m)
		{
			NativeMethods.NMDATETIMECHANGE nmdatetimechange = (NativeMethods.NMDATETIMECHANGE)m.GetLParam(typeof(NativeMethods.NMDATETIMECHANGE));
			DateTime d = this.value;
			bool flag = this.validTime;
			if (nmdatetimechange.dwFlags != 1)
			{
				this.validTime = true;
				this.value = DateTimePicker.SysTimeToDateTime(nmdatetimechange.st);
				this.userHasSetValue = true;
			}
			else
			{
				this.validTime = false;
			}
			if (this.value != d || flag != this.validTime)
			{
				this.OnValueChanged(EventArgs.Empty);
				this.OnTextChanged(EventArgs.Empty);
			}
		}

		// Token: 0x06002110 RID: 8464 RVA: 0x000A3D58 File Offset: 0x000A1F58
		private void WmDropDown(ref Message m)
		{
			if (this.RightToLeftLayout && this.RightToLeft == RightToLeft.Yes)
			{
				IntPtr intPtr = base.SendMessage(4104, 0, 0);
				if (intPtr != IntPtr.Zero)
				{
					int num = (int)((long)UnsafeNativeMethods.GetWindowLong(new HandleRef(this, intPtr), -20));
					num |= 5242880;
					num &= -12289;
					UnsafeNativeMethods.SetWindowLong(new HandleRef(this, intPtr), -20, new HandleRef(this, (IntPtr)num));
				}
			}
			this.OnDropDown(EventArgs.Empty);
		}

		// Token: 0x06002111 RID: 8465 RVA: 0x000A3DDC File Offset: 0x000A1FDC
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			this.SetAllControlColors();
			base.OnSystemColorsChanged(e);
		}

		// Token: 0x06002112 RID: 8466 RVA: 0x000A3DEC File Offset: 0x000A1FEC
		private void WmReflectCommand(ref Message m)
		{
			if (m.HWnd == base.Handle)
			{
				NativeMethods.NMHDR nmhdr = (NativeMethods.NMHDR)m.GetLParam(typeof(NativeMethods.NMHDR));
				int code = nmhdr.code;
				if (code == -759)
				{
					this.WmDateTimeChange(ref m);
					return;
				}
				if (code != -754)
				{
					if (code == -753)
					{
						this.WmCloseUp(ref m);
						return;
					}
				}
				else
				{
					this.WmDropDown(ref m);
				}
			}
		}

		// Token: 0x06002113 RID: 8467 RVA: 0x000A3E58 File Offset: 0x000A2058
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg != 71)
			{
				if (msg != 513)
				{
					if (msg == 8270)
					{
						this.WmReflectCommand(ref m);
						base.WndProc(ref m);
						return;
					}
					base.WndProc(ref m);
				}
				else
				{
					this.FocusInternal();
					if (!base.ValidationCancelled)
					{
						base.WndProc(ref m);
						return;
					}
				}
				return;
			}
			base.WndProc(ref m);
			this.UpdateUpDown();
		}

		// Token: 0x06002114 RID: 8468 RVA: 0x000A3EC0 File Offset: 0x000A20C0
		internal static NativeMethods.SYSTEMTIME DateTimeToSysTime(DateTime time)
		{
			return new NativeMethods.SYSTEMTIME
			{
				wYear = (short)time.Year,
				wMonth = (short)time.Month,
				wDayOfWeek = (short)time.DayOfWeek,
				wDay = (short)time.Day,
				wHour = (short)time.Hour,
				wMinute = (short)time.Minute,
				wSecond = (short)time.Second,
				wMilliseconds = 0
			};
		}

		// Token: 0x06002115 RID: 8469 RVA: 0x000A3F3D File Offset: 0x000A213D
		internal static DateTime SysTimeToDateTime(NativeMethods.SYSTEMTIME s)
		{
			return new DateTime((int)s.wYear, (int)s.wMonth, (int)s.wDay, (int)s.wHour, (int)s.wMinute, (int)s.wSecond);
		}

		// Token: 0x04000E03 RID: 3587
		protected static readonly Color DefaultTitleBackColor = SystemColors.ActiveCaption;

		// Token: 0x04000E04 RID: 3588
		protected static readonly Color DefaultTitleForeColor = SystemColors.ActiveCaptionText;

		// Token: 0x04000E05 RID: 3589
		protected static readonly Color DefaultMonthBackColor = SystemColors.Window;

		// Token: 0x04000E06 RID: 3590
		protected static readonly Color DefaultTrailingForeColor = SystemColors.GrayText;

		// Token: 0x04000E07 RID: 3591
		private static readonly object EVENT_FORMATCHANGED = new object();

		// Token: 0x04000E08 RID: 3592
		private static readonly string DateTimePickerLocalizedControlTypeString = SR.GetString("DateTimePickerLocalizedControlType");

		// Token: 0x04000E09 RID: 3593
		private const int TIMEFORMAT_NOUPDOWN = 8;

		// Token: 0x04000E0A RID: 3594
		private EventHandler onCloseUp;

		// Token: 0x04000E0B RID: 3595
		private EventHandler onDropDown;

		// Token: 0x04000E0C RID: 3596
		private EventHandler onValueChanged;

		// Token: 0x04000E0D RID: 3597
		private EventHandler onRightToLeftLayoutChanged;

		// Token: 0x04000E0E RID: 3598
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static readonly DateTime MinDateTime = new DateTime(1753, 1, 1);

		// Token: 0x04000E0F RID: 3599
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static readonly DateTime MaxDateTime = new DateTime(9998, 12, 31);

		// Token: 0x04000E10 RID: 3600
		private int style;

		// Token: 0x04000E11 RID: 3601
		private short prefHeightCache = -1;

		// Token: 0x04000E12 RID: 3602
		private bool validTime = true;

		// Token: 0x04000E13 RID: 3603
		private bool userHasSetValue;

		// Token: 0x04000E14 RID: 3604
		private DateTime value = DateTime.Now;

		// Token: 0x04000E15 RID: 3605
		private DateTime creationTime = DateTime.Now;

		// Token: 0x04000E16 RID: 3606
		private DateTime max = DateTime.MaxValue;

		// Token: 0x04000E17 RID: 3607
		private DateTime min = DateTime.MinValue;

		// Token: 0x04000E18 RID: 3608
		private Color calendarForeColor = Control.DefaultForeColor;

		// Token: 0x04000E19 RID: 3609
		private Color calendarTitleBackColor = DateTimePicker.DefaultTitleBackColor;

		// Token: 0x04000E1A RID: 3610
		private Color calendarTitleForeColor = DateTimePicker.DefaultTitleForeColor;

		// Token: 0x04000E1B RID: 3611
		private Color calendarMonthBackground = DateTimePicker.DefaultMonthBackColor;

		// Token: 0x04000E1C RID: 3612
		private Color calendarTrailingText = DateTimePicker.DefaultTrailingForeColor;

		// Token: 0x04000E1D RID: 3613
		private Font calendarFont;

		// Token: 0x04000E1E RID: 3614
		private Control.FontHandleWrapper calendarFontHandleWrapper;

		// Token: 0x04000E1F RID: 3615
		private string customFormat;

		// Token: 0x04000E20 RID: 3616
		private DateTimePickerFormat format;

		// Token: 0x04000E21 RID: 3617
		private bool rightToLeftLayout;

		// Token: 0x020005C5 RID: 1477
		private sealed class EnumChildren
		{
			// Token: 0x06005A29 RID: 23081 RVA: 0x0017C448 File Offset: 0x0017A648
			public bool enumChildren(IntPtr hwnd, IntPtr lparam)
			{
				this.hwndFound = hwnd;
				return true;
			}

			// Token: 0x04003951 RID: 14673
			public IntPtr hwndFound = IntPtr.Zero;
		}

		// Token: 0x020005C6 RID: 1478
		[ComVisible(true)]
		public class DateTimePickerAccessibleObject : Control.ControlAccessibleObject
		{
			// Token: 0x06005A2B RID: 23083 RVA: 0x000937C2 File Offset: 0x000919C2
			public DateTimePickerAccessibleObject(DateTimePicker owner) : base(owner)
			{
			}

			// Token: 0x170015CF RID: 5583
			// (get) Token: 0x06005A2C RID: 23084 RVA: 0x0017C468 File Offset: 0x0017A668
			public override string KeyboardShortcut
			{
				get
				{
					Label previousLabel = base.PreviousLabel;
					if (previousLabel != null)
					{
						char mnemonic = WindowsFormsUtils.GetMnemonic(previousLabel.Text, false);
						if (mnemonic != '\0')
						{
							return "Alt+" + mnemonic.ToString();
						}
					}
					string keyboardShortcut = base.KeyboardShortcut;
					if (keyboardShortcut == null || keyboardShortcut.Length == 0)
					{
						char mnemonic2 = WindowsFormsUtils.GetMnemonic(base.Owner.Text, false);
						if (mnemonic2 != '\0')
						{
							return "Alt+" + mnemonic2.ToString();
						}
					}
					return keyboardShortcut;
				}
			}

			// Token: 0x170015D0 RID: 5584
			// (get) Token: 0x06005A2D RID: 23085 RVA: 0x0017C4DC File Offset: 0x0017A6DC
			public override string Value
			{
				[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				get
				{
					string value = base.Value;
					if (value == null || value.Length == 0)
					{
						return base.Owner.Text;
					}
					return value;
				}
			}

			// Token: 0x170015D1 RID: 5585
			// (get) Token: 0x06005A2E RID: 23086 RVA: 0x0017C508 File Offset: 0x0017A708
			public override AccessibleStates State
			{
				get
				{
					AccessibleStates accessibleStates = base.State;
					if (((DateTimePicker)base.Owner).ShowCheckBox && ((DateTimePicker)base.Owner).Checked)
					{
						accessibleStates |= AccessibleStates.Checked;
					}
					return accessibleStates;
				}
			}

			// Token: 0x170015D2 RID: 5586
			// (get) Token: 0x06005A2F RID: 23087 RVA: 0x0017C548 File Offset: 0x0017A748
			public override AccessibleRole Role
			{
				get
				{
					AccessibleRole accessibleRole = base.Owner.AccessibleRole;
					if (accessibleRole != AccessibleRole.Default)
					{
						return accessibleRole;
					}
					if (!AccessibilityImprovements.Level3)
					{
						return AccessibleRole.DropList;
					}
					return AccessibleRole.ComboBox;
				}
			}

			// Token: 0x06005A30 RID: 23088 RVA: 0x000937CB File Offset: 0x000919CB
			internal override bool IsIAccessibleExSupported()
			{
				return AccessibilityImprovements.Level3 || base.IsIAccessibleExSupported();
			}

			// Token: 0x06005A31 RID: 23089 RVA: 0x0017C573 File Offset: 0x0017A773
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID == 30004)
				{
					return DateTimePicker.DateTimePickerLocalizedControlTypeString;
				}
				if (propertyID == 30041)
				{
					return this.IsPatternSupported(10015);
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x06005A32 RID: 23090 RVA: 0x0017C5A3 File Offset: 0x0017A7A3
			internal override bool IsPatternSupported(int patternId)
			{
				return (patternId == 10015 && ((DateTimePicker)base.Owner).ShowCheckBox) || base.IsPatternSupported(patternId);
			}

			// Token: 0x170015D3 RID: 5587
			// (get) Token: 0x06005A33 RID: 23091 RVA: 0x0017C5C8 File Offset: 0x0017A7C8
			internal override UnsafeNativeMethods.ToggleState ToggleState
			{
				get
				{
					if (!((DateTimePicker)base.Owner).Checked)
					{
						return UnsafeNativeMethods.ToggleState.ToggleState_Off;
					}
					return UnsafeNativeMethods.ToggleState.ToggleState_On;
				}
			}

			// Token: 0x06005A34 RID: 23092 RVA: 0x0017C5DF File Offset: 0x0017A7DF
			internal override void Toggle()
			{
				((DateTimePicker)base.Owner).Checked = !((DateTimePicker)base.Owner).Checked;
			}
		}
	}
}
