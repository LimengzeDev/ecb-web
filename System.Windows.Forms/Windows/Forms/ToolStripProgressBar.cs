using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x020003E7 RID: 999
	[DefaultProperty("Value")]
	public class ToolStripProgressBar : ToolStripControlHost
	{
		// Token: 0x060042ED RID: 17133 RVA: 0x00120340 File Offset: 0x0011E540
		public ToolStripProgressBar() : base(ToolStripProgressBar.CreateControlInstance())
		{
			ToolStripProgressBar.ToolStripProgressBarControl toolStripProgressBarControl = base.Control as ToolStripProgressBar.ToolStripProgressBarControl;
			if (toolStripProgressBarControl != null)
			{
				toolStripProgressBarControl.Owner = this;
			}
			if (DpiHelper.EnableToolStripHighDpiImprovements)
			{
				this.scaledDefaultMargin = DpiHelper.LogicalToDeviceUnits(ToolStripProgressBar.defaultMargin, 0);
				this.scaledDefaultStatusStripMargin = DpiHelper.LogicalToDeviceUnits(ToolStripProgressBar.defaultStatusStripMargin, 0);
			}
		}

		// Token: 0x060042EE RID: 17134 RVA: 0x001203AD File Offset: 0x0011E5AD
		public ToolStripProgressBar(string name) : this()
		{
			base.Name = name;
		}

		// Token: 0x170010D3 RID: 4307
		// (get) Token: 0x060042EF RID: 17135 RVA: 0x001203BC File Offset: 0x0011E5BC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ProgressBar ProgressBar
		{
			get
			{
				return base.Control as ProgressBar;
			}
		}

		// Token: 0x170010D4 RID: 4308
		// (get) Token: 0x060042F0 RID: 17136 RVA: 0x0010AB23 File Offset: 0x00108D23
		// (set) Token: 0x060042F1 RID: 17137 RVA: 0x0010AB2B File Offset: 0x00108D2B
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

		// Token: 0x170010D5 RID: 4309
		// (get) Token: 0x060042F2 RID: 17138 RVA: 0x0010AB34 File Offset: 0x00108D34
		// (set) Token: 0x060042F3 RID: 17139 RVA: 0x0010AB3C File Offset: 0x00108D3C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

		// Token: 0x170010D6 RID: 4310
		// (get) Token: 0x060042F4 RID: 17140 RVA: 0x001203C9 File Offset: 0x0011E5C9
		protected override Size DefaultSize
		{
			get
			{
				return new Size(100, 15);
			}
		}

		// Token: 0x170010D7 RID: 4311
		// (get) Token: 0x060042F5 RID: 17141 RVA: 0x001203D4 File Offset: 0x0011E5D4
		protected internal override Padding DefaultMargin
		{
			get
			{
				if (base.Owner != null && base.Owner is StatusStrip)
				{
					return this.scaledDefaultStatusStripMargin;
				}
				return this.scaledDefaultMargin;
			}
		}

		// Token: 0x170010D8 RID: 4312
		// (get) Token: 0x060042F6 RID: 17142 RVA: 0x001203F8 File Offset: 0x0011E5F8
		// (set) Token: 0x060042F7 RID: 17143 RVA: 0x00120405 File Offset: 0x0011E605
		[DefaultValue(100)]
		[SRCategory("CatBehavior")]
		[SRDescription("ProgressBarMarqueeAnimationSpeed")]
		public int MarqueeAnimationSpeed
		{
			get
			{
				return this.ProgressBar.MarqueeAnimationSpeed;
			}
			set
			{
				this.ProgressBar.MarqueeAnimationSpeed = value;
			}
		}

		// Token: 0x170010D9 RID: 4313
		// (get) Token: 0x060042F8 RID: 17144 RVA: 0x00120413 File Offset: 0x0011E613
		// (set) Token: 0x060042F9 RID: 17145 RVA: 0x00120420 File Offset: 0x0011E620
		[DefaultValue(100)]
		[SRCategory("CatBehavior")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[SRDescription("ProgressBarMaximumDescr")]
		public int Maximum
		{
			get
			{
				return this.ProgressBar.Maximum;
			}
			set
			{
				this.ProgressBar.Maximum = value;
			}
		}

		// Token: 0x170010DA RID: 4314
		// (get) Token: 0x060042FA RID: 17146 RVA: 0x0012042E File Offset: 0x0011E62E
		// (set) Token: 0x060042FB RID: 17147 RVA: 0x0012043B File Offset: 0x0011E63B
		[DefaultValue(0)]
		[SRCategory("CatBehavior")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[SRDescription("ProgressBarMinimumDescr")]
		public int Minimum
		{
			get
			{
				return this.ProgressBar.Minimum;
			}
			set
			{
				this.ProgressBar.Minimum = value;
			}
		}

		// Token: 0x170010DB RID: 4315
		// (get) Token: 0x060042FC RID: 17148 RVA: 0x00120449 File Offset: 0x0011E649
		// (set) Token: 0x060042FD RID: 17149 RVA: 0x00120456 File Offset: 0x0011E656
		[SRCategory("CatAppearance")]
		[Localizable(true)]
		[DefaultValue(false)]
		[SRDescription("ControlRightToLeftLayoutDescr")]
		public virtual bool RightToLeftLayout
		{
			get
			{
				return this.ProgressBar.RightToLeftLayout;
			}
			set
			{
				this.ProgressBar.RightToLeftLayout = value;
			}
		}

		// Token: 0x170010DC RID: 4316
		// (get) Token: 0x060042FE RID: 17150 RVA: 0x00120464 File Offset: 0x0011E664
		// (set) Token: 0x060042FF RID: 17151 RVA: 0x00120471 File Offset: 0x0011E671
		[DefaultValue(10)]
		[SRCategory("CatBehavior")]
		[SRDescription("ProgressBarStepDescr")]
		public int Step
		{
			get
			{
				return this.ProgressBar.Step;
			}
			set
			{
				this.ProgressBar.Step = value;
			}
		}

		// Token: 0x170010DD RID: 4317
		// (get) Token: 0x06004300 RID: 17152 RVA: 0x0012047F File Offset: 0x0011E67F
		// (set) Token: 0x06004301 RID: 17153 RVA: 0x0012048C File Offset: 0x0011E68C
		[DefaultValue(ProgressBarStyle.Blocks)]
		[SRCategory("CatBehavior")]
		[SRDescription("ProgressBarStyleDescr")]
		public ProgressBarStyle Style
		{
			get
			{
				return this.ProgressBar.Style;
			}
			set
			{
				this.ProgressBar.Style = value;
			}
		}

		// Token: 0x170010DE RID: 4318
		// (get) Token: 0x06004302 RID: 17154 RVA: 0x0010B5D5 File Offset: 0x001097D5
		// (set) Token: 0x06004303 RID: 17155 RVA: 0x0010B5E2 File Offset: 0x001097E2
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override string Text
		{
			get
			{
				return base.Control.Text;
			}
			set
			{
				base.Control.Text = value;
			}
		}

		// Token: 0x170010DF RID: 4319
		// (get) Token: 0x06004304 RID: 17156 RVA: 0x0012049A File Offset: 0x0011E69A
		// (set) Token: 0x06004305 RID: 17157 RVA: 0x001204A7 File Offset: 0x0011E6A7
		[DefaultValue(0)]
		[SRCategory("CatBehavior")]
		[Bindable(true)]
		[SRDescription("ProgressBarValueDescr")]
		public int Value
		{
			get
			{
				return this.ProgressBar.Value;
			}
			set
			{
				this.ProgressBar.Value = value;
			}
		}

		// Token: 0x06004306 RID: 17158 RVA: 0x001204B5 File Offset: 0x0011E6B5
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			if (AccessibilityImprovements.Level3)
			{
				return new ToolStripProgressBar.ToolStripProgressBarAccessibleObject(this);
			}
			return base.CreateAccessibilityInstance();
		}

		// Token: 0x06004307 RID: 17159 RVA: 0x001204CC File Offset: 0x0011E6CC
		private static Control CreateControlInstance()
		{
			ProgressBar progressBar = AccessibilityImprovements.Level3 ? new ToolStripProgressBar.ToolStripProgressBarControl() : new ProgressBar();
			progressBar.Size = new Size(100, 15);
			return progressBar;
		}

		// Token: 0x06004308 RID: 17160 RVA: 0x001204FD File Offset: 0x0011E6FD
		private void HandleRightToLeftLayoutChanged(object sender, EventArgs e)
		{
			this.OnRightToLeftLayoutChanged(e);
		}

		// Token: 0x06004309 RID: 17161 RVA: 0x00120506 File Offset: 0x0011E706
		protected virtual void OnRightToLeftLayoutChanged(EventArgs e)
		{
			base.RaiseEvent(ToolStripProgressBar.EventRightToLeftLayoutChanged, e);
		}

		// Token: 0x0600430A RID: 17162 RVA: 0x00120514 File Offset: 0x0011E714
		protected override void OnSubscribeControlEvents(Control control)
		{
			ProgressBar progressBar = control as ProgressBar;
			if (progressBar != null)
			{
				progressBar.RightToLeftLayoutChanged += this.HandleRightToLeftLayoutChanged;
			}
			base.OnSubscribeControlEvents(control);
		}

		// Token: 0x0600430B RID: 17163 RVA: 0x00120544 File Offset: 0x0011E744
		protected override void OnUnsubscribeControlEvents(Control control)
		{
			ProgressBar progressBar = control as ProgressBar;
			if (progressBar != null)
			{
				progressBar.RightToLeftLayoutChanged -= this.HandleRightToLeftLayoutChanged;
			}
			base.OnUnsubscribeControlEvents(control);
		}

		// Token: 0x1400035A RID: 858
		// (add) Token: 0x0600430C RID: 17164 RVA: 0x00120574 File Offset: 0x0011E774
		// (remove) Token: 0x0600430D RID: 17165 RVA: 0x0012057D File Offset: 0x0011E77D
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

		// Token: 0x1400035B RID: 859
		// (add) Token: 0x0600430E RID: 17166 RVA: 0x00120586 File Offset: 0x0011E786
		// (remove) Token: 0x0600430F RID: 17167 RVA: 0x0012058F File Offset: 0x0011E78F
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

		// Token: 0x1400035C RID: 860
		// (add) Token: 0x06004310 RID: 17168 RVA: 0x00120598 File Offset: 0x0011E798
		// (remove) Token: 0x06004311 RID: 17169 RVA: 0x001205A1 File Offset: 0x0011E7A1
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

		// Token: 0x1400035D RID: 861
		// (add) Token: 0x06004312 RID: 17170 RVA: 0x001205AA File Offset: 0x0011E7AA
		// (remove) Token: 0x06004313 RID: 17171 RVA: 0x001205B3 File Offset: 0x0011E7B3
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler LocationChanged
		{
			add
			{
				base.LocationChanged += value;
			}
			remove
			{
				base.LocationChanged -= value;
			}
		}

		// Token: 0x1400035E RID: 862
		// (add) Token: 0x06004314 RID: 17172 RVA: 0x001205BC File Offset: 0x0011E7BC
		// (remove) Token: 0x06004315 RID: 17173 RVA: 0x001205C5 File Offset: 0x0011E7C5
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler OwnerChanged
		{
			add
			{
				base.OwnerChanged += value;
			}
			remove
			{
				base.OwnerChanged -= value;
			}
		}

		// Token: 0x1400035F RID: 863
		// (add) Token: 0x06004316 RID: 17174 RVA: 0x001205CE File Offset: 0x0011E7CE
		// (remove) Token: 0x06004317 RID: 17175 RVA: 0x001205E1 File Offset: 0x0011E7E1
		[SRCategory("CatPropertyChanged")]
		[SRDescription("ControlOnRightToLeftLayoutChangedDescr")]
		public event EventHandler RightToLeftLayoutChanged
		{
			add
			{
				base.Events.AddHandler(ToolStripProgressBar.EventRightToLeftLayoutChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripProgressBar.EventRightToLeftLayoutChanged, value);
			}
		}

		// Token: 0x14000360 RID: 864
		// (add) Token: 0x06004318 RID: 17176 RVA: 0x001205F4 File Offset: 0x0011E7F4
		// (remove) Token: 0x06004319 RID: 17177 RVA: 0x001205FD File Offset: 0x0011E7FD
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

		// Token: 0x14000361 RID: 865
		// (add) Token: 0x0600431A RID: 17178 RVA: 0x00120606 File Offset: 0x0011E806
		// (remove) Token: 0x0600431B RID: 17179 RVA: 0x0012060F File Offset: 0x0011E80F
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler Validated
		{
			add
			{
				base.Validated += value;
			}
			remove
			{
				base.Validated -= value;
			}
		}

		// Token: 0x14000362 RID: 866
		// (add) Token: 0x0600431C RID: 17180 RVA: 0x00120618 File Offset: 0x0011E818
		// (remove) Token: 0x0600431D RID: 17181 RVA: 0x00120621 File Offset: 0x0011E821
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event CancelEventHandler Validating
		{
			add
			{
				base.Validating += value;
			}
			remove
			{
				base.Validating -= value;
			}
		}

		// Token: 0x0600431E RID: 17182 RVA: 0x0012062A File Offset: 0x0011E82A
		public void Increment(int value)
		{
			this.ProgressBar.Increment(value);
		}

		// Token: 0x0600431F RID: 17183 RVA: 0x00120638 File Offset: 0x0011E838
		public void PerformStep()
		{
			this.ProgressBar.PerformStep();
		}

		// Token: 0x04002576 RID: 9590
		internal static readonly object EventRightToLeftLayoutChanged = new object();

		// Token: 0x04002577 RID: 9591
		private static readonly Padding defaultMargin = new Padding(1, 2, 1, 1);

		// Token: 0x04002578 RID: 9592
		private static readonly Padding defaultStatusStripMargin = new Padding(1, 3, 1, 3);

		// Token: 0x04002579 RID: 9593
		private Padding scaledDefaultMargin = ToolStripProgressBar.defaultMargin;

		// Token: 0x0400257A RID: 9594
		private Padding scaledDefaultStatusStripMargin = ToolStripProgressBar.defaultStatusStripMargin;

		// Token: 0x02000749 RID: 1865
		[ComVisible(true)]
		internal class ToolStripProgressBarAccessibleObject : ToolStripItem.ToolStripItemAccessibleObject
		{
			// Token: 0x060061F2 RID: 25074 RVA: 0x00191B4B File Offset: 0x0018FD4B
			public ToolStripProgressBarAccessibleObject(ToolStripProgressBar ownerItem) : base(ownerItem)
			{
				this.ownerItem = ownerItem;
			}

			// Token: 0x17001761 RID: 5985
			// (get) Token: 0x060061F3 RID: 25075 RVA: 0x00191B5C File Offset: 0x0018FD5C
			public override AccessibleRole Role
			{
				get
				{
					AccessibleRole accessibleRole = base.Owner.AccessibleRole;
					if (accessibleRole != AccessibleRole.Default)
					{
						return accessibleRole;
					}
					return AccessibleRole.ProgressBar;
				}
			}

			// Token: 0x060061F4 RID: 25076 RVA: 0x00191B7D File Offset: 0x0018FD7D
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				if (direction == UnsafeNativeMethods.NavigateDirection.FirstChild || direction == UnsafeNativeMethods.NavigateDirection.LastChild)
				{
					return this.ownerItem.ProgressBar.AccessibilityObject;
				}
				return base.FragmentNavigate(direction);
			}

			// Token: 0x040041A5 RID: 16805
			private ToolStripProgressBar ownerItem;
		}

		// Token: 0x0200074A RID: 1866
		internal class ToolStripProgressBarControl : ProgressBar
		{
			// Token: 0x17001762 RID: 5986
			// (get) Token: 0x060061F5 RID: 25077 RVA: 0x00191B9F File Offset: 0x0018FD9F
			// (set) Token: 0x060061F6 RID: 25078 RVA: 0x00191BA7 File Offset: 0x0018FDA7
			public ToolStripProgressBar Owner
			{
				get
				{
					return this.ownerItem;
				}
				set
				{
					this.ownerItem = value;
				}
			}

			// Token: 0x17001763 RID: 5987
			// (get) Token: 0x060061F7 RID: 25079 RVA: 0x000A035F File Offset: 0x0009E55F
			internal override bool SupportsUiaProviders
			{
				get
				{
					return AccessibilityImprovements.Level3;
				}
			}

			// Token: 0x060061F8 RID: 25080 RVA: 0x00191BB0 File Offset: 0x0018FDB0
			protected override AccessibleObject CreateAccessibilityInstance()
			{
				if (AccessibilityImprovements.Level3)
				{
					return new ToolStripProgressBar.ToolStripProgressBarControlAccessibleObject(this);
				}
				return base.CreateAccessibilityInstance();
			}

			// Token: 0x040041A6 RID: 16806
			private ToolStripProgressBar ownerItem;
		}

		// Token: 0x0200074B RID: 1867
		internal class ToolStripProgressBarControlAccessibleObject : ProgressBar.ProgressBarAccessibleObject
		{
			// Token: 0x060061FA RID: 25082 RVA: 0x00191BCE File Offset: 0x0018FDCE
			public ToolStripProgressBarControlAccessibleObject(ToolStripProgressBar.ToolStripProgressBarControl toolStripProgressBarControl) : base(toolStripProgressBarControl)
			{
			}

			// Token: 0x17001764 RID: 5988
			// (get) Token: 0x060061FB RID: 25083 RVA: 0x00191BD8 File Offset: 0x0018FDD8
			internal override UnsafeNativeMethods.IRawElementProviderFragmentRoot FragmentRoot
			{
				get
				{
					ToolStripProgressBar.ToolStripProgressBarControl toolStripProgressBarControl = base.Owner as ToolStripProgressBar.ToolStripProgressBarControl;
					if (toolStripProgressBarControl != null)
					{
						return toolStripProgressBarControl.Owner.Owner.AccessibilityObject;
					}
					return base.FragmentRoot;
				}
			}

			// Token: 0x060061FC RID: 25084 RVA: 0x00191C0C File Offset: 0x0018FE0C
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				if (direction <= UnsafeNativeMethods.NavigateDirection.PreviousSibling)
				{
					ToolStripProgressBar.ToolStripProgressBarControl toolStripProgressBarControl = base.Owner as ToolStripProgressBar.ToolStripProgressBarControl;
					if (toolStripProgressBarControl != null)
					{
						return toolStripProgressBarControl.Owner.AccessibilityObject.FragmentNavigate(direction);
					}
				}
				return base.FragmentNavigate(direction);
			}

			// Token: 0x060061FD RID: 25085 RVA: 0x00191C45 File Offset: 0x0018FE45
			internal override object GetPropertyValue(int propertyID)
			{
				return base.GetPropertyValue(propertyID);
			}
		}
	}
}
