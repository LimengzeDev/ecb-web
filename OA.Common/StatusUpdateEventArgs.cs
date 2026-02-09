using System;

namespace OA.Common
{
	// Token: 0x0200002A RID: 42
	public class StatusUpdateEventArgs : EventArgs
	{
		// Token: 0x060000FD RID: 253 RVA: 0x00006809 File Offset: 0x00004A09
		public StatusUpdateEventArgs(int got, int total)
		{
			this.bytesGot = got;
			this.bytesTotal = total;
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000FE RID: 254 RVA: 0x0000681F File Offset: 0x00004A1F
		public int BytesGot
		{
			get
			{
				return this.bytesGot;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000FF RID: 255 RVA: 0x00006827 File Offset: 0x00004A27
		public int BytesTotal
		{
			get
			{
				return this.bytesTotal;
			}
		}

		// Token: 0x040000CB RID: 203
		private readonly int bytesGot;

		// Token: 0x040000CC RID: 204
		private readonly int bytesTotal;
	}
}
