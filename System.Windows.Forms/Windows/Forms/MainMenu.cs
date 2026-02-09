using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x020002D5 RID: 725
	[ToolboxItemFilter("System.Windows.Forms.MainMenu")]
	public class MainMenu : Menu
	{
		// Token: 0x06002B6B RID: 11115 RVA: 0x000CB202 File Offset: 0x000C9402
		public MainMenu() : base(null)
		{
		}

		// Token: 0x06002B6C RID: 11116 RVA: 0x000CB212 File Offset: 0x000C9412
		public MainMenu(IContainer container) : this()
		{
			if (container == null)
			{
				throw new ArgumentNullException("container");
			}
			container.Add(this);
		}

		// Token: 0x06002B6D RID: 11117 RVA: 0x000CB22F File Offset: 0x000C942F
		public MainMenu(MenuItem[] items) : base(items)
		{
		}

		// Token: 0x14000206 RID: 518
		// (add) Token: 0x06002B6E RID: 11118 RVA: 0x000CB23F File Offset: 0x000C943F
		// (remove) Token: 0x06002B6F RID: 11119 RVA: 0x000CB258 File Offset: 0x000C9458
		[SRDescription("MainMenuCollapseDescr")]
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

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x06002B70 RID: 11120 RVA: 0x000CB271 File Offset: 0x000C9471
		// (set) Token: 0x06002B71 RID: 11121 RVA: 0x000CB298 File Offset: 0x000C9498
		[Localizable(true)]
		[AmbientValue(RightToLeft.Inherit)]
		[SRDescription("MenuRightToLeftDescr")]
		public virtual RightToLeft RightToLeft
		{
			get
			{
				if (RightToLeft.Inherit != this.rightToLeft)
				{
					return this.rightToLeft;
				}
				if (this.form != null)
				{
					return this.form.RightToLeft;
				}
				return RightToLeft.Inherit;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new InvalidEnumArgumentException("RightToLeft", (int)value, typeof(RightToLeft));
				}
				if (this.rightToLeft != value)
				{
					this.rightToLeft = value;
					base.UpdateRtl(value == RightToLeft.Yes);
				}
			}
		}

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06002B72 RID: 11122 RVA: 0x000CB2E5 File Offset: 0x000C94E5
		internal override bool RenderIsRightToLeft
		{
			get
			{
				return this.RightToLeft == RightToLeft.Yes && (this.form == null || !this.form.IsMirrored);
			}
		}

		// Token: 0x06002B73 RID: 11123 RVA: 0x000CB30C File Offset: 0x000C950C
		public virtual MainMenu CloneMenu()
		{
			MainMenu mainMenu = new MainMenu();
			mainMenu.CloneMenu(this);
			return mainMenu;
		}

		// Token: 0x06002B74 RID: 11124 RVA: 0x000CB327 File Offset: 0x000C9527
		protected override IntPtr CreateMenuHandle()
		{
			return UnsafeNativeMethods.CreateMenu();
		}

		// Token: 0x06002B75 RID: 11125 RVA: 0x000CB32E File Offset: 0x000C952E
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.form != null && (this.ownerForm == null || this.form == this.ownerForm))
			{
				this.form.Menu = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x06002B76 RID: 11126 RVA: 0x000CB364 File Offset: 0x000C9564
		[UIPermission(SecurityAction.Demand, Window = UIPermissionWindow.AllWindows)]
		public Form GetForm()
		{
			return this.form;
		}

		// Token: 0x06002B77 RID: 11127 RVA: 0x000CB364 File Offset: 0x000C9564
		internal Form GetFormUnsafe()
		{
			return this.form;
		}

		// Token: 0x06002B78 RID: 11128 RVA: 0x000CB36C File Offset: 0x000C956C
		internal override void ItemsChanged(int change)
		{
			base.ItemsChanged(change);
			if (this.form != null)
			{
				this.form.MenuChanged(change, this);
			}
		}

		// Token: 0x06002B79 RID: 11129 RVA: 0x000CB38A File Offset: 0x000C958A
		internal virtual void ItemsChanged(int change, Menu menu)
		{
			if (this.form != null)
			{
				this.form.MenuChanged(change, menu);
			}
		}

		// Token: 0x06002B7A RID: 11130 RVA: 0x000CB3A1 File Offset: 0x000C95A1
		protected internal virtual void OnCollapse(EventArgs e)
		{
			if (this.onCollapse != null)
			{
				this.onCollapse(this, e);
			}
		}

		// Token: 0x06002B7B RID: 11131 RVA: 0x000CB3B8 File Offset: 0x000C95B8
		internal virtual bool ShouldSerializeRightToLeft()
		{
			return RightToLeft.Inherit != this.RightToLeft;
		}

		// Token: 0x06002B7C RID: 11132 RVA: 0x000CB3C6 File Offset: 0x000C95C6
		public override string ToString()
		{
			return base.ToString();
		}

		// Token: 0x040012AE RID: 4782
		internal Form form;

		// Token: 0x040012AF RID: 4783
		internal Form ownerForm;

		// Token: 0x040012B0 RID: 4784
		private RightToLeft rightToLeft = RightToLeft.Inherit;

		// Token: 0x040012B1 RID: 4785
		private EventHandler onCollapse;
	}
}
