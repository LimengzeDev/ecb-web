using System;

namespace YunEdu.Common.Rss
{
	// Token: 0x02000048 RID: 72
	[Serializable]
	public class Channel
	{
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600028A RID: 650 RVA: 0x0001A4A0 File Offset: 0x000194A0
		// (set) Token: 0x0600028B RID: 651 RVA: 0x0001A4B8 File Offset: 0x000194B8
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

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600028C RID: 652 RVA: 0x0001A4C8 File Offset: 0x000194C8
		// (set) Token: 0x0600028D RID: 653 RVA: 0x0001A4E0 File Offset: 0x000194E0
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

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600028E RID: 654 RVA: 0x0001A4F0 File Offset: 0x000194F0
		// (set) Token: 0x0600028F RID: 655 RVA: 0x0001A508 File Offset: 0x00019508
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

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000290 RID: 656 RVA: 0x0001A518 File Offset: 0x00019518
		// (set) Token: 0x06000291 RID: 657 RVA: 0x0001A530 File Offset: 0x00019530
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

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0001A540 File Offset: 0x00019540
		public ItemCollection Items
		{
			get
			{
				return this.items;
			}
		}

		// Token: 0x040000A6 RID: 166
		private string _title;

		// Token: 0x040000A7 RID: 167
		private string _link;

		// Token: 0x040000A8 RID: 168
		private string _description;

		// Token: 0x040000A9 RID: 169
		private string _category;

		// Token: 0x040000AA RID: 170
		private ItemCollection items = new ItemCollection();
	}
}
