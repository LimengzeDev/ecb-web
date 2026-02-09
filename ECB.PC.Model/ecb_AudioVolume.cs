using System;

namespace ECB.PC.Model
{
	// Token: 0x02000008 RID: 8
	[Serializable]
	public class ecb_AudioVolume
	{
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00002AF0 File Offset: 0x00000CF0
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x00002AE4 File Offset: 0x00000CE4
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

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00002B14 File Offset: 0x00000D14
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x00002B08 File Offset: 0x00000D08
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

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00002B38 File Offset: 0x00000D38
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x00002B2C File Offset: 0x00000D2C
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

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00002B5C File Offset: 0x00000D5C
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00002B50 File Offset: 0x00000D50
		public int ConfigType
		{
			get
			{
				return this._configtype;
			}
			set
			{
				this._configtype = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00002B80 File Offset: 0x00000D80
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00002B74 File Offset: 0x00000D74
		public DateTime? BootTime
		{
			get
			{
				return this._boottime;
			}
			set
			{
				this._boottime = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00002BA4 File Offset: 0x00000DA4
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00002B98 File Offset: 0x00000D98
		public DateTime? OffTime
		{
			get
			{
				return this._offtime;
			}
			set
			{
				this._offtime = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00002BC8 File Offset: 0x00000DC8
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00002BBC File Offset: 0x00000DBC
		public int Volume
		{
			get
			{
				return this._volume;
			}
			set
			{
				this._volume = value;
			}
		}

		// Token: 0x04000053 RID: 83
		private Guid _id;

		// Token: 0x04000054 RID: 84
		private int _columnid;

		// Token: 0x04000055 RID: 85
		private string _columnpath;

		// Token: 0x04000056 RID: 86
		private int _configtype;

		// Token: 0x04000057 RID: 87
		private DateTime? _boottime;

		// Token: 0x04000058 RID: 88
		private DateTime? _offtime;

		// Token: 0x04000059 RID: 89
		private int _volume;
	}
}
