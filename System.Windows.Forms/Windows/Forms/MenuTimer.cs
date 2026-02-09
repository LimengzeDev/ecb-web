using System;

namespace System.Windows.Forms
{
	// Token: 0x020003D7 RID: 983
	internal class MenuTimer
	{
		// Token: 0x0600414E RID: 16718 RVA: 0x00119EFC File Offset: 0x001180FC
		public MenuTimer()
		{
			this.autoMenuExpandTimer.Tick += this.OnTick;
			this.slowShow = Math.Max(this.quickShow, SystemInformation.MenuShowDelay);
		}

		// Token: 0x1700104D RID: 4173
		// (get) Token: 0x0600414F RID: 16719 RVA: 0x00119F4E File Offset: 0x0011814E
		// (set) Token: 0x06004150 RID: 16720 RVA: 0x00119F56 File Offset: 0x00118156
		private ToolStripMenuItem CurrentItem
		{
			get
			{
				return this.currentItem;
			}
			set
			{
				this.currentItem = value;
			}
		}

		// Token: 0x1700104E RID: 4174
		// (get) Token: 0x06004151 RID: 16721 RVA: 0x00119F5F File Offset: 0x0011815F
		// (set) Token: 0x06004152 RID: 16722 RVA: 0x00119F67 File Offset: 0x00118167
		public bool InTransition
		{
			get
			{
				return this.inTransition;
			}
			set
			{
				this.inTransition = value;
			}
		}

		// Token: 0x06004153 RID: 16723 RVA: 0x00119F70 File Offset: 0x00118170
		public void Start(ToolStripMenuItem item)
		{
			if (this.InTransition)
			{
				return;
			}
			this.StartCore(item);
		}

		// Token: 0x06004154 RID: 16724 RVA: 0x00119F84 File Offset: 0x00118184
		private void StartCore(ToolStripMenuItem item)
		{
			if (item != this.CurrentItem)
			{
				this.Cancel(this.CurrentItem);
			}
			this.CurrentItem = item;
			if (item != null)
			{
				this.CurrentItem = item;
				this.autoMenuExpandTimer.Interval = (item.IsOnDropDown ? this.slowShow : this.quickShow);
				this.autoMenuExpandTimer.Enabled = true;
			}
		}

		// Token: 0x06004155 RID: 16725 RVA: 0x00119FE4 File Offset: 0x001181E4
		public void Transition(ToolStripMenuItem fromItem, ToolStripMenuItem toItem)
		{
			if (toItem == null && this.InTransition)
			{
				this.Cancel();
				this.EndTransition(true);
				return;
			}
			if (this.fromItem != fromItem)
			{
				this.fromItem = fromItem;
				this.CancelCore();
				this.StartCore(toItem);
			}
			this.CurrentItem = toItem;
			this.InTransition = true;
		}

		// Token: 0x06004156 RID: 16726 RVA: 0x0011A035 File Offset: 0x00118235
		public void Cancel()
		{
			if (this.InTransition)
			{
				return;
			}
			this.CancelCore();
		}

		// Token: 0x06004157 RID: 16727 RVA: 0x0011A046 File Offset: 0x00118246
		public void Cancel(ToolStripMenuItem item)
		{
			if (this.InTransition)
			{
				return;
			}
			if (item == this.CurrentItem)
			{
				this.CancelCore();
			}
		}

		// Token: 0x06004158 RID: 16728 RVA: 0x0011A060 File Offset: 0x00118260
		private void CancelCore()
		{
			this.autoMenuExpandTimer.Enabled = false;
			this.CurrentItem = null;
		}

		// Token: 0x06004159 RID: 16729 RVA: 0x0011A078 File Offset: 0x00118278
		private void EndTransition(bool forceClose)
		{
			ToolStripMenuItem toolStripMenuItem = this.fromItem;
			this.fromItem = null;
			if (this.InTransition)
			{
				this.InTransition = false;
				bool flag = forceClose || (this.CurrentItem != null && this.CurrentItem != toolStripMenuItem && this.CurrentItem.Selected);
				if (flag && toolStripMenuItem != null && toolStripMenuItem.HasDropDownItems)
				{
					toolStripMenuItem.HideDropDown();
				}
			}
		}

		// Token: 0x0600415A RID: 16730 RVA: 0x0011A0DC File Offset: 0x001182DC
		internal void HandleToolStripMouseLeave(ToolStrip toolStrip)
		{
			if (this.InTransition && toolStrip == this.fromItem.ParentInternal)
			{
				if (this.CurrentItem != null)
				{
					this.CurrentItem.Select();
					return;
				}
			}
			else if (toolStrip.IsDropDown && toolStrip.ActiveDropDowns.Count > 0)
			{
				ToolStripDropDown toolStripDropDown = toolStrip.ActiveDropDowns[0] as ToolStripDropDown;
				ToolStripMenuItem toolStripMenuItem = (toolStripDropDown == null) ? null : (toolStripDropDown.OwnerItem as ToolStripMenuItem);
				if (toolStripMenuItem != null && toolStripMenuItem.Pressed)
				{
					toolStripMenuItem.Select();
				}
			}
		}

		// Token: 0x0600415B RID: 16731 RVA: 0x0011A160 File Offset: 0x00118360
		private void OnTick(object sender, EventArgs e)
		{
			this.autoMenuExpandTimer.Enabled = false;
			if (this.CurrentItem == null)
			{
				return;
			}
			this.EndTransition(false);
			if (this.CurrentItem != null && !this.CurrentItem.IsDisposed && this.CurrentItem.Selected && this.CurrentItem.Enabled && ToolStripManager.ModalMenuFilter.InMenuMode)
			{
				this.CurrentItem.OnMenuAutoExpand();
			}
		}

		// Token: 0x04002511 RID: 9489
		private Timer autoMenuExpandTimer = new Timer();

		// Token: 0x04002512 RID: 9490
		private ToolStripMenuItem currentItem;

		// Token: 0x04002513 RID: 9491
		private ToolStripMenuItem fromItem;

		// Token: 0x04002514 RID: 9492
		private bool inTransition;

		// Token: 0x04002515 RID: 9493
		private int quickShow = 1;

		// Token: 0x04002516 RID: 9494
		private int slowShow;
	}
}
