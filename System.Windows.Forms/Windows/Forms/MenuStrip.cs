using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x020002E6 RID: 742
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[SRDescription("DescriptionMenuStrip")]
	public class MenuStrip : ToolStrip
	{
		// Token: 0x06002CCD RID: 11469 RVA: 0x000D0BFF File Offset: 0x000CEDFF
		public MenuStrip()
		{
			this.CanOverflow = false;
			this.GripStyle = ToolStripGripStyle.Hidden;
			this.Stretch = true;
		}

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x06002CCE RID: 11470 RVA: 0x000D0C1C File Offset: 0x000CEE1C
		// (set) Token: 0x06002CCF RID: 11471 RVA: 0x000D0C24 File Offset: 0x000CEE24
		internal override bool KeyboardActive
		{
			get
			{
				return base.KeyboardActive;
			}
			set
			{
				if (base.KeyboardActive != value)
				{
					base.KeyboardActive = value;
					if (value)
					{
						this.OnMenuActivate(EventArgs.Empty);
						return;
					}
					this.OnMenuDeactivate(EventArgs.Empty);
				}
			}
		}

		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x06002CD0 RID: 11472 RVA: 0x000D0C50 File Offset: 0x000CEE50
		// (set) Token: 0x06002CD1 RID: 11473 RVA: 0x000D0C58 File Offset: 0x000CEE58
		[DefaultValue(false)]
		[SRDescription("ToolStripCanOverflowDescr")]
		[SRCategory("CatLayout")]
		[Browsable(false)]
		public new bool CanOverflow
		{
			get
			{
				return base.CanOverflow;
			}
			set
			{
				base.CanOverflow = value;
			}
		}

		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x06002CD2 RID: 11474 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		protected override bool DefaultShowItemToolTips
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x06002CD3 RID: 11475 RVA: 0x000D0C61 File Offset: 0x000CEE61
		protected override Padding DefaultGripMargin
		{
			get
			{
				if (!DpiHelper.EnableToolStripPerMonitorV2HighDpiImprovements)
				{
					return new Padding(2, 2, 0, 2);
				}
				return DpiHelper.LogicalToDeviceUnits(new Padding(2, 2, 0, 2), base.DeviceDpi);
			}
		}

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x06002CD4 RID: 11476 RVA: 0x000D0C88 File Offset: 0x000CEE88
		protected override Size DefaultSize
		{
			get
			{
				if (!DpiHelper.EnableToolStripPerMonitorV2HighDpiImprovements)
				{
					return new Size(200, 24);
				}
				return DpiHelper.LogicalToDeviceUnits(new Size(200, 24), base.DeviceDpi);
			}
		}

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x06002CD5 RID: 11477 RVA: 0x000D0CB8 File Offset: 0x000CEEB8
		protected override Padding DefaultPadding
		{
			get
			{
				if (this.GripStyle == ToolStripGripStyle.Visible)
				{
					if (!DpiHelper.EnableToolStripPerMonitorV2HighDpiImprovements)
					{
						return new Padding(3, 2, 0, 2);
					}
					return DpiHelper.LogicalToDeviceUnits(new Padding(3, 2, 0, 2), base.DeviceDpi);
				}
				else
				{
					if (!DpiHelper.EnableToolStripPerMonitorV2HighDpiImprovements)
					{
						return new Padding(6, 2, 0, 2);
					}
					return DpiHelper.LogicalToDeviceUnits(new Padding(6, 2, 0, 2), base.DeviceDpi);
				}
			}
		}

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x06002CD6 RID: 11478 RVA: 0x000D0D19 File Offset: 0x000CEF19
		// (set) Token: 0x06002CD7 RID: 11479 RVA: 0x000D0D21 File Offset: 0x000CEF21
		[DefaultValue(ToolStripGripStyle.Hidden)]
		public new ToolStripGripStyle GripStyle
		{
			get
			{
				return base.GripStyle;
			}
			set
			{
				base.GripStyle = value;
			}
		}

		// Token: 0x14000213 RID: 531
		// (add) Token: 0x06002CD8 RID: 11480 RVA: 0x000D0D2A File Offset: 0x000CEF2A
		// (remove) Token: 0x06002CD9 RID: 11481 RVA: 0x000D0D3D File Offset: 0x000CEF3D
		[SRCategory("CatBehavior")]
		[SRDescription("MenuStripMenuActivateDescr")]
		public event EventHandler MenuActivate
		{
			add
			{
				base.Events.AddHandler(MenuStrip.EventMenuActivate, value);
			}
			remove
			{
				base.Events.RemoveHandler(MenuStrip.EventMenuActivate, value);
			}
		}

		// Token: 0x14000214 RID: 532
		// (add) Token: 0x06002CDA RID: 11482 RVA: 0x000D0D50 File Offset: 0x000CEF50
		// (remove) Token: 0x06002CDB RID: 11483 RVA: 0x000D0D63 File Offset: 0x000CEF63
		[SRCategory("CatBehavior")]
		[SRDescription("MenuStripMenuDeactivateDescr")]
		public event EventHandler MenuDeactivate
		{
			add
			{
				base.Events.AddHandler(MenuStrip.EventMenuDeactivate, value);
			}
			remove
			{
				base.Events.RemoveHandler(MenuStrip.EventMenuDeactivate, value);
			}
		}

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x06002CDC RID: 11484 RVA: 0x000D0D76 File Offset: 0x000CEF76
		// (set) Token: 0x06002CDD RID: 11485 RVA: 0x000D0D7E File Offset: 0x000CEF7E
		[DefaultValue(false)]
		[SRDescription("ToolStripShowItemToolTipsDescr")]
		[SRCategory("CatBehavior")]
		public new bool ShowItemToolTips
		{
			get
			{
				return base.ShowItemToolTips;
			}
			set
			{
				base.ShowItemToolTips = value;
			}
		}

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x06002CDE RID: 11486 RVA: 0x000D0D87 File Offset: 0x000CEF87
		// (set) Token: 0x06002CDF RID: 11487 RVA: 0x000D0D8F File Offset: 0x000CEF8F
		[DefaultValue(true)]
		[SRCategory("CatLayout")]
		[SRDescription("ToolStripStretchDescr")]
		public new bool Stretch
		{
			get
			{
				return base.Stretch;
			}
			set
			{
				base.Stretch = value;
			}
		}

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x06002CE0 RID: 11488 RVA: 0x000D0D98 File Offset: 0x000CEF98
		// (set) Token: 0x06002CE1 RID: 11489 RVA: 0x000D0DA0 File Offset: 0x000CEFA0
		[DefaultValue(null)]
		[MergableProperty(false)]
		[SRDescription("MenuStripMdiWindowListItem")]
		[SRCategory("CatBehavior")]
		[TypeConverter(typeof(MdiWindowListItemConverter))]
		public ToolStripMenuItem MdiWindowListItem
		{
			get
			{
				return this.mdiWindowListItem;
			}
			set
			{
				this.mdiWindowListItem = value;
			}
		}

		// Token: 0x06002CE2 RID: 11490 RVA: 0x000D0DA9 File Offset: 0x000CEFA9
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new MenuStrip.MenuStripAccessibleObject(this);
		}

		// Token: 0x06002CE3 RID: 11491 RVA: 0x000D0DB1 File Offset: 0x000CEFB1
		protected internal override ToolStripItem CreateDefaultItem(string text, Image image, EventHandler onClick)
		{
			if (text == "-")
			{
				return new ToolStripSeparator();
			}
			return new ToolStripMenuItem(text, image, onClick);
		}

		// Token: 0x06002CE4 RID: 11492 RVA: 0x000D0DD0 File Offset: 0x000CEFD0
		internal override ToolStripItem GetNextItem(ToolStripItem start, ArrowDirection direction, bool rtlAware)
		{
			ToolStripItem nextItem = base.GetNextItem(start, direction, rtlAware);
			if (nextItem is MdiControlStrip.SystemMenuItem && AccessibilityImprovements.Level2)
			{
				nextItem = base.GetNextItem(nextItem, direction, rtlAware);
			}
			return nextItem;
		}

		// Token: 0x06002CE5 RID: 11493 RVA: 0x000D0E04 File Offset: 0x000CF004
		protected virtual void OnMenuActivate(EventArgs e)
		{
			if (base.IsHandleCreated)
			{
				base.AccessibilityNotifyClients(AccessibleEvents.SystemMenuStart, -1);
			}
			EventHandler eventHandler = (EventHandler)base.Events[MenuStrip.EventMenuActivate];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06002CE6 RID: 11494 RVA: 0x000D0E44 File Offset: 0x000CF044
		protected virtual void OnMenuDeactivate(EventArgs e)
		{
			if (base.IsHandleCreated)
			{
				base.AccessibilityNotifyClients(AccessibleEvents.SystemMenuEnd, -1);
			}
			EventHandler eventHandler = (EventHandler)base.Events[MenuStrip.EventMenuDeactivate];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06002CE7 RID: 11495 RVA: 0x000D0E84 File Offset: 0x000CF084
		internal bool OnMenuKey()
		{
			if (!this.Focused && !base.ContainsFocus)
			{
				ToolStripManager.ModalMenuFilter.SetActiveToolStrip(this, true);
				if (this.DisplayedItems.Count > 0)
				{
					if (this.DisplayedItems[0] is MdiControlStrip.SystemMenuItem)
					{
						base.SelectNextToolStripItem(this.DisplayedItems[0], true);
					}
					else
					{
						base.SelectNextToolStripItem(null, this.RightToLeft == RightToLeft.No);
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06002CE8 RID: 11496 RVA: 0x000D0EF4 File Offset: 0x000CF0F4
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override bool ProcessCmdKey(ref Message m, Keys keyData)
		{
			if (ToolStripManager.ModalMenuFilter.InMenuMode && keyData == Keys.Space && (this.Focused || !base.ContainsFocus))
			{
				base.NotifySelectionChange(null);
				ToolStripManager.ModalMenuFilter.ExitMenuMode();
				UnsafeNativeMethods.PostMessage(WindowsFormsUtils.GetRootHWnd(this), 274, 61696, 32);
				return true;
			}
			return base.ProcessCmdKey(ref m, keyData);
		}

		// Token: 0x06002CE9 RID: 11497 RVA: 0x000D0F4C File Offset: 0x000CF14C
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 33 && base.ActiveDropDowns.Count == 0)
			{
				Point point = base.PointToClient(WindowsFormsUtils.LastCursorPoint);
				ToolStripItem itemAt = base.GetItemAt(point);
				if (itemAt != null && !(itemAt is ToolStripControlHost))
				{
					this.KeyboardActive = true;
				}
			}
			base.WndProc(ref m);
		}

		// Token: 0x04001322 RID: 4898
		private ToolStripMenuItem mdiWindowListItem;

		// Token: 0x04001323 RID: 4899
		private static readonly object EventMenuActivate = new object();

		// Token: 0x04001324 RID: 4900
		private static readonly object EventMenuDeactivate = new object();

		// Token: 0x02000620 RID: 1568
		[ComVisible(true)]
		internal class MenuStripAccessibleObject : ToolStrip.ToolStripAccessibleObject
		{
			// Token: 0x06005E35 RID: 24117 RVA: 0x00186FAC File Offset: 0x001851AC
			public MenuStripAccessibleObject(MenuStrip owner) : base(owner)
			{
			}

			// Token: 0x1700169D RID: 5789
			// (get) Token: 0x06005E36 RID: 24118 RVA: 0x00186FB8 File Offset: 0x001851B8
			public override AccessibleRole Role
			{
				get
				{
					AccessibleRole accessibleRole = base.Owner.AccessibleRole;
					if (accessibleRole != AccessibleRole.Default)
					{
						return accessibleRole;
					}
					return AccessibleRole.MenuBar;
				}
			}

			// Token: 0x06005E37 RID: 24119 RVA: 0x00186FD8 File Offset: 0x001851D8
			internal override object GetPropertyValue(int propertyID)
			{
				if (AccessibilityImprovements.Level3 && propertyID == 30003)
				{
					return 50010;
				}
				return base.GetPropertyValue(propertyID);
			}
		}
	}
}
