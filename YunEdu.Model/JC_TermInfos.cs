using System;

namespace YunEdu.Model
{
	// Token: 0x02000047 RID: 71
	[Serializable]
	public class JC_TermInfos
	{
		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000823 RID: 2083 RVA: 0x0000655E File Offset: 0x0000555E
		// (set) Token: 0x06000824 RID: 2084 RVA: 0x00006566 File Offset: 0x00005566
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

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000825 RID: 2085 RVA: 0x0000656F File Offset: 0x0000556F
		// (set) Token: 0x06000826 RID: 2086 RVA: 0x00006577 File Offset: 0x00005577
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

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000827 RID: 2087 RVA: 0x00006580 File Offset: 0x00005580
		// (set) Token: 0x06000828 RID: 2088 RVA: 0x00006588 File Offset: 0x00005588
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

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x0600082A RID: 2090 RVA: 0x0000659A File Offset: 0x0000559A
		// (set) Token: 0x06000829 RID: 2089 RVA: 0x00006591 File Offset: 0x00005591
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

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x0600082C RID: 2092 RVA: 0x000065AB File Offset: 0x000055AB
		// (set) Token: 0x0600082B RID: 2091 RVA: 0x000065A2 File Offset: 0x000055A2
		public int SchoolColumnId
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

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x0600082E RID: 2094 RVA: 0x000065BC File Offset: 0x000055BC
		// (set) Token: 0x0600082D RID: 2093 RVA: 0x000065B3 File Offset: 0x000055B3
		public string TermCode
		{
			get
			{
				return this._termcode;
			}
			set
			{
				this._termcode = value;
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000830 RID: 2096 RVA: 0x000065CD File Offset: 0x000055CD
		// (set) Token: 0x0600082F RID: 2095 RVA: 0x000065C4 File Offset: 0x000055C4
		public string TermName
		{
			get
			{
				return this._termname;
			}
			set
			{
				this._termname = value;
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000832 RID: 2098 RVA: 0x000065DE File Offset: 0x000055DE
		// (set) Token: 0x06000831 RID: 2097 RVA: 0x000065D5 File Offset: 0x000055D5
		public DateTime BeginDate
		{
			get
			{
				return this._begindate;
			}
			set
			{
				this._begindate = value;
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000834 RID: 2100 RVA: 0x000065EF File Offset: 0x000055EF
		// (set) Token: 0x06000833 RID: 2099 RVA: 0x000065E6 File Offset: 0x000055E6
		public DateTime EndDate
		{
			get
			{
				return this._enddate;
			}
			set
			{
				this._enddate = value;
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000836 RID: 2102 RVA: 0x00006600 File Offset: 0x00005600
		// (set) Token: 0x06000835 RID: 2101 RVA: 0x000065F7 File Offset: 0x000055F7
		public bool IsCurrentTerm
		{
			get
			{
				return this._iscurrentterm;
			}
			set
			{
				this._iscurrentterm = value;
			}
		}

		// Token: 0x04000402 RID: 1026
		private Guid _id;

		// Token: 0x04000403 RID: 1027
		private int _schoolcolumnid;

		// Token: 0x04000404 RID: 1028
		private string _termcode;

		// Token: 0x04000405 RID: 1029
		private string _termname;

		// Token: 0x04000406 RID: 1030
		private DateTime _begindate;

		// Token: 0x04000407 RID: 1031
		private DateTime _enddate;

		// Token: 0x04000408 RID: 1032
		private bool _iscurrentterm;

		// Token: 0x04000409 RID: 1033
		private string _schoolcolumnpath;

		// Token: 0x0400040A RID: 1034
		private string _schoolyear;

		// Token: 0x0400040B RID: 1035
		private string _typecode;
	}
}
