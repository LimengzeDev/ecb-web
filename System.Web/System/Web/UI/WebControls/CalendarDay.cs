using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200038D RID: 909
	public class CalendarDay
	{
		// Token: 0x06002A99 RID: 10905 RVA: 0x0008AC8D File Offset: 0x00088E8D
		public CalendarDay(DateTime date, bool isWeekend, bool isToday, bool isSelected, bool isOtherMonth, string dayNumberText)
		{
			this.date = date;
			this.isWeekend = isWeekend;
			this.isToday = isToday;
			this.isOtherMonth = isOtherMonth;
			this.isSelected = isSelected;
			this.dayNumberText = dayNumberText;
		}

		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x06002A9A RID: 10906 RVA: 0x0008ACC2 File Offset: 0x00088EC2
		public DateTime Date
		{
			get
			{
				return this.date;
			}
		}

		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x06002A9B RID: 10907 RVA: 0x0008ACCA File Offset: 0x00088ECA
		public string DayNumberText
		{
			get
			{
				return this.dayNumberText;
			}
		}

		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x06002A9C RID: 10908 RVA: 0x0008ACD2 File Offset: 0x00088ED2
		public bool IsOtherMonth
		{
			get
			{
				return this.isOtherMonth;
			}
		}

		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x06002A9D RID: 10909 RVA: 0x0008ACDA File Offset: 0x00088EDA
		// (set) Token: 0x06002A9E RID: 10910 RVA: 0x0008ACE2 File Offset: 0x00088EE2
		public bool IsSelectable
		{
			get
			{
				return this.isSelectable;
			}
			set
			{
				this.isSelectable = value;
			}
		}

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x06002A9F RID: 10911 RVA: 0x0008ACEB File Offset: 0x00088EEB
		public bool IsSelected
		{
			get
			{
				return this.isSelected;
			}
		}

		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x06002AA0 RID: 10912 RVA: 0x0008ACF3 File Offset: 0x00088EF3
		public bool IsToday
		{
			get
			{
				return this.isToday;
			}
		}

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x06002AA1 RID: 10913 RVA: 0x0008ACFB File Offset: 0x00088EFB
		public bool IsWeekend
		{
			get
			{
				return this.isWeekend;
			}
		}

		// Token: 0x04001EBC RID: 7868
		private DateTime date;

		// Token: 0x04001EBD RID: 7869
		private bool isSelectable;

		// Token: 0x04001EBE RID: 7870
		private bool isToday;

		// Token: 0x04001EBF RID: 7871
		private bool isWeekend;

		// Token: 0x04001EC0 RID: 7872
		private bool isOtherMonth;

		// Token: 0x04001EC1 RID: 7873
		private bool isSelected;

		// Token: 0x04001EC2 RID: 7874
		private string dayNumberText;
	}
}
