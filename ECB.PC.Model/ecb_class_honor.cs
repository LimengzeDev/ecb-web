using System;

namespace ECB.PC.Model
{
	// Token: 0x0200000F RID: 15
	[Serializable]
	public class ecb_class_honor
	{
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000124 RID: 292 RVA: 0x000033A8 File Offset: 0x000015A8
		// (set) Token: 0x06000123 RID: 291 RVA: 0x0000339C File Offset: 0x0000159C
		public Guid ID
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

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000126 RID: 294 RVA: 0x000033CC File Offset: 0x000015CC
		// (set) Token: 0x06000125 RID: 293 RVA: 0x000033C0 File Offset: 0x000015C0
		public int? ColumnID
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

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000128 RID: 296 RVA: 0x000033F0 File Offset: 0x000015F0
		// (set) Token: 0x06000127 RID: 295 RVA: 0x000033E4 File Offset: 0x000015E4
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

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00003414 File Offset: 0x00001614
		// (set) Token: 0x06000129 RID: 297 RVA: 0x00003408 File Offset: 0x00001608
		public Guid ClassId
		{
			get
			{
				return this._classid;
			}
			set
			{
				this._classid = value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00003438 File Offset: 0x00001638
		// (set) Token: 0x0600012B RID: 299 RVA: 0x0000342C File Offset: 0x0000162C
		public string AwardsName
		{
			get
			{
				return this._awardsname;
			}
			set
			{
				this._awardsname = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600012E RID: 302 RVA: 0x0000345C File Offset: 0x0000165C
		// (set) Token: 0x0600012D RID: 301 RVA: 0x00003450 File Offset: 0x00001650
		public string TypeCode
		{
			get
			{
				return this._typecode;
			}
			set
			{
				this._typecode = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00003480 File Offset: 0x00001680
		// (set) Token: 0x0600012F RID: 303 RVA: 0x00003474 File Offset: 0x00001674
		public string LeveCode
		{
			get
			{
				return this._levecode;
			}
			set
			{
				this._levecode = value;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000132 RID: 306 RVA: 0x000034A4 File Offset: 0x000016A4
		// (set) Token: 0x06000131 RID: 305 RVA: 0x00003498 File Offset: 0x00001698
		public string RankCode
		{
			get
			{
				return this._rankcode;
			}
			set
			{
				this._rankcode = value;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000134 RID: 308 RVA: 0x000034C8 File Offset: 0x000016C8
		// (set) Token: 0x06000133 RID: 307 RVA: 0x000034BC File Offset: 0x000016BC
		public DateTime? AwardsDate
		{
			get
			{
				return this._awardsdate;
			}
			set
			{
				this._awardsdate = value;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000136 RID: 310 RVA: 0x000034EC File Offset: 0x000016EC
		// (set) Token: 0x06000135 RID: 309 RVA: 0x000034E0 File Offset: 0x000016E0
		public string AwardsDesc
		{
			get
			{
				return this._awardsdesc;
			}
			set
			{
				this._awardsdesc = value;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00003510 File Offset: 0x00001710
		// (set) Token: 0x06000137 RID: 311 RVA: 0x00003504 File Offset: 0x00001704
		public DateTime? CreatDate
		{
			get
			{
				return this._creatdate;
			}
			set
			{
				this._creatdate = value;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600013A RID: 314 RVA: 0x00003534 File Offset: 0x00001734
		// (set) Token: 0x06000139 RID: 313 RVA: 0x00003528 File Offset: 0x00001728
		public DateTime? LastEditDate
		{
			get
			{
				return this._lasteditdate;
			}
			set
			{
				this._lasteditdate = value;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00003558 File Offset: 0x00001758
		// (set) Token: 0x0600013B RID: 315 RVA: 0x0000354C File Offset: 0x0000174C
		public Guid LastEditBy
		{
			get
			{
				return this._lasteditby;
			}
			set
			{
				this._lasteditby = value;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600013E RID: 318 RVA: 0x0000357C File Offset: 0x0000177C
		// (set) Token: 0x0600013D RID: 317 RVA: 0x00003570 File Offset: 0x00001770
		public int? is_show
		{
			get
			{
				return this._is_show;
			}
			set
			{
				this._is_show = value;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000140 RID: 320 RVA: 0x000035A0 File Offset: 0x000017A0
		// (set) Token: 0x0600013F RID: 319 RVA: 0x00003594 File Offset: 0x00001794
		public int? is_top
		{
			get
			{
				return this._is_top;
			}
			set
			{
				this._is_top = value;
			}
		}

		// Token: 0x04000091 RID: 145
		private Guid _id;

		// Token: 0x04000092 RID: 146
		private int? _columnid;

		// Token: 0x04000093 RID: 147
		private string _columnpath;

		// Token: 0x04000094 RID: 148
		private Guid _classid;

		// Token: 0x04000095 RID: 149
		private string _awardsname;

		// Token: 0x04000096 RID: 150
		private string _typecode;

		// Token: 0x04000097 RID: 151
		private string _levecode;

		// Token: 0x04000098 RID: 152
		private string _rankcode;

		// Token: 0x04000099 RID: 153
		private DateTime? _awardsdate;

		// Token: 0x0400009A RID: 154
		private string _awardsdesc;

		// Token: 0x0400009B RID: 155
		private DateTime? _creatdate;

		// Token: 0x0400009C RID: 156
		private DateTime? _lasteditdate;

		// Token: 0x0400009D RID: 157
		private Guid _lasteditby;

		// Token: 0x0400009E RID: 158
		private int? _is_show;

		// Token: 0x0400009F RID: 159
		private int? _is_top;
	}
}
