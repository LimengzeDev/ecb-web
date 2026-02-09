using System;
using System.ComponentModel;
using System.Drawing;

namespace System.Windows.Forms.Design.Behavior
{
	// Token: 0x02000376 RID: 886
	public class ControlBodyGlyph : ComponentGlyph
	{
		// Token: 0x0600247E RID: 9342 RVA: 0x000E1DE5 File Offset: 0x000DFFE5
		public ControlBodyGlyph(Rectangle bounds, Cursor cursor, IComponent relatedComponent, ControlDesigner designer) : base(relatedComponent, new ControlDesigner.TransparentBehavior(designer))
		{
			this.bounds = bounds;
			this.hitTestCursor = cursor;
			this.component = relatedComponent;
		}

		// Token: 0x0600247F RID: 9343 RVA: 0x000E1E0A File Offset: 0x000E000A
		public ControlBodyGlyph(Rectangle bounds, Cursor cursor, IComponent relatedComponent, Behavior behavior) : base(relatedComponent, behavior)
		{
			this.bounds = bounds;
			this.hitTestCursor = cursor;
			this.component = relatedComponent;
		}

		// Token: 0x06002480 RID: 9344 RVA: 0x000E1E2C File Offset: 0x000E002C
		public override Cursor GetHitTest(Point p)
		{
			bool flag = !(this.component is Control) || ((Control)this.component).Visible;
			if (flag && this.bounds.Contains(p))
			{
				return this.hitTestCursor;
			}
			return null;
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06002481 RID: 9345 RVA: 0x000E1E73 File Offset: 0x000E0073
		public override Rectangle Bounds
		{
			get
			{
				return this.bounds;
			}
		}

		// Token: 0x04001A6A RID: 6762
		private Rectangle bounds;

		// Token: 0x04001A6B RID: 6763
		private Cursor hitTestCursor;

		// Token: 0x04001A6C RID: 6764
		private IComponent component;
	}
}
