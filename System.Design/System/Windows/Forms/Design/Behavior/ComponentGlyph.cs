using System;
using System.ComponentModel;
using System.Drawing;

namespace System.Windows.Forms.Design.Behavior
{
	// Token: 0x02000377 RID: 887
	public class ComponentGlyph : Glyph
	{
		// Token: 0x06002482 RID: 9346 RVA: 0x000E1E7B File Offset: 0x000E007B
		public ComponentGlyph(IComponent relatedComponent, Behavior behavior) : base(behavior)
		{
			this.relatedComponent = relatedComponent;
		}

		// Token: 0x06002483 RID: 9347 RVA: 0x000E1E8B File Offset: 0x000E008B
		public ComponentGlyph(IComponent relatedComponent) : base(null)
		{
			this.relatedComponent = relatedComponent;
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06002484 RID: 9348 RVA: 0x000E1E9B File Offset: 0x000E009B
		public IComponent RelatedComponent
		{
			get
			{
				return this.relatedComponent;
			}
		}

		// Token: 0x06002485 RID: 9349 RVA: 0x00003598 File Offset: 0x00001798
		public override Cursor GetHitTest(Point p)
		{
			return null;
		}

		// Token: 0x06002486 RID: 9350 RVA: 0x00003937 File Offset: 0x00001B37
		public override void Paint(PaintEventArgs pe)
		{
		}

		// Token: 0x04001A6D RID: 6765
		private IComponent relatedComponent;
	}
}
