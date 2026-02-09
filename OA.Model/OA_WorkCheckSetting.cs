using System;

namespace OA.Model
{
	// Token: 0x02000053 RID: 83
	[Serializable]
	public class OA_WorkCheckSetting
	{
		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x00005E16 File Offset: 0x00004016
		// (set) Token: 0x06000737 RID: 1847 RVA: 0x00005E0D File Offset: 0x0000400D
		public int SetID
		{
			get
			{
				return this._setid;
			}
			set
			{
				this._setid = value;
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x0600073A RID: 1850 RVA: 0x00005E27 File Offset: 0x00004027
		// (set) Token: 0x06000739 RID: 1849 RVA: 0x00005E1E File Offset: 0x0000401E
		public string WorkDate
		{
			get
			{
				return this._workdate;
			}
			set
			{
				this._workdate = value;
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x0600073C RID: 1852 RVA: 0x00005E38 File Offset: 0x00004038
		// (set) Token: 0x0600073B RID: 1851 RVA: 0x00005E2F File Offset: 0x0000402F
		public string Season
		{
			get
			{
				return this._season;
			}
			set
			{
				this._season = value;
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x0600073E RID: 1854 RVA: 0x00005E49 File Offset: 0x00004049
		// (set) Token: 0x0600073D RID: 1853 RVA: 0x00005E40 File Offset: 0x00004040
		public string WorkBeginTime
		{
			get
			{
				return this._workbegintime;
			}
			set
			{
				this._workbegintime = value;
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000740 RID: 1856 RVA: 0x00005E5A File Offset: 0x0000405A
		// (set) Token: 0x0600073F RID: 1855 RVA: 0x00005E51 File Offset: 0x00004051
		public string WorkEndTime
		{
			get
			{
				return this._workendtime;
			}
			set
			{
				this._workendtime = value;
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000742 RID: 1858 RVA: 0x00005E6B File Offset: 0x0000406B
		// (set) Token: 0x06000741 RID: 1857 RVA: 0x00005E62 File Offset: 0x00004062
		public DateTime? StartDate
		{
			get
			{
				return this._startdate;
			}
			set
			{
				this._startdate = value;
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000744 RID: 1860 RVA: 0x00005E7C File Offset: 0x0000407C
		// (set) Token: 0x06000743 RID: 1859 RVA: 0x00005E73 File Offset: 0x00004073
		public Guid CreateUser
		{
			get
			{
				return this._createuser;
			}
			set
			{
				this._createuser = value;
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000746 RID: 1862 RVA: 0x00005E8D File Offset: 0x0000408D
		// (set) Token: 0x06000745 RID: 1861 RVA: 0x00005E84 File Offset: 0x00004084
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

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000748 RID: 1864 RVA: 0x00005E9E File Offset: 0x0000409E
		// (set) Token: 0x06000747 RID: 1863 RVA: 0x00005E95 File Offset: 0x00004095
		public int? AreaId
		{
			get
			{
				return this._areaid;
			}
			set
			{
				this._areaid = value;
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x00005EAF File Offset: 0x000040AF
		// (set) Token: 0x06000749 RID: 1865 RVA: 0x00005EA6 File Offset: 0x000040A6
		public string AreaPath
		{
			get
			{
				return this._areapath;
			}
			set
			{
				this._areapath = value;
			}
		}

		// Token: 0x04000373 RID: 883
		private int _setid;

		// Token: 0x04000374 RID: 884
		private string _workdate;

		// Token: 0x04000375 RID: 885
		private string _season;

		// Token: 0x04000376 RID: 886
		private string _workbegintime;

		// Token: 0x04000377 RID: 887
		private string _workendtime;

		// Token: 0x04000378 RID: 888
		private DateTime? _startdate;

		// Token: 0x04000379 RID: 889
		private Guid _createuser;

		// Token: 0x0400037A RID: 890
		private DateTime? _createtime;

		// Token: 0x0400037B RID: 891
		private int? _areaid;

		// Token: 0x0400037C RID: 892
		private string _areapath;
	}
}
