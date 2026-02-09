using System;

namespace VRK.Controls
{
	// Token: 0x02000002 RID: 2
	public class CloudItem
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public CloudItem()
		{
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000205B File Offset: 0x0000025B
		public CloudItem(string text, double weight)
		{
			this._text = text;
			this._weight = weight;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002074 File Offset: 0x00000274
		public CloudItem(string text, double weight, string href) : this(text, weight)
		{
			this._href = href;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002088 File Offset: 0x00000288
		public CloudItem(string text, double weight, string href, string title) : this(text, weight, href)
		{
			this._title = title;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000005 RID: 5 RVA: 0x000020A0 File Offset: 0x000002A0
		// (set) Token: 0x06000006 RID: 6 RVA: 0x000020B8 File Offset: 0x000002B8
		public string Text
		{
			get
			{
				return this._text;
			}
			set
			{
				this._text = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000007 RID: 7 RVA: 0x000020C4 File Offset: 0x000002C4
		// (set) Token: 0x06000008 RID: 8 RVA: 0x000020DC File Offset: 0x000002DC
		public string Href
		{
			get
			{
				return this._href;
			}
			set
			{
				this._href = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000020E8 File Offset: 0x000002E8
		// (set) Token: 0x0600000A RID: 10 RVA: 0x00002100 File Offset: 0x00000300
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				this._title = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000B RID: 11 RVA: 0x0000210C File Offset: 0x0000030C
		// (set) Token: 0x0600000C RID: 12 RVA: 0x00002124 File Offset: 0x00000324
		public double Weight
		{
			get
			{
				return this._weight;
			}
			set
			{
				this._weight = value;
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002130 File Offset: 0x00000330
		private bool ShouldSerializeWeight()
		{
			return this._weight != 0.0;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002158 File Offset: 0x00000358
		private bool ShouldSerializeTitle()
		{
			return !string.IsNullOrEmpty(this._title);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002178 File Offset: 0x00000378
		private bool ShouldSerializeText()
		{
			return !string.IsNullOrEmpty(this._text);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002198 File Offset: 0x00000398
		private bool ShouldSerializeHref()
		{
			return !string.IsNullOrEmpty(this._href);
		}

		// Token: 0x04000001 RID: 1
		private string _text;

		// Token: 0x04000002 RID: 2
		private string _href;

		// Token: 0x04000003 RID: 3
		private string _title;

		// Token: 0x04000004 RID: 4
		private double _weight;
	}
}
