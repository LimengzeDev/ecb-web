using System;

namespace OA.Model
{
	// Token: 0x02000011 RID: 17
	[Serializable]
	public class OA_Finance_Advances
	{
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00002A3A File Offset: 0x00000C3A
		// (set) Token: 0x06000125 RID: 293 RVA: 0x00002A31 File Offset: 0x00000C31
		public int AdvanceID
		{
			get
			{
				return this._advanceid;
			}
			set
			{
				this._advanceid = value;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00002A4B File Offset: 0x00000C4B
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00002A42 File Offset: 0x00000C42
		public Guid AdvanceUser
		{
			get
			{
				return this._advanceuser;
			}
			set
			{
				this._advanceuser = value;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00002A5C File Offset: 0x00000C5C
		// (set) Token: 0x06000129 RID: 297 RVA: 0x00002A53 File Offset: 0x00000C53
		public DateTime? AdvanceTime
		{
			get
			{
				return this._advancetime;
			}
			set
			{
				this._advancetime = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00002A6D File Offset: 0x00000C6D
		// (set) Token: 0x0600012B RID: 299 RVA: 0x00002A64 File Offset: 0x00000C64
		public string AdvanceReason
		{
			get
			{
				return this._advancereason;
			}
			set
			{
				this._advancereason = value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00002A7E File Offset: 0x00000C7E
		// (set) Token: 0x0600012D RID: 301 RVA: 0x00002A75 File Offset: 0x00000C75
		public decimal? AdvanceMoney
		{
			get
			{
				return this._advancemoney;
			}
			set
			{
				this._advancemoney = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00002A8F File Offset: 0x00000C8F
		// (set) Token: 0x0600012F RID: 303 RVA: 0x00002A86 File Offset: 0x00000C86
		public DateTime? HuanKuanTime
		{
			get
			{
				return this._huankuantime;
			}
			set
			{
				this._huankuantime = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00002AA0 File Offset: 0x00000CA0
		// (set) Token: 0x06000131 RID: 305 RVA: 0x00002A97 File Offset: 0x00000C97
		public bool IsChecked
		{
			get
			{
				return this._ischecked;
			}
			set
			{
				this._ischecked = value;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00002AB1 File Offset: 0x00000CB1
		// (set) Token: 0x06000133 RID: 307 RVA: 0x00002AA8 File Offset: 0x00000CA8
		public DateTime? CheckTime
		{
			get
			{
				return this._checktime;
			}
			set
			{
				this._checktime = value;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00002AC2 File Offset: 0x00000CC2
		// (set) Token: 0x06000135 RID: 309 RVA: 0x00002AB9 File Offset: 0x00000CB9
		public Guid CheckUser
		{
			get
			{
				return this._checkuser;
			}
			set
			{
				this._checkuser = value;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00002AD3 File Offset: 0x00000CD3
		// (set) Token: 0x06000137 RID: 311 RVA: 0x00002ACA File Offset: 0x00000CCA
		public bool IsAccept
		{
			get
			{
				return this._isaccept;
			}
			set
			{
				this._isaccept = value;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600013A RID: 314 RVA: 0x00002AE4 File Offset: 0x00000CE4
		// (set) Token: 0x06000139 RID: 313 RVA: 0x00002ADB File Offset: 0x00000CDB
		public DateTime? AcceptTime
		{
			get
			{
				return this._accepttime;
			}
			set
			{
				this._accepttime = value;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00002AF5 File Offset: 0x00000CF5
		// (set) Token: 0x0600013B RID: 315 RVA: 0x00002AEC File Offset: 0x00000CEC
		public bool IsHuanKuan
		{
			get
			{
				return this._ishuankuan;
			}
			set
			{
				this._ishuankuan = value;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600013E RID: 318 RVA: 0x00002B06 File Offset: 0x00000D06
		// (set) Token: 0x0600013D RID: 317 RVA: 0x00002AFD File Offset: 0x00000CFD
		public bool IsOver
		{
			get
			{
				return this._isover;
			}
			set
			{
				this._isover = value;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00002B17 File Offset: 0x00000D17
		// (set) Token: 0x0600013F RID: 319 RVA: 0x00002B0E File Offset: 0x00000D0E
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

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00002B28 File Offset: 0x00000D28
		// (set) Token: 0x06000141 RID: 321 RVA: 0x00002B1F File Offset: 0x00000D1F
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

		// Token: 0x0400008B RID: 139
		private int _advanceid;

		// Token: 0x0400008C RID: 140
		private Guid _advanceuser;

		// Token: 0x0400008D RID: 141
		private DateTime? _advancetime;

		// Token: 0x0400008E RID: 142
		private string _advancereason;

		// Token: 0x0400008F RID: 143
		private decimal? _advancemoney;

		// Token: 0x04000090 RID: 144
		private DateTime? _huankuantime;

		// Token: 0x04000091 RID: 145
		private bool _ischecked;

		// Token: 0x04000092 RID: 146
		private DateTime? _checktime;

		// Token: 0x04000093 RID: 147
		private Guid _checkuser;

		// Token: 0x04000094 RID: 148
		private bool _isaccept;

		// Token: 0x04000095 RID: 149
		private DateTime? _accepttime;

		// Token: 0x04000096 RID: 150
		private bool _ishuankuan;

		// Token: 0x04000097 RID: 151
		private bool _isover;

		// Token: 0x04000098 RID: 152
		private int? _areaid;

		// Token: 0x04000099 RID: 153
		private string _areapath;
	}
}
