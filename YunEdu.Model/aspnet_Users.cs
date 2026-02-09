using System;

namespace YunEdu.Model
{
	// Token: 0x0200007E RID: 126
	[Serializable]
	public class aspnet_Users
	{
		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06000DDD RID: 3549 RVA: 0x00009647 File Offset: 0x00008647
		// (set) Token: 0x06000DDC RID: 3548 RVA: 0x0000963E File Offset: 0x0000863E
		public Guid ApplicationId
		{
			get
			{
				return this._applicationid;
			}
			set
			{
				this._applicationid = value;
			}
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x06000DDF RID: 3551 RVA: 0x00009658 File Offset: 0x00008658
		// (set) Token: 0x06000DDE RID: 3550 RVA: 0x0000964F File Offset: 0x0000864F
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

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06000DE1 RID: 3553 RVA: 0x00009669 File Offset: 0x00008669
		// (set) Token: 0x06000DE0 RID: 3552 RVA: 0x00009660 File Offset: 0x00008660
		public string UserName
		{
			get
			{
				return this._username;
			}
			set
			{
				this._username = value;
			}
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x0000967A File Offset: 0x0000867A
		// (set) Token: 0x06000DE2 RID: 3554 RVA: 0x00009671 File Offset: 0x00008671
		public string LoweredUserName
		{
			get
			{
				return this._loweredusername;
			}
			set
			{
				this._loweredusername = value;
			}
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x0000968B File Offset: 0x0000868B
		// (set) Token: 0x06000DE4 RID: 3556 RVA: 0x00009682 File Offset: 0x00008682
		public string MobileAlias
		{
			get
			{
				return this._mobilealias;
			}
			set
			{
				this._mobilealias = value;
			}
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x0000969C File Offset: 0x0000869C
		// (set) Token: 0x06000DE6 RID: 3558 RVA: 0x00009693 File Offset: 0x00008693
		public bool IsAnonymous
		{
			get
			{
				return this._isanonymous;
			}
			set
			{
				this._isanonymous = value;
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06000DE9 RID: 3561 RVA: 0x000096AD File Offset: 0x000086AD
		// (set) Token: 0x06000DE8 RID: 3560 RVA: 0x000096A4 File Offset: 0x000086A4
		public DateTime LastActivityDate
		{
			get
			{
				return this._lastactivitydate;
			}
			set
			{
				this._lastactivitydate = value;
			}
		}

		// Token: 0x040006C4 RID: 1732
		private Guid _applicationid;

		// Token: 0x040006C5 RID: 1733
		private Guid _userid = Guid.NewGuid();

		// Token: 0x040006C6 RID: 1734
		private string _username;

		// Token: 0x040006C7 RID: 1735
		private string _loweredusername;

		// Token: 0x040006C8 RID: 1736
		private string _mobilealias;

		// Token: 0x040006C9 RID: 1737
		private bool _isanonymous;

		// Token: 0x040006CA RID: 1738
		private DateTime _lastactivitydate;
	}
}
