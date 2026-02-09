using System;
using System.Drawing;

namespace System.Windows.Forms.Design.Behavior
{
	// Token: 0x02000379 RID: 889
	internal sealed class ContainerSelectorGlyph : Glyph
	{
		// Token: 0x06002494 RID: 9364 RVA: 0x000E2388 File Offset: 0x000E0588
		internal ContainerSelectorGlyph(Rectangle containerBounds, int glyphSize, int glyphOffset, ContainerSelectorBehavior behavior) : base(behavior)
		{
			this.relatedBehavior = behavior;
			this.glyphBounds = new Rectangle(containerBounds.X + glyphOffset, containerBounds.Y - (int)((double)glyphSize * 0.5), glyphSize, glyphSize);
		}

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06002495 RID: 9365 RVA: 0x000E23C5 File Offset: 0x000E05C5
		public override Rectangle Bounds
		{
			get
			{
				return this.glyphBounds;
			}
		}

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06002496 RID: 9366 RVA: 0x000E23CD File Offset: 0x000E05CD
		public Behavior RelatedBehavior
		{
			get
			{
				return this.relatedBehavior;
			}
		}

		// Token: 0x06002497 RID: 9367 RVA: 0x000E23D5 File Offset: 0x000E05D5
		public override Cursor GetHitTest(Point p)
		{
			if (this.glyphBounds.Contains(p) || this.relatedBehavior.OkToMove)
			{
				return Cursors.SizeAll;
			}
			return null;
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06002498 RID: 9368 RVA: 0x000E23F9 File Offset: 0x000E05F9
		private Bitmap MoveGlyph
		{
			get
			{
				if (this.glyph == null)
				{
					this.glyph = new Bitmap(typeof(ContainerSelectorGlyph), "MoverGlyph.bmp");
					this.glyph.MakeTransparent();
				}
				return this.glyph;
			}
		}

		// Token: 0x06002499 RID: 9369 RVA: 0x000E242E File Offset: 0x000E062E
		public override void Paint(PaintEventArgs pe)
		{
			pe.Graphics.DrawImage(this.MoveGlyph, this.glyphBounds);
		}

		// Token: 0x04001A74 RID: 6772
		private Rectangle glyphBounds;

		// Token: 0x04001A75 RID: 6773
		private ContainerSelectorBehavior relatedBehavior;

		// Token: 0x04001A76 RID: 6774
		private Bitmap glyph;
	}
}
