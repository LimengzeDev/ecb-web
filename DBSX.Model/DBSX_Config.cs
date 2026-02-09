using System;

namespace DBSX.Model
{
	// Token: 0x02000002 RID: 2
	[Serializable]
	public class DBSX_Config
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002061 File Offset: 0x00000261
		// (set) Token: 0x06000002 RID: 2 RVA: 0x00002058 File Offset: 0x00000258
		public int Id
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

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002072 File Offset: 0x00000272
		// (set) Token: 0x06000004 RID: 4 RVA: 0x00002069 File Offset: 0x00000269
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

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002083 File Offset: 0x00000283
		// (set) Token: 0x06000006 RID: 6 RVA: 0x0000207A File Offset: 0x0000027A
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

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002094 File Offset: 0x00000294
		// (set) Token: 0x06000008 RID: 8 RVA: 0x0000208B File Offset: 0x0000028B
		public bool IsRemindEnable
		{
			get
			{
				return this._isremindenable;
			}
			set
			{
				this._isremindenable = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000020A5 File Offset: 0x000002A5
		// (set) Token: 0x0600000A RID: 10 RVA: 0x0000209C File Offset: 0x0000029C
		public int? RemindTimeSpan
		{
			get
			{
				return this._remindtimespan;
			}
			set
			{
				this._remindtimespan = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000D RID: 13 RVA: 0x000020B6 File Offset: 0x000002B6
		// (set) Token: 0x0600000C RID: 12 RVA: 0x000020AD File Offset: 0x000002AD
		public Guid WxConfigId
		{
			get
			{
				return this._wxconfigid;
			}
			set
			{
				this._wxconfigid = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000F RID: 15 RVA: 0x000020C7 File Offset: 0x000002C7
		// (set) Token: 0x0600000E RID: 14 RVA: 0x000020BE File Offset: 0x000002BE
		public string XFBackGroudColor
		{
			get
			{
				return this._xfbackgroudcolor;
			}
			set
			{
				this._xfbackgroudcolor = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000020D8 File Offset: 0x000002D8
		// (set) Token: 0x06000010 RID: 16 RVA: 0x000020CF File Offset: 0x000002CF
		public string XFFontColor
		{
			get
			{
				return this._xffontcolor;
			}
			set
			{
				this._xffontcolor = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000013 RID: 19 RVA: 0x000020E9 File Offset: 0x000002E9
		// (set) Token: 0x06000012 RID: 18 RVA: 0x000020E0 File Offset: 0x000002E0
		public string GRBackGroudColor
		{
			get
			{
				return this._grbackgroudcolor;
			}
			set
			{
				this._grbackgroudcolor = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000015 RID: 21 RVA: 0x000020FA File Offset: 0x000002FA
		// (set) Token: 0x06000014 RID: 20 RVA: 0x000020F1 File Offset: 0x000002F1
		public string GRFontColor
		{
			get
			{
				return this._grfontcolor;
			}
			set
			{
				this._grfontcolor = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000017 RID: 23 RVA: 0x0000210B File Offset: 0x0000030B
		// (set) Token: 0x06000016 RID: 22 RVA: 0x00002102 File Offset: 0x00000302
		public string SysBackGroudColor
		{
			get
			{
				return this._sysbackgroudcolor;
			}
			set
			{
				this._sysbackgroudcolor = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000019 RID: 25 RVA: 0x0000211C File Offset: 0x0000031C
		// (set) Token: 0x06000018 RID: 24 RVA: 0x00002113 File Offset: 0x00000313
		public string SysFontColor
		{
			get
			{
				return this._sysfontcolor;
			}
			set
			{
				this._sysfontcolor = value;
			}
		}

		// Token: 0x04000001 RID: 1
		private int _id;

		// Token: 0x04000002 RID: 2
		private int? _columnid;

		// Token: 0x04000003 RID: 3
		private string _columnpath;

		// Token: 0x04000004 RID: 4
		private bool _isremindenable;

		// Token: 0x04000005 RID: 5
		private int? _remindtimespan;

		// Token: 0x04000006 RID: 6
		private Guid _wxconfigid;

		// Token: 0x04000007 RID: 7
		private string _xfbackgroudcolor;

		// Token: 0x04000008 RID: 8
		private string _xffontcolor;

		// Token: 0x04000009 RID: 9
		private string _grbackgroudcolor;

		// Token: 0x0400000A RID: 10
		private string _grfontcolor;

		// Token: 0x0400000B RID: 11
		private string _sysbackgroudcolor;

		// Token: 0x0400000C RID: 12
		private string _sysfontcolor;
	}
}
