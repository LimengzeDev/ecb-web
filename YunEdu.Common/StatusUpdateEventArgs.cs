using System;

namespace YunEdu.Common
{
	// Token: 0x0200002D RID: 45
	public class StatusUpdateEventArgs : EventArgs
	{
		// Token: 0x0600018C RID: 396 RVA: 0x0001053F File Offset: 0x0000F53F
		public StatusUpdateEventArgs(int got, int total)
		{
			this.bytesGot = got;
			this.bytesTotal = total;
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00010558 File Offset: 0x0000F558
		public int BytesGot
		{
			get
			{
				return this.bytesGot;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00010570 File Offset: 0x0000F570
		public int BytesTotal
		{
			get
			{
				return this.bytesTotal;
			}
		}

		// Token: 0x0400008A RID: 138
		private readonly int bytesGot;

		// Token: 0x0400008B RID: 139
		private readonly int bytesTotal;
	}
}
