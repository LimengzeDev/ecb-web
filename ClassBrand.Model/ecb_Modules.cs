using System;

namespace ClassBrand.Model
{
	// Token: 0x02000014 RID: 20
	[Serializable]
	public class ecb_Modules
	{
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00003670 File Offset: 0x00001870
		// (set) Token: 0x06000142 RID: 322 RVA: 0x00003663 File Offset: 0x00001863
		public int ColumnId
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

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00003694 File Offset: 0x00001894
		// (set) Token: 0x06000144 RID: 324 RVA: 0x00003688 File Offset: 0x00001888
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

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000147 RID: 327 RVA: 0x000036B8 File Offset: 0x000018B8
		// (set) Token: 0x06000146 RID: 326 RVA: 0x000036AC File Offset: 0x000018AC
		public string ModuleName
		{
			get
			{
				return this._modulename;
			}
			set
			{
				this._modulename = value;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000149 RID: 329 RVA: 0x000036DC File Offset: 0x000018DC
		// (set) Token: 0x06000148 RID: 328 RVA: 0x000036D0 File Offset: 0x000018D0
		public string ModuleUrl
		{
			get
			{
				return this._moduleurl;
			}
			set
			{
				this._moduleurl = value;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00003700 File Offset: 0x00001900
		// (set) Token: 0x0600014A RID: 330 RVA: 0x000036F4 File Offset: 0x000018F4
		public string InterfaceName
		{
			get
			{
				return this._interfacename;
			}
			set
			{
				this._interfacename = value;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00003724 File Offset: 0x00001924
		// (set) Token: 0x0600014C RID: 332 RVA: 0x00003718 File Offset: 0x00001918
		public string InterfaceUrl
		{
			get
			{
				return this._interfaceurl;
			}
			set
			{
				this._interfaceurl = value;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00003748 File Offset: 0x00001948
		// (set) Token: 0x0600014E RID: 334 RVA: 0x0000373C File Offset: 0x0000193C
		public string ParentModuleId
		{
			get
			{
				return this._parentmoduleid;
			}
			set
			{
				this._parentmoduleid = value;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000151 RID: 337 RVA: 0x0000376C File Offset: 0x0000196C
		// (set) Token: 0x06000150 RID: 336 RVA: 0x00003760 File Offset: 0x00001960
		public string ModulePath
		{
			get
			{
				return this._modulepath;
			}
			set
			{
				this._modulepath = value;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00003790 File Offset: 0x00001990
		// (set) Token: 0x06000152 RID: 338 RVA: 0x00003784 File Offset: 0x00001984
		public int? ModuleDepth
		{
			get
			{
				return this._moduledepth;
			}
			set
			{
				this._moduledepth = value;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000155 RID: 341 RVA: 0x000037B4 File Offset: 0x000019B4
		// (set) Token: 0x06000154 RID: 340 RVA: 0x000037A8 File Offset: 0x000019A8
		public int? SortId
		{
			get
			{
				return this._sortid;
			}
			set
			{
				this._sortid = value;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000157 RID: 343 RVA: 0x000037D8 File Offset: 0x000019D8
		// (set) Token: 0x06000156 RID: 342 RVA: 0x000037CC File Offset: 0x000019CC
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

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000159 RID: 345 RVA: 0x000037FC File Offset: 0x000019FC
		// (set) Token: 0x06000158 RID: 344 RVA: 0x000037F0 File Offset: 0x000019F0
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

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00003820 File Offset: 0x00001A20
		// (set) Token: 0x0600015A RID: 346 RVA: 0x00003814 File Offset: 0x00001A14
		public int? ModuleType
		{
			get
			{
				return this._moduletype;
			}
			set
			{
				this._moduletype = value;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00003844 File Offset: 0x00001A44
		// (set) Token: 0x0600015C RID: 348 RVA: 0x00003838 File Offset: 0x00001A38
		public string ModuleDescripion
		{
			get
			{
				return this._moduledescripion;
			}
			set
			{
				this._moduledescripion = value;
			}
		}

		// Token: 0x04000098 RID: 152
		private int _columnid;

		// Token: 0x04000099 RID: 153
		private string _moduleid;

		// Token: 0x0400009A RID: 154
		private string _modulename;

		// Token: 0x0400009B RID: 155
		private string _moduleurl;

		// Token: 0x0400009C RID: 156
		private string _interfacename;

		// Token: 0x0400009D RID: 157
		private string _interfaceurl;

		// Token: 0x0400009E RID: 158
		private string _parentmoduleid;

		// Token: 0x0400009F RID: 159
		private string _modulepath;

		// Token: 0x040000A0 RID: 160
		private int? _moduledepth;

		// Token: 0x040000A1 RID: 161
		private int? _sortid;

		// Token: 0x040000A2 RID: 162
		private DateTime? _lasteditdate;

		// Token: 0x040000A3 RID: 163
		private Guid _lasteditby;

		// Token: 0x040000A4 RID: 164
		private int? _moduletype;

		// Token: 0x040000A5 RID: 165
		private string _moduledescripion;
	}
}
