using System;
using System.Drawing;

namespace System.Windows.Forms.Design.Behavior
{
	// Token: 0x02000385 RID: 901
	internal class LockedHandleGlyph : SelectionGlyphBase
	{
		// Token: 0x06002507 RID: 9479 RVA: 0x000E643C File Offset: 0x000E463C
		internal LockedHandleGlyph(Rectangle controlBounds, bool primarySelection) : base(null)
		{
			this.isPrimary = primarySelection;
			this.hitTestCursor = Cursors.Default;
			this.rules = SelectionRules.None;
			this.bounds = new Rectangle(controlBounds.X + DesignerUtils.LOCKHANDLEOVERLAP - DesignerUtils.LOCKHANDLEWIDTH, controlBounds.Y + DesignerUtils.LOCKHANDLEOVERLAP - DesignerUtils.LOCKHANDLEHEIGHT, DesignerUtils.LOCKHANDLEWIDTH, DesignerUtils.LOCKHANDLEHEIGHT);
			this.hitBounds = this.bounds;
		}

		// Token: 0x06002508 RID: 9480 RVA: 0x000E64B0 File Offset: 0x000E46B0
		public override void Paint(PaintEventArgs pe)
		{
			DesignerUtils.DrawLockedHandle(pe.Graphics, this.bounds, this.isPrimary, this);
		}

		// Token: 0x04001AD6 RID: 6870
		private bool isPrimary;
	}
}
