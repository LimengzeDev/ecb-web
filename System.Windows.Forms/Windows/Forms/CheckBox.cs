using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Forms.ButtonInternal;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x0200013B RID: 315
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultProperty("Checked")]
	[DefaultEvent("CheckedChanged")]
	[DefaultBindingProperty("CheckState")]
	[ToolboxItem("System.Windows.Forms.Design.AutoSizeToolboxItem,System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SRDescription("DescriptionCheckBox")]
	public class CheckBox : ButtonBase
	{
		// Token: 0x0600098F RID: 2447 RVA: 0x0001CDC0 File Offset: 0x0001AFC0
		public CheckBox()
		{
			if (DpiHelper.EnableDpiChangedHighDpiImprovements)
			{
				this.flatSystemStylePaddingWidth = base.LogicalToDeviceUnits(25);
				this.flatSystemStyleMinimumHeight = base.LogicalToDeviceUnits(13);
			}
			base.SetStyle(ControlStyles.StandardClick | ControlStyles.StandardDoubleClick, false);
			base.SetAutoSizeMode(AutoSizeMode.GrowAndShrink);
			this.autoCheck = true;
			this.TextAlign = ContentAlignment.MiddleLeft;
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000990 RID: 2448 RVA: 0x0001CE30 File Offset: 0x0001B030
		// (set) Token: 0x06000991 RID: 2449 RVA: 0x0001CE38 File Offset: 0x0001B038
		private bool AccObjDoDefaultAction
		{
			get
			{
				return this.accObjDoDefaultAction;
			}
			set
			{
				this.accObjDoDefaultAction = value;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000992 RID: 2450 RVA: 0x0001CE41 File Offset: 0x0001B041
		// (set) Token: 0x06000993 RID: 2451 RVA: 0x0001CE4C File Offset: 0x0001B04C
		[DefaultValue(Appearance.Normal)]
		[Localizable(true)]
		[SRCategory("CatAppearance")]
		[SRDescription("CheckBoxAppearanceDescr")]
		public Appearance Appearance
		{
			get
			{
				return this.appearance;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 1))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(Appearance));
				}
				if (this.appearance != value)
				{
					using (LayoutTransaction.CreateTransactionIf(this.AutoSize, this.ParentInternal, this, PropertyNames.Appearance))
					{
						this.appearance = value;
						if (base.OwnerDraw)
						{
							this.Refresh();
						}
						else
						{
							base.UpdateStyles();
						}
						this.OnAppearanceChanged(EventArgs.Empty);
					}
				}
			}
		}

		// Token: 0x1400004B RID: 75
		// (add) Token: 0x06000994 RID: 2452 RVA: 0x0001CEE4 File Offset: 0x0001B0E4
		// (remove) Token: 0x06000995 RID: 2453 RVA: 0x0001CEF7 File Offset: 0x0001B0F7
		[SRCategory("CatPropertyChanged")]
		[SRDescription("CheckBoxOnAppearanceChangedDescr")]
		public event EventHandler AppearanceChanged
		{
			add
			{
				base.Events.AddHandler(CheckBox.EVENT_APPEARANCECHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(CheckBox.EVENT_APPEARANCECHANGED, value);
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000996 RID: 2454 RVA: 0x0001CF0A File Offset: 0x0001B10A
		// (set) Token: 0x06000997 RID: 2455 RVA: 0x0001CF12 File Offset: 0x0001B112
		[DefaultValue(true)]
		[SRCategory("CatBehavior")]
		[SRDescription("CheckBoxAutoCheckDescr")]
		public bool AutoCheck
		{
			get
			{
				return this.autoCheck;
			}
			set
			{
				this.autoCheck = value;
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000998 RID: 2456 RVA: 0x0001CF1B File Offset: 0x0001B11B
		// (set) Token: 0x06000999 RID: 2457 RVA: 0x0001CF24 File Offset: 0x0001B124
		[Bindable(true)]
		[Localizable(true)]
		[SRCategory("CatAppearance")]
		[DefaultValue(ContentAlignment.MiddleLeft)]
		[SRDescription("CheckBoxCheckAlignDescr")]
		public ContentAlignment CheckAlign
		{
			get
			{
				return this.checkAlign;
			}
			set
			{
				if (!WindowsFormsUtils.EnumValidator.IsValidContentAlignment(value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(ContentAlignment));
				}
				if (this.checkAlign != value)
				{
					this.checkAlign = value;
					LayoutTransaction.DoLayoutIf(this.AutoSize, this.ParentInternal, this, PropertyNames.CheckAlign);
					if (base.OwnerDraw)
					{
						base.Invalidate();
						return;
					}
					base.UpdateStyles();
				}
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x0600099A RID: 2458 RVA: 0x0001CF8B File Offset: 0x0001B18B
		// (set) Token: 0x0600099B RID: 2459 RVA: 0x0001CF96 File Offset: 0x0001B196
		[Bindable(true)]
		[SettingsBindable(true)]
		[DefaultValue(false)]
		[SRCategory("CatAppearance")]
		[RefreshProperties(RefreshProperties.All)]
		[SRDescription("CheckBoxCheckedDescr")]
		public bool Checked
		{
			get
			{
				return this.checkState > CheckState.Unchecked;
			}
			set
			{
				if (value != this.Checked)
				{
					this.CheckState = (value ? CheckState.Checked : CheckState.Unchecked);
				}
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x0600099C RID: 2460 RVA: 0x0001CFAE File Offset: 0x0001B1AE
		// (set) Token: 0x0600099D RID: 2461 RVA: 0x0001CFB8 File Offset: 0x0001B1B8
		[Bindable(true)]
		[SRCategory("CatAppearance")]
		[DefaultValue(CheckState.Unchecked)]
		[RefreshProperties(RefreshProperties.All)]
		[SRDescription("CheckBoxCheckStateDescr")]
		public CheckState CheckState
		{
			get
			{
				return this.checkState;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(CheckState));
				}
				if (this.checkState != value)
				{
					bool @checked = this.Checked;
					this.checkState = value;
					if (base.IsHandleCreated)
					{
						base.SendMessage(241, (int)this.checkState, 0);
					}
					if (@checked != this.Checked)
					{
						this.OnCheckedChanged(EventArgs.Empty);
					}
					this.OnCheckStateChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x1400004C RID: 76
		// (add) Token: 0x0600099E RID: 2462 RVA: 0x0001B7DB File Offset: 0x000199DB
		// (remove) Token: 0x0600099F RID: 2463 RVA: 0x0001B7E4 File Offset: 0x000199E4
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

		// Token: 0x1400004D RID: 77
		// (add) Token: 0x060009A0 RID: 2464 RVA: 0x0001B7ED File Offset: 0x000199ED
		// (remove) Token: 0x060009A1 RID: 2465 RVA: 0x0001B7F6 File Offset: 0x000199F6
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

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060009A2 RID: 2466 RVA: 0x0001D03C File Offset: 0x0001B23C
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ClassName = "BUTTON";
				if (base.OwnerDraw)
				{
					createParams.Style |= 11;
				}
				else
				{
					createParams.Style |= 5;
					if (this.Appearance == Appearance.Button)
					{
						createParams.Style |= 4096;
					}
					ContentAlignment contentAlignment = base.RtlTranslateContent(this.CheckAlign);
					if ((contentAlignment & CheckBox.anyRight) != (ContentAlignment)0)
					{
						createParams.Style |= 32;
					}
				}
				return createParams;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060009A3 RID: 2467 RVA: 0x0001D0C3 File Offset: 0x0001B2C3
		protected override Size DefaultSize
		{
			get
			{
				return new Size(104, 24);
			}
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x0001D0CE File Offset: 0x0001B2CE
		protected override void RescaleConstantsForDpi(int deviceDpiOld, int deviceDpiNew)
		{
			base.RescaleConstantsForDpi(deviceDpiOld, deviceDpiNew);
			if (DpiHelper.EnableDpiChangedHighDpiImprovements)
			{
				this.flatSystemStylePaddingWidth = base.LogicalToDeviceUnits(25);
				this.flatSystemStyleMinimumHeight = base.LogicalToDeviceUnits(13);
			}
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x0001D0FC File Offset: 0x0001B2FC
		internal override Size GetPreferredSizeCore(Size proposedConstraints)
		{
			if (this.Appearance == Appearance.Button)
			{
				ButtonStandardAdapter buttonStandardAdapter = new ButtonStandardAdapter(this);
				return buttonStandardAdapter.GetPreferredSizeCore(proposedConstraints);
			}
			if (base.FlatStyle != FlatStyle.System)
			{
				return base.GetPreferredSizeCore(proposedConstraints);
			}
			Size clientSize = TextRenderer.MeasureText(this.Text, this.Font);
			Size sz = this.SizeFromClientSize(clientSize);
			sz.Width += this.flatSystemStylePaddingWidth;
			sz.Height = (DpiHelper.EnableDpiChangedHighDpiImprovements ? Math.Max(sz.Height + 5, this.flatSystemStyleMinimumHeight) : (sz.Height + 5));
			return sz + base.Padding.Size;
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060009A6 RID: 2470 RVA: 0x0001D1A1 File Offset: 0x0001B3A1
		internal override Rectangle OverChangeRectangle
		{
			get
			{
				if (this.Appearance == Appearance.Button)
				{
					return base.OverChangeRectangle;
				}
				if (base.FlatStyle == FlatStyle.Standard)
				{
					return new Rectangle(-1, -1, 1, 1);
				}
				return base.Adapter.CommonLayout().Layout().checkBounds;
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x060009A7 RID: 2471 RVA: 0x0001D1DB File Offset: 0x0001B3DB
		internal override Rectangle DownChangeRectangle
		{
			get
			{
				if (this.Appearance == Appearance.Button || base.FlatStyle == FlatStyle.System)
				{
					return base.DownChangeRectangle;
				}
				return base.Adapter.CommonLayout().Layout().checkBounds;
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060009A8 RID: 2472 RVA: 0x0001D20B File Offset: 0x0001B40B
		// (set) Token: 0x060009A9 RID: 2473 RVA: 0x0001D213 File Offset: 0x0001B413
		[Localizable(true)]
		[DefaultValue(ContentAlignment.MiddleLeft)]
		public override ContentAlignment TextAlign
		{
			get
			{
				return base.TextAlign;
			}
			set
			{
				base.TextAlign = value;
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x060009AA RID: 2474 RVA: 0x0001D21C File Offset: 0x0001B41C
		// (set) Token: 0x060009AB RID: 2475 RVA: 0x0001D224 File Offset: 0x0001B424
		[DefaultValue(false)]
		[SRCategory("CatBehavior")]
		[SRDescription("CheckBoxThreeStateDescr")]
		public bool ThreeState
		{
			get
			{
				return this.threeState;
			}
			set
			{
				this.threeState = value;
			}
		}

		// Token: 0x1400004E RID: 78
		// (add) Token: 0x060009AC RID: 2476 RVA: 0x0001D22D File Offset: 0x0001B42D
		// (remove) Token: 0x060009AD RID: 2477 RVA: 0x0001D240 File Offset: 0x0001B440
		[SRDescription("CheckBoxOnCheckedChangedDescr")]
		public event EventHandler CheckedChanged
		{
			add
			{
				base.Events.AddHandler(CheckBox.EVENT_CHECKEDCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(CheckBox.EVENT_CHECKEDCHANGED, value);
			}
		}

		// Token: 0x1400004F RID: 79
		// (add) Token: 0x060009AE RID: 2478 RVA: 0x0001D253 File Offset: 0x0001B453
		// (remove) Token: 0x060009AF RID: 2479 RVA: 0x0001D266 File Offset: 0x0001B466
		[SRDescription("CheckBoxOnCheckStateChangedDescr")]
		public event EventHandler CheckStateChanged
		{
			add
			{
				base.Events.AddHandler(CheckBox.EVENT_CHECKSTATECHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(CheckBox.EVENT_CHECKSTATECHANGED, value);
			}
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x0001D279 File Offset: 0x0001B479
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new CheckBox.CheckBoxAccessibleObject(this);
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x0001D284 File Offset: 0x0001B484
		protected virtual void OnAppearanceChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[CheckBox.EVENT_APPEARANCECHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x0001D2B4 File Offset: 0x0001B4B4
		protected virtual void OnCheckedChanged(EventArgs e)
		{
			if (base.FlatStyle == FlatStyle.System)
			{
				base.AccessibilityNotifyClients(AccessibleEvents.SystemCaptureStart, -1);
			}
			base.AccessibilityNotifyClients(AccessibleEvents.StateChange, -1);
			base.AccessibilityNotifyClients(AccessibleEvents.NameChange, -1);
			if (base.FlatStyle == FlatStyle.System)
			{
				base.AccessibilityNotifyClients(AccessibleEvents.SystemCaptureEnd, -1);
			}
			EventHandler eventHandler = (EventHandler)base.Events[CheckBox.EVENT_CHECKEDCHANGED];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x0001D320 File Offset: 0x0001B520
		protected virtual void OnCheckStateChanged(EventArgs e)
		{
			if (base.OwnerDraw)
			{
				this.Refresh();
			}
			EventHandler eventHandler = (EventHandler)base.Events[CheckBox.EVENT_CHECKSTATECHANGED];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x0001D35C File Offset: 0x0001B55C
		protected override void OnClick(EventArgs e)
		{
			if (this.autoCheck)
			{
				CheckState checkState = this.CheckState;
				if (checkState != CheckState.Unchecked)
				{
					if (checkState != CheckState.Checked)
					{
						this.CheckState = CheckState.Unchecked;
					}
					else if (this.threeState)
					{
						this.CheckState = CheckState.Indeterminate;
						if (this.AccObjDoDefaultAction)
						{
							base.AccessibilityNotifyClients(AccessibleEvents.StateChange, -1);
						}
					}
					else
					{
						this.CheckState = CheckState.Unchecked;
					}
				}
				else
				{
					this.CheckState = CheckState.Checked;
				}
			}
			base.OnClick(e);
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x0001D3C6 File Offset: 0x0001B5C6
		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			if (base.IsHandleCreated)
			{
				base.SendMessage(241, (int)this.checkState, 0);
			}
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x0001D3EA File Offset: 0x0001B5EA
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x0001D3F4 File Offset: 0x0001B5F4
		protected override void OnMouseUp(MouseEventArgs mevent)
		{
			if (mevent.Button == MouseButtons.Left && base.MouseIsPressed && base.MouseIsDown)
			{
				Point point = base.PointToScreen(new Point(mevent.X, mevent.Y));
				if (UnsafeNativeMethods.WindowFromPoint(point.X, point.Y) == base.Handle)
				{
					base.ResetFlagsandPaint();
					if (!base.ValidationCancelled)
					{
						if (base.Capture)
						{
							this.OnClick(mevent);
						}
						this.OnMouseClick(mevent);
					}
				}
			}
			base.OnMouseUp(mevent);
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x0001D481 File Offset: 0x0001B681
		internal override ButtonBaseAdapter CreateFlatAdapter()
		{
			return new CheckBoxFlatAdapter(this);
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x0001D489 File Offset: 0x0001B689
		internal override ButtonBaseAdapter CreatePopupAdapter()
		{
			return new CheckBoxPopupAdapter(this);
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x0001D491 File Offset: 0x0001B691
		internal override ButtonBaseAdapter CreateStandardAdapter()
		{
			return new CheckBoxStandardAdapter(this);
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x0001D49C File Offset: 0x0001B69C
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected internal override bool ProcessMnemonic(char charCode)
		{
			if (base.UseMnemonic && Control.IsMnemonic(charCode, this.Text) && base.CanSelect)
			{
				if (this.FocusInternal())
				{
					base.ResetFlagsandPaint();
					if (!base.ValidationCancelled)
					{
						this.OnClick(EventArgs.Empty);
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x0001D4EC File Offset: 0x0001B6EC
		public override string ToString()
		{
			string str = base.ToString();
			return str + ", CheckState: " + ((int)this.CheckState).ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x040006AB RID: 1707
		private static readonly object EVENT_CHECKEDCHANGED = new object();

		// Token: 0x040006AC RID: 1708
		private static readonly object EVENT_CHECKSTATECHANGED = new object();

		// Token: 0x040006AD RID: 1709
		private static readonly object EVENT_APPEARANCECHANGED = new object();

		// Token: 0x040006AE RID: 1710
		private static readonly ContentAlignment anyRight = (ContentAlignment)1092;

		// Token: 0x040006AF RID: 1711
		private bool autoCheck;

		// Token: 0x040006B0 RID: 1712
		private bool threeState;

		// Token: 0x040006B1 RID: 1713
		private bool accObjDoDefaultAction;

		// Token: 0x040006B2 RID: 1714
		private ContentAlignment checkAlign = ContentAlignment.MiddleLeft;

		// Token: 0x040006B3 RID: 1715
		private CheckState checkState;

		// Token: 0x040006B4 RID: 1716
		private Appearance appearance;

		// Token: 0x040006B5 RID: 1717
		private const int FlatSystemStylePaddingWidth = 25;

		// Token: 0x040006B6 RID: 1718
		private const int FlatSystemStyleMinimumHeight = 13;

		// Token: 0x040006B7 RID: 1719
		internal int flatSystemStylePaddingWidth = 25;

		// Token: 0x040006B8 RID: 1720
		internal int flatSystemStyleMinimumHeight = 13;

		// Token: 0x02000560 RID: 1376
		[ComVisible(true)]
		public class CheckBoxAccessibleObject : ButtonBase.ButtonBaseAccessibleObject
		{
			// Token: 0x06005635 RID: 22069 RVA: 0x00169AED File Offset: 0x00167CED
			public CheckBoxAccessibleObject(Control owner) : base(owner)
			{
			}

			// Token: 0x1700147D RID: 5245
			// (get) Token: 0x06005636 RID: 22070 RVA: 0x00169AF8 File Offset: 0x00167CF8
			public override string DefaultAction
			{
				get
				{
					string accessibleDefaultActionDescription = base.Owner.AccessibleDefaultActionDescription;
					if (accessibleDefaultActionDescription != null)
					{
						return accessibleDefaultActionDescription;
					}
					if (((CheckBox)base.Owner).Checked)
					{
						return SR.GetString("AccessibleActionUncheck");
					}
					return SR.GetString("AccessibleActionCheck");
				}
			}

			// Token: 0x1700147E RID: 5246
			// (get) Token: 0x06005637 RID: 22071 RVA: 0x00169B40 File Offset: 0x00167D40
			public override AccessibleRole Role
			{
				get
				{
					AccessibleRole accessibleRole = base.Owner.AccessibleRole;
					if (accessibleRole != AccessibleRole.Default)
					{
						return accessibleRole;
					}
					return AccessibleRole.CheckButton;
				}
			}

			// Token: 0x1700147F RID: 5247
			// (get) Token: 0x06005638 RID: 22072 RVA: 0x00169B64 File Offset: 0x00167D64
			public override AccessibleStates State
			{
				get
				{
					CheckState checkState = ((CheckBox)base.Owner).CheckState;
					if (checkState == CheckState.Checked)
					{
						return AccessibleStates.Checked | base.State;
					}
					if (checkState != CheckState.Indeterminate)
					{
						return base.State;
					}
					return AccessibleStates.Mixed | base.State;
				}
			}

			// Token: 0x06005639 RID: 22073 RVA: 0x00169BA8 File Offset: 0x00167DA8
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override void DoDefaultAction()
			{
				CheckBox checkBox = base.Owner as CheckBox;
				if (checkBox != null)
				{
					checkBox.AccObjDoDefaultAction = true;
				}
				try
				{
					base.DoDefaultAction();
				}
				finally
				{
					if (checkBox != null)
					{
						checkBox.AccObjDoDefaultAction = false;
					}
				}
			}
		}
	}
}
