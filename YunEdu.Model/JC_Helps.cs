using System;

namespace YunEdu.Model
{
	// Token: 0x02000024 RID: 36
	[Serializable]
	public class JC_Helps
	{
		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060003CF RID: 975 RVA: 0x000040A6 File Offset: 0x000030A6
		// (set) Token: 0x060003CE RID: 974 RVA: 0x0000409D File Offset: 0x0000309D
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

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x000040B7 File Offset: 0x000030B7
		// (set) Token: 0x060003D0 RID: 976 RVA: 0x000040AE File Offset: 0x000030AE
		public string ModuleId
		{
			get
			{
				return this._moduleid;
			}
			set
			{
				this._moduleid = value;
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x000040C8 File Offset: 0x000030C8
		// (set) Token: 0x060003D2 RID: 978 RVA: 0x000040BF File Offset: 0x000030BF
		public string HelpContent
		{
			get
			{
				return this._helpcontent;
			}
			set
			{
				this._helpcontent = value;
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x000040D9 File Offset: 0x000030D9
		// (set) Token: 0x060003D4 RID: 980 RVA: 0x000040D0 File Offset: 0x000030D0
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

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x000040EA File Offset: 0x000030EA
		// (set) Token: 0x060003D6 RID: 982 RVA: 0x000040E1 File Offset: 0x000030E1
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

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x000040FB File Offset: 0x000030FB
		// (set) Token: 0x060003D8 RID: 984 RVA: 0x000040F2 File Offset: 0x000030F2
		public Guid RoleId
		{
			get
			{
				return this._RoleId;
			}
			set
			{
				this._RoleId = value;
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x060003DB RID: 987 RVA: 0x0000410C File Offset: 0x0000310C
		// (set) Token: 0x060003DA RID: 986 RVA: 0x00004103 File Offset: 0x00003103
		public string HelpImg
		{
			get
			{
				return this._HelpImg;
			}
			set
			{
				this._HelpImg = value;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060003DD RID: 989 RVA: 0x0000411D File Offset: 0x0000311D
		// (set) Token: 0x060003DC RID: 988 RVA: 0x00004114 File Offset: 0x00003114
		public string HelpUrl
		{
			get
			{
				return this._HelpUrl;
			}
			set
			{
				this._HelpUrl = value;
			}
		}

		// Token: 0x040001DC RID: 476
		private Guid _id;

		// Token: 0x040001DD RID: 477
		private string _moduleid;

		// Token: 0x040001DE RID: 478
		private string _helpcontent;

		// Token: 0x040001DF RID: 479
		private DateTime? _lasteditdate;

		// Token: 0x040001E0 RID: 480
		private Guid _lasteditby;

		// Token: 0x040001E1 RID: 481
		private Guid _RoleId;

		// Token: 0x040001E2 RID: 482
		private string _HelpImg;

		// Token: 0x040001E3 RID: 483
		private string _HelpUrl;
	}
}
