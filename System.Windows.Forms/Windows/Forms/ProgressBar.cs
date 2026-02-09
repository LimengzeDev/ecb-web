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
	// Token: 0x02000317 RID: 791
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultProperty("Value")]
	[DefaultBindingProperty("Value")]
	[SRDescription("DescriptionProgressBar")]
	public class ProgressBar : Control
	{
		// Token: 0x06003043 RID: 12355 RVA: 0x000E2D50 File Offset: 0x000E0F50
		public ProgressBar()
		{
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.Selectable | ControlStyles.UseTextForAccessibility, false);
			this.ForeColor = this.defaultForeColor;
		}

		// Token: 0x17000C04 RID: 3076
		// (get) Token: 0x06003044 RID: 12356 RVA: 0x000E2DA0 File Offset: 0x000E0FA0
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ClassName = "msctls_progress32";
				if (this.Style == ProgressBarStyle.Continuous)
				{
					createParams.Style |= 1;
				}
				else if (this.Style == ProgressBarStyle.Marquee && !base.DesignMode)
				{
					createParams.Style |= 8;
				}
				if (this.RightToLeft == RightToLeft.Yes && this.RightToLeftLayout)
				{
					createParams.ExStyle |= 4194304;
					createParams.ExStyle &= -28673;
				}
				return createParams;
			}
		}

		// Token: 0x17000C05 RID: 3077
		// (get) Token: 0x06003045 RID: 12357 RVA: 0x000B0E0D File Offset: 0x000AF00D
		// (set) Token: 0x06003046 RID: 12358 RVA: 0x000B0E15 File Offset: 0x000AF015
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool AllowDrop
		{
			get
			{
				return base.AllowDrop;
			}
			set
			{
				base.AllowDrop = value;
			}
		}

		// Token: 0x17000C06 RID: 3078
		// (get) Token: 0x06003047 RID: 12359 RVA: 0x000120A2 File Offset: 0x000102A2
		// (set) Token: 0x06003048 RID: 12360 RVA: 0x000120AA File Offset: 0x000102AA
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

		// Token: 0x17000C07 RID: 3079
		// (get) Token: 0x06003049 RID: 12361 RVA: 0x000E2E2D File Offset: 0x000E102D
		// (set) Token: 0x0600304A RID: 12362 RVA: 0x000E2E38 File Offset: 0x000E1038
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		[DefaultValue(ProgressBarStyle.Blocks)]
		[SRCategory("CatBehavior")]
		[SRDescription("ProgressBarStyleDescr")]
		public ProgressBarStyle Style
		{
			get
			{
				return this.style;
			}
			set
			{
				if (this.style != value)
				{
					if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
					{
						throw new InvalidEnumArgumentException("value", (int)value, typeof(ProgressBarStyle));
					}
					this.style = value;
					if (base.IsHandleCreated)
					{
						base.RecreateHandle();
					}
					if (this.style == ProgressBarStyle.Marquee)
					{
						this.StartMarquee();
					}
				}
			}
		}

		// Token: 0x14000244 RID: 580
		// (add) Token: 0x0600304B RID: 12363 RVA: 0x0001FE61 File Offset: 0x0001E061
		// (remove) Token: 0x0600304C RID: 12364 RVA: 0x0001FE6A File Offset: 0x0001E06A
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

		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x0600304D RID: 12365 RVA: 0x000120B3 File Offset: 0x000102B3
		// (set) Token: 0x0600304E RID: 12366 RVA: 0x000120BB File Offset: 0x000102BB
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

		// Token: 0x14000245 RID: 581
		// (add) Token: 0x0600304F RID: 12367 RVA: 0x0001FE73 File Offset: 0x0001E073
		// (remove) Token: 0x06003050 RID: 12368 RVA: 0x0001FE7C File Offset: 0x0001E07C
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

		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x06003051 RID: 12369 RVA: 0x000DA4AB File Offset: 0x000D86AB
		// (set) Token: 0x06003052 RID: 12370 RVA: 0x000DA4B3 File Offset: 0x000D86B3
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new bool CausesValidation
		{
			get
			{
				return base.CausesValidation;
			}
			set
			{
				base.CausesValidation = value;
			}
		}

		// Token: 0x14000246 RID: 582
		// (add) Token: 0x06003053 RID: 12371 RVA: 0x000DA4BC File Offset: 0x000D86BC
		// (remove) Token: 0x06003054 RID: 12372 RVA: 0x000DA4C5 File Offset: 0x000D86C5
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler CausesValidationChanged
		{
			add
			{
				base.CausesValidationChanged += value;
			}
			remove
			{
				base.CausesValidationChanged -= value;
			}
		}

		// Token: 0x17000C0A RID: 3082
		// (get) Token: 0x06003055 RID: 12373 RVA: 0x0001BC73 File Offset: 0x00019E73
		protected override ImeMode DefaultImeMode
		{
			get
			{
				return ImeMode.Disable;
			}
		}

		// Token: 0x17000C0B RID: 3083
		// (get) Token: 0x06003056 RID: 12374 RVA: 0x000E2E98 File Offset: 0x000E1098
		protected override Size DefaultSize
		{
			get
			{
				return new Size(100, 23);
			}
		}

		// Token: 0x17000C0C RID: 3084
		// (get) Token: 0x06003057 RID: 12375 RVA: 0x000A2F02 File Offset: 0x000A1102
		// (set) Token: 0x06003058 RID: 12376 RVA: 0x000A2F0A File Offset: 0x000A110A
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

		// Token: 0x17000C0D RID: 3085
		// (get) Token: 0x06003059 RID: 12377 RVA: 0x00012151 File Offset: 0x00010351
		// (set) Token: 0x0600305A RID: 12378 RVA: 0x00012159 File Offset: 0x00010359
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

		// Token: 0x14000247 RID: 583
		// (add) Token: 0x0600305B RID: 12379 RVA: 0x000529C8 File Offset: 0x00050BC8
		// (remove) Token: 0x0600305C RID: 12380 RVA: 0x000529D1 File Offset: 0x00050BD1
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

		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x0600305D RID: 12381 RVA: 0x000120C4 File Offset: 0x000102C4
		// (set) Token: 0x0600305E RID: 12382 RVA: 0x000120CC File Offset: 0x000102CC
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

		// Token: 0x14000248 RID: 584
		// (add) Token: 0x0600305F RID: 12383 RVA: 0x0001C00C File Offset: 0x0001A20C
		// (remove) Token: 0x06003060 RID: 12384 RVA: 0x0001C015 File Offset: 0x0001A215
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

		// Token: 0x17000C0F RID: 3087
		// (get) Token: 0x06003061 RID: 12385 RVA: 0x000E2EA3 File Offset: 0x000E10A3
		// (set) Token: 0x06003062 RID: 12386 RVA: 0x000E2EAB File Offset: 0x000E10AB
		[DefaultValue(100)]
		[SRCategory("CatBehavior")]
		[SRDescription("ProgressBarMarqueeAnimationSpeed")]
		public int MarqueeAnimationSpeed
		{
			get
			{
				return this.marqueeSpeed;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("MarqueeAnimationSpeed must be non-negative");
				}
				this.marqueeSpeed = value;
				if (!base.DesignMode)
				{
					this.StartMarquee();
				}
			}
		}

		// Token: 0x06003063 RID: 12387 RVA: 0x000E2ED4 File Offset: 0x000E10D4
		private void StartMarquee()
		{
			if (base.IsHandleCreated && this.style == ProgressBarStyle.Marquee)
			{
				if (this.marqueeSpeed == 0)
				{
					base.SendMessage(1034, 0, this.marqueeSpeed);
					return;
				}
				base.SendMessage(1034, 1, this.marqueeSpeed);
			}
		}

		// Token: 0x17000C10 RID: 3088
		// (get) Token: 0x06003064 RID: 12388 RVA: 0x000E2F21 File Offset: 0x000E1121
		// (set) Token: 0x06003065 RID: 12389 RVA: 0x000E2F2C File Offset: 0x000E112C
		[DefaultValue(100)]
		[SRCategory("CatBehavior")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[SRDescription("ProgressBarMaximumDescr")]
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
					if (value < 0)
					{
						throw new ArgumentOutOfRangeException("Maximum", SR.GetString("InvalidLowBoundArgumentEx", new object[]
						{
							"Maximum",
							value.ToString(CultureInfo.CurrentCulture),
							0.ToString(CultureInfo.CurrentCulture)
						}));
					}
					if (this.minimum > value)
					{
						this.minimum = value;
					}
					this.maximum = value;
					if (this.value > this.maximum)
					{
						this.value = this.maximum;
					}
					if (base.IsHandleCreated)
					{
						base.SendMessage(1030, this.minimum, this.maximum);
						this.UpdatePos();
					}
				}
			}
		}

		// Token: 0x17000C11 RID: 3089
		// (get) Token: 0x06003066 RID: 12390 RVA: 0x000E2FE3 File Offset: 0x000E11E3
		// (set) Token: 0x06003067 RID: 12391 RVA: 0x000E2FEC File Offset: 0x000E11EC
		[DefaultValue(0)]
		[SRCategory("CatBehavior")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[SRDescription("ProgressBarMinimumDescr")]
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
					if (value < 0)
					{
						throw new ArgumentOutOfRangeException("Minimum", SR.GetString("InvalidLowBoundArgumentEx", new object[]
						{
							"Minimum",
							value.ToString(CultureInfo.CurrentCulture),
							0.ToString(CultureInfo.CurrentCulture)
						}));
					}
					if (this.maximum < value)
					{
						this.maximum = value;
					}
					this.minimum = value;
					if (this.value < this.minimum)
					{
						this.value = this.minimum;
					}
					if (base.IsHandleCreated)
					{
						base.SendMessage(1030, this.minimum, this.maximum);
						this.UpdatePos();
					}
				}
			}
		}

		// Token: 0x06003068 RID: 12392 RVA: 0x000E30A3 File Offset: 0x000E12A3
		protected override void OnBackColorChanged(EventArgs e)
		{
			base.OnBackColorChanged(e);
			if (base.IsHandleCreated)
			{
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 8193, 0, ColorTranslator.ToWin32(this.BackColor));
			}
		}

		// Token: 0x06003069 RID: 12393 RVA: 0x000E30D7 File Offset: 0x000E12D7
		protected override void OnForeColorChanged(EventArgs e)
		{
			base.OnForeColorChanged(e);
			if (base.IsHandleCreated)
			{
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 1033, 0, ColorTranslator.ToWin32(this.ForeColor));
			}
		}

		// Token: 0x17000C12 RID: 3090
		// (get) Token: 0x0600306A RID: 12394 RVA: 0x0002057A File Offset: 0x0001E77A
		// (set) Token: 0x0600306B RID: 12395 RVA: 0x00020582 File Offset: 0x0001E782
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

		// Token: 0x14000249 RID: 585
		// (add) Token: 0x0600306C RID: 12396 RVA: 0x0002058B File Offset: 0x0001E78B
		// (remove) Token: 0x0600306D RID: 12397 RVA: 0x00020594 File Offset: 0x0001E794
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

		// Token: 0x17000C13 RID: 3091
		// (get) Token: 0x0600306E RID: 12398 RVA: 0x000E310B File Offset: 0x000E130B
		// (set) Token: 0x0600306F RID: 12399 RVA: 0x000E3114 File Offset: 0x000E1314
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

		// Token: 0x1400024A RID: 586
		// (add) Token: 0x06003070 RID: 12400 RVA: 0x000E3168 File Offset: 0x000E1368
		// (remove) Token: 0x06003071 RID: 12401 RVA: 0x000E3181 File Offset: 0x000E1381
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

		// Token: 0x17000C14 RID: 3092
		// (get) Token: 0x06003072 RID: 12402 RVA: 0x000E319A File Offset: 0x000E139A
		// (set) Token: 0x06003073 RID: 12403 RVA: 0x000E31A2 File Offset: 0x000E13A2
		[DefaultValue(10)]
		[SRCategory("CatBehavior")]
		[SRDescription("ProgressBarStepDescr")]
		public int Step
		{
			get
			{
				return this.step;
			}
			set
			{
				this.step = value;
				if (base.IsHandleCreated)
				{
					base.SendMessage(1028, this.step, 0);
				}
			}
		}

		// Token: 0x17000C15 RID: 3093
		// (get) Token: 0x06003074 RID: 12404 RVA: 0x000AA365 File Offset: 0x000A8565
		// (set) Token: 0x06003075 RID: 12405 RVA: 0x000AA36D File Offset: 0x000A856D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x1400024B RID: 587
		// (add) Token: 0x06003076 RID: 12406 RVA: 0x000AA376 File Offset: 0x000A8576
		// (remove) Token: 0x06003077 RID: 12407 RVA: 0x000AA37F File Offset: 0x000A857F
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler TabStopChanged
		{
			add
			{
				base.TabStopChanged += value;
			}
			remove
			{
				base.TabStopChanged -= value;
			}
		}

		// Token: 0x17000C16 RID: 3094
		// (get) Token: 0x06003078 RID: 12408 RVA: 0x0001C085 File Offset: 0x0001A285
		// (set) Token: 0x06003079 RID: 12409 RVA: 0x0001C08D File Offset: 0x0001A28D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Bindable(false)]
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

		// Token: 0x1400024C RID: 588
		// (add) Token: 0x0600307A RID: 12410 RVA: 0x0003E685 File Offset: 0x0003C885
		// (remove) Token: 0x0600307B RID: 12411 RVA: 0x0003E68E File Offset: 0x0003C88E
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

		// Token: 0x17000C17 RID: 3095
		// (get) Token: 0x0600307C RID: 12412 RVA: 0x000E31C6 File Offset: 0x000E13C6
		// (set) Token: 0x0600307D RID: 12413 RVA: 0x000E31D0 File Offset: 0x000E13D0
		[DefaultValue(0)]
		[SRCategory("CatBehavior")]
		[Bindable(true)]
		[SRDescription("ProgressBarValueDescr")]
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
					this.UpdatePos();
				}
			}
		}

		// Token: 0x1400024D RID: 589
		// (add) Token: 0x0600307E RID: 12414 RVA: 0x0001B7DB File Offset: 0x000199DB
		// (remove) Token: 0x0600307F RID: 12415 RVA: 0x0001B7E4 File Offset: 0x000199E4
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

		// Token: 0x1400024E RID: 590
		// (add) Token: 0x06003080 RID: 12416 RVA: 0x0001B7ED File Offset: 0x000199ED
		// (remove) Token: 0x06003081 RID: 12417 RVA: 0x0001B7F6 File Offset: 0x000199F6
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

		// Token: 0x1400024F RID: 591
		// (add) Token: 0x06003082 RID: 12418 RVA: 0x000B10DC File Offset: 0x000AF2DC
		// (remove) Token: 0x06003083 RID: 12419 RVA: 0x000B10E5 File Offset: 0x000AF2E5
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event KeyEventHandler KeyUp
		{
			add
			{
				base.KeyUp += value;
			}
			remove
			{
				base.KeyUp -= value;
			}
		}

		// Token: 0x14000250 RID: 592
		// (add) Token: 0x06003084 RID: 12420 RVA: 0x000B10EE File Offset: 0x000AF2EE
		// (remove) Token: 0x06003085 RID: 12421 RVA: 0x000B10F7 File Offset: 0x000AF2F7
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event KeyEventHandler KeyDown
		{
			add
			{
				base.KeyDown += value;
			}
			remove
			{
				base.KeyDown -= value;
			}
		}

		// Token: 0x14000251 RID: 593
		// (add) Token: 0x06003086 RID: 12422 RVA: 0x000B1100 File Offset: 0x000AF300
		// (remove) Token: 0x06003087 RID: 12423 RVA: 0x000B1109 File Offset: 0x000AF309
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event KeyPressEventHandler KeyPress
		{
			add
			{
				base.KeyPress += value;
			}
			remove
			{
				base.KeyPress -= value;
			}
		}

		// Token: 0x14000252 RID: 594
		// (add) Token: 0x06003088 RID: 12424 RVA: 0x000DAF0C File Offset: 0x000D910C
		// (remove) Token: 0x06003089 RID: 12425 RVA: 0x000DAF15 File Offset: 0x000D9115
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler Enter
		{
			add
			{
				base.Enter += value;
			}
			remove
			{
				base.Enter -= value;
			}
		}

		// Token: 0x14000253 RID: 595
		// (add) Token: 0x0600308A RID: 12426 RVA: 0x000DAF1E File Offset: 0x000D911E
		// (remove) Token: 0x0600308B RID: 12427 RVA: 0x000DAF27 File Offset: 0x000D9127
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler Leave
		{
			add
			{
				base.Leave += value;
			}
			remove
			{
				base.Leave -= value;
			}
		}

		// Token: 0x14000254 RID: 596
		// (add) Token: 0x0600308C RID: 12428 RVA: 0x00020E17 File Offset: 0x0001F017
		// (remove) Token: 0x0600308D RID: 12429 RVA: 0x00020E20 File Offset: 0x0001F020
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

		// Token: 0x0600308E RID: 12430 RVA: 0x000E3248 File Offset: 0x000E1448
		protected override void CreateHandle()
		{
			if (!base.RecreatingHandle)
			{
				IntPtr userCookie = UnsafeNativeMethods.ThemingScope.Activate();
				try
				{
					SafeNativeMethods.InitCommonControlsEx(new NativeMethods.INITCOMMONCONTROLSEX
					{
						dwICC = 32
					});
				}
				finally
				{
					UnsafeNativeMethods.ThemingScope.Deactivate(userCookie);
				}
			}
			base.CreateHandle();
		}

		// Token: 0x0600308F RID: 12431 RVA: 0x000E3298 File Offset: 0x000E1498
		public void Increment(int value)
		{
			if (this.Style == ProgressBarStyle.Marquee)
			{
				throw new InvalidOperationException(SR.GetString("ProgressBarIncrementMarqueeException"));
			}
			this.value += value;
			if (this.value < this.minimum)
			{
				this.value = this.minimum;
			}
			if (this.value > this.maximum)
			{
				this.value = this.maximum;
			}
			this.UpdatePos();
		}

		// Token: 0x06003090 RID: 12432 RVA: 0x000E3308 File Offset: 0x000E1508
		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			base.SendMessage(1030, this.minimum, this.maximum);
			base.SendMessage(1028, this.step, 0);
			base.SendMessage(1026, this.value, 0);
			UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 8193, 0, ColorTranslator.ToWin32(this.BackColor));
			UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 1033, 0, ColorTranslator.ToWin32(this.ForeColor));
			this.StartMarquee();
			SystemEvents.UserPreferenceChanged += this.UserPreferenceChangedHandler;
		}

		// Token: 0x06003091 RID: 12433 RVA: 0x000E33B7 File Offset: 0x000E15B7
		protected override void OnHandleDestroyed(EventArgs e)
		{
			SystemEvents.UserPreferenceChanged -= this.UserPreferenceChangedHandler;
			base.OnHandleDestroyed(e);
		}

		// Token: 0x06003092 RID: 12434 RVA: 0x000E33D1 File Offset: 0x000E15D1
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

		// Token: 0x06003093 RID: 12435 RVA: 0x000E3400 File Offset: 0x000E1600
		public void PerformStep()
		{
			if (this.Style == ProgressBarStyle.Marquee)
			{
				throw new InvalidOperationException(SR.GetString("ProgressBarPerformStepMarqueeException"));
			}
			this.Increment(this.step);
		}

		// Token: 0x06003094 RID: 12436 RVA: 0x000E3427 File Offset: 0x000E1627
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void ResetForeColor()
		{
			this.ForeColor = this.defaultForeColor;
		}

		// Token: 0x06003095 RID: 12437 RVA: 0x000E3435 File Offset: 0x000E1635
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal override bool ShouldSerializeForeColor()
		{
			return this.ForeColor != this.defaultForeColor;
		}

		// Token: 0x17000C18 RID: 3096
		// (get) Token: 0x06003096 RID: 12438 RVA: 0x00020CFB File Offset: 0x0001EEFB
		internal override bool SupportsUiaProviders
		{
			get
			{
				return AccessibilityImprovements.Level3 && !base.DesignMode;
			}
		}

		// Token: 0x06003097 RID: 12439 RVA: 0x000E3448 File Offset: 0x000E1648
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

		// Token: 0x06003098 RID: 12440 RVA: 0x000E34C5 File Offset: 0x000E16C5
		private void UpdatePos()
		{
			if (base.IsHandleCreated)
			{
				base.SendMessage(1026, this.value, 0);
			}
		}

		// Token: 0x06003099 RID: 12441 RVA: 0x000E34E4 File Offset: 0x000E16E4
		private void UserPreferenceChangedHandler(object o, UserPreferenceChangedEventArgs e)
		{
			if (base.IsHandleCreated)
			{
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 1033, 0, ColorTranslator.ToWin32(this.ForeColor));
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 8193, 0, ColorTranslator.ToWin32(this.BackColor));
			}
		}

		// Token: 0x0600309A RID: 12442 RVA: 0x000E353F File Offset: 0x000E173F
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			if (AccessibilityImprovements.Level3)
			{
				return new ProgressBar.ProgressBarAccessibleObject(this);
			}
			return base.CreateAccessibilityInstance();
		}

		// Token: 0x04001DAE RID: 7598
		private int minimum;

		// Token: 0x04001DAF RID: 7599
		private int maximum = 100;

		// Token: 0x04001DB0 RID: 7600
		private int step = 10;

		// Token: 0x04001DB1 RID: 7601
		private int value;

		// Token: 0x04001DB2 RID: 7602
		private int marqueeSpeed = 100;

		// Token: 0x04001DB3 RID: 7603
		private Color defaultForeColor = SystemColors.Highlight;

		// Token: 0x04001DB4 RID: 7604
		private ProgressBarStyle style;

		// Token: 0x04001DB5 RID: 7605
		private EventHandler onRightToLeftLayoutChanged;

		// Token: 0x04001DB6 RID: 7606
		private bool rightToLeftLayout;

		// Token: 0x02000700 RID: 1792
		[ComVisible(true)]
		internal class ProgressBarAccessibleObject : Control.ControlAccessibleObject
		{
			// Token: 0x06005FBF RID: 24511 RVA: 0x000937C2 File Offset: 0x000919C2
			internal ProgressBarAccessibleObject(ProgressBar owner) : base(owner)
			{
			}

			// Token: 0x170016E3 RID: 5859
			// (get) Token: 0x06005FC0 RID: 24512 RVA: 0x00189A38 File Offset: 0x00187C38
			private ProgressBar OwningProgressBar
			{
				get
				{
					return base.Owner as ProgressBar;
				}
			}

			// Token: 0x06005FC1 RID: 24513 RVA: 0x000937CB File Offset: 0x000919CB
			internal override bool IsIAccessibleExSupported()
			{
				return AccessibilityImprovements.Level3 || base.IsIAccessibleExSupported();
			}

			// Token: 0x06005FC2 RID: 24514 RVA: 0x00189A45 File Offset: 0x00187C45
			internal override bool IsPatternSupported(int patternId)
			{
				return patternId == 10002 || patternId == 10003 || patternId == 10018 || base.IsPatternSupported(patternId);
			}

			// Token: 0x06005FC3 RID: 24515 RVA: 0x00189A68 File Offset: 0x00187C68
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID > 30009)
				{
					if (propertyID <= 30043)
					{
						if (propertyID != 30033 && propertyID != 30043)
						{
							goto IL_7F;
						}
					}
					else if (propertyID != 30048)
					{
						if (propertyID - 30051 > 1)
						{
							goto IL_7F;
						}
						return double.NaN;
					}
					return true;
				}
				if (propertyID == 30003)
				{
					return 50012;
				}
				if (propertyID == 30005)
				{
					return this.Name;
				}
				if (propertyID == 30009)
				{
					return true;
				}
				IL_7F:
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x06005FC4 RID: 24516 RVA: 0x00189AFB File Offset: 0x00187CFB
			internal override void SetValue(double newValue)
			{
				throw new InvalidOperationException("Progress Bar is read-only.");
			}

			// Token: 0x170016E4 RID: 5860
			// (get) Token: 0x06005FC5 RID: 24517 RVA: 0x0000E258 File Offset: 0x0000C458
			internal override double LargeChange
			{
				get
				{
					return double.NaN;
				}
			}

			// Token: 0x170016E5 RID: 5861
			// (get) Token: 0x06005FC6 RID: 24518 RVA: 0x00189B08 File Offset: 0x00187D08
			internal override double Maximum
			{
				get
				{
					ProgressBar owningProgressBar = this.OwningProgressBar;
					int? num = (owningProgressBar != null) ? new int?(owningProgressBar.Maximum) : null;
					if (num == null)
					{
						return double.NaN;
					}
					return (double)num.GetValueOrDefault();
				}
			}

			// Token: 0x170016E6 RID: 5862
			// (get) Token: 0x06005FC7 RID: 24519 RVA: 0x00189B50 File Offset: 0x00187D50
			internal override double Minimum
			{
				get
				{
					ProgressBar owningProgressBar = this.OwningProgressBar;
					int? num = (owningProgressBar != null) ? new int?(owningProgressBar.Minimum) : null;
					if (num == null)
					{
						return double.NaN;
					}
					return (double)num.GetValueOrDefault();
				}
			}

			// Token: 0x170016E7 RID: 5863
			// (get) Token: 0x06005FC8 RID: 24520 RVA: 0x0000E258 File Offset: 0x0000C458
			internal override double SmallChange
			{
				get
				{
					return double.NaN;
				}
			}

			// Token: 0x170016E8 RID: 5864
			// (get) Token: 0x06005FC9 RID: 24521 RVA: 0x00189B98 File Offset: 0x00187D98
			internal override double RangeValue
			{
				get
				{
					ProgressBar owningProgressBar = this.OwningProgressBar;
					int? num = (owningProgressBar != null) ? new int?(owningProgressBar.Value) : null;
					if (num == null)
					{
						return double.NaN;
					}
					return (double)num.GetValueOrDefault();
				}
			}

			// Token: 0x170016E9 RID: 5865
			// (get) Token: 0x06005FCA RID: 24522 RVA: 0x0000E244 File Offset: 0x0000C444
			internal override bool IsReadOnly
			{
				get
				{
					return true;
				}
			}
		}
	}
}
