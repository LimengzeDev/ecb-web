using System;

namespace OA.Model
{
	// Token: 0x0200005B RID: 91
	[Serializable]
	public class OA_MessageRead
	{
		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000806 RID: 2054 RVA: 0x000064E9 File Offset: 0x000046E9
		// (set) Token: 0x06000805 RID: 2053 RVA: 0x000064E0 File Offset: 0x000046E0
		public int ReadID
		{
			get
			{
				return this._readid;
			}
			set
			{
				this._readid = value;
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000808 RID: 2056 RVA: 0x000064FA File Offset: 0x000046FA
		// (set) Token: 0x06000807 RID: 2055 RVA: 0x000064F1 File Offset: 0x000046F1
		public int? MessageID
		{
			get
			{
				return this._messageid;
			}
			set
			{
				this._messageid = value;
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x0000650B File Offset: 0x0000470B
		// (set) Token: 0x06000809 RID: 2057 RVA: 0x00006502 File Offset: 0x00004702
		public bool IsRead
		{
			get
			{
				return this._isread;
			}
			set
			{
				this._isread = value;
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x0600080C RID: 2060 RVA: 0x0000651C File Offset: 0x0000471C
		// (set) Token: 0x0600080B RID: 2059 RVA: 0x00006513 File Offset: 0x00004713
		public Guid ReadUser
		{
			get
			{
				return this._readuser;
			}
			set
			{
				this._readuser = value;
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x0000652D File Offset: 0x0000472D
		// (set) Token: 0x0600080D RID: 2061 RVA: 0x00006524 File Offset: 0x00004724
		public DateTime? ReadTime
		{
			get
			{
				return this._readtime;
			}
			set
			{
				this._readtime = value;
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x0000653E File Offset: 0x0000473E
		// (set) Token: 0x0600080F RID: 2063 RVA: 0x00006535 File Offset: 0x00004735
		public bool IsReply
		{
			get
			{
				return this._isreply;
			}
			set
			{
				this._isreply = value;
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x0000654F File Offset: 0x0000474F
		// (set) Token: 0x06000811 RID: 2065 RVA: 0x00006546 File Offset: 0x00004746
		public int? ReplyMsgID
		{
			get
			{
				return this._replymsgid;
			}
			set
			{
				this._replymsgid = value;
			}
		}

		// Token: 0x040003D6 RID: 982
		private int _readid;

		// Token: 0x040003D7 RID: 983
		private int? _messageid;

		// Token: 0x040003D8 RID: 984
		private bool _isread;

		// Token: 0x040003D9 RID: 985
		private Guid _readuser;

		// Token: 0x040003DA RID: 986
		private DateTime? _readtime;

		// Token: 0x040003DB RID: 987
		private bool _isreply;

		// Token: 0x040003DC RID: 988
		private int? _replymsgid;
	}
}
