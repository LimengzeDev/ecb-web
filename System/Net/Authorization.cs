using System;

namespace System.Net
{
	// Token: 0x020000C6 RID: 198
	public class Authorization
	{
		// Token: 0x06000698 RID: 1688 RVA: 0x00025215 File Offset: 0x00023415
		public Authorization(string token)
		{
			this.m_Message = ValidationHelper.MakeStringNull(token);
			this.m_Complete = true;
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x00025230 File Offset: 0x00023430
		public Authorization(string token, bool finished)
		{
			this.m_Message = ValidationHelper.MakeStringNull(token);
			this.m_Complete = finished;
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x0002524B File Offset: 0x0002344B
		public Authorization(string token, bool finished, string connectionGroupId) : this(token, finished, connectionGroupId, false)
		{
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x00025257 File Offset: 0x00023457
		internal Authorization(string token, bool finished, string connectionGroupId, bool mutualAuth)
		{
			this.m_Message = ValidationHelper.MakeStringNull(token);
			this.m_ConnectionGroupId = ValidationHelper.MakeStringNull(connectionGroupId);
			this.m_Complete = finished;
			this.m_MutualAuth = mutualAuth;
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x00025286 File Offset: 0x00023486
		public string Message
		{
			get
			{
				return this.m_Message;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x0002528E File Offset: 0x0002348E
		public string ConnectionGroupId
		{
			get
			{
				return this.m_ConnectionGroupId;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x00025296 File Offset: 0x00023496
		public bool Complete
		{
			get
			{
				return this.m_Complete;
			}
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x0002529E File Offset: 0x0002349E
		internal void SetComplete(bool complete)
		{
			this.m_Complete = complete;
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x000252A7 File Offset: 0x000234A7
		// (set) Token: 0x060006A1 RID: 1697 RVA: 0x000252B0 File Offset: 0x000234B0
		public string[] ProtectionRealm
		{
			get
			{
				return this.m_ProtectionRealm;
			}
			set
			{
				string[] protectionRealm = ValidationHelper.MakeEmptyArrayNull(value);
				this.m_ProtectionRealm = protectionRealm;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x000252CB File Offset: 0x000234CB
		// (set) Token: 0x060006A3 RID: 1699 RVA: 0x000252DD File Offset: 0x000234DD
		public bool MutuallyAuthenticated
		{
			get
			{
				return this.Complete && this.m_MutualAuth;
			}
			set
			{
				this.m_MutualAuth = value;
			}
		}

		// Token: 0x04000C81 RID: 3201
		private string m_Message;

		// Token: 0x04000C82 RID: 3202
		private bool m_Complete;

		// Token: 0x04000C83 RID: 3203
		private string[] m_ProtectionRealm;

		// Token: 0x04000C84 RID: 3204
		private string m_ConnectionGroupId;

		// Token: 0x04000C85 RID: 3205
		private bool m_MutualAuth;
	}
}
