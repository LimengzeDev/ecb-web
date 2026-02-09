using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x02000355 RID: 853
	[TypeConverter(typeof(SelectionRangeConverter))]
	public sealed class SelectionRange
	{
		// Token: 0x06003526 RID: 13606 RVA: 0x000F23FC File Offset: 0x000F05FC
		public SelectionRange()
		{
		}

		// Token: 0x06003527 RID: 13607 RVA: 0x000F2438 File Offset: 0x000F0638
		public SelectionRange(DateTime lower, DateTime upper)
		{
			if (lower < upper)
			{
				this.start = lower.Date;
				this.end = upper.Date;
				return;
			}
			this.start = upper.Date;
			this.end = lower.Date;
		}

		// Token: 0x06003528 RID: 13608 RVA: 0x000F24B0 File Offset: 0x000F06B0
		public SelectionRange(SelectionRange range)
		{
			this.start = range.start;
			this.end = range.end;
		}

		// Token: 0x17000CF9 RID: 3321
		// (get) Token: 0x06003529 RID: 13609 RVA: 0x000F2501 File Offset: 0x000F0701
		// (set) Token: 0x0600352A RID: 13610 RVA: 0x000F2509 File Offset: 0x000F0709
		public DateTime End
		{
			get
			{
				return this.end;
			}
			set
			{
				this.end = value.Date;
			}
		}

		// Token: 0x17000CFA RID: 3322
		// (get) Token: 0x0600352B RID: 13611 RVA: 0x000F2518 File Offset: 0x000F0718
		// (set) Token: 0x0600352C RID: 13612 RVA: 0x000F2520 File Offset: 0x000F0720
		public DateTime Start
		{
			get
			{
				return this.start;
			}
			set
			{
				this.start = value.Date;
			}
		}

		// Token: 0x0600352D RID: 13613 RVA: 0x000F252F File Offset: 0x000F072F
		public override string ToString()
		{
			return "SelectionRange: Start: " + this.start.ToString() + ", End: " + this.end.ToString();
		}

		// Token: 0x040020B5 RID: 8373
		private DateTime start = DateTime.MinValue.Date;

		// Token: 0x040020B6 RID: 8374
		private DateTime end = DateTime.MaxValue.Date;
	}
}
