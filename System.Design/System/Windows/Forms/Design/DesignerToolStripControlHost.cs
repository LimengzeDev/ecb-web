using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms.Design.Behavior;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002D8 RID: 728
	internal class DesignerToolStripControlHost : ToolStripControlHost, IComponent, IDisposable
	{
		// Token: 0x06001CF3 RID: 7411 RVA: 0x000AE2AF File Offset: 0x000AC4AF
		public DesignerToolStripControlHost(Control c) : base(c)
		{
			base.Margin = Padding.Empty;
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06001CF4 RID: 7412 RVA: 0x000AE2C3 File Offset: 0x000AC4C3
		protected override Size DefaultSize
		{
			get
			{
				return new Size(92, 22);
			}
		}

		// Token: 0x06001CF5 RID: 7413 RVA: 0x000AE2D0 File Offset: 0x000AC4D0
		internal GlyphCollection GetGlyphs(ToolStrip parent, GlyphCollection glyphs, Behavior standardBehavior)
		{
			if (this.b == null)
			{
				this.b = (BehaviorService)parent.Site.GetService(typeof(BehaviorService));
			}
			Point pos = this.b.ControlToAdornerWindow(base.Parent);
			Rectangle bounds = this.Bounds;
			bounds.Offset(pos);
			bounds.Inflate(-2, -2);
			glyphs.Add(new MiniLockedBorderGlyph(bounds, SelectionBorderGlyphType.Top, standardBehavior, true));
			glyphs.Add(new MiniLockedBorderGlyph(bounds, SelectionBorderGlyphType.Bottom, standardBehavior, true));
			glyphs.Add(new MiniLockedBorderGlyph(bounds, SelectionBorderGlyphType.Left, standardBehavior, true));
			glyphs.Add(new MiniLockedBorderGlyph(bounds, SelectionBorderGlyphType.Right, standardBehavior, true));
			return glyphs;
		}

		// Token: 0x06001CF6 RID: 7414 RVA: 0x000AE374 File Offset: 0x000AC574
		internal void RefreshSelectionGlyph()
		{
			ToolStrip toolStrip = base.Control as ToolStrip;
			if (toolStrip != null)
			{
				ToolStripTemplateNode.MiniToolStripRenderer miniToolStripRenderer = toolStrip.Renderer as ToolStripTemplateNode.MiniToolStripRenderer;
				if (miniToolStripRenderer != null)
				{
					miniToolStripRenderer.State = 0;
					toolStrip.Invalidate();
				}
			}
		}

		// Token: 0x06001CF7 RID: 7415 RVA: 0x000AE3AC File Offset: 0x000AC5AC
		internal void SelectControl()
		{
			ToolStrip toolStrip = base.Control as ToolStrip;
			if (toolStrip != null)
			{
				ToolStripTemplateNode.MiniToolStripRenderer miniToolStripRenderer = toolStrip.Renderer as ToolStripTemplateNode.MiniToolStripRenderer;
				if (miniToolStripRenderer != null)
				{
					miniToolStripRenderer.State = 1;
					toolStrip.Invalidate();
				}
			}
		}

		// Token: 0x04001724 RID: 5924
		private BehaviorService b;

		// Token: 0x04001725 RID: 5925
		internal ToolStrip parent;
	}
}
