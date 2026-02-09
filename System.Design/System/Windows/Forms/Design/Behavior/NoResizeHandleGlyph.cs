using System;
using System.Drawing;

namespace System.Windows.Forms.Design.Behavior
{
	// Token: 0x02000387 RID: 903
	internal class NoResizeHandleGlyph : SelectionGlyphBase
	{
		// Token: 0x0600250C RID: 9484 RVA: 0x000E6540 File Offset: 0x000E4740
		internal NoResizeHandleGlyph(Rectangle controlBounds, SelectionRules selRules, bool primarySelection, Behavior behavior) : base(behavior)
		{
			this.isPrimary = primarySelection;
			this.hitTestCursor = Cursors.Default;
			this.rules = SelectionRules.None;
			if ((selRules & SelectionRules.Moveable) != SelectionRules.None)
			{
				this.rules = SelectionRules.Moveable;
				this.hitTestCursor = Cursors.SizeAll;
			}
			this.bounds = new Rectangle(controlBounds.X - DesignerUtils.NORESIZEHANDLESIZE, controlBounds.Y - DesignerUtils.NORESIZEHANDLESIZE, DesignerUtils.NORESIZEHANDLESIZE, DesignerUtils.NORESIZEHANDLESIZE);
			this.hitBounds = this.bounds;
		}

		// Token: 0x0600250D RID: 9485 RVA: 0x000E65C8 File Offset: 0x000E47C8
		public override void Paint(PaintEventArgs pe)
		{
			DesignerUtils.DrawNoResizeHandle(pe.Graphics, this.bounds, this.isPrimary, this);
		}

		// Token: 0x04001AD8 RID: 6872
		private bool isPrimary;
	}
}
