using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x020002DA RID: 730
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ToolboxItem(false)]
	[DesignTimeVisible(false)]
	public sealed class MdiClient : Control
	{
		// Token: 0x06002C15 RID: 11285 RVA: 0x000CD868 File Offset: 0x000CBA68
		public MdiClient()
		{
			base.SetStyle(ControlStyles.Selectable, false);
			this.BackColor = SystemColors.AppWorkspace;
			this.Dock = DockStyle.Fill;
		}

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x06002C16 RID: 11286 RVA: 0x000CD89C File Offset: 0x000CBA9C
		// (set) Token: 0x06002C17 RID: 11287 RVA: 0x000120AA File Offset: 0x000102AA
		[Localizable(true)]
		public override Image BackgroundImage
		{
			get
			{
				Image backgroundImage = base.BackgroundImage;
				if (backgroundImage == null && this.ParentInternal != null)
				{
					backgroundImage = this.ParentInternal.BackgroundImage;
				}
				return backgroundImage;
			}
			set
			{
				base.BackgroundImage = value;
			}
		}

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x06002C18 RID: 11288 RVA: 0x000CD8C8 File Offset: 0x000CBAC8
		// (set) Token: 0x06002C19 RID: 11289 RVA: 0x000120BB File Offset: 0x000102BB
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override ImageLayout BackgroundImageLayout
		{
			get
			{
				Image backgroundImage = this.BackgroundImage;
				if (backgroundImage != null && this.ParentInternal != null)
				{
					ImageLayout backgroundImageLayout = base.BackgroundImageLayout;
					if (backgroundImageLayout != this.ParentInternal.BackgroundImageLayout)
					{
						return this.ParentInternal.BackgroundImageLayout;
					}
				}
				return base.BackgroundImageLayout;
			}
			set
			{
				base.BackgroundImageLayout = value;
			}
		}

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x06002C1A RID: 11290 RVA: 0x000CD910 File Offset: 0x000CBB10
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ClassName = "MDICLIENT";
				createParams.Style |= 3145728;
				createParams.ExStyle |= 512;
				createParams.Param = new NativeMethods.CLIENTCREATESTRUCT(IntPtr.Zero, 1);
				ISite site = (this.ParentInternal == null) ? null : this.ParentInternal.Site;
				if (site != null && site.DesignMode)
				{
					createParams.Style |= 134217728;
					base.SetState(4, false);
				}
				if (this.RightToLeft == RightToLeft.Yes && this.ParentInternal != null && this.ParentInternal.IsMirrored)
				{
					createParams.ExStyle |= 5242880;
					createParams.ExStyle &= -28673;
				}
				return createParams;
			}
		}

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x06002C1B RID: 11291 RVA: 0x000CD9E4 File Offset: 0x000CBBE4
		public Form[] MdiChildren
		{
			get
			{
				Form[] array = new Form[this.children.Count];
				this.children.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x06002C1C RID: 11292 RVA: 0x000CDA10 File Offset: 0x000CBC10
		protected override Control.ControlCollection CreateControlsInstance()
		{
			return new MdiClient.ControlCollection(this);
		}

		// Token: 0x06002C1D RID: 11293 RVA: 0x000CDA18 File Offset: 0x000CBC18
		public void LayoutMdi(MdiLayout value)
		{
			if (base.Handle == IntPtr.Zero)
			{
				return;
			}
			switch (value)
			{
			case MdiLayout.Cascade:
				base.SendMessage(551, 0, 0);
				return;
			case MdiLayout.TileHorizontal:
				base.SendMessage(550, 1, 0);
				return;
			case MdiLayout.TileVertical:
				base.SendMessage(550, 0, 0);
				return;
			case MdiLayout.ArrangeIcons:
				base.SendMessage(552, 0, 0);
				return;
			default:
				return;
			}
		}

		// Token: 0x06002C1E RID: 11294 RVA: 0x000CDA8C File Offset: 0x000CBC8C
		protected override void OnResize(EventArgs e)
		{
			ISite site = (this.ParentInternal == null) ? null : this.ParentInternal.Site;
			if (site != null && site.DesignMode && base.Handle != IntPtr.Zero)
			{
				this.SetWindowRgn();
			}
			base.OnResize(e);
		}

		// Token: 0x06002C1F RID: 11295 RVA: 0x000CDADC File Offset: 0x000CBCDC
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected override void ScaleCore(float dx, float dy)
		{
			base.SuspendLayout();
			try
			{
				Rectangle bounds = base.Bounds;
				int num = (int)Math.Round((double)((float)bounds.X * dx));
				int num2 = (int)Math.Round((double)((float)bounds.Y * dy));
				int width = (int)Math.Round((double)((float)(bounds.X + bounds.Width) * dx - (float)num));
				int height = (int)Math.Round((double)((float)(bounds.Y + bounds.Height) * dy - (float)num2));
				base.SetBounds(num, num2, width, height, BoundsSpecified.All);
			}
			finally
			{
				base.ResumeLayout();
			}
		}

		// Token: 0x06002C20 RID: 11296 RVA: 0x000CDB7C File Offset: 0x000CBD7C
		protected override void ScaleControl(SizeF factor, BoundsSpecified specified)
		{
			specified &= ~(BoundsSpecified.X | BoundsSpecified.Y);
			base.ScaleControl(factor, specified);
		}

		// Token: 0x06002C21 RID: 11297 RVA: 0x000CDB8C File Offset: 0x000CBD8C
		protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
		{
			ISite site = (this.ParentInternal == null) ? null : this.ParentInternal.Site;
			if (base.IsHandleCreated && (site == null || !site.DesignMode))
			{
				Rectangle bounds = base.Bounds;
				base.SetBoundsCore(x, y, width, height, specified);
				Rectangle bounds2 = base.Bounds;
				int num = bounds.Height - bounds2.Height;
				if (num != 0)
				{
					NativeMethods.WINDOWPLACEMENT windowplacement = default(NativeMethods.WINDOWPLACEMENT);
					windowplacement.length = Marshal.SizeOf(typeof(NativeMethods.WINDOWPLACEMENT));
					for (int i = 0; i < base.Controls.Count; i++)
					{
						Control control = base.Controls[i];
						if (control != null && control is Form)
						{
							Form form = (Form)control;
							if (form.CanRecreateHandle() && form.WindowState == FormWindowState.Minimized)
							{
								UnsafeNativeMethods.GetWindowPlacement(new HandleRef(form, form.Handle), ref windowplacement);
								windowplacement.ptMinPosition_y -= num;
								if (windowplacement.ptMinPosition_y == -1)
								{
									if (num < 0)
									{
										windowplacement.ptMinPosition_y = 0;
									}
									else
									{
										windowplacement.ptMinPosition_y = -2;
									}
								}
								windowplacement.flags = 1;
								UnsafeNativeMethods.SetWindowPlacement(new HandleRef(form, form.Handle), ref windowplacement);
								windowplacement.flags = 0;
							}
						}
					}
					return;
				}
			}
			else
			{
				base.SetBoundsCore(x, y, width, height, specified);
			}
		}

		// Token: 0x06002C22 RID: 11298 RVA: 0x000CDCF0 File Offset: 0x000CBEF0
		private void SetWindowRgn()
		{
			IntPtr intPtr = IntPtr.Zero;
			IntPtr intPtr2 = IntPtr.Zero;
			NativeMethods.RECT rect = default(NativeMethods.RECT);
			CreateParams createParams = this.CreateParams;
			base.AdjustWindowRectEx(ref rect, createParams.Style, false, createParams.ExStyle);
			Rectangle bounds = base.Bounds;
			intPtr = SafeNativeMethods.CreateRectRgn(0, 0, bounds.Width, bounds.Height);
			try
			{
				intPtr2 = SafeNativeMethods.CreateRectRgn(-rect.left, -rect.top, bounds.Width - rect.right, bounds.Height - rect.bottom);
				try
				{
					if (intPtr == IntPtr.Zero || intPtr2 == IntPtr.Zero)
					{
						throw new InvalidOperationException(SR.GetString("ErrorSettingWindowRegion"));
					}
					if (SafeNativeMethods.CombineRgn(new HandleRef(null, intPtr), new HandleRef(null, intPtr), new HandleRef(null, intPtr2), 4) == 0)
					{
						throw new InvalidOperationException(SR.GetString("ErrorSettingWindowRegion"));
					}
					if (UnsafeNativeMethods.SetWindowRgn(new HandleRef(this, base.Handle), new HandleRef(null, intPtr), true) == 0)
					{
						throw new InvalidOperationException(SR.GetString("ErrorSettingWindowRegion"));
					}
					intPtr = IntPtr.Zero;
				}
				finally
				{
					if (intPtr2 != IntPtr.Zero)
					{
						SafeNativeMethods.DeleteObject(new HandleRef(null, intPtr2));
					}
				}
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					SafeNativeMethods.DeleteObject(new HandleRef(null, intPtr));
				}
			}
		}

		// Token: 0x06002C23 RID: 11299 RVA: 0x000CDE58 File Offset: 0x000CC058
		internal override bool ShouldSerializeBackColor()
		{
			return this.BackColor != SystemColors.AppWorkspace;
		}

		// Token: 0x06002C24 RID: 11300 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		private bool ShouldSerializeLocation()
		{
			return false;
		}

		// Token: 0x06002C25 RID: 11301 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		internal override bool ShouldSerializeSize()
		{
			return false;
		}

		// Token: 0x06002C26 RID: 11302 RVA: 0x000CDE6C File Offset: 0x000CC06C
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg != 1)
			{
				if (msg == 7)
				{
					base.InvokeGotFocus(this.ParentInternal, EventArgs.Empty);
					Form form = null;
					if (this.ParentInternal is Form)
					{
						form = ((Form)this.ParentInternal).ActiveMdiChildInternal;
					}
					if (form == null && this.MdiChildren.Length != 0 && this.MdiChildren[0].IsMdiChildFocusable)
					{
						form = this.MdiChildren[0];
					}
					if (form != null && form.Visible)
					{
						form.Active = true;
					}
					base.WmImeSetFocus();
					this.DefWndProc(ref m);
					base.InvokeGotFocus(this, EventArgs.Empty);
					return;
				}
				if (msg == 8)
				{
					base.InvokeLostFocus(this.ParentInternal, EventArgs.Empty);
				}
			}
			else if (this.ParentInternal != null && this.ParentInternal.Site != null && this.ParentInternal.Site.DesignMode && base.Handle != IntPtr.Zero)
			{
				this.SetWindowRgn();
			}
			base.WndProc(ref m);
		}

		// Token: 0x06002C27 RID: 11303 RVA: 0x000CDF7D File Offset: 0x000CC17D
		internal override void OnInvokedSetScrollPosition(object sender, EventArgs e)
		{
			Application.Idle += this.OnIdle;
		}

		// Token: 0x06002C28 RID: 11304 RVA: 0x000CDF90 File Offset: 0x000CC190
		private void OnIdle(object sender, EventArgs e)
		{
			Application.Idle -= this.OnIdle;
			base.OnInvokedSetScrollPosition(sender, e);
		}

		// Token: 0x040012DA RID: 4826
		private ArrayList children = new ArrayList();

		// Token: 0x02000615 RID: 1557
		[ComVisible(false)]
		public new class ControlCollection : Control.ControlCollection
		{
			// Token: 0x06005DE6 RID: 24038 RVA: 0x00186127 File Offset: 0x00184327
			public ControlCollection(MdiClient owner) : base(owner)
			{
				this.owner = owner;
			}

			// Token: 0x06005DE7 RID: 24039 RVA: 0x00186138 File Offset: 0x00184338
			public override void Add(Control value)
			{
				if (value == null)
				{
					return;
				}
				if (!(value is Form) || !((Form)value).IsMdiChild)
				{
					throw new ArgumentException(SR.GetString("MDIChildAddToNonMDIParent"), "value");
				}
				if (this.owner.CreateThreadId != value.CreateThreadId)
				{
					throw new ArgumentException(SR.GetString("AddDifferentThreads"), "value");
				}
				this.owner.children.Add((Form)value);
				base.Add(value);
			}

			// Token: 0x06005DE8 RID: 24040 RVA: 0x001861B9 File Offset: 0x001843B9
			public override void Remove(Control value)
			{
				this.owner.children.Remove(value);
				base.Remove(value);
			}

			// Token: 0x04003A16 RID: 14870
			private MdiClient owner;
		}
	}
}
