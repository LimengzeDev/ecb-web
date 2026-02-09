using System;

namespace ClassBrand.Model
{
	// Token: 0x02000008 RID: 8
	[Serializable]
	public class ecb_news
	{
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00002790 File Offset: 0x00000990
		// (set) Token: 0x0600006A RID: 106 RVA: 0x00002785 File Offset: 0x00000985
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

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600006D RID: 109 RVA: 0x000027B4 File Offset: 0x000009B4
		// (set) Token: 0x0600006C RID: 108 RVA: 0x000027A8 File Offset: 0x000009A8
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

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600006F RID: 111 RVA: 0x000027D8 File Offset: 0x000009D8
		// (set) Token: 0x0600006E RID: 110 RVA: 0x000027CC File Offset: 0x000009CC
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

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000071 RID: 113 RVA: 0x000027FC File Offset: 0x000009FC
		// (set) Token: 0x06000070 RID: 112 RVA: 0x000027F0 File Offset: 0x000009F0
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

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00002820 File Offset: 0x00000A20
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00002814 File Offset: 0x00000A14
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

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00002844 File Offset: 0x00000A44
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00002838 File Offset: 0x00000A38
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

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00002868 File Offset: 0x00000A68
		// (set) Token: 0x06000076 RID: 118 RVA: 0x0000285C File Offset: 0x00000A5C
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

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000079 RID: 121 RVA: 0x0000288C File Offset: 0x00000A8C
		// (set) Token: 0x06000078 RID: 120 RVA: 0x00002880 File Offset: 0x00000A80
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

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600007B RID: 123 RVA: 0x000028B0 File Offset: 0x00000AB0
		// (set) Token: 0x0600007A RID: 122 RVA: 0x000028A4 File Offset: 0x00000AA4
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

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600007D RID: 125 RVA: 0x000028D4 File Offset: 0x00000AD4
		// (set) Token: 0x0600007C RID: 124 RVA: 0x000028C8 File Offset: 0x00000AC8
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

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600007F RID: 127 RVA: 0x000028F8 File Offset: 0x00000AF8
		// (set) Token: 0x0600007E RID: 126 RVA: 0x000028EC File Offset: 0x00000AEC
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

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000081 RID: 129 RVA: 0x0000291C File Offset: 0x00000B1C
		// (set) Token: 0x06000080 RID: 128 RVA: 0x00002910 File Offset: 0x00000B10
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

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00002940 File Offset: 0x00000B40
		// (set) Token: 0x06000082 RID: 130 RVA: 0x00002934 File Offset: 0x00000B34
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

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00002964 File Offset: 0x00000B64
		// (set) Token: 0x06000084 RID: 132 RVA: 0x00002958 File Offset: 0x00000B58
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

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00002988 File Offset: 0x00000B88
		// (set) Token: 0x06000086 RID: 134 RVA: 0x0000297C File Offset: 0x00000B7C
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

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000089 RID: 137 RVA: 0x000029AC File Offset: 0x00000BAC
		// (set) Token: 0x06000088 RID: 136 RVA: 0x000029A0 File Offset: 0x00000BA0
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

		// Token: 0x04000032 RID: 50
		private Guid _id;

		// Token: 0x04000033 RID: 51
		private int _columnid;

		// Token: 0x04000034 RID: 52
		private string _columnpath;

		// Token: 0x04000035 RID: 53
		private int _categoryid;

		// Token: 0x04000036 RID: 54
		private string _imgurl;

		// Token: 0x04000037 RID: 55
		private string _title;

		// Token: 0x04000038 RID: 56
		private string _zhaiyao;

		// Token: 0x04000039 RID: 57
		private string _content;

		// Token: 0x0400003A RID: 58
		private Guid _author;

		// Token: 0x0400003B RID: 59
		private DateTime _addtime;

		// Token: 0x0400003C RID: 60
		private Guid _updateuser;

		// Token: 0x0400003D RID: 61
		private DateTime? _updatetime;

		// Token: 0x0400003E RID: 62
		private int _sort;

		// Token: 0x0400003F RID: 63
		private int _ispublish;

		// Token: 0x04000040 RID: 64
		private int _istop;

		// Token: 0x04000041 RID: 65
		private int _isslide;
	}
}
