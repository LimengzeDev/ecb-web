using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x02000345 RID: 837
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultProperty("Value")]
	[DefaultEvent("Scroll")]
	public abstract class ScrollBar : Control
	{
		// Token: 0x06003489 RID: 13449 RVA: 0x000F148C File Offset: 0x000EF68C
		public ScrollBar()
		{
			base.SetStyle(ControlStyles.UserPaint, false);
			base.SetStyle(ControlStyles.StandardClick, false);
			base.SetStyle(ControlStyles.UseTextForAccessibility, false);
			this.TabStop = false;
			if ((this.CreateParams.Style & 1) != 0)
			{
				this.scrollOrientation = ScrollOrientation.VerticalScroll;
				return;
			}
			this.scrollOrientation = ScrollOrientation.HorizontalScroll;
		}

		// Token: 0x17000CCC RID: 3276
		// (get) Token: 0x0600348A RID: 13450 RVA: 0x0001BAF3 File Offset: 0x00019CF3
		// (set) Token: 0x0600348B RID: 13451 RVA: 0x000B0E1E File Offset: 0x000AF01E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override bool AutoSize
		{
			get
			{
				return base.AutoSize;
			}
			set
			{
				base.AutoSize = value;
			}
		}

		// Token: 0x1400027C RID: 636
		// (add) Token: 0x0600348C RID: 13452 RVA: 0x0001BB0E File Offset: 0x00019D0E
		// (remove) Token: 0x0600348D RID: 13453 RVA: 0x0001BB17 File Offset: 0x00019D17
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler AutoSizeChanged
		{
			add
			{
				base.AutoSizeChanged += value;
			}
			remove
			{
				base.AutoSizeChanged -= value;
			}
		}

		// Token: 0x17000CCD RID: 3277
		// (get) Token: 0x0600348E RID: 13454 RVA: 0x00012091 File Offset: 0x00010291
		// (set) Token: 0x0600348F RID: 13455 RVA: 0x00012099 File Offset: 0x00010299
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		// Token: 0x1400027D RID: 637
		// (add) Token: 0x06003490 RID: 13456 RVA: 0x00050CCA File Offset: 0x0004EECA
		// (remove) Token: 0x06003491 RID: 13457 RVA: 0x00050CD3 File Offset: 0x0004EED3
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

		// Token: 0x17000CCE RID: 3278
		// (get) Token: 0x06003492 RID: 13458 RVA: 0x000120A2 File Offset: 0x000102A2
		// (set) Token: 0x06003493 RID: 13459 RVA: 0x000120AA File Offset: 0x000102AA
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

		// Token: 0x1400027E RID: 638
		// (add) Token: 0x06003494 RID: 13460 RVA: 0x0001FE61 File Offset: 0x0001E061
		// (remove) Token: 0x06003495 RID: 13461 RVA: 0x0001FE6A File Offset: 0x0001E06A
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

		// Token: 0x17000CCF RID: 3279
		// (get) Token: 0x06003496 RID: 13462 RVA: 0x000120B3 File Offset: 0x000102B3
		// (set) Token: 0x06003497 RID: 13463 RVA: 0x000120BB File Offset: 0x000102BB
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

		// Token: 0x1400027F RID: 639
		// (add) Token: 0x06003498 RID: 13464 RVA: 0x0001FE73 File Offset: 0x0001E073
		// (remove) Token: 0x06003499 RID: 13465 RVA: 0x0001FE7C File Offset: 0x0001E07C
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

		// Token: 0x17000CD0 RID: 3280
		// (get) Token: 0x0600349A RID: 13466 RVA: 0x000F1504 File Offset: 0x000EF704
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ClassName = "SCROLLBAR";
				createParams.Style &= -8388609;
				return createParams;
			}
		}

		// Token: 0x17000CD1 RID: 3281
		// (get) Token: 0x0600349B RID: 13467 RVA: 0x0001BC73 File Offset: 0x00019E73
		protected override ImeMode DefaultImeMode
		{
			get
			{
				return ImeMode.Disable;
			}
		}

		// Token: 0x17000CD2 RID: 3282
		// (get) Token: 0x0600349C RID: 13468 RVA: 0x00011AA9 File Offset: 0x0000FCA9
		protected override Padding DefaultMargin
		{
			get
			{
				return Padding.Empty;
			}
		}

		// Token: 0x0600349D RID: 13469 RVA: 0x000F1536 File Offset: 0x000EF736
		protected override void RescaleConstantsForDpi(int deviceDpiOld, int deviceDpiNew)
		{
			base.RescaleConstantsForDpi(deviceDpiOld, deviceDpiNew);
			if (DpiHelper.EnableDpiChangedHighDpiImprovements && this.ScaleScrollBarForDpiChange)
			{
				base.Scale((float)deviceDpiNew / (float)deviceDpiOld);
			}
		}

		// Token: 0x17000CD3 RID: 3283
		// (get) Token: 0x0600349E RID: 13470 RVA: 0x00012162 File Offset: 0x00010362
		// (set) Token: 0x0600349F RID: 13471 RVA: 0x0001216A File Offset: 0x0001036A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Color ForeColor
		{
			get
			{
				return base.ForeColor;
			}
			set
			{
				base.ForeColor = value;
			}
		}

		// Token: 0x14000280 RID: 640
		// (add) Token: 0x060034A0 RID: 13472 RVA: 0x000529B6 File Offset: 0x00050BB6
		// (remove) Token: 0x060034A1 RID: 13473 RVA: 0x000529BF File Offset: 0x00050BBF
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

		// Token: 0x17000CD4 RID: 3284
		// (get) Token: 0x060034A2 RID: 13474 RVA: 0x00012151 File Offset: 0x00010351
		// (set) Token: 0x060034A3 RID: 13475 RVA: 0x00012159 File Offset: 0x00010359
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Font Font
		{
			get
			{
				return base.Font;
			}
			set
			{
				base.Font = value;
			}
		}

		// Token: 0x14000281 RID: 641
		// (add) Token: 0x060034A4 RID: 13476 RVA: 0x000529C8 File Offset: 0x00050BC8
		// (remove) Token: 0x060034A5 RID: 13477 RVA: 0x000529D1 File Offset: 0x00050BD1
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler FontChanged
		{
			add
			{
				base.FontChanged += value;
			}
			remove
			{
				base.FontChanged -= value;
			}
		}

		// Token: 0x17000CD5 RID: 3285
		// (get) Token: 0x060034A6 RID: 13478 RVA: 0x000120C4 File Offset: 0x000102C4
		// (set) Token: 0x060034A7 RID: 13479 RVA: 0x000120CC File Offset: 0x000102CC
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

		// Token: 0x14000282 RID: 642
		// (add) Token: 0x060034A8 RID: 13480 RVA: 0x0001C00C File Offset: 0x0001A20C
		// (remove) Token: 0x060034A9 RID: 13481 RVA: 0x0001C015 File Offset: 0x0001A215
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

		// Token: 0x17000CD6 RID: 3286
		// (get) Token: 0x060034AA RID: 13482 RVA: 0x000F155A File Offset: 0x000EF75A
		// (set) Token: 0x060034AB RID: 13483 RVA: 0x000F1578 File Offset: 0x000EF778
		[SRCategory("CatBehavior")]
		[DefaultValue(10)]
		[SRDescription("ScrollBarLargeChangeDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public int LargeChange
		{
			get
			{
				return Math.Min(this.largeChange, this.maximum - this.minimum + 1);
			}
			set
			{
				if (this.largeChange != value)
				{
					if (value < 0)
					{
						throw new ArgumentOutOfRangeException("LargeChange", SR.GetString("InvalidLowBoundArgumentEx", new object[]
						{
							"LargeChange",
							value.ToString(CultureInfo.CurrentCulture),
							0.ToString(CultureInfo.CurrentCulture)
						}));
					}
					this.largeChange = value;
					this.UpdateScrollInfo();
				}
			}
		}

		// Token: 0x17000CD7 RID: 3287
		// (get) Token: 0x060034AC RID: 13484 RVA: 0x000F15E2 File Offset: 0x000EF7E2
		// (set) Token: 0x060034AD RID: 13485 RVA: 0x000F15EA File Offset: 0x000EF7EA
		[SRCategory("CatBehavior")]
		[DefaultValue(100)]
		[SRDescription("ScrollBarMaximumDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public int Maximum
		{
			get
			{
				return this.maximum;
			}
			set
			{
				if (this.maximum != value)
				{
					if (this.minimum > value)
					{
						this.minimum = value;
					}
					if (value < this.value)
					{
						this.Value = value;
					}
					this.maximum = value;
					this.UpdateScrollInfo();
				}
			}
		}

		// Token: 0x17000CD8 RID: 3288
		// (get) Token: 0x060034AE RID: 13486 RVA: 0x000F1622 File Offset: 0x000EF822
		// (set) Token: 0x060034AF RID: 13487 RVA: 0x000F162A File Offset: 0x000EF82A
		[SRCategory("CatBehavior")]
		[DefaultValue(0)]
		[SRDescription("ScrollBarMinimumDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public int Minimum
		{
			get
			{
				return this.minimum;
			}
			set
			{
				if (this.minimum != value)
				{
					if (this.maximum < value)
					{
						this.maximum = value;
					}
					if (value > this.value)
					{
						this.value = value;
					}
					this.minimum = value;
					this.UpdateScrollInfo();
				}
			}
		}

		// Token: 0x17000CD9 RID: 3289
		// (get) Token: 0x060034B0 RID: 13488 RVA: 0x000F1662 File Offset: 0x000EF862
		// (set) Token: 0x060034B1 RID: 13489 RVA: 0x000F1678 File Offset: 0x000EF878
		[SRCategory("CatBehavior")]
		[DefaultValue(1)]
		[SRDescription("ScrollBarSmallChangeDescr")]
		public int SmallChange
		{
			get
			{
				return Math.Min(this.smallChange, this.LargeChange);
			}
			set
			{
				if (this.smallChange != value)
				{
					if (value < 0)
					{
						throw new ArgumentOutOfRangeException("SmallChange", SR.GetString("InvalidLowBoundArgumentEx", new object[]
						{
							"SmallChange",
							value.ToString(CultureInfo.CurrentCulture),
							0.ToString(CultureInfo.CurrentCulture)
						}));
					}
					this.smallChange = value;
					this.UpdateScrollInfo();
				}
			}
		}

		// Token: 0x17000CDA RID: 3290
		// (get) Token: 0x060034B2 RID: 13490 RVA: 0x000AA365 File Offset: 0x000A8565
		// (set) Token: 0x060034B3 RID: 13491 RVA: 0x000AA36D File Offset: 0x000A856D
		[DefaultValue(false)]
		public new bool TabStop
		{
			get
			{
				return base.TabStop;
			}
			set
			{
				base.TabStop = value;
			}
		}

		// Token: 0x17000CDB RID: 3291
		// (get) Token: 0x060034B4 RID: 13492 RVA: 0x0001C085 File Offset: 0x0001A285
		// (set) Token: 0x060034B5 RID: 13493 RVA: 0x0001C08D File Offset: 0x0001A28D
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

		// Token: 0x14000283 RID: 643
		// (add) Token: 0x060034B6 RID: 13494 RVA: 0x0003E685 File Offset: 0x0003C885
		// (remove) Token: 0x060034B7 RID: 13495 RVA: 0x0003E68E File Offset: 0x0003C88E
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

		// Token: 0x17000CDC RID: 3292
		// (get) Token: 0x060034B8 RID: 13496 RVA: 0x000F16E2 File Offset: 0x000EF8E2
		// (set) Token: 0x060034B9 RID: 13497 RVA: 0x000F16EC File Offset: 0x000EF8EC
		[SRCategory("CatBehavior")]
		[DefaultValue(0)]
		[Bindable(true)]
		[SRDescription("ScrollBarValueDescr")]
		public int Value
		{
			get
			{
				return this.value;
			}
			set
			{
				if (this.value != value)
				{
					if (value < this.minimum || value > this.maximum)
					{
						throw new ArgumentOutOfRangeException("Value", SR.GetString("InvalidBoundArgument", new object[]
						{
							"Value",
							value.ToString(CultureInfo.CurrentCulture),
							"'minimum'",
							"'maximum'"
						}));
					}
					this.value = value;
					this.UpdateScrollInfo();
					this.OnValueChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x17000CDD RID: 3293
		// (get) Token: 0x060034BA RID: 13498 RVA: 0x000F176E File Offset: 0x000EF96E
		// (set) Token: 0x060034BB RID: 13499 RVA: 0x000F1776 File Offset: 0x000EF976
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		[SRDescription("ControlDpiChangeScale")]
		public bool ScaleScrollBarForDpiChange
		{
			get
			{
				return this.scaleScrollBarForDpiChange;
			}
			set
			{
				this.scaleScrollBarForDpiChange = value;
			}
		}

		// Token: 0x14000284 RID: 644
		// (add) Token: 0x060034BC RID: 13500 RVA: 0x000A2DC2 File Offset: 0x000A0FC2
		// (remove) Token: 0x060034BD RID: 13501 RVA: 0x000A2DCB File Offset: 0x000A0FCB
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

		// Token: 0x14000285 RID: 645
		// (add) Token: 0x060034BE RID: 13502 RVA: 0x00020E17 File Offset: 0x0001F017
		// (remove) Token: 0x060034BF RID: 13503 RVA: 0x00020E20 File Offset: 0x0001F020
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

		// Token: 0x14000286 RID: 646
		// (add) Token: 0x060034C0 RID: 13504 RVA: 0x0001B7DB File Offset: 0x000199DB
		// (remove) Token: 0x060034C1 RID: 13505 RVA: 0x0001B7E4 File Offset: 0x000199E4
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

		// Token: 0x14000287 RID: 647
		// (add) Token: 0x060034C2 RID: 13506 RVA: 0x000A3239 File Offset: 0x000A1439
		// (remove) Token: 0x060034C3 RID: 13507 RVA: 0x000A3242 File Offset: 0x000A1442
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

		// Token: 0x14000288 RID: 648
		// (add) Token: 0x060034C4 RID: 13508 RVA: 0x0001B7ED File Offset: 0x000199ED
		// (remove) Token: 0x060034C5 RID: 13509 RVA: 0x0001B7F6 File Offset: 0x000199F6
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

		// Token: 0x14000289 RID: 649
		// (add) Token: 0x060034C6 RID: 13510 RVA: 0x000B1112 File Offset: 0x000AF312
		// (remove) Token: 0x060034C7 RID: 13511 RVA: 0x000B111B File Offset: 0x000AF31B
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event MouseEventHandler MouseDown
		{
			add
			{
				base.MouseDown += value;
			}
			remove
			{
				base.MouseDown -= value;
			}
		}

		// Token: 0x1400028A RID: 650
		// (add) Token: 0x060034C8 RID: 13512 RVA: 0x000B1124 File Offset: 0x000AF324
		// (remove) Token: 0x060034C9 RID: 13513 RVA: 0x000B112D File Offset: 0x000AF32D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event MouseEventHandler MouseUp
		{
			add
			{
				base.MouseUp += value;
			}
			remove
			{
				base.MouseUp -= value;
			}
		}

		// Token: 0x1400028B RID: 651
		// (add) Token: 0x060034CA RID: 13514 RVA: 0x000B1136 File Offset: 0x000AF336
		// (remove) Token: 0x060034CB RID: 13515 RVA: 0x000B113F File Offset: 0x000AF33F
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event MouseEventHandler MouseMove
		{
			add
			{
				base.MouseMove += value;
			}
			remove
			{
				base.MouseMove -= value;
			}
		}

		// Token: 0x1400028C RID: 652
		// (add) Token: 0x060034CC RID: 13516 RVA: 0x000F177F File Offset: 0x000EF97F
		// (remove) Token: 0x060034CD RID: 13517 RVA: 0x000F1792 File Offset: 0x000EF992
		[SRCategory("CatAction")]
		[SRDescription("ScrollBarOnScrollDescr")]
		public event ScrollEventHandler Scroll
		{
			add
			{
				base.Events.AddHandler(ScrollBar.EVENT_SCROLL, value);
			}
			remove
			{
				base.Events.RemoveHandler(ScrollBar.EVENT_SCROLL, value);
			}
		}

		// Token: 0x1400028D RID: 653
		// (add) Token: 0x060034CE RID: 13518 RVA: 0x000F17A5 File Offset: 0x000EF9A5
		// (remove) Token: 0x060034CF RID: 13519 RVA: 0x000F17B8 File Offset: 0x000EF9B8
		[SRCategory("CatAction")]
		[SRDescription("valueChangedEventDescr")]
		public event EventHandler ValueChanged
		{
			add
			{
				base.Events.AddHandler(ScrollBar.EVENT_VALUECHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(ScrollBar.EVENT_VALUECHANGED, value);
			}
		}

		// Token: 0x060034D0 RID: 13520 RVA: 0x000F17CB File Offset: 0x000EF9CB
		protected override Rectangle GetScaledBounds(Rectangle bounds, SizeF factor, BoundsSpecified specified)
		{
			if (this.scrollOrientation == ScrollOrientation.VerticalScroll)
			{
				specified &= ~BoundsSpecified.Width;
			}
			else
			{
				specified &= ~BoundsSpecified.Height;
			}
			return base.GetScaledBounds(bounds, factor, specified);
		}

		// Token: 0x060034D1 RID: 13521 RVA: 0x000F17ED File Offset: 0x000EF9ED
		internal override IntPtr InitializeDCForWmCtlColor(IntPtr dc, int msg)
		{
			return IntPtr.Zero;
		}

		// Token: 0x060034D2 RID: 13522 RVA: 0x000F17F4 File Offset: 0x000EF9F4
		protected override void OnEnabledChanged(EventArgs e)
		{
			if (base.Enabled)
			{
				this.UpdateScrollInfo();
			}
			base.OnEnabledChanged(e);
		}

		// Token: 0x060034D3 RID: 13523 RVA: 0x000F180B File Offset: 0x000EFA0B
		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			this.UpdateScrollInfo();
		}

		// Token: 0x060034D4 RID: 13524 RVA: 0x000F181C File Offset: 0x000EFA1C
		protected virtual void OnScroll(ScrollEventArgs se)
		{
			ScrollEventHandler scrollEventHandler = (ScrollEventHandler)base.Events[ScrollBar.EVENT_SCROLL];
			if (scrollEventHandler != null)
			{
				scrollEventHandler(this, se);
			}
		}

		// Token: 0x060034D5 RID: 13525 RVA: 0x000F184C File Offset: 0x000EFA4C
		protected override void OnMouseWheel(MouseEventArgs e)
		{
			this.wheelDelta += e.Delta;
			bool flag = false;
			while (Math.Abs(this.wheelDelta) >= 120)
			{
				if (this.wheelDelta > 0)
				{
					this.wheelDelta -= 120;
					this.DoScroll(ScrollEventType.SmallDecrement);
					flag = true;
				}
				else
				{
					this.wheelDelta += 120;
					this.DoScroll(ScrollEventType.SmallIncrement);
					flag = true;
				}
			}
			if (flag)
			{
				this.DoScroll(ScrollEventType.EndScroll);
			}
			if (e is HandledMouseEventArgs)
			{
				((HandledMouseEventArgs)e).Handled = true;
			}
			base.OnMouseWheel(e);
		}

		// Token: 0x060034D6 RID: 13526 RVA: 0x000F18E0 File Offset: 0x000EFAE0
		protected virtual void OnValueChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[ScrollBar.EVENT_VALUECHANGED];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060034D7 RID: 13527 RVA: 0x000F190E File Offset: 0x000EFB0E
		private int ReflectPosition(int position)
		{
			if (this is HScrollBar)
			{
				return this.minimum + (this.maximum - this.LargeChange + 1) - position;
			}
			return position;
		}

		// Token: 0x060034D8 RID: 13528 RVA: 0x000F1934 File Offset: 0x000EFB34
		public override string ToString()
		{
			string text = base.ToString();
			return string.Concat(new string[]
			{
				text,
				", Minimum: ",
				this.Minimum.ToString(CultureInfo.CurrentCulture),
				", Maximum: ",
				this.Maximum.ToString(CultureInfo.CurrentCulture),
				", Value: ",
				this.Value.ToString(CultureInfo.CurrentCulture)
			});
		}

		// Token: 0x060034D9 RID: 13529 RVA: 0x000F19B4 File Offset: 0x000EFBB4
		protected void UpdateScrollInfo()
		{
			if (base.IsHandleCreated && base.Enabled)
			{
				NativeMethods.SCROLLINFO scrollinfo = new NativeMethods.SCROLLINFO();
				scrollinfo.cbSize = Marshal.SizeOf(typeof(NativeMethods.SCROLLINFO));
				scrollinfo.fMask = 23;
				scrollinfo.nMin = this.minimum;
				scrollinfo.nMax = this.maximum;
				scrollinfo.nPage = this.LargeChange;
				if (this.RightToLeft == RightToLeft.Yes)
				{
					scrollinfo.nPos = this.ReflectPosition(this.value);
				}
				else
				{
					scrollinfo.nPos = this.value;
				}
				scrollinfo.nTrackPos = 0;
				UnsafeNativeMethods.SetScrollInfo(new HandleRef(this, base.Handle), 2, scrollinfo, true);
			}
		}

		// Token: 0x060034DA RID: 13530 RVA: 0x000F1A64 File Offset: 0x000EFC64
		private void WmReflectScroll(ref Message m)
		{
			ScrollEventType type = (ScrollEventType)NativeMethods.Util.LOWORD(m.WParam);
			this.DoScroll(type);
		}

		// Token: 0x060034DB RID: 13531 RVA: 0x000F1A84 File Offset: 0x000EFC84
		private void DoScroll(ScrollEventType type)
		{
			if (this.RightToLeft == RightToLeft.Yes)
			{
				switch (type)
				{
				case ScrollEventType.SmallDecrement:
					type = ScrollEventType.SmallIncrement;
					break;
				case ScrollEventType.SmallIncrement:
					type = ScrollEventType.SmallDecrement;
					break;
				case ScrollEventType.LargeDecrement:
					type = ScrollEventType.LargeIncrement;
					break;
				case ScrollEventType.LargeIncrement:
					type = ScrollEventType.LargeDecrement;
					break;
				case ScrollEventType.First:
					type = ScrollEventType.Last;
					break;
				case ScrollEventType.Last:
					type = ScrollEventType.First;
					break;
				}
			}
			int newValue = this.value;
			int oldValue = this.value;
			switch (type)
			{
			case ScrollEventType.SmallDecrement:
				newValue = Math.Max(this.value - this.SmallChange, this.minimum);
				break;
			case ScrollEventType.SmallIncrement:
				newValue = Math.Min(this.value + this.SmallChange, this.maximum - this.LargeChange + 1);
				break;
			case ScrollEventType.LargeDecrement:
				newValue = Math.Max(this.value - this.LargeChange, this.minimum);
				break;
			case ScrollEventType.LargeIncrement:
				newValue = Math.Min(this.value + this.LargeChange, this.maximum - this.LargeChange + 1);
				break;
			case ScrollEventType.ThumbPosition:
			case ScrollEventType.ThumbTrack:
			{
				NativeMethods.SCROLLINFO scrollinfo = new NativeMethods.SCROLLINFO();
				scrollinfo.fMask = 16;
				SafeNativeMethods.GetScrollInfo(new HandleRef(this, base.Handle), 2, scrollinfo);
				if (this.RightToLeft == RightToLeft.Yes)
				{
					newValue = this.ReflectPosition(scrollinfo.nTrackPos);
				}
				else
				{
					newValue = scrollinfo.nTrackPos;
				}
				break;
			}
			case ScrollEventType.First:
				newValue = this.minimum;
				break;
			case ScrollEventType.Last:
				newValue = this.maximum - this.LargeChange + 1;
				break;
			}
			ScrollEventArgs scrollEventArgs = new ScrollEventArgs(type, oldValue, newValue, this.scrollOrientation);
			this.OnScroll(scrollEventArgs);
			this.Value = scrollEventArgs.NewValue;
		}

		// Token: 0x060034DC RID: 13532 RVA: 0x000F1C20 File Offset: 0x000EFE20
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg != 5)
			{
				if (msg != 20)
				{
					if (msg - 8468 <= 1)
					{
						this.WmReflectScroll(ref m);
						return;
					}
					base.WndProc(ref m);
				}
			}
			else if (UnsafeNativeMethods.GetFocus() == base.Handle)
			{
				this.DefWndProc(ref m);
				base.SendMessage(8, 0, 0);
				base.SendMessage(7, 0, 0);
				return;
			}
		}

		// Token: 0x04002063 RID: 8291
		private static readonly object EVENT_SCROLL = new object();

		// Token: 0x04002064 RID: 8292
		private static readonly object EVENT_VALUECHANGED = new object();

		// Token: 0x04002065 RID: 8293
		private int minimum;

		// Token: 0x04002066 RID: 8294
		private int maximum = 100;

		// Token: 0x04002067 RID: 8295
		private int smallChange = 1;

		// Token: 0x04002068 RID: 8296
		private int largeChange = 10;

		// Token: 0x04002069 RID: 8297
		private int value;

		// Token: 0x0400206A RID: 8298
		private ScrollOrientation scrollOrientation;

		// Token: 0x0400206B RID: 8299
		private int wheelDelta;

		// Token: 0x0400206C RID: 8300
		private bool scaleScrollBarForDpiChange = true;
	}
}
