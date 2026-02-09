using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Windows.Forms
{
	// Token: 0x020002DB RID: 731
	internal class MdiControlStrip : MenuStrip
	{
		// Token: 0x06002C29 RID: 11305 RVA: 0x000CDFAC File Offset: 0x000CC1AC
		public MdiControlStrip(IWin32Window target)
		{
			IntPtr systemMenu = UnsafeNativeMethods.GetSystemMenu(new HandleRef(this, Control.GetSafeHandle(target)), false);
			this.target = target;
			this.minimize = new MdiControlStrip.ControlBoxMenuItem(systemMenu, 61472, target);
			this.close = new MdiControlStrip.ControlBoxMenuItem(systemMenu, 61536, target);
			this.restore = new MdiControlStrip.ControlBoxMenuItem(systemMenu, 61728, target);
			this.system = new MdiControlStrip.SystemMenuItem();
			Control control = target as Control;
			if (control != null)
			{
				control.HandleCreated += this.OnTargetWindowHandleRecreated;
				control.Disposed += this.OnTargetWindowDisposed;
			}
			this.Items.AddRange(new ToolStripItem[]
			{
				this.minimize,
				this.restore,
				this.close,
				this.system
			});
			base.SuspendLayout();
			foreach (object obj in this.Items)
			{
				ToolStripItem toolStripItem = (ToolStripItem)obj;
				toolStripItem.DisplayStyle = ToolStripItemDisplayStyle.Image;
				toolStripItem.MergeIndex = 0;
				toolStripItem.MergeAction = MergeAction.Insert;
				toolStripItem.Overflow = ToolStripItemOverflow.Never;
				toolStripItem.Alignment = ToolStripItemAlignment.Right;
				toolStripItem.Padding = Padding.Empty;
				toolStripItem.ImageScaling = ToolStripItemImageScaling.SizeToFit;
			}
			this.system.Image = this.GetTargetWindowIcon();
			this.system.Alignment = ToolStripItemAlignment.Left;
			this.system.DropDownOpening += this.OnSystemMenuDropDownOpening;
			this.system.ImageScaling = ToolStripItemImageScaling.None;
			this.system.DoubleClickEnabled = true;
			this.system.DoubleClick += this.OnSystemMenuDoubleClick;
			this.system.Padding = Padding.Empty;
			this.system.ShortcutKeys = (Keys.LButton | Keys.MButton | Keys.Back | Keys.ShiftKey | Keys.Space | Keys.F17 | Keys.Alt);
			base.ResumeLayout(false);
		}

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x06002C2A RID: 11306 RVA: 0x000CE18C File Offset: 0x000CC38C
		public ToolStripMenuItem Close
		{
			get
			{
				return this.close;
			}
		}

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x06002C2B RID: 11307 RVA: 0x000CE194 File Offset: 0x000CC394
		// (set) Token: 0x06002C2C RID: 11308 RVA: 0x000CE19C File Offset: 0x000CC39C
		internal MenuStrip MergedMenu
		{
			get
			{
				return this.mergedMenu;
			}
			set
			{
				this.mergedMenu = value;
			}
		}

		// Token: 0x06002C2D RID: 11309 RVA: 0x000CE1A8 File Offset: 0x000CC3A8
		private Image GetTargetWindowIcon()
		{
			Image result = null;
			IntPtr intPtr = UnsafeNativeMethods.SendMessage(new HandleRef(this, Control.GetSafeHandle(this.target)), 127, 0, 0);
			IntSecurity.ObjectFromWin32Handle.Assert();
			try
			{
				Icon original = (intPtr != IntPtr.Zero) ? Icon.FromHandle(intPtr) : Form.DefaultIcon;
				Icon icon = new Icon(original, SystemInformation.SmallIconSize);
				result = icon.ToBitmap();
				icon.Dispose();
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return result;
		}

		// Token: 0x06002C2E RID: 11310 RVA: 0x000CE22C File Offset: 0x000CC42C
		protected internal override void OnItemAdded(ToolStripItemEventArgs e)
		{
			base.OnItemAdded(e);
		}

		// Token: 0x06002C2F RID: 11311 RVA: 0x000CE235 File Offset: 0x000CC435
		private void OnTargetWindowDisposed(object sender, EventArgs e)
		{
			this.UnhookTarget();
			this.target = null;
		}

		// Token: 0x06002C30 RID: 11312 RVA: 0x000CE244 File Offset: 0x000CC444
		private void OnTargetWindowHandleRecreated(object sender, EventArgs e)
		{
			this.system.SetNativeTargetWindow(this.target);
			this.minimize.SetNativeTargetWindow(this.target);
			this.close.SetNativeTargetWindow(this.target);
			this.restore.SetNativeTargetWindow(this.target);
			IntPtr systemMenu = UnsafeNativeMethods.GetSystemMenu(new HandleRef(this, Control.GetSafeHandle(this.target)), false);
			this.system.SetNativeTargetMenu(systemMenu);
			this.minimize.SetNativeTargetMenu(systemMenu);
			this.close.SetNativeTargetMenu(systemMenu);
			this.restore.SetNativeTargetMenu(systemMenu);
			if (this.system.HasDropDownItems)
			{
				this.system.DropDown.Items.Clear();
				this.system.DropDown.Dispose();
			}
			this.system.Image = this.GetTargetWindowIcon();
		}

		// Token: 0x06002C31 RID: 11313 RVA: 0x000CE320 File Offset: 0x000CC520
		private void OnSystemMenuDropDownOpening(object sender, EventArgs e)
		{
			if (!this.system.HasDropDownItems && this.target != null)
			{
				this.system.DropDown = ToolStripDropDownMenu.FromHMenu(UnsafeNativeMethods.GetSystemMenu(new HandleRef(this, Control.GetSafeHandle(this.target)), false), this.target);
				return;
			}
			if (this.MergedMenu == null)
			{
				this.system.DropDown.Dispose();
			}
		}

		// Token: 0x06002C32 RID: 11314 RVA: 0x000CE388 File Offset: 0x000CC588
		private void OnSystemMenuDoubleClick(object sender, EventArgs e)
		{
			this.Close.PerformClick();
		}

		// Token: 0x06002C33 RID: 11315 RVA: 0x000CE395 File Offset: 0x000CC595
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.UnhookTarget();
				this.target = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x06002C34 RID: 11316 RVA: 0x000CE3B0 File Offset: 0x000CC5B0
		private void UnhookTarget()
		{
			if (this.target != null)
			{
				Control control = this.target as Control;
				if (control != null)
				{
					control.HandleCreated -= this.OnTargetWindowHandleRecreated;
					control.Disposed -= this.OnTargetWindowDisposed;
				}
				this.target = null;
			}
		}

		// Token: 0x040012DB RID: 4827
		private ToolStripMenuItem system;

		// Token: 0x040012DC RID: 4828
		private ToolStripMenuItem close;

		// Token: 0x040012DD RID: 4829
		private ToolStripMenuItem minimize;

		// Token: 0x040012DE RID: 4830
		private ToolStripMenuItem restore;

		// Token: 0x040012DF RID: 4831
		private MenuStrip mergedMenu;

		// Token: 0x040012E0 RID: 4832
		private IWin32Window target;

		// Token: 0x02000616 RID: 1558
		internal class ControlBoxMenuItem : ToolStripMenuItem
		{
			// Token: 0x06005DE9 RID: 24041 RVA: 0x001861D3 File Offset: 0x001843D3
			internal ControlBoxMenuItem(IntPtr hMenu, int nativeMenuCommandId, IWin32Window targetWindow) : base(hMenu, nativeMenuCommandId, targetWindow)
			{
			}

			// Token: 0x1700168C RID: 5772
			// (get) Token: 0x06005DEA RID: 24042 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			internal override bool CanKeyboardSelect
			{
				get
				{
					return false;
				}
			}
		}

		// Token: 0x02000617 RID: 1559
		internal class SystemMenuItem : ToolStripMenuItem
		{
			// Token: 0x06005DEB RID: 24043 RVA: 0x001861DE File Offset: 0x001843DE
			public SystemMenuItem()
			{
				if (AccessibilityImprovements.Level1)
				{
					base.AccessibleName = SR.GetString("MDIChildSystemMenuItemAccessibleName");
				}
			}

			// Token: 0x06005DEC RID: 24044 RVA: 0x001861FD File Offset: 0x001843FD
			protected internal override bool ProcessCmdKey(ref Message m, Keys keyData)
			{
				if (base.Visible && base.ShortcutKeys == keyData)
				{
					base.ShowDropDown();
					base.DropDown.SelectNextToolStripItem(null, true);
					return true;
				}
				return base.ProcessCmdKey(ref m, keyData);
			}

			// Token: 0x06005DED RID: 24045 RVA: 0x0018622E File Offset: 0x0018442E
			protected override void OnOwnerChanged(EventArgs e)
			{
				if (this.HasDropDownItems && base.DropDown.Visible)
				{
					base.HideDropDown();
				}
				base.OnOwnerChanged(e);
			}
		}
	}
}
