using System;

namespace System.IO
{
	// Token: 0x02000405 RID: 1029
	public struct WaitForChangedResult
	{
		// Token: 0x0600269A RID: 9882 RVA: 0x000B1A4B File Offset: 0x000AFC4B
		internal WaitForChangedResult(WatcherChangeTypes changeType, string name, bool timedOut)
		{
			this = new WaitForChangedResult(changeType, name, null, timedOut);
		}

		// Token: 0x0600269B RID: 9883 RVA: 0x000B1A57 File Offset: 0x000AFC57
		internal WaitForChangedResult(WatcherChangeTypes changeType, string name, string oldName, bool timedOut)
		{
			this.changeType = changeType;
			this.name = name;
			this.oldName = oldName;
			this.timedOut = timedOut;
		}

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x0600269C RID: 9884 RVA: 0x000B1A76 File Offset: 0x000AFC76
		// (set) Token: 0x0600269D RID: 9885 RVA: 0x000B1A7E File Offset: 0x000AFC7E
		public WatcherChangeTypes ChangeType
		{
			get
			{
				return this.changeType;
			}
			set
			{
				this.changeType = value;
			}
		}

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x0600269E RID: 9886 RVA: 0x000B1A87 File Offset: 0x000AFC87
		// (set) Token: 0x0600269F RID: 9887 RVA: 0x000B1A8F File Offset: 0x000AFC8F
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x060026A0 RID: 9888 RVA: 0x000B1A98 File Offset: 0x000AFC98
		// (set) Token: 0x060026A1 RID: 9889 RVA: 0x000B1AA0 File Offset: 0x000AFCA0
		public string OldName
		{
			get
			{
				return this.oldName;
			}
			set
			{
				this.oldName = value;
			}
		}

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x060026A2 RID: 9890 RVA: 0x000B1AA9 File Offset: 0x000AFCA9
		// (set) Token: 0x060026A3 RID: 9891 RVA: 0x000B1AB1 File Offset: 0x000AFCB1
		public bool TimedOut
		{
			get
			{
				return this.timedOut;
			}
			set
			{
				this.timedOut = value;
			}
		}

		// Token: 0x040020CA RID: 8394
		private WatcherChangeTypes changeType;

		// Token: 0x040020CB RID: 8395
		private string name;

		// Token: 0x040020CC RID: 8396
		private string oldName;

		// Token: 0x040020CD RID: 8397
		private bool timedOut;

		// Token: 0x040020CE RID: 8398
		internal static readonly WaitForChangedResult TimedOutResult = new WaitForChangedResult((WatcherChangeTypes)0, null, true);
	}
}
