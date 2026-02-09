using System;
using System.ComponentModel.Design;
using System.Drawing;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000334 RID: 820
	internal class StandardCommandToolStripMenuItem : ToolStripMenuItem
	{
		// Token: 0x0600206C RID: 8300 RVA: 0x000C4648 File Offset: 0x000C2848
		public StandardCommandToolStripMenuItem(CommandID menuID, string text, string imageName, IServiceProvider serviceProvider)
		{
			this.menuID = menuID;
			this.serviceProvider = serviceProvider;
			try
			{
				this.menuCommand = this.MenuService.FindCommand(menuID);
			}
			catch
			{
				this.Enabled = false;
			}
			this.Text = text;
			this.name = imageName;
			this.RefreshItem();
		}

		// Token: 0x0600206D RID: 8301 RVA: 0x000C46AC File Offset: 0x000C28AC
		public void RefreshItem()
		{
			if (this.menuCommand != null)
			{
				base.Visible = this.menuCommand.Visible;
				this.Enabled = this.menuCommand.Enabled;
				base.Checked = this.menuCommand.Checked;
			}
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x0600206E RID: 8302 RVA: 0x000C46E9 File Offset: 0x000C28E9
		public IMenuCommandService MenuService
		{
			get
			{
				if (this.menuCommandService == null)
				{
					this.menuCommandService = (IMenuCommandService)this.serviceProvider.GetService(typeof(IMenuCommandService));
				}
				return this.menuCommandService;
			}
		}

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x0600206F RID: 8303 RVA: 0x000C471C File Offset: 0x000C291C
		// (set) Token: 0x06002070 RID: 8304 RVA: 0x000C479C File Offset: 0x000C299C
		public override Image Image
		{
			get
			{
				if (!this._cachedImage)
				{
					this._cachedImage = true;
					try
					{
						if (this.name != null)
						{
							this._image = new Bitmap(BitmapSelector.GetResourceStream(typeof(ToolStripMenuItem), this.name + ".bmp"));
						}
						base.ImageTransparentColor = Color.Magenta;
					}
					catch (Exception ex)
					{
						if (ClientUtils.IsCriticalException(ex))
						{
							throw;
						}
					}
				}
				return this._image;
			}
			set
			{
				this._image = value;
				this._cachedImage = true;
			}
		}

		// Token: 0x06002071 RID: 8305 RVA: 0x000C47AC File Offset: 0x000C29AC
		protected override void OnClick(EventArgs e)
		{
			if (this.menuCommand != null)
			{
				this.menuCommand.Invoke();
				return;
			}
			if (this.MenuService != null)
			{
				this.MenuService.GlobalInvoke(this.menuID);
				return;
			}
		}

		// Token: 0x040018DB RID: 6363
		private bool _cachedImage;

		// Token: 0x040018DC RID: 6364
		private Image _image;

		// Token: 0x040018DD RID: 6365
		private CommandID menuID;

		// Token: 0x040018DE RID: 6366
		private IMenuCommandService menuCommandService;

		// Token: 0x040018DF RID: 6367
		private IServiceProvider serviceProvider;

		// Token: 0x040018E0 RID: 6368
		private string name;

		// Token: 0x040018E1 RID: 6369
		private MenuCommand menuCommand;
	}
}
