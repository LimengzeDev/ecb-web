using System;

namespace WXZB.Model
{
	// Token: 0x0200001A RID: 26
	[Serializable]
	public class ZB_SettleMent
	{
		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600026D RID: 621 RVA: 0x00004B18 File Offset: 0x00002D18
		// (set) Token: 0x0600026C RID: 620 RVA: 0x00004B0B File Offset: 0x00002D0B
		public int SettleMentId
		{
			get
			{
				return this._settlementid;
			}
			set
			{
				this._settlementid = value;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600026F RID: 623 RVA: 0x00004B3C File Offset: 0x00002D3C
		// (set) Token: 0x0600026E RID: 622 RVA: 0x00004B30 File Offset: 0x00002D30
		public Guid MaintainId
		{
			get
			{
				return this._maintainid;
			}
			set
			{
				this._maintainid = value;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000271 RID: 625 RVA: 0x00004B60 File Offset: 0x00002D60
		// (set) Token: 0x06000270 RID: 624 RVA: 0x00004B54 File Offset: 0x00002D54
		public decimal? TotalMoney
		{
			get
			{
				return this._totalmoney;
			}
			set
			{
				this._totalmoney = value;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000273 RID: 627 RVA: 0x00004B84 File Offset: 0x00002D84
		// (set) Token: 0x06000272 RID: 626 RVA: 0x00004B78 File Offset: 0x00002D78
		public Guid ExamineUser
		{
			get
			{
				return this._examineuser;
			}
			set
			{
				this._examineuser = value;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000275 RID: 629 RVA: 0x00004BA8 File Offset: 0x00002DA8
		// (set) Token: 0x06000274 RID: 628 RVA: 0x00004B9C File Offset: 0x00002D9C
		public bool IsExamine
		{
			get
			{
				return this._isexamine;
			}
			set
			{
				this._isexamine = value;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000277 RID: 631 RVA: 0x00004BCC File Offset: 0x00002DCC
		// (set) Token: 0x06000276 RID: 630 RVA: 0x00004BC0 File Offset: 0x00002DC0
		public string ExamineIdea
		{
			get
			{
				return this._examineidea;
			}
			set
			{
				this._examineidea = value;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000279 RID: 633 RVA: 0x00004BF0 File Offset: 0x00002DF0
		// (set) Token: 0x06000278 RID: 632 RVA: 0x00004BE4 File Offset: 0x00002DE4
		public DateTime? ExamineTime
		{
			get
			{
				return this._examinetime;
			}
			set
			{
				this._examinetime = value;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600027B RID: 635 RVA: 0x00004C14 File Offset: 0x00002E14
		// (set) Token: 0x0600027A RID: 634 RVA: 0x00004C08 File Offset: 0x00002E08
		public bool IsSettlement
		{
			get
			{
				return this._issettlement;
			}
			set
			{
				this._issettlement = value;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600027D RID: 637 RVA: 0x00004C38 File Offset: 0x00002E38
		// (set) Token: 0x0600027C RID: 636 RVA: 0x00004C2C File Offset: 0x00002E2C
		public DateTime? SettlementTime
		{
			get
			{
				return this._settlementtime;
			}
			set
			{
				this._settlementtime = value;
			}
		}

		// Token: 0x0400012D RID: 301
		private int _settlementid;

		// Token: 0x0400012E RID: 302
		private Guid _maintainid;

		// Token: 0x0400012F RID: 303
		private decimal? _totalmoney;

		// Token: 0x04000130 RID: 304
		private Guid _examineuser;

		// Token: 0x04000131 RID: 305
		private bool _isexamine;

		// Token: 0x04000132 RID: 306
		private string _examineidea;

		// Token: 0x04000133 RID: 307
		private DateTime? _examinetime;

		// Token: 0x04000134 RID: 308
		private bool _issettlement;

		// Token: 0x04000135 RID: 309
		private DateTime? _settlementtime;
	}
}
