using System;
using System.Drawing;

namespace System.Windows.Forms.Design.Behavior
{
	// Token: 0x0200037F RID: 895
	public abstract class Glyph
	{
		// Token: 0x060024EF RID: 9455 RVA: 0x000E5FDC File Offset: 0x000E41DC
		protected Glyph(Behavior behavior)
		{
			this.behavior = behavior;
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x060024F0 RID: 9456 RVA: 0x000E5FEB File Offset: 0x000E41EB
		public virtual Behavior Behavior
		{
			get
			{
				return this.behavior;
			}
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x060024F1 RID: 9457 RVA: 0x0009B7D3 File Offset: 0x000999D3
		public virtual Rectangle Bounds
		{
			get
			{
				return Rectangle.Empty;
			}
		}

		// Token: 0x060024F2 RID: 9458
		public abstract Cursor GetHitTest(Point p);

		// Token: 0x060024F3 RID: 9459
		public abstract void Paint(PaintEventArgs pe);

		// Token: 0x060024F4 RID: 9460 RVA: 0x000E5FF3 File Offset: 0x000E41F3
		protected void SetBehavior(Behavior behavior)
		{
			this.behavior = behavior;
		}

		// Token: 0x04001AC7 RID: 6855
		private Behavior behavior;
	}
}
