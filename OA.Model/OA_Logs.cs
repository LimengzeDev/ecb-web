using System;

namespace OA.Model
{
	// Token: 0x02000059 RID: 89
	[Serializable]
	public class OA_Logs
	{
		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x060007D8 RID: 2008 RVA: 0x00006363 File Offset: 0x00004563
		// (set) Token: 0x060007D7 RID: 2007 RVA: 0x0000635A File Offset: 0x0000455A
		public int LogId
		{
			get
			{
				return this._logid;
			}
			set
			{
				this._logid = value;
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x060007DA RID: 2010 RVA: 0x00006374 File Offset: 0x00004574
		// (set) Token: 0x060007D9 RID: 2009 RVA: 0x0000636B File Offset: 0x0000456B
		public Guid UserID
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

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x060007DC RID: 2012 RVA: 0x00006385 File Offset: 0x00004585
		// (set) Token: 0x060007DB RID: 2011 RVA: 0x0000637C File Offset: 0x0000457C
		public string UserName
		{
			get
			{
				return this._username;
			}
			set
			{
				this._username = value;
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x060007DE RID: 2014 RVA: 0x00006396 File Offset: 0x00004596
		// (set) Token: 0x060007DD RID: 2013 RVA: 0x0000638D File Offset: 0x0000458D
		public string Module
		{
			get
			{
				return this._module;
			}
			set
			{
				this._module = value;
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x060007E0 RID: 2016 RVA: 0x000063A7 File Offset: 0x000045A7
		// (set) Token: 0x060007DF RID: 2015 RVA: 0x0000639E File Offset: 0x0000459E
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

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x060007E2 RID: 2018 RVA: 0x000063B8 File Offset: 0x000045B8
		// (set) Token: 0x060007E1 RID: 2017 RVA: 0x000063AF File Offset: 0x000045AF
		public string UserIP
		{
			get
			{
				return this._userip;
			}
			set
			{
				this._userip = value;
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x060007E4 RID: 2020 RVA: 0x000063C9 File Offset: 0x000045C9
		// (set) Token: 0x060007E3 RID: 2019 RVA: 0x000063C0 File Offset: 0x000045C0
		public string Summary
		{
			get
			{
				return this._summary;
			}
			set
			{
				this._summary = value;
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x060007E6 RID: 2022 RVA: 0x000063DA File Offset: 0x000045DA
		// (set) Token: 0x060007E5 RID: 2021 RVA: 0x000063D1 File Offset: 0x000045D1
		public string BeforeValue
		{
			get
			{
				return this._beforevalue;
			}
			set
			{
				this._beforevalue = value;
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x060007E8 RID: 2024 RVA: 0x000063EB File Offset: 0x000045EB
		// (set) Token: 0x060007E7 RID: 2023 RVA: 0x000063E2 File Offset: 0x000045E2
		public string ModifiedValue
		{
			get
			{
				return this._modifiedvalue;
			}
			set
			{
				this._modifiedvalue = value;
			}
		}

		// Token: 0x040003C0 RID: 960
		private int _logid;

		// Token: 0x040003C1 RID: 961
		private Guid _userid;

		// Token: 0x040003C2 RID: 962
		private string _username;

		// Token: 0x040003C3 RID: 963
		private string _module;

		// Token: 0x040003C4 RID: 964
		private DateTime? _createtime;

		// Token: 0x040003C5 RID: 965
		private string _userip;

		// Token: 0x040003C6 RID: 966
		private string _summary;

		// Token: 0x040003C7 RID: 967
		private string _beforevalue;

		// Token: 0x040003C8 RID: 968
		private string _modifiedvalue;
	}
}
