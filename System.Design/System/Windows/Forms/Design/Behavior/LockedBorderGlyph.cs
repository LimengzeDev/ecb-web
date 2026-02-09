using System;
using System.Drawing;

namespace System.Windows.Forms.Design.Behavior
{
	// Token: 0x02000384 RID: 900
	internal class LockedBorderGlyph : SelectionGlyphBase
	{
		// Token: 0x06002504 RID: 9476 RVA: 0x000E63EA File Offset: 0x000E45EA
		internal LockedBorderGlyph(Rectangle controlBounds, SelectionBorderGlyphType type) : base(null)
		{
			this.InitializeGlyph(controlBounds, type);
		}

		// Token: 0x06002505 RID: 9477 RVA: 0x000E63FB File Offset: 0x000E45FB
		private void InitializeGlyph(Rectangle controlBounds, SelectionBorderGlyphType type)
		{
			this.hitTestCursor = Cursors.Default;
			this.rules = SelectionRules.None;
			this.bounds = DesignerUtils.GetBoundsForSelectionType(controlBounds, type);
			this.hitBounds = this.bounds;
		}

		// Token: 0x06002506 RID: 9478 RVA: 0x000E6428 File Offset: 0x000E4628
		public override void Paint(PaintEventArgs pe)
		{
			DesignerUtils.DrawSelectionBorder(pe.Graphics, this.bounds);
		}
	}
}
