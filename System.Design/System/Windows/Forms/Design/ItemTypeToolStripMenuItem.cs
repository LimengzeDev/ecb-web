using System;
using System.Drawing;
using System.Drawing.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000302 RID: 770
	internal class ItemTypeToolStripMenuItem : ToolStripMenuItem
	{
		// Token: 0x06001E91 RID: 7825 RVA: 0x000B7313 File Offset: 0x000B5513
		public ItemTypeToolStripMenuItem(Type t)
		{
			this._itemType = t;
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06001E92 RID: 7826 RVA: 0x000B732D File Offset: 0x000B552D
		public Type ItemType
		{
			get
			{
				return this._itemType;
			}
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06001E93 RID: 7827 RVA: 0x000B7335 File Offset: 0x000B5535
		// (set) Token: 0x06001E94 RID: 7828 RVA: 0x000B733D File Offset: 0x000B553D
		public bool ConvertTo
		{
			get
			{
				return this.convertTo;
			}
			set
			{
				this.convertTo = value;
			}
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06001E95 RID: 7829 RVA: 0x000B7346 File Offset: 0x000B5546
		// (set) Token: 0x06001E96 RID: 7830 RVA: 0x00003937 File Offset: 0x00001B37
		public override Image Image
		{
			get
			{
				if (this._image == null)
				{
					this._image = ToolStripDesignerUtils.GetToolboxBitmap(this.ItemType);
				}
				return this._image;
			}
			set
			{
			}
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06001E97 RID: 7831 RVA: 0x000B7367 File Offset: 0x000B5567
		// (set) Token: 0x06001E98 RID: 7832 RVA: 0x00003937 File Offset: 0x00001B37
		public override string Text
		{
			get
			{
				return ToolStripDesignerUtils.GetToolboxDescription(this.ItemType);
			}
			set
			{
			}
		}

		// Token: 0x06001E99 RID: 7833 RVA: 0x000B7374 File Offset: 0x000B5574
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.tbxItem = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x040017CB RID: 6091
		private static string systemWindowsFormsNamespace = typeof(ToolStripItem).Namespace;

		// Token: 0x040017CC RID: 6092
		private static ToolboxItem invalidToolboxItem = new ToolboxItem();

		// Token: 0x040017CD RID: 6093
		private Type _itemType;

		// Token: 0x040017CE RID: 6094
		private bool convertTo;

		// Token: 0x040017CF RID: 6095
		private ToolboxItem tbxItem = ItemTypeToolStripMenuItem.invalidToolboxItem;

		// Token: 0x040017D0 RID: 6096
		private Image _image;
	}
}
