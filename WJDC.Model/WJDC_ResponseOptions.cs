using System;

namespace WJDC.Model
{
	// Token: 0x02000006 RID: 6
	[Serializable]
	public class WJDC_ResponseOptions
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002518 File Offset: 0x00000718
		// (set) Token: 0x06000046 RID: 70 RVA: 0x0000250B File Offset: 0x0000070B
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

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000049 RID: 73 RVA: 0x0000253C File Offset: 0x0000073C
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00002530 File Offset: 0x00000730
		public Guid SuerveryId
		{
			get
			{
				return this._suerveryid;
			}
			set
			{
				this._suerveryid = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00002560 File Offset: 0x00000760
		// (set) Token: 0x0600004A RID: 74 RVA: 0x00002554 File Offset: 0x00000754
		public Guid ItemId
		{
			get
			{
				return this._itemid;
			}
			set
			{
				this._itemid = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00002584 File Offset: 0x00000784
		// (set) Token: 0x0600004C RID: 76 RVA: 0x00002578 File Offset: 0x00000778
		public Guid OptionId
		{
			get
			{
				return this._optionid;
			}
			set
			{
				this._optionid = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600004F RID: 79 RVA: 0x000025A8 File Offset: 0x000007A8
		// (set) Token: 0x0600004E RID: 78 RVA: 0x0000259C File Offset: 0x0000079C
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

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000051 RID: 81 RVA: 0x000025CC File Offset: 0x000007CC
		// (set) Token: 0x06000050 RID: 80 RVA: 0x000025C0 File Offset: 0x000007C0
		public string AnswerText
		{
			get
			{
				return this._answertext;
			}
			set
			{
				this._answertext = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000053 RID: 83 RVA: 0x000025F0 File Offset: 0x000007F0
		// (set) Token: 0x06000052 RID: 82 RVA: 0x000025E4 File Offset: 0x000007E4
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

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00002614 File Offset: 0x00000814
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00002608 File Offset: 0x00000808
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

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00002638 File Offset: 0x00000838
		// (set) Token: 0x06000056 RID: 86 RVA: 0x0000262C File Offset: 0x0000082C
		public Guid TermId
		{
			get
			{
				return this._termid;
			}
			set
			{
				this._termid = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000059 RID: 89 RVA: 0x0000265C File Offset: 0x0000085C
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00002650 File Offset: 0x00000850
		public string SchoolYear
		{
			get
			{
				return this._schoolyear;
			}
			set
			{
				this._schoolyear = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002674 File Offset: 0x00000874
		// (set) Token: 0x0600005B RID: 91 RVA: 0x0000268C File Offset: 0x0000088C
		public Guid ResponseUsersId
		{
			get
			{
				return this._responseusersid;
			}
			set
			{
				this._responseusersid = value;
			}
		}

		// Token: 0x04000021 RID: 33
		private Guid _id;

		// Token: 0x04000022 RID: 34
		private Guid _suerveryid;

		// Token: 0x04000023 RID: 35
		private Guid _itemid;

		// Token: 0x04000024 RID: 36
		private Guid _optionid;

		// Token: 0x04000025 RID: 37
		private Guid _userid;

		// Token: 0x04000026 RID: 38
		private string _answertext;

		// Token: 0x04000027 RID: 39
		private int? _columnid;

		// Token: 0x04000028 RID: 40
		private string _columnpath;

		// Token: 0x04000029 RID: 41
		private Guid _termid;

		// Token: 0x0400002A RID: 42
		private string _schoolyear;

		// Token: 0x0400002B RID: 43
		private Guid _responseusersid;
	}
}
