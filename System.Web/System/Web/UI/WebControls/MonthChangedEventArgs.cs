using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200047E RID: 1150
	public class MonthChangedEventArgs
	{
		// Token: 0x06003916 RID: 14614 RVA: 0x000B9BAC File Offset: 0x000B7DAC
		public MonthChangedEventArgs(DateTime newDate, DateTime previousDate)
		{
			this.newDate = newDate;
			this.previousDate = previousDate;
		}

		// Token: 0x170010A5 RID: 4261
		// (get) Token: 0x06003917 RID: 14615 RVA: 0x000B9BC2 File Offset: 0x000B7DC2
		public DateTime NewDate
		{
			get
			{
				return this.newDate;
			}
		}

		// Token: 0x170010A6 RID: 4262
		// (get) Token: 0x06003918 RID: 14616 RVA: 0x000B9BCA File Offset: 0x000B7DCA
		public DateTime PreviousDate
		{
			get
			{
				return this.previousDate;
			}
		}

		// Token: 0x040022A3 RID: 8867
		private DateTime newDate;

		// Token: 0x040022A4 RID: 8868
		private DateTime previousDate;
	}
}
