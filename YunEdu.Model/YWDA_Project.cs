using System;

namespace YunEdu.Model
{
	// Token: 0x020000A5 RID: 165
	[Serializable]
	public class YWDA_Project
	{
		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x06001302 RID: 4866 RVA: 0x0000C2CE File Offset: 0x0000B2CE
		// (set) Token: 0x06001301 RID: 4865 RVA: 0x0000C2C5 File Offset: 0x0000B2C5
		public int ID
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

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x06001304 RID: 4868 RVA: 0x0000C2DF File Offset: 0x0000B2DF
		// (set) Token: 0x06001303 RID: 4867 RVA: 0x0000C2D6 File Offset: 0x0000B2D6
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x06001306 RID: 4870 RVA: 0x0000C2F0 File Offset: 0x0000B2F0
		// (set) Token: 0x06001305 RID: 4869 RVA: 0x0000C2E7 File Offset: 0x0000B2E7
		public int? ParentId
		{
			get
			{
				return this._parentid;
			}
			set
			{
				this._parentid = value;
			}
		}

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x06001308 RID: 4872 RVA: 0x0000C301 File Offset: 0x0000B301
		// (set) Token: 0x06001307 RID: 4871 RVA: 0x0000C2F8 File Offset: 0x0000B2F8
		public string Path
		{
			get
			{
				return this._path;
			}
			set
			{
				this._path = value;
			}
		}

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x0600130A RID: 4874 RVA: 0x0000C312 File Offset: 0x0000B312
		// (set) Token: 0x06001309 RID: 4873 RVA: 0x0000C309 File Offset: 0x0000B309
		public int? Depth
		{
			get
			{
				return this._depth;
			}
			set
			{
				this._depth = value;
			}
		}

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x0600130C RID: 4876 RVA: 0x0000C323 File Offset: 0x0000B323
		// (set) Token: 0x0600130B RID: 4875 RVA: 0x0000C31A File Offset: 0x0000B31A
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

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x0600130E RID: 4878 RVA: 0x0000C334 File Offset: 0x0000B334
		// (set) Token: 0x0600130D RID: 4877 RVA: 0x0000C32B File Offset: 0x0000B32B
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

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x06001310 RID: 4880 RVA: 0x0000C345 File Offset: 0x0000B345
		// (set) Token: 0x0600130F RID: 4879 RVA: 0x0000C33C File Offset: 0x0000B33C
		public int? UploadFreq
		{
			get
			{
				return this._uploadfreq;
			}
			set
			{
				this._uploadfreq = value;
			}
		}

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x06001312 RID: 4882 RVA: 0x0000C356 File Offset: 0x0000B356
		// (set) Token: 0x06001311 RID: 4881 RVA: 0x0000C34D File Offset: 0x0000B34D
		public bool IsAuto
		{
			get
			{
				return this._isauto;
			}
			set
			{
				this._isauto = value;
			}
		}

		// Token: 0x04000946 RID: 2374
		private int _id;

		// Token: 0x04000947 RID: 2375
		private string _name;

		// Token: 0x04000948 RID: 2376
		private int? _parentid;

		// Token: 0x04000949 RID: 2377
		private string _path;

		// Token: 0x0400094A RID: 2378
		private int? _depth;

		// Token: 0x0400094B RID: 2379
		private int? _columnid;

		// Token: 0x0400094C RID: 2380
		private string _columnpath;

		// Token: 0x0400094D RID: 2381
		private int? _uploadfreq;

		// Token: 0x0400094E RID: 2382
		private bool _isauto;
	}
}
