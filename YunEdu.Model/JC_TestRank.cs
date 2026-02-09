using System;

namespace YunEdu.Model
{
	// Token: 0x02000048 RID: 72
	[Serializable]
	public class JC_TestRank
	{
		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000838 RID: 2104 RVA: 0x00006610 File Offset: 0x00005610
		// (set) Token: 0x06000839 RID: 2105 RVA: 0x00006618 File Offset: 0x00005618
		public Guid ClassID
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

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x0600083A RID: 2106 RVA: 0x00006621 File Offset: 0x00005621
		// (set) Token: 0x0600083B RID: 2107 RVA: 0x00006629 File Offset: 0x00005629
		public string SchoolYear
		{
			get
			{
				return this._schoolYear;
			}
			set
			{
				this._schoolYear = value;
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x0600083D RID: 2109 RVA: 0x0000663B File Offset: 0x0000563B
		// (set) Token: 0x0600083C RID: 2108 RVA: 0x00006632 File Offset: 0x00005632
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

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x0600083F RID: 2111 RVA: 0x0000664C File Offset: 0x0000564C
		// (set) Token: 0x0600083E RID: 2110 RVA: 0x00006643 File Offset: 0x00005643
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

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000841 RID: 2113 RVA: 0x0000665D File Offset: 0x0000565D
		// (set) Token: 0x06000840 RID: 2112 RVA: 0x00006654 File Offset: 0x00005654
		public Guid TestId
		{
			get
			{
				return this._testid;
			}
			set
			{
				this._testid = value;
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000843 RID: 2115 RVA: 0x0000666E File Offset: 0x0000566E
		// (set) Token: 0x06000842 RID: 2114 RVA: 0x00006665 File Offset: 0x00005665
		public string SubjectCode
		{
			get
			{
				return this._subjectcode;
			}
			set
			{
				this._subjectcode = value;
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000845 RID: 2117 RVA: 0x0000667F File Offset: 0x0000567F
		// (set) Token: 0x06000844 RID: 2116 RVA: 0x00006676 File Offset: 0x00005676
		public int? Rank
		{
			get
			{
				return this._rank;
			}
			set
			{
				this._rank = value;
			}
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000847 RID: 2119 RVA: 0x00006690 File Offset: 0x00005690
		// (set) Token: 0x06000846 RID: 2118 RVA: 0x00006687 File Offset: 0x00005687
		public string RankStyleCode
		{
			get
			{
				return this._rankstylecode;
			}
			set
			{
				this._rankstylecode = value;
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000848 RID: 2120 RVA: 0x00006698 File Offset: 0x00005698
		// (set) Token: 0x06000849 RID: 2121 RVA: 0x000066A0 File Offset: 0x000056A0
		public int? SchoolColumnID
		{
			get
			{
				return this._schoolColumnID;
			}
			set
			{
				this._schoolColumnID = value;
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x0600084A RID: 2122 RVA: 0x000066A9 File Offset: 0x000056A9
		// (set) Token: 0x0600084B RID: 2123 RVA: 0x000066B1 File Offset: 0x000056B1
		public string SchoolColumnPath
		{
			get
			{
				return this._schoolColumnPath;
			}
			set
			{
				this._schoolColumnPath = value;
			}
		}

		// Token: 0x0400040C RID: 1036
		private Guid _id;

		// Token: 0x0400040D RID: 1037
		private Guid _userid;

		// Token: 0x0400040E RID: 1038
		private Guid _testid;

		// Token: 0x0400040F RID: 1039
		private string _subjectcode;

		// Token: 0x04000410 RID: 1040
		private int? _rank;

		// Token: 0x04000411 RID: 1041
		private string _rankstylecode;

		// Token: 0x04000412 RID: 1042
		private int? _schoolColumnID;

		// Token: 0x04000413 RID: 1043
		private string _schoolColumnPath;

		// Token: 0x04000414 RID: 1044
		private Guid _classid;

		// Token: 0x04000415 RID: 1045
		private string _schoolYear;
	}
}
