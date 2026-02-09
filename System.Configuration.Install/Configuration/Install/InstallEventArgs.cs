using System;
using System.Collections;

namespace System.Configuration.Install
{
	// Token: 0x02000011 RID: 17
	public class InstallEventArgs : EventArgs
	{
		// Token: 0x06000082 RID: 130 RVA: 0x000048B2 File Offset: 0x00002AB2
		public InstallEventArgs()
		{
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000048BA File Offset: 0x00002ABA
		public InstallEventArgs(IDictionary savedState)
		{
			this.savedState = savedState;
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000084 RID: 132 RVA: 0x000048C9 File Offset: 0x00002AC9
		public IDictionary SavedState
		{
			get
			{
				return this.savedState;
			}
		}

		// Token: 0x040000C3 RID: 195
		private IDictionary savedState;
	}
}
