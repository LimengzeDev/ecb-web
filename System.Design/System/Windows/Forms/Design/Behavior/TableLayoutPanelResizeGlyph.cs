using System;
using System.Drawing;

namespace System.Windows.Forms.Design.Behavior
{
	// Token: 0x02000392 RID: 914
	internal class TableLayoutPanelResizeGlyph : Glyph
	{
		// Token: 0x0600254E RID: 9550 RVA: 0x000E99C4 File Offset: 0x000E7BC4
		internal TableLayoutPanelResizeGlyph(Rectangle controlBounds, TableLayoutStyle style, Cursor hitTestCursor, Behavior behavior) : base(behavior)
		{
			this.bounds = controlBounds;
			this.hitTestCursor = hitTestCursor;
			this.style = style;
			if (style is ColumnStyle)
			{
				this.type = TableLayoutPanelResizeGlyph.TableLayoutResizeType.Column;
				return;
			}
			this.type = TableLayoutPanelResizeGlyph.TableLayoutResizeType.Row;
		}

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x0600254F RID: 9551 RVA: 0x000E99FA File Offset: 0x000E7BFA
		public override Rectangle Bounds
		{
			get
			{
				return this.bounds;
			}
		}

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06002550 RID: 9552 RVA: 0x000E9A02 File Offset: 0x000E7C02
		public TableLayoutStyle Style
		{
			get
			{
				return this.style;
			}
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x06002551 RID: 9553 RVA: 0x000E9A0A File Offset: 0x000E7C0A
		public TableLayoutPanelResizeGlyph.TableLayoutResizeType Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x06002552 RID: 9554 RVA: 0x000E9A12 File Offset: 0x000E7C12
		public override Cursor GetHitTest(Point p)
		{
			if (this.bounds.Contains(p))
			{
				return this.hitTestCursor;
			}
			return null;
		}

		// Token: 0x06002553 RID: 9555 RVA: 0x00003937 File Offset: 0x00001B37
		public override void Paint(PaintEventArgs pe)
		{
		}

		// Token: 0x04001B33 RID: 6963
		private Rectangle bounds;

		// Token: 0x04001B34 RID: 6964
		private Cursor hitTestCursor;

		// Token: 0x04001B35 RID: 6965
		private TableLayoutStyle style;

		// Token: 0x04001B36 RID: 6966
		private TableLayoutPanelResizeGlyph.TableLayoutResizeType type;

		// Token: 0x020005AD RID: 1453
		public enum TableLayoutResizeType
		{
			// Token: 0x040022AE RID: 8878
			Column,
			// Token: 0x040022AF RID: 8879
			Row
		}
	}
}
