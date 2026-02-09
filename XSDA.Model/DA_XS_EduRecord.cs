using System;

namespace XSDA.Model
{
	// Token: 0x0200000D RID: 13
	[Serializable]
	public class DA_XS_EduRecord
	{
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00002824 File Offset: 0x00000A24
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x0000281B File Offset: 0x00000A1B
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

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00002835 File Offset: 0x00000A35
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x0000282C File Offset: 0x00000A2C
		public int? SchoolColumnId
		{
			get
			{
				return this._schoolcolumnid;
			}
			set
			{
				this._schoolcolumnid = value;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00002846 File Offset: 0x00000A46
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x0000283D File Offset: 0x00000A3D
		public string SchoolColumnPath
		{
			get
			{
				return this._schoolcolumnpath;
			}
			set
			{
				this._schoolcolumnpath = value;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00002857 File Offset: 0x00000A57
		// (set) Token: 0x060000EA RID: 234 RVA: 0x0000284E File Offset: 0x00000A4E
		public string SchoolYear
		{
			get
			{
				return this._schoolyear;
			}
			set
			{
				this._schoolyear = value;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00002868 File Offset: 0x00000A68
		// (set) Token: 0x060000EC RID: 236 RVA: 0x0000285F File Offset: 0x00000A5F
		public Guid TermId
		{
			get
			{
				return this._termid;
			}
			set
			{
				this._termid = value;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00002879 File Offset: 0x00000A79
		// (set) Token: 0x060000EE RID: 238 RVA: 0x00002870 File Offset: 0x00000A70
		public Guid GradeId
		{
			get
			{
				return this._gradeid;
			}
			set
			{
				this._gradeid = value;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x0000288A File Offset: 0x00000A8A
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x00002881 File Offset: 0x00000A81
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

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x0000289B File Offset: 0x00000A9B
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x00002892 File Offset: 0x00000A92
		public int? WeekNum
		{
			get
			{
				return this._weeknum;
			}
			set
			{
				this._weeknum = value;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x000028AC File Offset: 0x00000AAC
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x000028A3 File Offset: 0x00000AA3
		public string Theme
		{
			get
			{
				return this._theme;
			}
			set
			{
				this._theme = value;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x000028BD File Offset: 0x00000ABD
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x000028B4 File Offset: 0x00000AB4
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				this._description = value;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x000028CE File Offset: 0x00000ACE
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x000028C5 File Offset: 0x00000AC5
		public DateTime? CreateTime
		{
			get
			{
				return this._createtime;
			}
			set
			{
				this._createtime = value;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060000FB RID: 251 RVA: 0x000028DF File Offset: 0x00000ADF
		// (set) Token: 0x060000FA RID: 250 RVA: 0x000028D6 File Offset: 0x00000AD6
		public Guid CreatorUserId
		{
			get
			{
				return this._creatoruserid;
			}
			set
			{
				this._creatoruserid = value;
			}
		}

		// Token: 0x0400006C RID: 108
		private Guid _id;

		// Token: 0x0400006D RID: 109
		private int? _schoolcolumnid;

		// Token: 0x0400006E RID: 110
		private string _schoolcolumnpath;

		// Token: 0x0400006F RID: 111
		private string _schoolyear;

		// Token: 0x04000070 RID: 112
		private Guid _termid;

		// Token: 0x04000071 RID: 113
		private Guid _gradeid;

		// Token: 0x04000072 RID: 114
		private Guid _classid;

		// Token: 0x04000073 RID: 115
		private int? _weeknum;

		// Token: 0x04000074 RID: 116
		private string _theme;

		// Token: 0x04000075 RID: 117
		private string _description;

		// Token: 0x04000076 RID: 118
		private DateTime? _createtime;

		// Token: 0x04000077 RID: 119
		private Guid _creatoruserid;
	}
}
