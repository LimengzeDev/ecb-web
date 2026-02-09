using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Forms.ButtonInternal;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x0200032C RID: 812
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultProperty("Checked")]
	[DefaultEvent("CheckedChanged")]
	[DefaultBindingProperty("Checked")]
	[ToolboxItem("System.Windows.Forms.Design.AutoSizeToolboxItem,System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[Designer("System.Windows.Forms.Design.RadioButtonDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SRDescription("DescriptionRadioButton")]
	public class RadioButton : ButtonBase
	{
		// Token: 0x06003228 RID: 12840 RVA: 0x000EA27C File Offset: 0x000E847C
		public RadioButton()
		{
			if (DpiHelper.EnableDpiChangedHighDpiImprovements)
			{
				this.flatSystemStylePaddingWidth = base.LogicalToDeviceUnits(24);
				this.flatSystemStyleMinimumHeight = base.LogicalToDeviceUnits(13);
			}
			base.SetStyle(ControlStyles.StandardClick, false);
			this.TextAlign = ContentAlignment.MiddleLeft;
			this.TabStop = false;
			base.SetAutoSizeMode(AutoSizeMode.GrowAndShrink);
		}

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x06003229 RID: 12841 RVA: 0x000EA2FA File Offset: 0x000E84FA
		// (set) Token: 0x0600322A RID: 12842 RVA: 0x000EA302 File Offset: 0x000E8502
		[DefaultValue(true)]
		[SRCategory("CatBehavior")]
		[SRDescription("RadioButtonAutoCheckDescr")]
		public bool AutoCheck
		{
			get
			{
				return this.autoCheck;
			}
			set
			{
				if (this.autoCheck != value)
				{
					this.autoCheck = value;
					this.PerformAutoUpdates(false);
				}
			}
		}

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x0600322B RID: 12843 RVA: 0x000EA31B File Offset: 0x000E851B
		// (set) Token: 0x0600322C RID: 12844 RVA: 0x000EA324 File Offset: 0x000E8524
		[DefaultValue(Appearance.Normal)]
		[SRCategory("CatAppearance")]
		[Localizable(true)]
		[SRDescription("RadioButtonAppearanceDescr")]
		public Appearance Appearance
		{
			get
			{
				return this.appearance;
			}
			set
			{
				if (this.appearance != value)
				{
					if (!ClientUtils.IsEnumValid(value, (int)value, 0, 1))
					{
						throw new InvalidEnumArgumentException("value", (int)value, typeof(Appearance));
					}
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

		// Token: 0x14000268 RID: 616
		// (add) Token: 0x0600322D RID: 12845 RVA: 0x000EA3BC File Offset: 0x000E85BC
		// (remove) Token: 0x0600322E RID: 12846 RVA: 0x000EA3CF File Offset: 0x000E85CF
		[SRCategory("CatPropertyChanged")]
		[SRDescription("RadioButtonOnAppearanceChangedDescr")]
		public event EventHandler AppearanceChanged
		{
			add
			{
				base.Events.AddHandler(RadioButton.EVENT_APPEARANCECHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(RadioButton.EVENT_APPEARANCECHANGED, value);
			}
		}

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x0600322F RID: 12847 RVA: 0x000EA3E2 File Offset: 0x000E85E2
		// (set) Token: 0x06003230 RID: 12848 RVA: 0x000EA3EA File Offset: 0x000E85EA
		[Localizable(true)]
		[SRCategory("CatAppearance")]
		[DefaultValue(ContentAlignment.MiddleLeft)]
		[SRDescription("RadioButtonCheckAlignDescr")]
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
				this.checkAlign = value;
				if (base.OwnerDraw)
				{
					base.Invalidate();
					return;
				}
				base.UpdateStyles();
			}
		}

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x06003231 RID: 12849 RVA: 0x000EA426 File Offset: 0x000E8626
		// (set) Token: 0x06003232 RID: 12850 RVA: 0x000EA430 File Offset: 0x000E8630
		[Bindable(true)]
		[SettingsBindable(true)]
		[DefaultValue(false)]
		[SRCategory("CatAppearance")]
		[SRDescription("RadioButtonCheckedDescr")]
		public bool Checked
		{
			get
			{
				return this.isChecked;
			}
			set
			{
				if (this.isChecked != value)
				{
					this.isChecked = value;
					if (base.IsHandleCreated)
					{
						base.SendMessage(241, value ? 1 : 0, 0);
					}
					base.Invalidate();
					base.Update();
					this.PerformAutoUpdates(false);
					this.OnCheckedChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x14000269 RID: 617
		// (add) Token: 0x06003233 RID: 12851 RVA: 0x0001B7DB File Offset: 0x000199DB
		// (remove) Token: 0x06003234 RID: 12852 RVA: 0x0001B7E4 File Offset: 0x000199E4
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

		// Token: 0x1400026A RID: 618
		// (add) Token: 0x06003235 RID: 12853 RVA: 0x0001B7ED File Offset: 0x000199ED
		// (remove) Token: 0x06003236 RID: 12854 RVA: 0x0001B7F6 File Offset: 0x000199F6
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

		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x06003237 RID: 12855 RVA: 0x000EA488 File Offset: 0x000E8688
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
					createParams.Style |= 4;
					if (this.Appearance == Appearance.Button)
					{
						createParams.Style |= 4096;
					}
					ContentAlignment contentAlignment = base.RtlTranslateContent(this.CheckAlign);
					if ((contentAlignment & RadioButton.anyRight) != (ContentAlignment)0)
					{
						createParams.Style |= 32;
					}
				}
				return createParams;
			}
		}

		// Token: 0x17000C76 RID: 3190
		// (get) Token: 0x06003238 RID: 12856 RVA: 0x0001D0C3 File Offset: 0x0001B2C3
		protected override Size DefaultSize
		{
			get
			{
				return new Size(104, 24);
			}
		}

		// Token: 0x06003239 RID: 12857 RVA: 0x000EA50F File Offset: 0x000E870F
		protected override void RescaleConstantsForDpi(int deviceDpiOld, int deviceDpiNew)
		{
			base.RescaleConstantsForDpi(deviceDpiOld, deviceDpiNew);
			if (DpiHelper.EnableDpiChangedHighDpiImprovements)
			{
				this.flatSystemStylePaddingWidth = base.LogicalToDeviceUnits(24);
				this.flatSystemStyleMinimumHeight = base.LogicalToDeviceUnits(13);
			}
		}

		// Token: 0x0600323A RID: 12858 RVA: 0x000EA53C File Offset: 0x000E873C
		internal override Size GetPreferredSizeCore(Size proposedConstraints)
		{
			if (base.FlatStyle != FlatStyle.System)
			{
				return base.GetPreferredSizeCore(proposedConstraints);
			}
			Size clientSize = TextRenderer.MeasureText(this.Text, this.Font);
			Size result = this.SizeFromClientSize(clientSize);
			result.Width += this.flatSystemStylePaddingWidth;
			result.Height = (DpiHelper.EnableDpiChangedHighDpiImprovements ? Math.Max(result.Height + 5, this.flatSystemStyleMinimumHeight) : (result.Height + 5));
			return result;
		}

		// Token: 0x17000C77 RID: 3191
		// (get) Token: 0x0600323B RID: 12859 RVA: 0x000EA5B6 File Offset: 0x000E87B6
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

		// Token: 0x17000C78 RID: 3192
		// (get) Token: 0x0600323C RID: 12860 RVA: 0x000EA5F0 File Offset: 0x000E87F0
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

		// Token: 0x17000C79 RID: 3193
		// (get) Token: 0x0600323D RID: 12861 RVA: 0x000AA365 File Offset: 0x000A8565
		// (set) Token: 0x0600323E RID: 12862 RVA: 0x000AA36D File Offset: 0x000A856D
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

		// Token: 0x17000C7A RID: 3194
		// (get) Token: 0x0600323F RID: 12863 RVA: 0x0001D20B File Offset: 0x0001B40B
		// (set) Token: 0x06003240 RID: 12864 RVA: 0x0001D213 File Offset: 0x0001B413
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

		// Token: 0x1400026B RID: 619
		// (add) Token: 0x06003241 RID: 12865 RVA: 0x000EA620 File Offset: 0x000E8820
		// (remove) Token: 0x06003242 RID: 12866 RVA: 0x000EA633 File Offset: 0x000E8833
		[SRDescription("RadioButtonOnCheckedChangedDescr")]
		public event EventHandler CheckedChanged
		{
			add
			{
				base.Events.AddHandler(RadioButton.EVENT_CHECKEDCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(RadioButton.EVENT_CHECKEDCHANGED, value);
			}
		}

		// Token: 0x06003243 RID: 12867 RVA: 0x000EA646 File Offset: 0x000E8846
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new RadioButton.RadioButtonAccessibleObject(this);
		}

		// Token: 0x06003244 RID: 12868 RVA: 0x000EA64E File Offset: 0x000E884E
		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			if (base.IsHandleCreated)
			{
				base.SendMessage(241, this.isChecked ? 1 : 0, 0);
			}
		}

		// Token: 0x06003245 RID: 12869 RVA: 0x000EA678 File Offset: 0x000E8878
		protected virtual void OnCheckedChanged(EventArgs e)
		{
			base.AccessibilityNotifyClients(AccessibleEvents.StateChange, -1);
			base.AccessibilityNotifyClients(AccessibleEvents.NameChange, -1);
			EventHandler eventHandler = (EventHandler)base.Events[RadioButton.EVENT_CHECKEDCHANGED];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06003246 RID: 12870 RVA: 0x000EA6BE File Offset: 0x000E88BE
		protected override void OnClick(EventArgs e)
		{
			if (this.autoCheck)
			{
				this.Checked = true;
			}
			base.OnClick(e);
		}

		// Token: 0x06003247 RID: 12871 RVA: 0x000EA6D6 File Offset: 0x000E88D6
		protected override void OnEnter(EventArgs e)
		{
			if (Control.MouseButtons == MouseButtons.None)
			{
				if (UnsafeNativeMethods.GetKeyState(9) >= 0)
				{
					base.ResetFlagsandPaint();
					if (!base.ValidationCancelled)
					{
						this.OnClick(e);
					}
				}
				else
				{
					this.PerformAutoUpdates(true);
					this.TabStop = true;
				}
			}
			base.OnEnter(e);
		}

		// Token: 0x06003248 RID: 12872 RVA: 0x000EA718 File Offset: 0x000E8918
		private void PerformAutoUpdates(bool tabbedInto)
		{
			if (this.autoCheck)
			{
				if (this.firstfocus)
				{
					this.WipeTabStops(tabbedInto);
				}
				this.TabStop = this.isChecked;
				if (this.isChecked)
				{
					Control parentInternal = this.ParentInternal;
					if (parentInternal != null)
					{
						Control.ControlCollection controls = parentInternal.Controls;
						for (int i = 0; i < controls.Count; i++)
						{
							Control control = controls[i];
							if (control != this && control is RadioButton)
							{
								RadioButton radioButton = (RadioButton)control;
								if (radioButton.autoCheck && radioButton.Checked)
								{
									PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(this)["Checked"];
									propertyDescriptor.SetValue(radioButton, false);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06003249 RID: 12873 RVA: 0x000EA7C4 File Offset: 0x000E89C4
		private void WipeTabStops(bool tabbedInto)
		{
			Control parentInternal = this.ParentInternal;
			if (parentInternal != null)
			{
				Control.ControlCollection controls = parentInternal.Controls;
				for (int i = 0; i < controls.Count; i++)
				{
					Control control = controls[i];
					if (control is RadioButton)
					{
						RadioButton radioButton = (RadioButton)control;
						if (!tabbedInto)
						{
							radioButton.firstfocus = false;
						}
						if (radioButton.autoCheck)
						{
							radioButton.TabStop = false;
						}
					}
				}
			}
		}

		// Token: 0x0600324A RID: 12874 RVA: 0x000EA827 File Offset: 0x000E8A27
		internal override ButtonBaseAdapter CreateFlatAdapter()
		{
			return new RadioButtonFlatAdapter(this);
		}

		// Token: 0x0600324B RID: 12875 RVA: 0x000EA82F File Offset: 0x000E8A2F
		internal override ButtonBaseAdapter CreatePopupAdapter()
		{
			return new RadioButtonPopupAdapter(this);
		}

		// Token: 0x0600324C RID: 12876 RVA: 0x000EA837 File Offset: 0x000E8A37
		internal override ButtonBaseAdapter CreateStandardAdapter()
		{
			return new RadioButtonStandardAdapter(this);
		}

		// Token: 0x0600324D RID: 12877 RVA: 0x000EA840 File Offset: 0x000E8A40
		private void OnAppearanceChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[RadioButton.EVENT_APPEARANCECHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600324E RID: 12878 RVA: 0x000EA870 File Offset: 0x000E8A70
		protected override void OnMouseUp(MouseEventArgs mevent)
		{
			if (mevent.Button == MouseButtons.Left && base.GetStyle(ControlStyles.UserPaint) && base.MouseIsDown)
			{
				Point point = base.PointToScreen(new Point(mevent.X, mevent.Y));
				if (UnsafeNativeMethods.WindowFromPoint(point.X, point.Y) == base.Handle)
				{
					base.ResetFlagsandPaint();
					if (!base.ValidationCancelled)
					{
						this.OnClick(mevent);
						this.OnMouseClick(mevent);
					}
				}
			}
			base.OnMouseUp(mevent);
		}

		// Token: 0x0600324F RID: 12879 RVA: 0x000EA8F6 File Offset: 0x000E8AF6
		public void PerformClick()
		{
			if (base.CanSelect)
			{
				base.ResetFlagsandPaint();
				if (!base.ValidationCancelled)
				{
					this.OnClick(EventArgs.Empty);
				}
			}
		}

		// Token: 0x06003250 RID: 12880 RVA: 0x000EA919 File Offset: 0x000E8B19
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected internal override bool ProcessMnemonic(char charCode)
		{
			if (base.UseMnemonic && Control.IsMnemonic(charCode, this.Text) && base.CanSelect)
			{
				if (!this.Focused)
				{
					this.FocusInternal();
				}
				else
				{
					this.PerformClick();
				}
				return true;
			}
			return false;
		}

		// Token: 0x06003251 RID: 12881 RVA: 0x000EA954 File Offset: 0x000E8B54
		public override string ToString()
		{
			string str = base.ToString();
			return str + ", Checked: " + this.Checked.ToString();
		}

		// Token: 0x04001E3A RID: 7738
		private static readonly object EVENT_CHECKEDCHANGED = new object();

		// Token: 0x04001E3B RID: 7739
		private static readonly ContentAlignment anyRight = (ContentAlignment)1092;

		// Token: 0x04001E3C RID: 7740
		private bool firstfocus = true;

		// Token: 0x04001E3D RID: 7741
		private bool isChecked;

		// Token: 0x04001E3E RID: 7742
		private bool autoCheck = true;

		// Token: 0x04001E3F RID: 7743
		private ContentAlignment checkAlign = ContentAlignment.MiddleLeft;

		// Token: 0x04001E40 RID: 7744
		private Appearance appearance;

		// Token: 0x04001E41 RID: 7745
		private const int FlatSystemStylePaddingWidth = 24;

		// Token: 0x04001E42 RID: 7746
		private const int FlatSystemStyleMinimumHeight = 13;

		// Token: 0x04001E43 RID: 7747
		internal int flatSystemStylePaddingWidth = 24;

		// Token: 0x04001E44 RID: 7748
		internal int flatSystemStyleMinimumHeight = 13;

		// Token: 0x04001E45 RID: 7749
		private static readonly object EVENT_APPEARANCECHANGED = new object();

		// Token: 0x0200070D RID: 1805
		[ComVisible(true)]
		public class RadioButtonAccessibleObject : ButtonBase.ButtonBaseAccessibleObject
		{
			// Token: 0x06005FEC RID: 24556 RVA: 0x00169AED File Offset: 0x00167CED
			public RadioButtonAccessibleObject(RadioButton owner) : base(owner)
			{
			}

			// Token: 0x170016F0 RID: 5872
			// (get) Token: 0x06005FED RID: 24557 RVA: 0x00189F74 File Offset: 0x00188174
			public override string DefaultAction
			{
				get
				{
					string accessibleDefaultActionDescription = base.Owner.AccessibleDefaultActionDescription;
					if (accessibleDefaultActionDescription != null)
					{
						return accessibleDefaultActionDescription;
					}
					return SR.GetString("AccessibleActionCheck");
				}
			}

			// Token: 0x170016F1 RID: 5873
			// (get) Token: 0x06005FEE RID: 24558 RVA: 0x00189F9C File Offset: 0x0018819C
			public override AccessibleRole Role
			{
				get
				{
					AccessibleRole accessibleRole = base.Owner.AccessibleRole;
					if (accessibleRole != AccessibleRole.Default)
					{
						return accessibleRole;
					}
					return AccessibleRole.RadioButton;
				}
			}

			// Token: 0x170016F2 RID: 5874
			// (get) Token: 0x06005FEF RID: 24559 RVA: 0x00189FBD File Offset: 0x001881BD
			public override AccessibleStates State
			{
				get
				{
					if (((RadioButton)base.Owner).Checked)
					{
						return AccessibleStates.Checked | base.State;
					}
					return base.State;
				}
			}

			// Token: 0x06005FF0 RID: 24560 RVA: 0x00189FE1 File Offset: 0x001881E1
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override void DoDefaultAction()
			{
				((RadioButton)base.Owner).PerformClick();
			}
		}
	}
}
