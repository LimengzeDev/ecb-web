using System;
using System.Drawing;

namespace System.Windows.Forms.Design.Behavior
{
	// Token: 0x02000386 RID: 902
	internal class MiniLockedBorderGlyph : SelectionGlyphBase
	{
		// Token: 0x06002509 RID: 9481 RVA: 0x000E64CA File Offset: 0x000E46CA
		internal MiniLockedBorderGlyph(Rectangle controlBounds, SelectionBorderGlyphType type, Behavior behavior, bool primarySelection) : base(behavior)
		{
			this.InitializeGlyph(controlBounds, type, primarySelection);
		}

		// Token: 0x0600250A RID: 9482 RVA: 0x000E64E0 File Offset: 0x000E46E0
		private void InitializeGlyph(Rectangle controlBounds, SelectionBorderGlyphType type, bool primarySelection)
		{
			this.hitTestCursor = Cursors.Default;
			this.rules = SelectionRules.None;
			int borderSize = 1;
			this.type = type;
			this.bounds = DesignerUtils.GetBoundsForSelectionType(controlBounds, type, borderSize);
			this.hitBounds = this.bounds;
		}

		// Token: 0x0600250B RID: 9483 RVA: 0x000E6522 File Offset: 0x000E4722
		public override void Paint(PaintEventArgs pe)
		{
			pe.Graphics.FillRectangle(new SolidBrush(SystemColors.ControlText), this.bounds);
		}

		// Token: 0x04001AD7 RID: 6871
		private SelectionBorderGlyphType type;
	}
}
