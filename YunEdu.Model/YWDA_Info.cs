using System;

namespace YunEdu.Model
{
	// Token: 0x020000A4 RID: 164
	[Serializable]
	public class YWDA_Info
	{
		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x060012E9 RID: 4841 RVA: 0x0000C1FA File Offset: 0x0000B1FA
		// (set) Token: 0x060012E8 RID: 4840 RVA: 0x0000C1F1 File Offset: 0x0000B1F1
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

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x060012EB RID: 4843 RVA: 0x0000C20B File Offset: 0x0000B20B
		// (set) Token: 0x060012EA RID: 4842 RVA: 0x0000C202 File Offset: 0x0000B202
		public int? ProjectId
		{
			get
			{
				return this._projectid;
			}
			set
			{
				this._projectid = value;
			}
		}

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x060012ED RID: 4845 RVA: 0x0000C21C File Offset: 0x0000B21C
		// (set) Token: 0x060012EC RID: 4844 RVA: 0x0000C213 File Offset: 0x0000B213
		public string ProjectValue
		{
			get
			{
				return this._projectvalue;
			}
			set
			{
				this._projectvalue = value;
			}
		}

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x060012EF RID: 4847 RVA: 0x0000C22D File Offset: 0x0000B22D
		// (set) Token: 0x060012EE RID: 4846 RVA: 0x0000C224 File Offset: 0x0000B224
		public Guid Group
		{
			get
			{
				return this._group;
			}
			set
			{
				this._group = value;
			}
		}

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x060012F1 RID: 4849 RVA: 0x0000C23E File Offset: 0x0000B23E
		// (set) Token: 0x060012F0 RID: 4848 RVA: 0x0000C235 File Offset: 0x0000B235
		public Guid UserId
		{
			get
			{
				return this._userid;
			}
			set
			{
				this._userid = value;
			}
		}

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x060012F3 RID: 4851 RVA: 0x0000C24F File Offset: 0x0000B24F
		// (set) Token: 0x060012F2 RID: 4850 RVA: 0x0000C246 File Offset: 0x0000B246
		public string Cname
		{
			get
			{
				return this._cname;
			}
			set
			{
				this._cname = value;
			}
		}

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x060012F5 RID: 4853 RVA: 0x0000C260 File Offset: 0x0000B260
		// (set) Token: 0x060012F4 RID: 4852 RVA: 0x0000C257 File Offset: 0x0000B257
		public DateTime? RecordDate
		{
			get
			{
				return this._recorddate;
			}
			set
			{
				this._recorddate = value;
			}
		}

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x060012F7 RID: 4855 RVA: 0x0000C271 File Offset: 0x0000B271
		// (set) Token: 0x060012F6 RID: 4854 RVA: 0x0000C268 File Offset: 0x0000B268
		public int? ColumnId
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

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x060012F9 RID: 4857 RVA: 0x0000C282 File Offset: 0x0000B282
		// (set) Token: 0x060012F8 RID: 4856 RVA: 0x0000C279 File Offset: 0x0000B279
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

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x060012FB RID: 4859 RVA: 0x0000C293 File Offset: 0x0000B293
		// (set) Token: 0x060012FA RID: 4858 RVA: 0x0000C28A File Offset: 0x0000B28A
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

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x060012FD RID: 4861 RVA: 0x0000C2A4 File Offset: 0x0000B2A4
		// (set) Token: 0x060012FC RID: 4860 RVA: 0x0000C29B File Offset: 0x0000B29B
		public Guid Creator
		{
			get
			{
				return this._creator;
			}
			set
			{
				this._creator = value;
			}
		}

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x060012FF RID: 4863 RVA: 0x0000C2B5 File Offset: 0x0000B2B5
		// (set) Token: 0x060012FE RID: 4862 RVA: 0x0000C2AC File Offset: 0x0000B2AC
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

		// Token: 0x0400093A RID: 2362
		private Guid _id;

		// Token: 0x0400093B RID: 2363
		private int? _projectid;

		// Token: 0x0400093C RID: 2364
		private string _projectvalue;

		// Token: 0x0400093D RID: 2365
		private Guid _group;

		// Token: 0x0400093E RID: 2366
		private Guid _userid;

		// Token: 0x0400093F RID: 2367
		private string _cname;

		// Token: 0x04000940 RID: 2368
		private DateTime? _recorddate;

		// Token: 0x04000941 RID: 2369
		private int? _columnid;

		// Token: 0x04000942 RID: 2370
		private string _columnpath;

		// Token: 0x04000943 RID: 2371
		private Guid _termid;

		// Token: 0x04000944 RID: 2372
		private Guid _creator;

		// Token: 0x04000945 RID: 2373
		private DateTime? _createtime;
	}
}
