using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x02000157 RID: 343
	[DefaultEvent("Popup")]
	public class ContextMenu : Menu
	{
		// Token: 0x06000BF1 RID: 3057 RVA: 0x00026879 File Offset: 0x00024A79
		public ContextMenu() : base(null)
		{
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x00026889 File Offset: 0x00024A89
		public ContextMenu(MenuItem[] menuItems) : base(menuItems)
		{
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000BF3 RID: 3059 RVA: 0x00026899 File Offset: 0x00024A99
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ContextMenuSourceControlDescr")]
		public Control SourceControl
		{
			[UIPermission(SecurityAction.Demand, Window = UIPermissionWindow.AllWindows)]
			get
			{
				return this.sourceControl;
			}
		}

		// Token: 0x14000067 RID: 103
		// (add) Token: 0x06000BF4 RID: 3060 RVA: 0x000268A1 File Offset: 0x00024AA1
		// (remove) Token: 0x06000BF5 RID: 3061 RVA: 0x000268BA File Offset: 0x00024ABA
		[SRDescription("MenuItemOnInitDescr")]
		public event EventHandler Popup
		{
			add
			{
				this.onPopup = (EventHandler)Delegate.Combine(this.onPopup, value);
			}
			remove
			{
				this.onPopup = (EventHandler)Delegate.Remove(this.onPopup, value);
			}
		}

		// Token: 0x14000068 RID: 104
		// (add) Token: 0x06000BF6 RID: 3062 RVA: 0x000268D3 File Offset: 0x00024AD3
		// (remove) Token: 0x06000BF7 RID: 3063 RVA: 0x000268EC File Offset: 0x00024AEC
		[SRDescription("ContextMenuCollapseDescr")]
		public event EventHandler Collapse
		{
			add
			{
				this.onCollapse = (EventHandler)Delegate.Combine(this.onCollapse, value);
			}
			remove
			{
				this.onCollapse = (EventHandler)Delegate.Remove(this.onCollapse, value);
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000BF8 RID: 3064 RVA: 0x00026905 File Offset: 0x00024B05
		// (set) Token: 0x06000BF9 RID: 3065 RVA: 0x0002692C File Offset: 0x00024B2C
		[Localizable(true)]
		[DefaultValue(RightToLeft.No)]
		[SRDescription("MenuRightToLeftDescr")]
		public virtual RightToLeft RightToLeft
		{
			get
			{
				if (RightToLeft.Inherit != this.rightToLeft)
				{
					return this.rightToLeft;
				}
				if (this.sourceControl != null)
				{
					return this.sourceControl.RightToLeft;
				}
				return RightToLeft.No;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new InvalidEnumArgumentException("RightToLeft", (int)value, typeof(RightToLeft));
				}
				if (this.RightToLeft != value)
				{
					this.rightToLeft = value;
					base.UpdateRtl(value == RightToLeft.Yes);
				}
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000BFA RID: 3066 RVA: 0x00026979 File Offset: 0x00024B79
		internal override bool RenderIsRightToLeft
		{
			get
			{
				return this.rightToLeft == RightToLeft.Yes;
			}
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x00026984 File Offset: 0x00024B84
		protected internal virtual void OnPopup(EventArgs e)
		{
			if (this.onPopup != null)
			{
				this.onPopup(this, e);
			}
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x0002699B File Offset: 0x00024B9B
		protected internal virtual void OnCollapse(EventArgs e)
		{
			if (this.onCollapse != null)
			{
				this.onCollapse(this, e);
			}
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x000269B2 File Offset: 0x00024BB2
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected internal virtual bool ProcessCmdKey(ref Message msg, Keys keyData, Control control)
		{
			this.sourceControl = control;
			return this.ProcessCmdKey(ref msg, keyData);
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x000269C3 File Offset: 0x00024BC3
		private void ResetRightToLeft()
		{
			this.RightToLeft = RightToLeft.No;
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x000269CC File Offset: 0x00024BCC
		internal virtual bool ShouldSerializeRightToLeft()
		{
			return RightToLeft.Inherit != this.rightToLeft;
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x000269DA File Offset: 0x00024BDA
		public void Show(Control control, Point pos)
		{
			this.Show(control, pos, 66);
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x000269E6 File Offset: 0x00024BE6
		public void Show(Control control, Point pos, LeftRightAlignment alignment)
		{
			if (alignment == LeftRightAlignment.Left)
			{
				this.Show(control, pos, 74);
				return;
			}
			this.Show(control, pos, 66);
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x00026A00 File Offset: 0x00024C00
		private void Show(Control control, Point pos, int flags)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			if (!control.IsHandleCreated || !control.Visible)
			{
				throw new ArgumentException(SR.GetString("ContextMenuInvalidParent"), "control");
			}
			this.sourceControl = control;
			this.OnPopup(EventArgs.Empty);
			pos = control.PointToScreen(pos);
			SafeNativeMethods.TrackPopupMenuEx(new HandleRef(this, base.Handle), flags, pos.X, pos.Y, new HandleRef(control, control.Handle), null);
		}

		// Token: 0x04000765 RID: 1893
		private EventHandler onPopup;

		// Token: 0x04000766 RID: 1894
		private EventHandler onCollapse;

		// Token: 0x04000767 RID: 1895
		internal Control sourceControl;

		// Token: 0x04000768 RID: 1896
		private RightToLeft rightToLeft = RightToLeft.Inherit;
	}
}
