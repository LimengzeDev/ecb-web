using System;

namespace System.Windows.Forms
{
	// Token: 0x020003A1 RID: 929
	internal class MouseHoverTimer : IDisposable
	{
		// Token: 0x06003BF6 RID: 15350 RVA: 0x00109E44 File Offset: 0x00108044
		public MouseHoverTimer()
		{
			int num = SystemInformation.MouseHoverTime;
			if (num == 0)
			{
				num = 400;
			}
			this.mouseHoverTimer.Interval = num;
			this.mouseHoverTimer.Tick += this.OnTick;
		}

		// Token: 0x06003BF7 RID: 15351 RVA: 0x00109E94 File Offset: 0x00108094
		public void Start(ToolStripItem item)
		{
			if (item != this.currentItem)
			{
				this.Cancel(this.currentItem);
			}
			this.currentItem = item;
			if (this.currentItem != null)
			{
				this.mouseHoverTimer.Enabled = true;
			}
		}

		// Token: 0x06003BF8 RID: 15352 RVA: 0x00109EC6 File Offset: 0x001080C6
		public void Cancel()
		{
			this.mouseHoverTimer.Enabled = false;
			this.currentItem = null;
		}

		// Token: 0x06003BF9 RID: 15353 RVA: 0x00109EDB File Offset: 0x001080DB
		public void Cancel(ToolStripItem item)
		{
			if (item == this.currentItem)
			{
				this.Cancel();
			}
		}

		// Token: 0x06003BFA RID: 15354 RVA: 0x00109EEC File Offset: 0x001080EC
		public void Dispose()
		{
			if (this.mouseHoverTimer != null)
			{
				this.Cancel();
				this.mouseHoverTimer.Dispose();
				this.mouseHoverTimer = null;
			}
		}

		// Token: 0x06003BFB RID: 15355 RVA: 0x00109F0E File Offset: 0x0010810E
		private void OnTick(object sender, EventArgs e)
		{
			this.mouseHoverTimer.Enabled = false;
			if (this.currentItem != null && !this.currentItem.IsDisposed)
			{
				this.currentItem.FireEvent(EventArgs.Empty, ToolStripItemEventType.MouseHover);
			}
		}

		// Token: 0x0400238C RID: 9100
		private Timer mouseHoverTimer = new Timer();

		// Token: 0x0400238D RID: 9101
		private const int SPI_GETMOUSEHOVERTIME_WIN9X = 400;

		// Token: 0x0400238E RID: 9102
		private ToolStripItem currentItem;
	}
}
