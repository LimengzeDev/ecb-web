using System;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000324 RID: 804
	internal class RichTextBoxContextMenu : ContextMenu
	{
		// Token: 0x06001FD3 RID: 8147 RVA: 0x000C0E0C File Offset: 0x000BF00C
		public RichTextBoxContextMenu(RichTextBox parent)
		{
			this.undoMenu = new MenuItem(SR.GetString("StandardMenuUndo"), new EventHandler(this.undoMenu_Clicked));
			this.cutMenu = new MenuItem(SR.GetString("StandardMenuCut"), new EventHandler(this.cutMenu_Clicked));
			this.copyMenu = new MenuItem(SR.GetString("StandardMenuCopy"), new EventHandler(this.copyMenu_Clicked));
			this.pasteMenu = new MenuItem(SR.GetString("StandardMenuPaste"), new EventHandler(this.pasteMenu_Clicked));
			this.deleteMenu = new MenuItem(SR.GetString("StandardMenuDelete"), new EventHandler(this.deleteMenu_Clicked));
			this.selectAllMenu = new MenuItem(SR.GetString("StandardMenuSelectAll"), new EventHandler(this.selectAllMenu_Clicked));
			MenuItem item = new MenuItem("-");
			MenuItem item2 = new MenuItem("-");
			base.MenuItems.Add(this.undoMenu);
			base.MenuItems.Add(item);
			base.MenuItems.Add(this.cutMenu);
			base.MenuItems.Add(this.copyMenu);
			base.MenuItems.Add(this.pasteMenu);
			base.MenuItems.Add(this.deleteMenu);
			base.MenuItems.Add(item2);
			base.MenuItems.Add(this.selectAllMenu);
			this.parent = parent;
		}

		// Token: 0x06001FD4 RID: 8148 RVA: 0x000C0F88 File Offset: 0x000BF188
		protected override void OnPopup(EventArgs e)
		{
			if (this.parent.SelectionLength > 0)
			{
				this.cutMenu.Enabled = true;
				this.copyMenu.Enabled = true;
				this.deleteMenu.Enabled = true;
			}
			else
			{
				this.cutMenu.Enabled = false;
				this.copyMenu.Enabled = false;
				this.deleteMenu.Enabled = false;
			}
			if (Clipboard.GetText() != null)
			{
				this.pasteMenu.Enabled = true;
			}
			else
			{
				this.pasteMenu.Enabled = false;
			}
			if (this.parent.CanUndo)
			{
				this.undoMenu.Enabled = true;
				return;
			}
			this.undoMenu.Enabled = false;
		}

		// Token: 0x06001FD5 RID: 8149 RVA: 0x000C1034 File Offset: 0x000BF234
		private void cutMenu_Clicked(object sender, EventArgs e)
		{
			Clipboard.SetText(this.parent.SelectedText);
			this.parent.SelectedText = "";
		}

		// Token: 0x06001FD6 RID: 8150 RVA: 0x000C1056 File Offset: 0x000BF256
		private void copyMenu_Clicked(object sender, EventArgs e)
		{
			Clipboard.SetText(this.parent.SelectedText);
		}

		// Token: 0x06001FD7 RID: 8151 RVA: 0x000C1068 File Offset: 0x000BF268
		private void deleteMenu_Clicked(object sender, EventArgs e)
		{
			this.parent.SelectedText = "";
		}

		// Token: 0x06001FD8 RID: 8152 RVA: 0x000C107A File Offset: 0x000BF27A
		private void pasteMenu_Clicked(object sender, EventArgs e)
		{
			this.parent.SelectedText = Clipboard.GetText();
		}

		// Token: 0x06001FD9 RID: 8153 RVA: 0x000C108C File Offset: 0x000BF28C
		private void selectAllMenu_Clicked(object sender, EventArgs e)
		{
			this.parent.SelectAll();
		}

		// Token: 0x06001FDA RID: 8154 RVA: 0x000C1099 File Offset: 0x000BF299
		private void undoMenu_Clicked(object sender, EventArgs e)
		{
			this.parent.Undo();
		}

		// Token: 0x04001890 RID: 6288
		private MenuItem undoMenu;

		// Token: 0x04001891 RID: 6289
		private MenuItem cutMenu;

		// Token: 0x04001892 RID: 6290
		private MenuItem copyMenu;

		// Token: 0x04001893 RID: 6291
		private MenuItem pasteMenu;

		// Token: 0x04001894 RID: 6292
		private MenuItem deleteMenu;

		// Token: 0x04001895 RID: 6293
		private MenuItem selectAllMenu;

		// Token: 0x04001896 RID: 6294
		private RichTextBox parent;
	}
}
