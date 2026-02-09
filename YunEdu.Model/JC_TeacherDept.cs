using System;

namespace YunEdu.Model
{
	// Token: 0x02000042 RID: 66
	[Serializable]
	public class JC_TeacherDept
	{
		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x00005F09 File Offset: 0x00004F09
		// (set) Token: 0x06000765 RID: 1893 RVA: 0x00005F11 File Offset: 0x00004F11
		public int OrderId { get; set; }

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x00005F1A File Offset: 0x00004F1A
		// (set) Token: 0x06000767 RID: 1895 RVA: 0x00005F22 File Offset: 0x00004F22
		public string DeptPath
		{
			get
			{
				return this._deptpath;
			}
			set
			{
				this._deptpath = value;
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000769 RID: 1897 RVA: 0x00005F34 File Offset: 0x00004F34
		// (set) Token: 0x06000768 RID: 1896 RVA: 0x00005F2B File Offset: 0x00004F2B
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

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x0600076B RID: 1899 RVA: 0x00005F45 File Offset: 0x00004F45
		// (set) Token: 0x0600076A RID: 1898 RVA: 0x00005F3C File Offset: 0x00004F3C
		public string TeacherNo
		{
			get
			{
				return this._teacherno;
			}
			set
			{
				this._teacherno = value;
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x0600076D RID: 1901 RVA: 0x00005F56 File Offset: 0x00004F56
		// (set) Token: 0x0600076C RID: 1900 RVA: 0x00005F4D File Offset: 0x00004F4D
		public int? DeptId
		{
			get
			{
				return this._deptid;
			}
			set
			{
				this._deptid = value;
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x0600076F RID: 1903 RVA: 0x00005F67 File Offset: 0x00004F67
		// (set) Token: 0x0600076E RID: 1902 RVA: 0x00005F5E File Offset: 0x00004F5E
		public string FirstRoleCode
		{
			get
			{
				return this._firstrolecode;
			}
			set
			{
				this._firstrolecode = value;
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x00005F78 File Offset: 0x00004F78
		// (set) Token: 0x06000770 RID: 1904 RVA: 0x00005F6F File Offset: 0x00004F6F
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

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000773 RID: 1907 RVA: 0x00005F89 File Offset: 0x00004F89
		// (set) Token: 0x06000772 RID: 1906 RVA: 0x00005F80 File Offset: 0x00004F80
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

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000774 RID: 1908 RVA: 0x00005F91 File Offset: 0x00004F91
		// (set) Token: 0x06000775 RID: 1909 RVA: 0x00005F99 File Offset: 0x00004F99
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

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000776 RID: 1910 RVA: 0x00005FA2 File Offset: 0x00004FA2
		// (set) Token: 0x06000777 RID: 1911 RVA: 0x00005FAA File Offset: 0x00004FAA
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

		// Token: 0x040003A5 RID: 933
		private Guid _id;

		// Token: 0x040003A6 RID: 934
		private string _teacherno;

		// Token: 0x040003A7 RID: 935
		private int? _deptid;

		// Token: 0x040003A8 RID: 936
		private string _firstrolecode;

		// Token: 0x040003A9 RID: 937
		private DateTime? _lasteditdate;

		// Token: 0x040003AA RID: 938
		private Guid _lasteditby;

		// Token: 0x040003AB RID: 939
		private string _deptpath;

		// Token: 0x040003AC RID: 940
		private int? _schoolColumnID;

		// Token: 0x040003AD RID: 941
		private string _schoolColumnPath;
	}
}
