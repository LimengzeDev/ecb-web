using System;

namespace System.Windows.Forms
{
	// Token: 0x02000216 RID: 534
	public class DateBoldEventArgs : EventArgs
	{
		// Token: 0x0600207A RID: 8314 RVA: 0x000A295C File Offset: 0x000A0B5C
		internal DateBoldEventArgs(DateTime start, int size)
		{
			this.startDate = start;
			this.size = size;
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x0600207B RID: 8315 RVA: 0x000A2972 File Offset: 0x000A0B72
		public DateTime StartDate
		{
			get
			{
				return this.startDate;
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x0600207C RID: 8316 RVA: 0x000A297A File Offset: 0x000A0B7A
		public int Size
		{
			get
			{
				return this.size;
			}
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x0600207D RID: 8317 RVA: 0x000A2982 File Offset: 0x000A0B82
		// (set) Token: 0x0600207E RID: 8318 RVA: 0x000A298A File Offset: 0x000A0B8A
		public int[] DaysToBold
		{
			get
			{
				return this.daysToBold;
			}
			set
			{
				this.daysToBold = value;
			}
		}

		// Token: 0x04000DFE RID: 3582
		private readonly DateTime startDate;

		// Token: 0x04000DFF RID: 3583
		private readonly int size;

		// Token: 0x04000E00 RID: 3584
		private int[] daysToBold;
	}
}
