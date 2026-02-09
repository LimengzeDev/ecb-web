using System;

namespace WXZB.Model
{
	// Token: 0x02000011 RID: 17
	[Serializable]
	public class ZB_MaintenanceInfo
	{
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600015C RID: 348 RVA: 0x00003828 File Offset: 0x00001A28
		// (set) Token: 0x0600015B RID: 347 RVA: 0x0000381B File Offset: 0x00001A1B
		public Guid MaintenanceId
		{
			get
			{
				return this._maintenanceid;
			}
			set
			{
				this._maintenanceid = value;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600015E RID: 350 RVA: 0x0000384C File Offset: 0x00001A4C
		// (set) Token: 0x0600015D RID: 349 RVA: 0x00003840 File Offset: 0x00001A40
		public Guid DeviceId
		{
			get
			{
				return this._deviceid;
			}
			set
			{
				this._deviceid = value;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00003870 File Offset: 0x00001A70
		// (set) Token: 0x0600015F RID: 351 RVA: 0x00003864 File Offset: 0x00001A64
		public string RepairCode
		{
			get
			{
				return this._repaircode;
			}
			set
			{
				this._repaircode = value;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000162 RID: 354 RVA: 0x00003894 File Offset: 0x00001A94
		// (set) Token: 0x06000161 RID: 353 RVA: 0x00003888 File Offset: 0x00001A88
		public Guid RepairUser
		{
			get
			{
				return this._repairuser;
			}
			set
			{
				this._repairuser = value;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000164 RID: 356 RVA: 0x000038B8 File Offset: 0x00001AB8
		// (set) Token: 0x06000163 RID: 355 RVA: 0x000038AC File Offset: 0x00001AAC
		public DateTime? RepairTime
		{
			get
			{
				return this._repairtime;
			}
			set
			{
				this._repairtime = value;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000166 RID: 358 RVA: 0x000038DC File Offset: 0x00001ADC
		// (set) Token: 0x06000165 RID: 357 RVA: 0x000038D0 File Offset: 0x00001AD0
		public string FaultyDescription
		{
			get
			{
				return this._faultydescription;
			}
			set
			{
				this._faultydescription = value;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000168 RID: 360 RVA: 0x00003900 File Offset: 0x00001B00
		// (set) Token: 0x06000167 RID: 359 RVA: 0x000038F4 File Offset: 0x00001AF4
		public bool IsResponse
		{
			get
			{
				return this._isresponse;
			}
			set
			{
				this._isresponse = value;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600016A RID: 362 RVA: 0x00003924 File Offset: 0x00001B24
		// (set) Token: 0x06000169 RID: 361 RVA: 0x00003918 File Offset: 0x00001B18
		public DateTime? ResponseTime
		{
			get
			{
				return this._responsetime;
			}
			set
			{
				this._responsetime = value;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00003948 File Offset: 0x00001B48
		// (set) Token: 0x0600016B RID: 363 RVA: 0x0000393C File Offset: 0x00001B3C
		public Guid MaintenanceUser
		{
			get
			{
				return this._maintenanceuser;
			}
			set
			{
				this._maintenanceuser = value;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600016E RID: 366 RVA: 0x0000396C File Offset: 0x00001B6C
		// (set) Token: 0x0600016D RID: 365 RVA: 0x00003960 File Offset: 0x00001B60
		public DateTime? MaintenanceFinishTime
		{
			get
			{
				return this._maintenancefinishtime;
			}
			set
			{
				this._maintenancefinishtime = value;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00003990 File Offset: 0x00001B90
		// (set) Token: 0x0600016F RID: 367 RVA: 0x00003984 File Offset: 0x00001B84
		public string MaintenanceDescription
		{
			get
			{
				return this._maintenancedescription;
			}
			set
			{
				this._maintenancedescription = value;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000172 RID: 370 RVA: 0x000039B4 File Offset: 0x00001BB4
		// (set) Token: 0x06000171 RID: 369 RVA: 0x000039A8 File Offset: 0x00001BA8
		public bool IsMaintenanceFinish
		{
			get
			{
				return this._ismaintenancefinish;
			}
			set
			{
				this._ismaintenancefinish = value;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000174 RID: 372 RVA: 0x000039D8 File Offset: 0x00001BD8
		// (set) Token: 0x06000173 RID: 371 RVA: 0x000039CC File Offset: 0x00001BCC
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

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000176 RID: 374 RVA: 0x000039FC File Offset: 0x00001BFC
		// (set) Token: 0x06000175 RID: 373 RVA: 0x000039F0 File Offset: 0x00001BF0
		public Guid AcceptUser
		{
			get
			{
				return this._acceptuser;
			}
			set
			{
				this._acceptuser = value;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00003A20 File Offset: 0x00001C20
		// (set) Token: 0x06000177 RID: 375 RVA: 0x00003A14 File Offset: 0x00001C14
		public DateTime? AcceptTIme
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

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00003A44 File Offset: 0x00001C44
		// (set) Token: 0x06000179 RID: 377 RVA: 0x00003A38 File Offset: 0x00001C38
		public string AcceptOpinion
		{
			get
			{
				return this._acceptopinion;
			}
			set
			{
				this._acceptopinion = value;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00003A68 File Offset: 0x00001C68
		// (set) Token: 0x0600017B RID: 379 RVA: 0x00003A5C File Offset: 0x00001C5C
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

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00003A8C File Offset: 0x00001C8C
		// (set) Token: 0x0600017D RID: 381 RVA: 0x00003A80 File Offset: 0x00001C80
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

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00003AB0 File Offset: 0x00001CB0
		// (set) Token: 0x0600017F RID: 383 RVA: 0x00003AA4 File Offset: 0x00001CA4
		public int? DeviceState
		{
			get
			{
				return this._devicestate;
			}
			set
			{
				this._devicestate = value;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00003AD4 File Offset: 0x00001CD4
		// (set) Token: 0x06000181 RID: 385 RVA: 0x00003AC8 File Offset: 0x00001CC8
		public int? ApplyClearingState
		{
			get
			{
				return this._applyclearingstate;
			}
			set
			{
				this._applyclearingstate = value;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00003AF8 File Offset: 0x00001CF8
		// (set) Token: 0x06000183 RID: 387 RVA: 0x00003AEC File Offset: 0x00001CEC
		public Guid ApplyClearingUser
		{
			get
			{
				return this._applyclearinguser;
			}
			set
			{
				this._applyclearinguser = value;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000186 RID: 390 RVA: 0x00003B1C File Offset: 0x00001D1C
		// (set) Token: 0x06000185 RID: 389 RVA: 0x00003B10 File Offset: 0x00001D10
		public DateTime? ApplyClearingTime
		{
			get
			{
				return this._applyclearingtime;
			}
			set
			{
				this._applyclearingtime = value;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000188 RID: 392 RVA: 0x00003B40 File Offset: 0x00001D40
		// (set) Token: 0x06000187 RID: 391 RVA: 0x00003B34 File Offset: 0x00001D34
		public int? MaintenanceType
		{
			get
			{
				return this._MaintenanceType;
			}
			set
			{
				this._MaintenanceType = value;
			}
		}

		// Token: 0x040000A7 RID: 167
		private Guid _maintenanceid;

		// Token: 0x040000A8 RID: 168
		private Guid _deviceid;

		// Token: 0x040000A9 RID: 169
		private string _repaircode;

		// Token: 0x040000AA RID: 170
		private Guid _repairuser;

		// Token: 0x040000AB RID: 171
		private DateTime? _repairtime;

		// Token: 0x040000AC RID: 172
		private string _faultydescription;

		// Token: 0x040000AD RID: 173
		private bool _isresponse;

		// Token: 0x040000AE RID: 174
		private DateTime? _responsetime;

		// Token: 0x040000AF RID: 175
		private Guid _maintenanceuser;

		// Token: 0x040000B0 RID: 176
		private DateTime? _maintenancefinishtime;

		// Token: 0x040000B1 RID: 177
		private string _maintenancedescription;

		// Token: 0x040000B2 RID: 178
		private bool _ismaintenancefinish;

		// Token: 0x040000B3 RID: 179
		private bool _isaccept;

		// Token: 0x040000B4 RID: 180
		private Guid _acceptuser;

		// Token: 0x040000B5 RID: 181
		private DateTime? _accepttime;

		// Token: 0x040000B6 RID: 182
		private string _acceptopinion;

		// Token: 0x040000B7 RID: 183
		private string _columnpath;

		// Token: 0x040000B8 RID: 184
		private int? _columnid;

		// Token: 0x040000B9 RID: 185
		private int? _devicestate;

		// Token: 0x040000BA RID: 186
		private int? _applyclearingstate;

		// Token: 0x040000BB RID: 187
		private Guid _applyclearinguser;

		// Token: 0x040000BC RID: 188
		private DateTime? _applyclearingtime;

		// Token: 0x040000BD RID: 189
		private int? _MaintenanceType;

		// Token: 0x040000BE RID: 190
		public string ComBackReason;

		// Token: 0x040000BF RID: 191
		public string Pictrue;
	}
}
