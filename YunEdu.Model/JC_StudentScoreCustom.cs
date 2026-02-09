using System;

namespace YunEdu.Model
{
	// Token: 0x02000040 RID: 64
	[Serializable]
	public class JC_StudentScoreCustom
	{
		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000730 RID: 1840 RVA: 0x00005D50 File Offset: 0x00004D50
		// (set) Token: 0x06000731 RID: 1841 RVA: 0x00005D58 File Offset: 0x00004D58
		public Guid GradeID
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

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000733 RID: 1843 RVA: 0x00005D6A File Offset: 0x00004D6A
		// (set) Token: 0x06000732 RID: 1842 RVA: 0x00005D61 File Offset: 0x00004D61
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

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000735 RID: 1845 RVA: 0x00005D7B File Offset: 0x00004D7B
		// (set) Token: 0x06000734 RID: 1844 RVA: 0x00005D72 File Offset: 0x00004D72
		public int? SchoolColumnID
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

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000737 RID: 1847 RVA: 0x00005D8C File Offset: 0x00004D8C
		// (set) Token: 0x06000736 RID: 1846 RVA: 0x00005D83 File Offset: 0x00004D83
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

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000739 RID: 1849 RVA: 0x00005D9D File Offset: 0x00004D9D
		// (set) Token: 0x06000738 RID: 1848 RVA: 0x00005D94 File Offset: 0x00004D94
		public string TestName
		{
			get
			{
				return this._testname;
			}
			set
			{
				this._testname = value;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x0600073B RID: 1851 RVA: 0x00005DAE File Offset: 0x00004DAE
		// (set) Token: 0x0600073A RID: 1850 RVA: 0x00005DA5 File Offset: 0x00004DA5
		public string TestScore
		{
			get
			{
				return this._testscore;
			}
			set
			{
				this._testscore = value;
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x0600073D RID: 1853 RVA: 0x00005DBF File Offset: 0x00004DBF
		// (set) Token: 0x0600073C RID: 1852 RVA: 0x00005DB6 File Offset: 0x00004DB6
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

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x00005DD0 File Offset: 0x00004DD0
		// (set) Token: 0x0600073E RID: 1854 RVA: 0x00005DC7 File Offset: 0x00004DC7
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

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x00005DE1 File Offset: 0x00004DE1
		// (set) Token: 0x06000740 RID: 1856 RVA: 0x00005DD8 File Offset: 0x00004DD8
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

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x00005DF2 File Offset: 0x00004DF2
		// (set) Token: 0x06000742 RID: 1858 RVA: 0x00005DE9 File Offset: 0x00004DE9
		public Guid LastEditByUserId
		{
			get
			{
				return this._lasteditbyuserid;
			}
			set
			{
				this._lasteditbyuserid = value;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000745 RID: 1861 RVA: 0x00005E03 File Offset: 0x00004E03
		// (set) Token: 0x06000744 RID: 1860 RVA: 0x00005DFA File Offset: 0x00004DFA
		public bool IsPush
		{
			get
			{
				return this._ispush;
			}
			set
			{
				this._ispush = value;
			}
		}

		// Token: 0x0400038C RID: 908
		private Guid _id;

		// Token: 0x0400038D RID: 909
		private int? _schoolcolumnid;

		// Token: 0x0400038E RID: 910
		private string _schoolcolumnpath;

		// Token: 0x0400038F RID: 911
		private string _testname;

		// Token: 0x04000390 RID: 912
		private string _testscore;

		// Token: 0x04000391 RID: 913
		private DateTime? _creatdate;

		// Token: 0x04000392 RID: 914
		private Guid _creatoruserid;

		// Token: 0x04000393 RID: 915
		private DateTime? _lasteditdate;

		// Token: 0x04000394 RID: 916
		private Guid _lasteditbyuserid;

		// Token: 0x04000395 RID: 917
		private bool _ispush;

		// Token: 0x04000396 RID: 918
		private Guid _gradeid;
	}
}
