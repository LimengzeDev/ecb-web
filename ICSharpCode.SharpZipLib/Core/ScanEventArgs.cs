using System;

namespace ICSharpCode.SharpZipLib.Core
{
	// Token: 0x0200000C RID: 12
	public class ScanEventArgs : EventArgs
	{
		// Token: 0x06000081 RID: 129 RVA: 0x00006EA0 File Offset: 0x00005EA0
		public ScanEventArgs(string name)
		{
			this.name_ = name;
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00006EC4 File Offset: 0x00005EC4
		public string Name
		{
			get
			{
				return this.name_;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00006ED8 File Offset: 0x00005ED8
		// (set) Token: 0x06000084 RID: 132 RVA: 0x00006EEC File Offset: 0x00005EEC
		public bool ContinueRunning
		{
			get
			{
				return this.continueRunning_;
			}
			set
			{
				this.continueRunning_ = value;
			}
		}

		// Token: 0x0400006D RID: 109
		private string name_;

		// Token: 0x0400006E RID: 110
		private bool continueRunning_ = true;
	}
}
