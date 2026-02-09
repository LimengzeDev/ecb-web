using System;

namespace YunEdu.Common.Rss
{
	// Token: 0x0200004A RID: 74
	public class Item
	{
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600029E RID: 670 RVA: 0x0001A8D8 File Offset: 0x000198D8
		// (set) Token: 0x0600029F RID: 671 RVA: 0x0001A8F0 File Offset: 0x000198F0
		public string title
		{
			get
			{
				return this._title;
			}
			set
			{
				this._title = value.ToString();
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0001A900 File Offset: 0x00019900
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x0001A918 File Offset: 0x00019918
		public string link
		{
			get
			{
				return this._link;
			}
			set
			{
				this._link = value.ToString();
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x0001A928 File Offset: 0x00019928
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x0001A940 File Offset: 0x00019940
		public string description
		{
			get
			{
				return this._description;
			}
			set
			{
				this._description = value.ToString();
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x0001A950 File Offset: 0x00019950
		// (set) Token: 0x060002A5 RID: 677 RVA: 0x0001A968 File Offset: 0x00019968
		public string category
		{
			get
			{
				return this._category;
			}
			set
			{
				this._category = value.ToString();
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x0001A978 File Offset: 0x00019978
		// (set) Token: 0x060002A7 RID: 679 RVA: 0x0001A990 File Offset: 0x00019990
		public string pubDate
		{
			get
			{
				return this._pubDate;
			}
			set
			{
				this._pubDate = this.C_Date(value);
			}
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0001A9A0 File Offset: 0x000199A0
		private string C_Date(string input)
		{
			DateTime dateTime;
			try
			{
				dateTime = Convert.ToDateTime(input);
			}
			catch
			{
				dateTime = DateTime.Now;
			}
			return dateTime.ToString();
		}

		// Token: 0x040000AF RID: 175
		private string _title;

		// Token: 0x040000B0 RID: 176
		private string _link;

		// Token: 0x040000B1 RID: 177
		private string _description;

		// Token: 0x040000B2 RID: 178
		private string _pubDate;

		// Token: 0x040000B3 RID: 179
		private string _category;
	}
}
