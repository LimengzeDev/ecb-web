using System;
using System.ComponentModel.Design;
using System.Drawing;
using System.Windows.Forms.Design.Behavior;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000343 RID: 835
	internal class TabPageDesigner : PanelDesigner
	{
		// Token: 0x0600212C RID: 8492 RVA: 0x000CADE8 File Offset: 0x000C8FE8
		public override bool CanBeParentedTo(IDesigner parentDesigner)
		{
			return parentDesigner != null && parentDesigner.Component is TabControl;
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x0600212D RID: 8493 RVA: 0x000CAE00 File Offset: 0x000C9000
		public override SelectionRules SelectionRules
		{
			get
			{
				SelectionRules selectionRules = base.SelectionRules;
				Control control = this.Control;
				if (control != null && control.Parent is TabControl)
				{
					selectionRules &= ~(SelectionRules.TopSizeable | SelectionRules.BottomSizeable | SelectionRules.LeftSizeable | SelectionRules.RightSizeable);
				}
				return selectionRules;
			}
		}

		// Token: 0x0600212E RID: 8494 RVA: 0x000CAE31 File Offset: 0x000C9031
		internal void OnDragDropInternal(DragEventArgs de)
		{
			this.OnDragDrop(de);
		}

		// Token: 0x0600212F RID: 8495 RVA: 0x000CAE3A File Offset: 0x000C903A
		internal void OnDragEnterInternal(DragEventArgs de)
		{
			this.OnDragEnter(de);
		}

		// Token: 0x06002130 RID: 8496 RVA: 0x000CAE43 File Offset: 0x000C9043
		internal void OnDragLeaveInternal(EventArgs e)
		{
			this.OnDragLeave(e);
		}

		// Token: 0x06002131 RID: 8497 RVA: 0x000CAE4C File Offset: 0x000C904C
		internal void OnDragOverInternal(DragEventArgs e)
		{
			this.OnDragOver(e);
		}

		// Token: 0x06002132 RID: 8498 RVA: 0x000CAE55 File Offset: 0x000C9055
		internal void OnGiveFeedbackInternal(GiveFeedbackEventArgs e)
		{
			this.OnGiveFeedback(e);
		}

		// Token: 0x06002133 RID: 8499 RVA: 0x000CAE60 File Offset: 0x000C9060
		protected override ControlBodyGlyph GetControlGlyph(GlyphSelectionType selectionType)
		{
			this.OnSetCursor();
			Rectangle empty = Rectangle.Empty;
			return new ControlBodyGlyph(empty, Cursor.Current, this.Control, this);
		}
	}
}
