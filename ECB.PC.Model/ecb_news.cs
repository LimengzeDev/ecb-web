using System;

namespace ECB.PC.Model
{
	// Token: 0x0200001F RID: 31
	[Serializable]
	public class ecb_news
	{
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000260 RID: 608 RVA: 0x00004828 File Offset: 0x00002A28
		// (set) Token: 0x0600025F RID: 607 RVA: 0x0000481C File Offset: 0x00002A1C
		public Guid Id
		{
			get
			{
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000262 RID: 610 RVA: 0x0000484C File Offset: 0x00002A4C
		// (set) Token: 0x06000261 RID: 609 RVA: 0x00004840 File Offset: 0x00002A40
		public int ColumnId
		{
			get
			{
				return this._columnid;
			}
			set
			{
				this._columnid = value;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000264 RID: 612 RVA: 0x00004870 File Offset: 0x00002A70
		// (set) Token: 0x06000263 RID: 611 RVA: 0x00004864 File Offset: 0x00002A64
		public string ColumnPath
		{
			get
			{
				return this._columnpath;
			}
			set
			{
				this._columnpath = value;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000266 RID: 614 RVA: 0x00004894 File Offset: 0x00002A94
		// (set) Token: 0x06000265 RID: 613 RVA: 0x00004888 File Offset: 0x00002A88
		public int CategoryId
		{
			get
			{
				return this._categoryid;
			}
			set
			{
				this._categoryid = value;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000268 RID: 616 RVA: 0x000048B8 File Offset: 0x00002AB8
		// (set) Token: 0x06000267 RID: 615 RVA: 0x000048AC File Offset: 0x00002AAC
		public string ImgUrl
		{
			get
			{
				return this._imgurl;
			}
			set
			{
				this._imgurl = value;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600026A RID: 618 RVA: 0x000048DC File Offset: 0x00002ADC
		// (set) Token: 0x06000269 RID: 617 RVA: 0x000048D0 File Offset: 0x00002AD0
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

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600026C RID: 620 RVA: 0x00004900 File Offset: 0x00002B00
		// (set) Token: 0x0600026B RID: 619 RVA: 0x000048F4 File Offset: 0x00002AF4
		public string ZhaiYao
		{
			get
			{
				return this._zhaiyao;
			}
			set
			{
				this._zhaiyao = value;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600026E RID: 622 RVA: 0x00004924 File Offset: 0x00002B24
		// (set) Token: 0x0600026D RID: 621 RVA: 0x00004918 File Offset: 0x00002B18
		public string Content
		{
			get
			{
				return this._content;
			}
			set
			{
				this._content = value;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000270 RID: 624 RVA: 0x00004948 File Offset: 0x00002B48
		// (set) Token: 0x0600026F RID: 623 RVA: 0x0000493C File Offset: 0x00002B3C
		public Guid Author
		{
			get
			{
				return this._author;
			}
			set
			{
				this._author = value;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000272 RID: 626 RVA: 0x0000496C File Offset: 0x00002B6C
		// (set) Token: 0x06000271 RID: 625 RVA: 0x00004960 File Offset: 0x00002B60
		public DateTime AddTime
		{
			get
			{
				return this._addtime;
			}
			set
			{
				this._addtime = value;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000274 RID: 628 RVA: 0x00004990 File Offset: 0x00002B90
		// (set) Token: 0x06000273 RID: 627 RVA: 0x00004984 File Offset: 0x00002B84
		public Guid UpdateUser
		{
			get
			{
				return this._updateuser;
			}
			set
			{
				this._updateuser = value;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000276 RID: 630 RVA: 0x000049B4 File Offset: 0x00002BB4
		// (set) Token: 0x06000275 RID: 629 RVA: 0x000049A8 File Offset: 0x00002BA8
		public DateTime? UpdateTime
		{
			get
			{
				return this._updatetime;
			}
			set
			{
				this._updatetime = value;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000278 RID: 632 RVA: 0x000049D8 File Offset: 0x00002BD8
		// (set) Token: 0x06000277 RID: 631 RVA: 0x000049CC File Offset: 0x00002BCC
		public int Sort
		{
			get
			{
				return this._sort;
			}
			set
			{
				this._sort = value;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600027A RID: 634 RVA: 0x000049FC File Offset: 0x00002BFC
		// (set) Token: 0x06000279 RID: 633 RVA: 0x000049F0 File Offset: 0x00002BF0
		public int IsPublish
		{
			get
			{
				return this._ispublish;
			}
			set
			{
				this._ispublish = value;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600027C RID: 636 RVA: 0x00004A20 File Offset: 0x00002C20
		// (set) Token: 0x0600027B RID: 635 RVA: 0x00004A14 File Offset: 0x00002C14
		public int IsTop
		{
			get
			{
				return this._istop;
			}
			set
			{
				this._istop = value;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600027E RID: 638 RVA: 0x00004A44 File Offset: 0x00002C44
		// (set) Token: 0x0600027D RID: 637 RVA: 0x00004A38 File Offset: 0x00002C38
		public int IsSlide
		{
			get
			{
				return this._isslide;
			}
			set
			{
				this._isslide = value;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000280 RID: 640 RVA: 0x00004A68 File Offset: 0x00002C68
		// (set) Token: 0x0600027F RID: 639 RVA: 0x00004A5C File Offset: 0x00002C5C
		public int IsShowECB
		{
			get
			{
				return this._isshowecb;
			}
			set
			{
				this._isshowecb = value;
			}
		}

		// Token: 0x04000127 RID: 295
		private Guid _id;

		// Token: 0x04000128 RID: 296
		private int _columnid;

		// Token: 0x04000129 RID: 297
		private string _columnpath;

		// Token: 0x0400012A RID: 298
		private int _categoryid;

		// Token: 0x0400012B RID: 299
		private string _imgurl;

		// Token: 0x0400012C RID: 300
		private string _title;

		// Token: 0x0400012D RID: 301
		private string _zhaiyao;

		// Token: 0x0400012E RID: 302
		private string _content;

		// Token: 0x0400012F RID: 303
		private Guid _author;

		// Token: 0x04000130 RID: 304
		private DateTime _addtime;

		// Token: 0x04000131 RID: 305
		private Guid _updateuser;

		// Token: 0x04000132 RID: 306
		private DateTime? _updatetime;

		// Token: 0x04000133 RID: 307
		private int _sort;

		// Token: 0x04000134 RID: 308
		private int _ispublish;

		// Token: 0x04000135 RID: 309
		private int _istop;

		// Token: 0x04000136 RID: 310
		private int _isslide;

		// Token: 0x04000137 RID: 311
		private int _isshowecb;
	}
}
