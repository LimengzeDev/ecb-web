using System;

namespace HYKQ.Model
{
	// Token: 0x02000005 RID: 5
	[Serializable]
	public class HY_PeopleSign
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00002550 File Offset: 0x00000750
		// (set) Token: 0x06000049 RID: 73 RVA: 0x00002543 File Offset: 0x00000743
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

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00002574 File Offset: 0x00000774
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00002568 File Offset: 0x00000768
		public Guid MeetingId
		{
			get
			{
				return this._meetingid;
			}
			set
			{
				this._meetingid = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00002598 File Offset: 0x00000798
		// (set) Token: 0x0600004D RID: 77 RVA: 0x0000258C File Offset: 0x0000078C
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
		// (get) Token: 0x06000050 RID: 80 RVA: 0x000025BC File Offset: 0x000007BC
		// (set) Token: 0x0600004F RID: 79 RVA: 0x000025B0 File Offset: 0x000007B0
		public int? SignIn
		{
			get
			{
				return this._signin;
			}
			set
			{
				this._signin = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000052 RID: 82 RVA: 0x000025E0 File Offset: 0x000007E0
		// (set) Token: 0x06000051 RID: 81 RVA: 0x000025D4 File Offset: 0x000007D4
		public DateTime? SignInTime
		{
			get
			{
				return this._signintime;
			}
			set
			{
				this._signintime = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00002604 File Offset: 0x00000804
		// (set) Token: 0x06000053 RID: 83 RVA: 0x000025F8 File Offset: 0x000007F8
		public int? SignInStatus
		{
			get
			{
				return this._signinstatus;
			}
			set
			{
				this._signinstatus = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002628 File Offset: 0x00000828
		// (set) Token: 0x06000055 RID: 85 RVA: 0x0000261C File Offset: 0x0000081C
		public int? SignOut
		{
			get
			{
				return this._signout;
			}
			set
			{
				this._signout = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000058 RID: 88 RVA: 0x0000264C File Offset: 0x0000084C
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00002640 File Offset: 0x00000840
		public DateTime? SignOutTime
		{
			get
			{
				return this._signouttime;
			}
			set
			{
				this._signouttime = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002670 File Offset: 0x00000870
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00002664 File Offset: 0x00000864
		public int? SignOutStatus
		{
			get
			{
				return this._signoutstatus;
			}
			set
			{
				this._signoutstatus = value;
			}
		}

		// Token: 0x04000024 RID: 36
		private Guid _id;

		// Token: 0x04000025 RID: 37
		private Guid _meetingid;

		// Token: 0x04000026 RID: 38
		private Guid _userid;

		// Token: 0x04000027 RID: 39
		private int? _signin;

		// Token: 0x04000028 RID: 40
		private DateTime? _signintime;

		// Token: 0x04000029 RID: 41
		private int? _signinstatus;

		// Token: 0x0400002A RID: 42
		private int? _signout;

		// Token: 0x0400002B RID: 43
		private DateTime? _signouttime;

		// Token: 0x0400002C RID: 44
		private int? _signoutstatus;
	}
}
