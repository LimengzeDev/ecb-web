using System;

namespace ClassBrand.Model
{
	// Token: 0x0200000F RID: 15
	[Serializable]
	public class ecb_welcome_message
	{
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00003078 File Offset: 0x00001278
		// (set) Token: 0x060000EB RID: 235 RVA: 0x0000306B File Offset: 0x0000126B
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

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060000EE RID: 238 RVA: 0x0000309C File Offset: 0x0000129C
		// (set) Token: 0x060000ED RID: 237 RVA: 0x00003090 File Offset: 0x00001290
		public int? CoumnId
		{
			get
			{
				return this._coumnid;
			}
			set
			{
				this._coumnid = value;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x000030C0 File Offset: 0x000012C0
		// (set) Token: 0x060000EF RID: 239 RVA: 0x000030B4 File Offset: 0x000012B4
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

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x000030E4 File Offset: 0x000012E4
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x000030D8 File Offset: 0x000012D8
		public string MessageContent
		{
			get
			{
				return this._messagecontent;
			}
			set
			{
				this._messagecontent = value;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x00003108 File Offset: 0x00001308
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x000030FC File Offset: 0x000012FC
		public int? IsEnable
		{
			get
			{
				return this._isenable;
			}
			set
			{
				this._isenable = value;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x0000312C File Offset: 0x0000132C
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x00003120 File Offset: 0x00001320
		public DateTime? StarTime
		{
			get
			{
				return this._startime;
			}
			set
			{
				this._startime = value;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x00003150 File Offset: 0x00001350
		// (set) Token: 0x060000F7 RID: 247 RVA: 0x00003144 File Offset: 0x00001344
		public DateTime? EndTime
		{
			get
			{
				return this._endtime;
			}
			set
			{
				this._endtime = value;
			}
		}

		// Token: 0x0400006F RID: 111
		private Guid _id;

		// Token: 0x04000070 RID: 112
		private int? _coumnid;

		// Token: 0x04000071 RID: 113
		private string _columnpath;

		// Token: 0x04000072 RID: 114
		private string _messagecontent;

		// Token: 0x04000073 RID: 115
		private int? _isenable;

		// Token: 0x04000074 RID: 116
		private DateTime? _startime;

		// Token: 0x04000075 RID: 117
		private DateTime? _endtime;
	}
}
