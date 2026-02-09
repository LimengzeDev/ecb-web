using System;
using System.Globalization;
using System.Security;

namespace System.Windows.Forms
{
	// Token: 0x020002DC RID: 732
	internal class MdiWindowListStrip : MenuStrip
	{
		// Token: 0x06002C36 RID: 11318 RVA: 0x000CE407 File Offset: 0x000CC607
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.mdiParent = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x06002C37 RID: 11319 RVA: 0x000CE41C File Offset: 0x000CC61C
		internal ToolStripMenuItem MergeItem
		{
			get
			{
				if (this.mergeItem == null)
				{
					this.mergeItem = new ToolStripMenuItem();
					this.mergeItem.MergeAction = MergeAction.MatchOnly;
				}
				if (this.mergeItem.Owner == null)
				{
					this.Items.Add(this.mergeItem);
				}
				return this.mergeItem;
			}
		}

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x06002C38 RID: 11320 RVA: 0x000CE46D File Offset: 0x000CC66D
		// (set) Token: 0x06002C39 RID: 11321 RVA: 0x000CE475 File Offset: 0x000CC675
		internal MenuStrip MergedMenu
		{
			get
			{
				return this.mergedMenu;
			}
			set
			{
				this.mergedMenu = value;
			}
		}

		// Token: 0x06002C3A RID: 11322 RVA: 0x000CE480 File Offset: 0x000CC680
		public void PopulateItems(Form mdiParent, ToolStripMenuItem mdiMergeItem, bool includeSeparator)
		{
			this.mdiParent = mdiParent;
			base.SuspendLayout();
			this.MergeItem.DropDown.SuspendLayout();
			try
			{
				ToolStripMenuItem toolStripMenuItem = this.MergeItem;
				toolStripMenuItem.DropDownItems.Clear();
				toolStripMenuItem.Text = mdiMergeItem.Text;
				Form[] mdiChildren = mdiParent.MdiChildren;
				if (mdiChildren != null && mdiChildren.Length != 0)
				{
					if (includeSeparator)
					{
						ToolStripSeparator toolStripSeparator = new ToolStripSeparator();
						toolStripSeparator.MergeAction = MergeAction.Append;
						toolStripSeparator.MergeIndex = -1;
						toolStripMenuItem.DropDownItems.Add(toolStripSeparator);
					}
					Form activeMdiChild = mdiParent.ActiveMdiChild;
					int num = 0;
					int num2 = 1;
					int num3 = 0;
					bool flag = false;
					for (int i = 0; i < mdiChildren.Length; i++)
					{
						if (mdiChildren[i].Visible && mdiChildren[i].CloseReason == CloseReason.None)
						{
							num++;
							if ((flag && num3 < 9) || (!flag && num3 < 8) || mdiChildren[i].Equals(activeMdiChild))
							{
								string text = WindowsFormsUtils.EscapeTextWithAmpersands(mdiParent.MdiChildren[i].Text);
								text = ((text == null) ? string.Empty : text);
								ToolStripMenuItem toolStripMenuItem2 = new ToolStripMenuItem(mdiParent.MdiChildren[i]);
								toolStripMenuItem2.Text = string.Format(CultureInfo.CurrentCulture, "&{0} {1}", new object[]
								{
									num2,
									text
								});
								toolStripMenuItem2.MergeAction = MergeAction.Append;
								toolStripMenuItem2.MergeIndex = num2;
								toolStripMenuItem2.Click += this.OnWindowListItemClick;
								if (mdiChildren[i].Equals(activeMdiChild))
								{
									toolStripMenuItem2.Checked = true;
									flag = true;
								}
								num2++;
								num3++;
								toolStripMenuItem.DropDownItems.Add(toolStripMenuItem2);
							}
						}
					}
					if (num > 9)
					{
						ToolStripMenuItem toolStripMenuItem3 = new ToolStripMenuItem();
						toolStripMenuItem3.Text = SR.GetString("MDIMenuMoreWindows");
						toolStripMenuItem3.Click += this.OnMoreWindowsMenuItemClick;
						toolStripMenuItem3.MergeAction = MergeAction.Append;
						toolStripMenuItem.DropDownItems.Add(toolStripMenuItem3);
					}
				}
			}
			finally
			{
				base.ResumeLayout(false);
				this.MergeItem.DropDown.ResumeLayout(false);
			}
		}

		// Token: 0x06002C3B RID: 11323 RVA: 0x000CE6A4 File Offset: 0x000CC8A4
		private void OnMoreWindowsMenuItemClick(object sender, EventArgs e)
		{
			Form[] mdiChildren = this.mdiParent.MdiChildren;
			if (mdiChildren != null)
			{
				IntSecurity.AllWindows.Assert();
				try
				{
					using (MdiWindowDialog mdiWindowDialog = new MdiWindowDialog())
					{
						mdiWindowDialog.SetItems(this.mdiParent.ActiveMdiChild, mdiChildren);
						DialogResult dialogResult = mdiWindowDialog.ShowDialog();
						if (dialogResult == DialogResult.OK)
						{
							mdiWindowDialog.ActiveChildForm.Activate();
							if (mdiWindowDialog.ActiveChildForm.ActiveControl != null && !mdiWindowDialog.ActiveChildForm.ActiveControl.Focused)
							{
								mdiWindowDialog.ActiveChildForm.ActiveControl.Focus();
							}
						}
					}
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
		}

		// Token: 0x06002C3C RID: 11324 RVA: 0x000CE758 File Offset: 0x000CC958
		private void OnWindowListItemClick(object sender, EventArgs e)
		{
			ToolStripMenuItem toolStripMenuItem = sender as ToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				Form mdiForm = toolStripMenuItem.MdiForm;
				if (mdiForm != null)
				{
					IntSecurity.ModifyFocus.Assert();
					try
					{
						mdiForm.Activate();
						if (mdiForm.ActiveControl != null && !mdiForm.ActiveControl.Focused)
						{
							mdiForm.ActiveControl.Focus();
						}
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
			}
		}

		// Token: 0x040012E1 RID: 4833
		private Form mdiParent;

		// Token: 0x040012E2 RID: 4834
		private ToolStripMenuItem mergeItem;

		// Token: 0x040012E3 RID: 4835
		private MenuStrip mergedMenu;
	}
}
