using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Forms.Design;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x020003D6 RID: 982
	[ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.MenuStrip | ToolStripItemDesignerAvailability.ContextMenuStrip)]
	[DesignerSerializer("System.Windows.Forms.Design.ToolStripMenuItemCodeDomSerializer, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.ComponentModel.Design.Serialization.CodeDomSerializer, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class ToolStripMenuItem : ToolStripDropDownItem
	{
		// Token: 0x06004101 RID: 16641 RVA: 0x00118620 File Offset: 0x00116820
		public ToolStripMenuItem()
		{
			this.Initialize();
		}

		// Token: 0x06004102 RID: 16642 RVA: 0x0011868C File Offset: 0x0011688C
		public ToolStripMenuItem(string text) : base(text, null, null)
		{
			this.Initialize();
		}

		// Token: 0x06004103 RID: 16643 RVA: 0x001186F8 File Offset: 0x001168F8
		public ToolStripMenuItem(Image image) : base(null, image, null)
		{
			this.Initialize();
		}

		// Token: 0x06004104 RID: 16644 RVA: 0x00118764 File Offset: 0x00116964
		public ToolStripMenuItem(string text, Image image) : base(text, image, null)
		{
			this.Initialize();
		}

		// Token: 0x06004105 RID: 16645 RVA: 0x001187D0 File Offset: 0x001169D0
		public ToolStripMenuItem(string text, Image image, EventHandler onClick) : base(text, image, onClick)
		{
			this.Initialize();
		}

		// Token: 0x06004106 RID: 16646 RVA: 0x0011883C File Offset: 0x00116A3C
		public ToolStripMenuItem(string text, Image image, EventHandler onClick, string name) : base(text, image, onClick, name)
		{
			this.Initialize();
		}

		// Token: 0x06004107 RID: 16647 RVA: 0x001188AC File Offset: 0x00116AAC
		public ToolStripMenuItem(string text, Image image, params ToolStripItem[] dropDownItems) : base(text, image, dropDownItems)
		{
			this.Initialize();
		}

		// Token: 0x06004108 RID: 16648 RVA: 0x00118918 File Offset: 0x00116B18
		public ToolStripMenuItem(string text, Image image, EventHandler onClick, Keys shortcutKeys) : base(text, image, onClick)
		{
			this.Initialize();
			this.ShortcutKeys = shortcutKeys;
		}

		// Token: 0x06004109 RID: 16649 RVA: 0x0011898C File Offset: 0x00116B8C
		internal ToolStripMenuItem(Form mdiForm)
		{
			this.Initialize();
			base.Properties.SetObject(ToolStripMenuItem.PropMdiForm, mdiForm);
		}

		// Token: 0x0600410A RID: 16650 RVA: 0x00118A08 File Offset: 0x00116C08
		internal ToolStripMenuItem(IntPtr hMenu, int nativeMenuCommandId, IWin32Window targetWindow)
		{
			this.Initialize();
			this.Overflow = ToolStripItemOverflow.Never;
			this.nativeMenuCommandID = nativeMenuCommandId;
			this.targetWindowHandle = Control.GetSafeHandle(targetWindow);
			this.nativeMenuHandle = hMenu;
			this.Image = this.GetNativeMenuItemImage();
			base.ImageScaling = ToolStripItemImageScaling.None;
			string nativeMenuItemTextAndShortcut = this.GetNativeMenuItemTextAndShortcut();
			if (nativeMenuItemTextAndShortcut != null)
			{
				string[] array = nativeMenuItemTextAndShortcut.Split(new char[]
				{
					'\t'
				});
				if (array.Length >= 1)
				{
					this.Text = array[0];
				}
				if (array.Length >= 2)
				{
					this.ShowShortcutKeys = true;
					this.ShortcutKeyDisplayString = array[1];
				}
			}
		}

		// Token: 0x0600410B RID: 16651 RVA: 0x00118AE6 File Offset: 0x00116CE6
		internal override void AutoHide(ToolStripItem otherItemBeingSelected)
		{
			if (base.IsOnDropDown)
			{
				ToolStripMenuItem.MenuTimer.Transition(this, otherItemBeingSelected as ToolStripMenuItem);
				return;
			}
			base.AutoHide(otherItemBeingSelected);
		}

		// Token: 0x0600410C RID: 16652 RVA: 0x00118B09 File Offset: 0x00116D09
		private void ClearShortcutCache()
		{
			this.cachedShortcutSize = Size.Empty;
			this.cachedShortcutText = null;
		}

		// Token: 0x0600410D RID: 16653 RVA: 0x0010E178 File Offset: 0x0010C378
		protected override ToolStripDropDown CreateDefaultDropDown()
		{
			return new ToolStripDropDownMenu(this, true);
		}

		// Token: 0x0600410E RID: 16654 RVA: 0x00118B1D File Offset: 0x00116D1D
		internal override ToolStripItemInternalLayout CreateInternalLayout()
		{
			return new ToolStripMenuItemInternalLayout(this);
		}

		// Token: 0x0600410F RID: 16655 RVA: 0x00118B25 File Offset: 0x00116D25
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new ToolStripMenuItem.ToolStripMenuItemAccessibleObject(this);
		}

		// Token: 0x06004110 RID: 16656 RVA: 0x00118B30 File Offset: 0x00116D30
		private void Initialize()
		{
			if (DpiHelper.EnableToolStripHighDpiImprovements)
			{
				this.scaledDefaultPadding = DpiHelper.LogicalToDeviceUnits(ToolStripMenuItem.defaultPadding, 0);
				this.scaledDefaultDropDownPadding = DpiHelper.LogicalToDeviceUnits(ToolStripMenuItem.defaultDropDownPadding, 0);
				this.scaledCheckMarkBitmapSize = DpiHelper.LogicalToDeviceUnits(ToolStripMenuItem.checkMarkBitmapSize, 0);
			}
			this.Overflow = ToolStripItemOverflow.Never;
			base.MouseDownAndUpMustBeInSameItem = false;
			base.SupportsDisabledHotTracking = true;
		}

		// Token: 0x1700103C RID: 4156
		// (get) Token: 0x06004111 RID: 16657 RVA: 0x00118B8C File Offset: 0x00116D8C
		protected override Size DefaultSize
		{
			get
			{
				if (!DpiHelper.EnableToolStripPerMonitorV2HighDpiImprovements)
				{
					return new Size(32, 19);
				}
				return DpiHelper.LogicalToDeviceUnits(new Size(32, 19), this.DeviceDpi);
			}
		}

		// Token: 0x1700103D RID: 4157
		// (get) Token: 0x06004112 RID: 16658 RVA: 0x00011AA9 File Offset: 0x0000FCA9
		protected internal override Padding DefaultMargin
		{
			get
			{
				return Padding.Empty;
			}
		}

		// Token: 0x1700103E RID: 4158
		// (get) Token: 0x06004113 RID: 16659 RVA: 0x00118BB3 File Offset: 0x00116DB3
		protected override Padding DefaultPadding
		{
			get
			{
				if (base.IsOnDropDown)
				{
					return this.scaledDefaultDropDownPadding;
				}
				return this.scaledDefaultPadding;
			}
		}

		// Token: 0x1700103F RID: 4159
		// (get) Token: 0x06004114 RID: 16660 RVA: 0x00118BCC File Offset: 0x00116DCC
		// (set) Token: 0x06004115 RID: 16661 RVA: 0x00118C1D File Offset: 0x00116E1D
		public override bool Enabled
		{
			get
			{
				if (this.nativeMenuCommandID != -1)
				{
					return base.Enabled && this.nativeMenuHandle != IntPtr.Zero && this.targetWindowHandle != IntPtr.Zero && this.GetNativeMenuItemEnabled();
				}
				return base.Enabled;
			}
			set
			{
				base.Enabled = value;
			}
		}

		// Token: 0x17001040 RID: 4160
		// (get) Token: 0x06004116 RID: 16662 RVA: 0x00118C26 File Offset: 0x00116E26
		// (set) Token: 0x06004117 RID: 16663 RVA: 0x00118C31 File Offset: 0x00116E31
		[Bindable(true)]
		[DefaultValue(false)]
		[SRCategory("CatAppearance")]
		[RefreshProperties(RefreshProperties.All)]
		[SRDescription("CheckBoxCheckedDescr")]
		public bool Checked
		{
			get
			{
				return this.CheckState > CheckState.Unchecked;
			}
			set
			{
				if (value != this.Checked)
				{
					this.CheckState = (value ? CheckState.Checked : CheckState.Unchecked);
					base.InvokePaint();
				}
			}
		}

		// Token: 0x17001041 RID: 4161
		// (get) Token: 0x06004118 RID: 16664 RVA: 0x00118C50 File Offset: 0x00116E50
		internal Image CheckedImage
		{
			get
			{
				CheckState checkState = this.CheckState;
				if (checkState == CheckState.Indeterminate)
				{
					if (ToolStripMenuItem.indeterminateCheckedImage == null)
					{
						if (DpiHelper.EnableToolStripHighDpiImprovements)
						{
							ToolStripMenuItem.indeterminateCheckedImage = ToolStripMenuItem.GetBitmapFromIcon("IndeterminateChecked.ico", this.scaledCheckMarkBitmapSize);
						}
						else
						{
							Bitmap bitmap = new Bitmap(typeof(ToolStripMenuItem), "IndeterminateChecked.bmp");
							if (bitmap != null)
							{
								bitmap.MakeTransparent(bitmap.GetPixel(1, 1));
								if (DpiHelper.IsScalingRequired)
								{
									DpiHelper.ScaleBitmapLogicalToDevice(ref bitmap, 0);
								}
								ToolStripMenuItem.indeterminateCheckedImage = bitmap;
							}
						}
					}
					return ToolStripMenuItem.indeterminateCheckedImage;
				}
				if (checkState == CheckState.Checked)
				{
					if (ToolStripMenuItem.checkedImage == null)
					{
						if (DpiHelper.EnableToolStripHighDpiImprovements)
						{
							ToolStripMenuItem.checkedImage = ToolStripMenuItem.GetBitmapFromIcon("Checked.ico", this.scaledCheckMarkBitmapSize);
						}
						else
						{
							Bitmap bitmap2 = new Bitmap(typeof(ToolStripMenuItem), "Checked.bmp");
							if (bitmap2 != null)
							{
								bitmap2.MakeTransparent(bitmap2.GetPixel(1, 1));
								if (DpiHelper.IsScalingRequired)
								{
									DpiHelper.ScaleBitmapLogicalToDevice(ref bitmap2, 0);
								}
								ToolStripMenuItem.checkedImage = bitmap2;
							}
						}
					}
					return ToolStripMenuItem.checkedImage;
				}
				return null;
			}
		}

		// Token: 0x06004119 RID: 16665 RVA: 0x00118D3C File Offset: 0x00116F3C
		private static Bitmap GetBitmapFromIcon(string iconName, Size desiredIconSize)
		{
			Bitmap bitmap = null;
			Icon icon = new Icon(typeof(ToolStripMenuItem), iconName);
			if (icon != null)
			{
				Icon icon2 = new Icon(icon, desiredIconSize);
				if (icon2 != null)
				{
					try
					{
						bitmap = icon2.ToBitmap();
						if (bitmap != null)
						{
							bitmap.MakeTransparent(bitmap.GetPixel(1, 1));
							if (DpiHelper.IsScalingRequired && (bitmap.Size.Width != desiredIconSize.Width || bitmap.Size.Height != desiredIconSize.Height))
							{
								Bitmap bitmap2 = DpiHelper.CreateResizedBitmap(bitmap, desiredIconSize);
								if (bitmap2 != null)
								{
									bitmap.Dispose();
									bitmap = bitmap2;
								}
							}
						}
					}
					finally
					{
						icon.Dispose();
						icon2.Dispose();
					}
				}
			}
			return bitmap;
		}

		// Token: 0x17001042 RID: 4162
		// (get) Token: 0x0600411A RID: 16666 RVA: 0x00118DF0 File Offset: 0x00116FF0
		// (set) Token: 0x0600411B RID: 16667 RVA: 0x00118DF8 File Offset: 0x00116FF8
		[DefaultValue(false)]
		[SRCategory("CatBehavior")]
		[SRDescription("ToolStripButtonCheckOnClickDescr")]
		public bool CheckOnClick
		{
			get
			{
				return this.checkOnClick;
			}
			set
			{
				this.checkOnClick = value;
			}
		}

		// Token: 0x17001043 RID: 4163
		// (get) Token: 0x0600411C RID: 16668 RVA: 0x00118E04 File Offset: 0x00117004
		// (set) Token: 0x0600411D RID: 16669 RVA: 0x00118E38 File Offset: 0x00117038
		[Bindable(true)]
		[SRCategory("CatAppearance")]
		[DefaultValue(CheckState.Unchecked)]
		[RefreshProperties(RefreshProperties.All)]
		[SRDescription("CheckBoxCheckStateDescr")]
		public CheckState CheckState
		{
			get
			{
				bool flag = false;
				object obj = base.Properties.GetInteger(ToolStripMenuItem.PropCheckState, out flag);
				if (!flag)
				{
					return CheckState.Unchecked;
				}
				return (CheckState)obj;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(CheckState));
				}
				if (value != this.CheckState)
				{
					base.Properties.SetInteger(ToolStripMenuItem.PropCheckState, (int)value);
					this.OnCheckedChanged(EventArgs.Empty);
					this.OnCheckStateChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x14000344 RID: 836
		// (add) Token: 0x0600411E RID: 16670 RVA: 0x00118E9B File Offset: 0x0011709B
		// (remove) Token: 0x0600411F RID: 16671 RVA: 0x00118EAE File Offset: 0x001170AE
		[SRDescription("CheckBoxOnCheckedChangedDescr")]
		public event EventHandler CheckedChanged
		{
			add
			{
				base.Events.AddHandler(ToolStripMenuItem.EventCheckedChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripMenuItem.EventCheckedChanged, value);
			}
		}

		// Token: 0x14000345 RID: 837
		// (add) Token: 0x06004120 RID: 16672 RVA: 0x00118EC1 File Offset: 0x001170C1
		// (remove) Token: 0x06004121 RID: 16673 RVA: 0x00118ED4 File Offset: 0x001170D4
		[SRDescription("CheckBoxOnCheckStateChangedDescr")]
		public event EventHandler CheckStateChanged
		{
			add
			{
				base.Events.AddHandler(ToolStripMenuItem.EventCheckStateChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripMenuItem.EventCheckStateChanged, value);
			}
		}

		// Token: 0x17001044 RID: 4164
		// (get) Token: 0x06004122 RID: 16674 RVA: 0x00118EE7 File Offset: 0x001170E7
		// (set) Token: 0x06004123 RID: 16675 RVA: 0x00118EEF File Offset: 0x001170EF
		[DefaultValue(ToolStripItemOverflow.Never)]
		[SRDescription("ToolStripItemOverflowDescr")]
		[SRCategory("CatLayout")]
		public new ToolStripItemOverflow Overflow
		{
			get
			{
				return base.Overflow;
			}
			set
			{
				base.Overflow = value;
			}
		}

		// Token: 0x17001045 RID: 4165
		// (get) Token: 0x06004124 RID: 16676 RVA: 0x00118EF8 File Offset: 0x001170F8
		// (set) Token: 0x06004125 RID: 16677 RVA: 0x00118F2C File Offset: 0x0011712C
		[Localizable(true)]
		[DefaultValue(Keys.None)]
		[SRDescription("MenuItemShortCutDescr")]
		public Keys ShortcutKeys
		{
			get
			{
				bool flag = false;
				object obj = base.Properties.GetInteger(ToolStripMenuItem.PropShortcutKeys, out flag);
				if (!flag)
				{
					return Keys.None;
				}
				return (Keys)obj;
			}
			set
			{
				if (value != Keys.None && !ToolStripManager.IsValidShortcut(value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(Keys));
				}
				Keys shortcutKeys = this.ShortcutKeys;
				if (shortcutKeys != value)
				{
					this.ClearShortcutCache();
					ToolStrip owner = base.Owner;
					if (owner != null)
					{
						if (shortcutKeys != Keys.None)
						{
							owner.Shortcuts.Remove(shortcutKeys);
						}
						if (owner.Shortcuts.Contains(value))
						{
							owner.Shortcuts[value] = this;
						}
						else
						{
							owner.Shortcuts.Add(value, this);
						}
					}
					base.Properties.SetInteger(ToolStripMenuItem.PropShortcutKeys, (int)value);
					if (this.ShowShortcutKeys && base.IsOnDropDown)
					{
						ToolStripDropDownMenu toolStripDropDownMenu = base.GetCurrentParentDropDown() as ToolStripDropDownMenu;
						if (toolStripDropDownMenu != null)
						{
							LayoutTransaction.DoLayout(base.ParentInternal, this, "ShortcutKeys");
							toolStripDropDownMenu.AdjustSize();
						}
					}
				}
			}
		}

		// Token: 0x17001046 RID: 4166
		// (get) Token: 0x06004126 RID: 16678 RVA: 0x0011900C File Offset: 0x0011720C
		// (set) Token: 0x06004127 RID: 16679 RVA: 0x00119014 File Offset: 0x00117214
		[SRDescription("ToolStripMenuItemShortcutKeyDisplayStringDescr")]
		[SRCategory("CatAppearance")]
		[DefaultValue(null)]
		[Localizable(true)]
		public string ShortcutKeyDisplayString
		{
			get
			{
				return this.shortcutKeyDisplayString;
			}
			set
			{
				if (this.shortcutKeyDisplayString != value)
				{
					this.shortcutKeyDisplayString = value;
					this.ClearShortcutCache();
					if (this.ShowShortcutKeys)
					{
						ToolStripDropDown toolStripDropDown = base.ParentInternal as ToolStripDropDown;
						if (toolStripDropDown != null)
						{
							LayoutTransaction.DoLayout(toolStripDropDown, this, "ShortcutKeyDisplayString");
							toolStripDropDown.AdjustSize();
						}
					}
				}
			}
		}

		// Token: 0x17001047 RID: 4167
		// (get) Token: 0x06004128 RID: 16680 RVA: 0x00119065 File Offset: 0x00117265
		// (set) Token: 0x06004129 RID: 16681 RVA: 0x00119070 File Offset: 0x00117270
		[DefaultValue(true)]
		[Localizable(true)]
		[SRDescription("MenuItemShowShortCutDescr")]
		public bool ShowShortcutKeys
		{
			get
			{
				return this.showShortcutKeys;
			}
			set
			{
				if (value != this.showShortcutKeys)
				{
					this.ClearShortcutCache();
					this.showShortcutKeys = value;
					ToolStripDropDown toolStripDropDown = base.ParentInternal as ToolStripDropDown;
					if (toolStripDropDown != null)
					{
						LayoutTransaction.DoLayout(toolStripDropDown, this, "ShortcutKeys");
						toolStripDropDown.AdjustSize();
					}
				}
			}
		}

		// Token: 0x17001048 RID: 4168
		// (get) Token: 0x0600412A RID: 16682 RVA: 0x001190B4 File Offset: 0x001172B4
		internal bool IsTopLevel
		{
			get
			{
				return !(base.ParentInternal is ToolStripDropDown);
			}
		}

		// Token: 0x17001049 RID: 4169
		// (get) Token: 0x0600412B RID: 16683 RVA: 0x001190C4 File Offset: 0x001172C4
		[Browsable(false)]
		public bool IsMdiWindowListEntry
		{
			get
			{
				return this.MdiForm != null;
			}
		}

		// Token: 0x1700104A RID: 4170
		// (get) Token: 0x0600412C RID: 16684 RVA: 0x001190CF File Offset: 0x001172CF
		internal static MenuTimer MenuTimer
		{
			get
			{
				return ToolStripMenuItem.menuTimer;
			}
		}

		// Token: 0x1700104B RID: 4171
		// (get) Token: 0x0600412D RID: 16685 RVA: 0x001190D6 File Offset: 0x001172D6
		internal Form MdiForm
		{
			get
			{
				if (base.Properties.ContainsObject(ToolStripMenuItem.PropMdiForm))
				{
					return base.Properties.GetObject(ToolStripMenuItem.PropMdiForm) as Form;
				}
				return null;
			}
		}

		// Token: 0x0600412E RID: 16686 RVA: 0x00119104 File Offset: 0x00117304
		internal ToolStripMenuItem Clone()
		{
			ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
			toolStripMenuItem.Events.AddHandlers(base.Events);
			toolStripMenuItem.AccessibleName = base.AccessibleName;
			toolStripMenuItem.AccessibleRole = base.AccessibleRole;
			toolStripMenuItem.Alignment = base.Alignment;
			toolStripMenuItem.AllowDrop = this.AllowDrop;
			toolStripMenuItem.Anchor = base.Anchor;
			toolStripMenuItem.AutoSize = base.AutoSize;
			toolStripMenuItem.AutoToolTip = base.AutoToolTip;
			toolStripMenuItem.BackColor = this.BackColor;
			toolStripMenuItem.BackgroundImage = this.BackgroundImage;
			toolStripMenuItem.BackgroundImageLayout = this.BackgroundImageLayout;
			toolStripMenuItem.Checked = this.Checked;
			toolStripMenuItem.CheckOnClick = this.CheckOnClick;
			toolStripMenuItem.CheckState = this.CheckState;
			toolStripMenuItem.DisplayStyle = this.DisplayStyle;
			toolStripMenuItem.Dock = base.Dock;
			toolStripMenuItem.DoubleClickEnabled = base.DoubleClickEnabled;
			toolStripMenuItem.Enabled = this.Enabled;
			toolStripMenuItem.Font = this.Font;
			toolStripMenuItem.ForeColor = this.ForeColor;
			toolStripMenuItem.Image = this.Image;
			toolStripMenuItem.ImageAlign = base.ImageAlign;
			toolStripMenuItem.ImageScaling = base.ImageScaling;
			toolStripMenuItem.ImageTransparentColor = base.ImageTransparentColor;
			toolStripMenuItem.Margin = base.Margin;
			toolStripMenuItem.MergeAction = base.MergeAction;
			toolStripMenuItem.MergeIndex = base.MergeIndex;
			toolStripMenuItem.Name = base.Name;
			toolStripMenuItem.Overflow = this.Overflow;
			toolStripMenuItem.Padding = this.Padding;
			toolStripMenuItem.RightToLeft = this.RightToLeft;
			toolStripMenuItem.ShortcutKeys = this.ShortcutKeys;
			toolStripMenuItem.ShowShortcutKeys = this.ShowShortcutKeys;
			toolStripMenuItem.Tag = base.Tag;
			toolStripMenuItem.Text = this.Text;
			toolStripMenuItem.TextAlign = this.TextAlign;
			toolStripMenuItem.TextDirection = this.TextDirection;
			toolStripMenuItem.TextImageRelation = base.TextImageRelation;
			toolStripMenuItem.ToolTipText = base.ToolTipText;
			toolStripMenuItem.Visible = ((IArrangedElement)this).ParticipatesInLayout;
			if (!base.AutoSize)
			{
				toolStripMenuItem.Size = this.Size;
			}
			return toolStripMenuItem;
		}

		// Token: 0x1700104C RID: 4172
		// (get) Token: 0x0600412F RID: 16687 RVA: 0x0010A81F File Offset: 0x00108A1F
		// (set) Token: 0x06004130 RID: 16688 RVA: 0x00119311 File Offset: 0x00117511
		internal override int DeviceDpi
		{
			get
			{
				return base.DeviceDpi;
			}
			set
			{
				base.DeviceDpi = value;
				this.scaledDefaultPadding = DpiHelper.LogicalToDeviceUnits(ToolStripMenuItem.defaultPadding, value);
				this.scaledDefaultDropDownPadding = DpiHelper.LogicalToDeviceUnits(ToolStripMenuItem.defaultDropDownPadding, value);
				this.scaledCheckMarkBitmapSize = DpiHelper.LogicalToDeviceUnits(ToolStripMenuItem.checkMarkBitmapSize, value);
			}
		}

		// Token: 0x06004131 RID: 16689 RVA: 0x00119350 File Offset: 0x00117550
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.lastOwner != null)
			{
				Keys shortcutKeys = this.ShortcutKeys;
				if (shortcutKeys != Keys.None && this.lastOwner.Shortcuts.ContainsKey(shortcutKeys))
				{
					this.lastOwner.Shortcuts.Remove(shortcutKeys);
				}
				this.lastOwner = null;
				if (this.MdiForm != null)
				{
					base.Properties.SetObject(ToolStripMenuItem.PropMdiForm, null);
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x06004132 RID: 16690 RVA: 0x001193C8 File Offset: 0x001175C8
		private bool GetNativeMenuItemEnabled()
		{
			if (this.nativeMenuCommandID == -1 || this.nativeMenuHandle == IntPtr.Zero)
			{
				return false;
			}
			NativeMethods.MENUITEMINFO_T_RW menuiteminfo_T_RW = new NativeMethods.MENUITEMINFO_T_RW();
			menuiteminfo_T_RW.cbSize = Marshal.SizeOf(typeof(NativeMethods.MENUITEMINFO_T_RW));
			menuiteminfo_T_RW.fMask = 1;
			menuiteminfo_T_RW.fType = 1;
			menuiteminfo_T_RW.wID = this.nativeMenuCommandID;
			UnsafeNativeMethods.GetMenuItemInfo(new HandleRef(this, this.nativeMenuHandle), this.nativeMenuCommandID, false, menuiteminfo_T_RW);
			return (menuiteminfo_T_RW.fState & 3) == 0;
		}

		// Token: 0x06004133 RID: 16691 RVA: 0x0011944C File Offset: 0x0011764C
		private string GetNativeMenuItemTextAndShortcut()
		{
			if (this.nativeMenuCommandID == -1 || this.nativeMenuHandle == IntPtr.Zero)
			{
				return null;
			}
			string result = null;
			NativeMethods.MENUITEMINFO_T_RW menuiteminfo_T_RW = new NativeMethods.MENUITEMINFO_T_RW();
			menuiteminfo_T_RW.fMask = 64;
			menuiteminfo_T_RW.fType = 64;
			menuiteminfo_T_RW.wID = this.nativeMenuCommandID;
			menuiteminfo_T_RW.dwTypeData = IntPtr.Zero;
			UnsafeNativeMethods.GetMenuItemInfo(new HandleRef(this, this.nativeMenuHandle), this.nativeMenuCommandID, false, menuiteminfo_T_RW);
			if (menuiteminfo_T_RW.cch > 0)
			{
				menuiteminfo_T_RW.cch++;
				menuiteminfo_T_RW.wID = this.nativeMenuCommandID;
				IntPtr intPtr = Marshal.AllocCoTaskMem(menuiteminfo_T_RW.cch * Marshal.SystemDefaultCharSize);
				menuiteminfo_T_RW.dwTypeData = intPtr;
				try
				{
					UnsafeNativeMethods.GetMenuItemInfo(new HandleRef(this, this.nativeMenuHandle), this.nativeMenuCommandID, false, menuiteminfo_T_RW);
					if (menuiteminfo_T_RW.dwTypeData != IntPtr.Zero)
					{
						result = Marshal.PtrToStringAuto(menuiteminfo_T_RW.dwTypeData, menuiteminfo_T_RW.cch);
					}
				}
				finally
				{
					if (intPtr != IntPtr.Zero)
					{
						Marshal.FreeCoTaskMem(intPtr);
					}
				}
			}
			return result;
		}

		// Token: 0x06004134 RID: 16692 RVA: 0x00119564 File Offset: 0x00117764
		private Image GetNativeMenuItemImage()
		{
			if (this.nativeMenuCommandID == -1 || this.nativeMenuHandle == IntPtr.Zero)
			{
				return null;
			}
			NativeMethods.MENUITEMINFO_T_RW menuiteminfo_T_RW = new NativeMethods.MENUITEMINFO_T_RW();
			menuiteminfo_T_RW.fMask = 128;
			menuiteminfo_T_RW.fType = 128;
			menuiteminfo_T_RW.wID = this.nativeMenuCommandID;
			UnsafeNativeMethods.GetMenuItemInfo(new HandleRef(this, this.nativeMenuHandle), this.nativeMenuCommandID, false, menuiteminfo_T_RW);
			if (menuiteminfo_T_RW.hbmpItem != IntPtr.Zero && menuiteminfo_T_RW.hbmpItem.ToInt32() > 11)
			{
				return Image.FromHbitmap(menuiteminfo_T_RW.hbmpItem);
			}
			int num = -1;
			switch (menuiteminfo_T_RW.hbmpItem.ToInt32())
			{
			case 2:
			case 9:
				num = 3;
				break;
			case 3:
			case 7:
			case 11:
				num = 1;
				break;
			case 5:
			case 6:
			case 8:
				num = 0;
				break;
			case 10:
				num = 2;
				break;
			}
			if (num > -1)
			{
				Bitmap bitmap = new Bitmap(16, 16);
				using (Graphics graphics = Graphics.FromImage(bitmap))
				{
					ControlPaint.DrawCaptionButton(graphics, new Rectangle(Point.Empty, bitmap.Size), (CaptionButton)num, ButtonState.Flat);
					graphics.DrawRectangle(SystemPens.Control, 0, 0, bitmap.Width - 1, bitmap.Height - 1);
				}
				bitmap.MakeTransparent(SystemColors.Control);
				return bitmap;
			}
			return null;
		}

		// Token: 0x06004135 RID: 16693 RVA: 0x001196D4 File Offset: 0x001178D4
		internal Size GetShortcutTextSize()
		{
			if (!this.ShowShortcutKeys)
			{
				return Size.Empty;
			}
			string shortcutText = this.GetShortcutText();
			if (string.IsNullOrEmpty(shortcutText))
			{
				return Size.Empty;
			}
			if (this.cachedShortcutSize == Size.Empty)
			{
				this.cachedShortcutSize = TextRenderer.MeasureText(shortcutText, this.Font);
			}
			return this.cachedShortcutSize;
		}

		// Token: 0x06004136 RID: 16694 RVA: 0x0011972E File Offset: 0x0011792E
		internal string GetShortcutText()
		{
			if (this.cachedShortcutText == null)
			{
				this.cachedShortcutText = ToolStripMenuItem.ShortcutToText(this.ShortcutKeys, this.ShortcutKeyDisplayString);
			}
			return this.cachedShortcutText;
		}

		// Token: 0x06004137 RID: 16695 RVA: 0x00119758 File Offset: 0x00117958
		internal void HandleAutoExpansion()
		{
			if (this.Enabled && base.ParentInternal != null && base.ParentInternal.MenuAutoExpand && this.HasDropDownItems)
			{
				base.ShowDropDown();
				if (!AccessibilityImprovements.UseLegacyToolTipDisplay)
				{
					KeyboardToolTipStateMachine.Instance.NotifyAboutLostFocus(this);
				}
				base.DropDown.SelectNextToolStripItem(null, true);
			}
		}

		// Token: 0x06004138 RID: 16696 RVA: 0x001197B0 File Offset: 0x001179B0
		protected override void OnClick(EventArgs e)
		{
			if (this.checkOnClick)
			{
				this.Checked = !this.Checked;
			}
			base.OnClick(e);
			if (this.nativeMenuCommandID != -1)
			{
				if ((this.nativeMenuCommandID & 61440) != 0)
				{
					UnsafeNativeMethods.PostMessage(new HandleRef(this, this.targetWindowHandle), 274, this.nativeMenuCommandID, 0);
				}
				else
				{
					UnsafeNativeMethods.PostMessage(new HandleRef(this, this.targetWindowHandle), 273, this.nativeMenuCommandID, 0);
				}
				base.Invalidate();
			}
		}

		// Token: 0x06004139 RID: 16697 RVA: 0x00119838 File Offset: 0x00117A38
		protected virtual void OnCheckedChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[ToolStripMenuItem.EventCheckedChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600413A RID: 16698 RVA: 0x00119868 File Offset: 0x00117A68
		protected virtual void OnCheckStateChanged(EventArgs e)
		{
			base.AccessibilityNotifyClients(AccessibleEvents.StateChange);
			EventHandler eventHandler = (EventHandler)base.Events[ToolStripMenuItem.EventCheckStateChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600413B RID: 16699 RVA: 0x001198A1 File Offset: 0x00117AA1
		protected override void OnDropDownHide(EventArgs e)
		{
			ToolStripMenuItem.MenuTimer.Cancel(this);
			base.OnDropDownHide(e);
		}

		// Token: 0x0600413C RID: 16700 RVA: 0x001198B5 File Offset: 0x00117AB5
		protected override void OnDropDownShow(EventArgs e)
		{
			ToolStripMenuItem.MenuTimer.Cancel(this);
			if (base.ParentInternal != null)
			{
				base.ParentInternal.MenuAutoExpand = true;
			}
			base.OnDropDownShow(e);
		}

		// Token: 0x0600413D RID: 16701 RVA: 0x001198DD File Offset: 0x00117ADD
		protected override void OnFontChanged(EventArgs e)
		{
			this.ClearShortcutCache();
			base.OnFontChanged(e);
		}

		// Token: 0x0600413E RID: 16702 RVA: 0x001198EC File Offset: 0x00117AEC
		internal void OnMenuAutoExpand()
		{
			base.ShowDropDown();
		}

		// Token: 0x0600413F RID: 16703 RVA: 0x001198F4 File Offset: 0x00117AF4
		protected override void OnMouseDown(MouseEventArgs e)
		{
			ToolStripMenuItem.MenuTimer.Cancel(this);
			this.OnMouseButtonStateChange(e, true);
		}

		// Token: 0x06004140 RID: 16704 RVA: 0x00119909 File Offset: 0x00117B09
		protected override void OnMouseUp(MouseEventArgs e)
		{
			this.OnMouseButtonStateChange(e, false);
			base.OnMouseUp(e);
		}

		// Token: 0x06004141 RID: 16705 RVA: 0x0011991C File Offset: 0x00117B1C
		private void OnMouseButtonStateChange(MouseEventArgs e, bool isMouseDown)
		{
			bool flag = true;
			if (base.IsOnDropDown)
			{
				ToolStripDropDown currentParentDropDown = base.GetCurrentParentDropDown();
				base.SupportsRightClick = (currentParentDropDown.GetFirstDropDown() is ContextMenuStrip);
			}
			else
			{
				flag = !base.DropDown.Visible;
				base.SupportsRightClick = false;
			}
			if (e.Button == MouseButtons.Left || (e.Button == MouseButtons.Right && base.SupportsRightClick))
			{
				if (isMouseDown && flag)
				{
					this.openMouseId = ((base.ParentInternal == null) ? 0 : base.ParentInternal.GetMouseId());
					base.ShowDropDown(true);
					return;
				}
				if (!isMouseDown && !flag)
				{
					byte b = (base.ParentInternal == null) ? 0 : base.ParentInternal.GetMouseId();
					int num = (int)this.openMouseId;
					if ((int)b != num)
					{
						this.openMouseId = 0;
						ToolStripManager.ModalMenuFilter.CloseActiveDropDown(base.DropDown, ToolStripDropDownCloseReason.AppClicked);
						base.Select();
					}
				}
			}
		}

		// Token: 0x06004142 RID: 16706 RVA: 0x001199F2 File Offset: 0x00117BF2
		protected override void OnMouseEnter(EventArgs e)
		{
			if (base.ParentInternal != null && base.ParentInternal.MenuAutoExpand && this.Selected)
			{
				ToolStripMenuItem.MenuTimer.Cancel(this);
				ToolStripMenuItem.MenuTimer.Start(this);
			}
			base.OnMouseEnter(e);
		}

		// Token: 0x06004143 RID: 16707 RVA: 0x00119A2E File Offset: 0x00117C2E
		protected override void OnMouseLeave(EventArgs e)
		{
			ToolStripMenuItem.MenuTimer.Cancel(this);
			base.OnMouseLeave(e);
		}

		// Token: 0x06004144 RID: 16708 RVA: 0x00119A44 File Offset: 0x00117C44
		protected override void OnOwnerChanged(EventArgs e)
		{
			Keys shortcutKeys = this.ShortcutKeys;
			if (shortcutKeys != Keys.None)
			{
				if (this.lastOwner != null)
				{
					this.lastOwner.Shortcuts.Remove(shortcutKeys);
				}
				if (base.Owner != null)
				{
					if (base.Owner.Shortcuts.Contains(shortcutKeys))
					{
						base.Owner.Shortcuts[shortcutKeys] = this;
					}
					else
					{
						base.Owner.Shortcuts.Add(shortcutKeys, this);
					}
					this.lastOwner = base.Owner;
				}
			}
			base.OnOwnerChanged(e);
		}

		// Token: 0x06004145 RID: 16709 RVA: 0x00119ADC File Offset: 0x00117CDC
		protected override void OnPaint(PaintEventArgs e)
		{
			if (base.Owner != null)
			{
				ToolStripRenderer renderer = base.Renderer;
				Graphics graphics = e.Graphics;
				renderer.DrawMenuItemBackground(new ToolStripItemRenderEventArgs(graphics, this));
				Color textColor = SystemColors.MenuText;
				if (base.IsForeColorSet)
				{
					textColor = this.ForeColor;
				}
				else if (!this.IsTopLevel || ToolStripManager.VisualStylesEnabled)
				{
					if (this.Selected || this.Pressed)
					{
						textColor = SystemColors.HighlightText;
					}
					else
					{
						textColor = SystemColors.MenuText;
					}
				}
				bool flag = this.RightToLeft == RightToLeft.Yes;
				ToolStripMenuItemInternalLayout toolStripMenuItemInternalLayout = base.InternalLayout as ToolStripMenuItemInternalLayout;
				if (toolStripMenuItemInternalLayout != null && toolStripMenuItemInternalLayout.UseMenuLayout)
				{
					if (this.CheckState != CheckState.Unchecked && toolStripMenuItemInternalLayout.PaintCheck)
					{
						Rectangle imageRectangle = toolStripMenuItemInternalLayout.CheckRectangle;
						if (!toolStripMenuItemInternalLayout.ShowCheckMargin)
						{
							imageRectangle = toolStripMenuItemInternalLayout.ImageRectangle;
						}
						if (imageRectangle.Width != 0)
						{
							renderer.DrawItemCheck(new ToolStripItemImageRenderEventArgs(graphics, this, this.CheckedImage, imageRectangle));
						}
					}
					if ((this.DisplayStyle & ToolStripItemDisplayStyle.Text) == ToolStripItemDisplayStyle.Text)
					{
						renderer.DrawItemText(new ToolStripItemTextRenderEventArgs(graphics, this, this.Text, base.InternalLayout.TextRectangle, textColor, this.Font, flag ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft));
						bool flag2 = this.ShowShortcutKeys;
						if (!base.DesignMode)
						{
							flag2 = (flag2 && !this.HasDropDownItems);
						}
						if (flag2)
						{
							renderer.DrawItemText(new ToolStripItemTextRenderEventArgs(graphics, this, this.GetShortcutText(), base.InternalLayout.TextRectangle, textColor, this.Font, flag ? ContentAlignment.MiddleLeft : ContentAlignment.MiddleRight));
						}
					}
					if (this.HasDropDownItems)
					{
						ArrowDirection arrowDirection = flag ? ArrowDirection.Left : ArrowDirection.Right;
						Color color = (this.Selected || this.Pressed) ? SystemColors.HighlightText : SystemColors.MenuText;
						color = (this.Enabled ? color : SystemColors.ControlDark);
						renderer.DrawArrow(new ToolStripArrowRenderEventArgs(graphics, this, toolStripMenuItemInternalLayout.ArrowRectangle, color, arrowDirection));
					}
					if (toolStripMenuItemInternalLayout.PaintImage && (this.DisplayStyle & ToolStripItemDisplayStyle.Image) == ToolStripItemDisplayStyle.Image && this.Image != null)
					{
						renderer.DrawItemImage(new ToolStripItemImageRenderEventArgs(graphics, this, base.InternalLayout.ImageRectangle));
						return;
					}
				}
				else
				{
					if ((this.DisplayStyle & ToolStripItemDisplayStyle.Text) == ToolStripItemDisplayStyle.Text)
					{
						renderer.DrawItemText(new ToolStripItemTextRenderEventArgs(graphics, this, this.Text, base.InternalLayout.TextRectangle, textColor, this.Font, base.InternalLayout.TextFormat));
					}
					if ((this.DisplayStyle & ToolStripItemDisplayStyle.Image) == ToolStripItemDisplayStyle.Image && this.Image != null)
					{
						renderer.DrawItemImage(new ToolStripItemImageRenderEventArgs(graphics, this, base.InternalLayout.ImageRectangle));
					}
				}
			}
		}

		// Token: 0x06004146 RID: 16710 RVA: 0x00119D53 File Offset: 0x00117F53
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected internal override bool ProcessCmdKey(ref Message m, Keys keyData)
		{
			if (this.Enabled && this.ShortcutKeys == keyData && !this.HasDropDownItems)
			{
				base.FireEvent(ToolStripItemEventType.Click);
				return true;
			}
			return base.ProcessCmdKey(ref m, keyData);
		}

		// Token: 0x06004147 RID: 16711 RVA: 0x00119D7F File Offset: 0x00117F7F
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected internal override bool ProcessMnemonic(char charCode)
		{
			if (this.HasDropDownItems)
			{
				base.Select();
				base.ShowDropDown();
				if (!AccessibilityImprovements.UseLegacyToolTipDisplay)
				{
					KeyboardToolTipStateMachine.Instance.NotifyAboutLostFocus(this);
				}
				base.DropDown.SelectNextToolStripItem(null, true);
				return true;
			}
			return base.ProcessMnemonic(charCode);
		}

		// Token: 0x06004148 RID: 16712 RVA: 0x00119DC0 File Offset: 0x00117FC0
		protected internal override void SetBounds(Rectangle rect)
		{
			ToolStripMenuItemInternalLayout toolStripMenuItemInternalLayout = base.InternalLayout as ToolStripMenuItemInternalLayout;
			if (toolStripMenuItemInternalLayout != null && toolStripMenuItemInternalLayout.UseMenuLayout)
			{
				ToolStripDropDownMenu toolStripDropDownMenu = base.Owner as ToolStripDropDownMenu;
				if (toolStripDropDownMenu != null)
				{
					rect.X -= toolStripDropDownMenu.Padding.Left;
					rect.X = Math.Max(rect.X, 0);
				}
			}
			base.SetBounds(rect);
		}

		// Token: 0x06004149 RID: 16713 RVA: 0x00119E2A File Offset: 0x0011802A
		internal void SetNativeTargetWindow(IWin32Window window)
		{
			this.targetWindowHandle = Control.GetSafeHandle(window);
		}

		// Token: 0x0600414A RID: 16714 RVA: 0x00119E38 File Offset: 0x00118038
		internal void SetNativeTargetMenu(IntPtr hMenu)
		{
			this.nativeMenuHandle = hMenu;
		}

		// Token: 0x0600414B RID: 16715 RVA: 0x00119E41 File Offset: 0x00118041
		internal static string ShortcutToText(Keys shortcutKeys, string shortcutKeyDisplayString)
		{
			if (!string.IsNullOrEmpty(shortcutKeyDisplayString))
			{
				return shortcutKeyDisplayString;
			}
			if (shortcutKeys == Keys.None)
			{
				return string.Empty;
			}
			return TypeDescriptor.GetConverter(typeof(Keys)).ConvertToString(shortcutKeys);
		}

		// Token: 0x0600414C RID: 16716 RVA: 0x00119E70 File Offset: 0x00118070
		internal override bool IsBeingTabbedTo()
		{
			return base.IsBeingTabbedTo() || ToolStripManager.ModalMenuFilter.InMenuMode;
		}

		// Token: 0x040024F9 RID: 9465
		private static MenuTimer menuTimer = new MenuTimer();

		// Token: 0x040024FA RID: 9466
		private static readonly int PropShortcutKeys = PropertyStore.CreateKey();

		// Token: 0x040024FB RID: 9467
		private static readonly int PropCheckState = PropertyStore.CreateKey();

		// Token: 0x040024FC RID: 9468
		private static readonly int PropMdiForm = PropertyStore.CreateKey();

		// Token: 0x040024FD RID: 9469
		private bool checkOnClick;

		// Token: 0x040024FE RID: 9470
		private bool showShortcutKeys = true;

		// Token: 0x040024FF RID: 9471
		private ToolStrip lastOwner;

		// Token: 0x04002500 RID: 9472
		private int nativeMenuCommandID = -1;

		// Token: 0x04002501 RID: 9473
		private IntPtr targetWindowHandle = IntPtr.Zero;

		// Token: 0x04002502 RID: 9474
		private IntPtr nativeMenuHandle = IntPtr.Zero;

		// Token: 0x04002503 RID: 9475
		[ThreadStatic]
		private static Image indeterminateCheckedImage;

		// Token: 0x04002504 RID: 9476
		[ThreadStatic]
		private static Image checkedImage;

		// Token: 0x04002505 RID: 9477
		private string shortcutKeyDisplayString;

		// Token: 0x04002506 RID: 9478
		private string cachedShortcutText;

		// Token: 0x04002507 RID: 9479
		private Size cachedShortcutSize = Size.Empty;

		// Token: 0x04002508 RID: 9480
		private static readonly Padding defaultPadding = new Padding(4, 0, 4, 0);

		// Token: 0x04002509 RID: 9481
		private static readonly Padding defaultDropDownPadding = new Padding(0, 1, 0, 1);

		// Token: 0x0400250A RID: 9482
		private static readonly Size checkMarkBitmapSize = new Size(16, 16);

		// Token: 0x0400250B RID: 9483
		private Padding scaledDefaultPadding = ToolStripMenuItem.defaultPadding;

		// Token: 0x0400250C RID: 9484
		private Padding scaledDefaultDropDownPadding = ToolStripMenuItem.defaultDropDownPadding;

		// Token: 0x0400250D RID: 9485
		private Size scaledCheckMarkBitmapSize = ToolStripMenuItem.checkMarkBitmapSize;

		// Token: 0x0400250E RID: 9486
		private byte openMouseId;

		// Token: 0x0400250F RID: 9487
		private static readonly object EventCheckedChanged = new object();

		// Token: 0x04002510 RID: 9488
		private static readonly object EventCheckStateChanged = new object();

		// Token: 0x0200073E RID: 1854
		[ComVisible(true)]
		internal class ToolStripMenuItemAccessibleObject : ToolStripDropDownItemAccessibleObject
		{
			// Token: 0x06006177 RID: 24951 RVA: 0x0018F3BC File Offset: 0x0018D5BC
			public ToolStripMenuItemAccessibleObject(ToolStripMenuItem ownerItem) : base(ownerItem)
			{
				this.ownerItem = ownerItem;
			}

			// Token: 0x1700174C RID: 5964
			// (get) Token: 0x06006178 RID: 24952 RVA: 0x0018F3CC File Offset: 0x0018D5CC
			public override AccessibleStates State
			{
				get
				{
					if (this.ownerItem.Enabled)
					{
						AccessibleStates accessibleStates = base.State;
						if ((accessibleStates & AccessibleStates.Pressed) == AccessibleStates.Pressed)
						{
							accessibleStates &= ~AccessibleStates.Pressed;
						}
						if (this.ownerItem.Checked)
						{
							accessibleStates |= AccessibleStates.Checked;
						}
						return accessibleStates;
					}
					return base.State;
				}
			}

			// Token: 0x06006179 RID: 24953 RVA: 0x0018F412 File Offset: 0x0018D612
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID == 30003)
				{
					return 50011;
				}
				if (AccessibilityImprovements.Level2 && propertyID == 30006)
				{
					return this.ownerItem.GetShortcutText();
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x04004197 RID: 16791
			private ToolStripMenuItem ownerItem;
		}
	}
}
