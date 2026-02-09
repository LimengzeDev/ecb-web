using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Windows.Forms.Design.Behavior;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000358 RID: 856
	internal class ToolStripEditorManager
	{
		// Token: 0x0600226D RID: 8813 RVA: 0x000D3344 File Offset: 0x000D1544
		public ToolStripEditorManager(IComponent comp)
		{
			this.comp = comp;
			this.behaviorService = (BehaviorService)comp.Site.GetService(typeof(BehaviorService));
			this.designerHost = (IDesignerHost)comp.Site.GetService(typeof(IDesignerHost));
		}

		// Token: 0x0600226E RID: 8814 RVA: 0x000D33AC File Offset: 0x000D15AC
		internal void ActivateEditor(ToolStripItem item, bool clicked)
		{
			if (item != this.currentItem)
			{
				if (this.editor != null)
				{
					this.behaviorService.AdornerWindowControl.Controls.Remove(this.editor);
					this.behaviorService.Invalidate(this.editor.Bounds);
					this.editorUI = null;
					this.editor = null;
					this.currentItem = null;
					this.itemDesigner.IsEditorActive = false;
					if (this.currentItem != null)
					{
						this.currentItem = null;
					}
				}
				if (item != null)
				{
					this.currentItem = item;
					if (this.designerHost != null)
					{
						this.itemDesigner = (ToolStripItemDesigner)this.designerHost.GetDesigner(this.currentItem);
					}
					this.editorUI = this.itemDesigner.Editor;
					if (this.editorUI != null)
					{
						this.itemDesigner.IsEditorActive = true;
						this.editor = new ToolStripEditorManager.ToolStripEditorControl(this.editorUI.EditorToolStrip, this.editorUI.Bounds);
						this.behaviorService.AdornerWindowControl.Controls.Add(this.editor);
						this.lastKnownEditorBounds = this.editor.Bounds;
						this.editor.BringToFront();
						this.editorUI.ignoreFirstKeyUp = true;
						this.editorUI.FocusEditor(this.currentItem);
					}
				}
			}
		}

		// Token: 0x0600226F RID: 8815 RVA: 0x00003937 File Offset: 0x00001B37
		internal void CloseManager()
		{
		}

		// Token: 0x06002270 RID: 8816 RVA: 0x000D34FC File Offset: 0x000D16FC
		private void OnEditorResize(object sender, EventArgs e)
		{
			this.behaviorService.Invalidate(this.lastKnownEditorBounds);
			if (this.editor != null)
			{
				this.lastKnownEditorBounds = this.editor.Bounds;
			}
		}

		// Token: 0x040019A3 RID: 6563
		private BehaviorService behaviorService;

		// Token: 0x040019A4 RID: 6564
		private IDesignerHost designerHost;

		// Token: 0x040019A5 RID: 6565
		private IComponent comp;

		// Token: 0x040019A6 RID: 6566
		private Rectangle lastKnownEditorBounds = Rectangle.Empty;

		// Token: 0x040019A7 RID: 6567
		private ToolStripEditorManager.ToolStripEditorControl editor;

		// Token: 0x040019A8 RID: 6568
		private ToolStripTemplateNode editorUI;

		// Token: 0x040019A9 RID: 6569
		private ToolStripItem currentItem;

		// Token: 0x040019AA RID: 6570
		private ToolStripItemDesigner itemDesigner;

		// Token: 0x0200059C RID: 1436
		private class ToolStripEditorControl : Panel
		{
			// Token: 0x06003354 RID: 13140 RVA: 0x001183F0 File Offset: 0x001165F0
			public ToolStripEditorControl(Control editorToolStrip, Rectangle bounds)
			{
				this.wrappedEditor = editorToolStrip;
				this.bounds = bounds;
				this.wrappedEditor.Resize += this.OnWrappedEditorResize;
				base.Controls.Add(editorToolStrip);
				base.Location = new Point(bounds.X, bounds.Y);
				this.Text = "InSituEditorWrapper";
				this.UpdateSize();
			}

			// Token: 0x06003355 RID: 13141 RVA: 0x00003937 File Offset: 0x00001B37
			private void OnWrappedEditorResize(object sender, EventArgs e)
			{
			}

			// Token: 0x06003356 RID: 13142 RVA: 0x00118460 File Offset: 0x00116660
			private void UpdateSize()
			{
				base.Size = new Size(this.wrappedEditor.Size.Width, this.wrappedEditor.Size.Height);
			}

			// Token: 0x0400225C RID: 8796
			private Control wrappedEditor;

			// Token: 0x0400225D RID: 8797
			private Rectangle bounds;
		}
	}
}
