using System;
using System.Drawing;
using System.Windows.Forms.Design.Behavior;
using System.Windows.Forms.VisualStyles;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200035D RID: 861
	internal class ToolStripItemGlyph : ControlBodyGlyph
	{
		// Token: 0x060022CE RID: 8910 RVA: 0x000D6B4F File Offset: 0x000D4D4F
		public ToolStripItemGlyph(ToolStripItem item, ToolStripItemDesigner itemDesigner, Rectangle bounds, Behavior b) : base(bounds, Cursors.Default, item, b)
		{
			this._item = item;
			this._bounds = bounds;
			this._itemDesigner = itemDesigner;
		}

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x060022CF RID: 8911 RVA: 0x000D6B75 File Offset: 0x000D4D75
		public ToolStripItem Item
		{
			get
			{
				return this._item;
			}
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x060022D0 RID: 8912 RVA: 0x000D6B7D File Offset: 0x000D4D7D
		public override Rectangle Bounds
		{
			get
			{
				return this._bounds;
			}
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x060022D1 RID: 8913 RVA: 0x000D6B85 File Offset: 0x000D4D85
		public ToolStripItemDesigner ItemDesigner
		{
			get
			{
				return this._itemDesigner;
			}
		}

		// Token: 0x060022D2 RID: 8914 RVA: 0x000D6B8D File Offset: 0x000D4D8D
		public override Cursor GetHitTest(Point p)
		{
			if (this._item.Visible && this._bounds.Contains(p))
			{
				return Cursors.Default;
			}
			return null;
		}

		// Token: 0x060022D3 RID: 8915 RVA: 0x000D6BB1 File Offset: 0x000D4DB1
		public override void Paint(PaintEventArgs pe)
		{
			if (this._item is ToolStripControlHost && this._item.IsOnDropDown)
			{
				if (this._item is ToolStripComboBox && VisualStyleRenderer.IsSupported)
				{
					return;
				}
				this._item.Invalidate();
			}
		}

		// Token: 0x040019CA RID: 6602
		private ToolStripItem _item;

		// Token: 0x040019CB RID: 6603
		private Rectangle _bounds;

		// Token: 0x040019CC RID: 6604
		private ToolStripItemDesigner _itemDesigner;
	}
}
