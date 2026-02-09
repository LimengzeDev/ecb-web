using System;
using System.ComponentModel.Design;
using System.Drawing;

namespace System.Windows.Forms.Design.Behavior
{
	// Token: 0x02000372 RID: 882
	public abstract class Behavior
	{
		// Token: 0x06002419 RID: 9241 RVA: 0x0000362F File Offset: 0x0000182F
		protected Behavior()
		{
		}

		// Token: 0x0600241A RID: 9242 RVA: 0x000E0655 File Offset: 0x000DE855
		protected Behavior(bool callParentBehavior, BehaviorService behaviorService)
		{
			if (callParentBehavior && behaviorService == null)
			{
				throw new ArgumentException("behaviorService");
			}
			this.callParentBehavior = callParentBehavior;
			this.bhvSvc = behaviorService;
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x0600241B RID: 9243 RVA: 0x000E067C File Offset: 0x000DE87C
		private Behavior GetNextBehavior
		{
			get
			{
				if (this.bhvSvc != null)
				{
					return this.bhvSvc.GetNextBehavior(this);
				}
				return null;
			}
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x0600241C RID: 9244 RVA: 0x000E0694 File Offset: 0x000DE894
		public virtual Cursor Cursor
		{
			get
			{
				return Cursors.Default;
			}
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x0600241D RID: 9245 RVA: 0x000E069B File Offset: 0x000DE89B
		public virtual bool DisableAllCommands
		{
			get
			{
				return this.callParentBehavior && this.GetNextBehavior != null && this.GetNextBehavior.DisableAllCommands;
			}
		}

		// Token: 0x0600241E RID: 9246 RVA: 0x000E06BC File Offset: 0x000DE8BC
		public virtual MenuCommand FindCommand(CommandID commandId)
		{
			MenuCommand result;
			try
			{
				if (this.callParentBehavior && this.GetNextBehavior != null)
				{
					result = this.GetNextBehavior.FindCommand(commandId);
				}
				else
				{
					result = null;
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600241F RID: 9247 RVA: 0x000E0704 File Offset: 0x000DE904
		private bool GlyphIsValid(Glyph g)
		{
			return g != null && g.Behavior != null && g.Behavior != this;
		}

		// Token: 0x06002420 RID: 9248 RVA: 0x000E071F File Offset: 0x000DE91F
		public virtual void OnLoseCapture(Glyph g, EventArgs e)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				this.GetNextBehavior.OnLoseCapture(g, e);
				return;
			}
			if (this.GlyphIsValid(g))
			{
				g.Behavior.OnLoseCapture(g, e);
			}
		}

		// Token: 0x06002421 RID: 9249 RVA: 0x000E0755 File Offset: 0x000DE955
		public virtual bool OnMouseDoubleClick(Glyph g, MouseButtons button, Point mouseLoc)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				return this.GetNextBehavior.OnMouseDoubleClick(g, button, mouseLoc);
			}
			return this.GlyphIsValid(g) && g.Behavior.OnMouseDoubleClick(g, button, mouseLoc);
		}

		// Token: 0x06002422 RID: 9250 RVA: 0x000E078F File Offset: 0x000DE98F
		public virtual bool OnMouseDown(Glyph g, MouseButtons button, Point mouseLoc)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				return this.GetNextBehavior.OnMouseDown(g, button, mouseLoc);
			}
			return this.GlyphIsValid(g) && g.Behavior.OnMouseDown(g, button, mouseLoc);
		}

		// Token: 0x06002423 RID: 9251 RVA: 0x000E07C9 File Offset: 0x000DE9C9
		public virtual bool OnMouseEnter(Glyph g)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				return this.GetNextBehavior.OnMouseEnter(g);
			}
			return this.GlyphIsValid(g) && g.Behavior.OnMouseEnter(g);
		}

		// Token: 0x06002424 RID: 9252 RVA: 0x000E07FF File Offset: 0x000DE9FF
		public virtual bool OnMouseHover(Glyph g, Point mouseLoc)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				return this.GetNextBehavior.OnMouseHover(g, mouseLoc);
			}
			return this.GlyphIsValid(g) && g.Behavior.OnMouseHover(g, mouseLoc);
		}

		// Token: 0x06002425 RID: 9253 RVA: 0x000E0837 File Offset: 0x000DEA37
		public virtual bool OnMouseLeave(Glyph g)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				return this.GetNextBehavior.OnMouseLeave(g);
			}
			return this.GlyphIsValid(g) && g.Behavior.OnMouseLeave(g);
		}

		// Token: 0x06002426 RID: 9254 RVA: 0x000E086D File Offset: 0x000DEA6D
		public virtual bool OnMouseMove(Glyph g, MouseButtons button, Point mouseLoc)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				return this.GetNextBehavior.OnMouseMove(g, button, mouseLoc);
			}
			return this.GlyphIsValid(g) && g.Behavior.OnMouseMove(g, button, mouseLoc);
		}

		// Token: 0x06002427 RID: 9255 RVA: 0x000E08A7 File Offset: 0x000DEAA7
		public virtual bool OnMouseUp(Glyph g, MouseButtons button)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				return this.GetNextBehavior.OnMouseUp(g, button);
			}
			return this.GlyphIsValid(g) && g.Behavior.OnMouseUp(g, button);
		}

		// Token: 0x06002428 RID: 9256 RVA: 0x000E08DF File Offset: 0x000DEADF
		public virtual void OnDragDrop(Glyph g, DragEventArgs e)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				this.GetNextBehavior.OnDragDrop(g, e);
				return;
			}
			if (this.GlyphIsValid(g))
			{
				g.Behavior.OnDragDrop(g, e);
			}
		}

		// Token: 0x06002429 RID: 9257 RVA: 0x000E0915 File Offset: 0x000DEB15
		public virtual void OnDragEnter(Glyph g, DragEventArgs e)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				this.GetNextBehavior.OnDragEnter(g, e);
				return;
			}
			if (this.GlyphIsValid(g))
			{
				g.Behavior.OnDragEnter(g, e);
			}
		}

		// Token: 0x0600242A RID: 9258 RVA: 0x000E094B File Offset: 0x000DEB4B
		public virtual void OnDragLeave(Glyph g, EventArgs e)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				this.GetNextBehavior.OnDragLeave(g, e);
				return;
			}
			if (this.GlyphIsValid(g))
			{
				g.Behavior.OnDragLeave(g, e);
			}
		}

		// Token: 0x0600242B RID: 9259 RVA: 0x000E0984 File Offset: 0x000DEB84
		public virtual void OnDragOver(Glyph g, DragEventArgs e)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				this.GetNextBehavior.OnDragOver(g, e);
				return;
			}
			if (this.GlyphIsValid(g))
			{
				g.Behavior.OnDragOver(g, e);
				return;
			}
			if (e.Effect != DragDropEffects.None)
			{
				e.Effect = ((Control.ModifierKeys == Keys.Control) ? DragDropEffects.Copy : DragDropEffects.Move);
			}
		}

		// Token: 0x0600242C RID: 9260 RVA: 0x000E09E4 File Offset: 0x000DEBE4
		public virtual void OnGiveFeedback(Glyph g, GiveFeedbackEventArgs e)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				this.GetNextBehavior.OnGiveFeedback(g, e);
				return;
			}
			if (this.GlyphIsValid(g))
			{
				g.Behavior.OnGiveFeedback(g, e);
			}
		}

		// Token: 0x0600242D RID: 9261 RVA: 0x000E0A1A File Offset: 0x000DEC1A
		public virtual void OnQueryContinueDrag(Glyph g, QueryContinueDragEventArgs e)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				this.GetNextBehavior.OnQueryContinueDrag(g, e);
				return;
			}
			if (this.GlyphIsValid(g))
			{
				g.Behavior.OnQueryContinueDrag(g, e);
			}
		}

		// Token: 0x04001A4C RID: 6732
		private bool callParentBehavior;

		// Token: 0x04001A4D RID: 6733
		private BehaviorService bhvSvc;
	}
}
