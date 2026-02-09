using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x020005A3 RID: 1443
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class RefreshEventArgs : EventArgs
	{
		// Token: 0x060035F1 RID: 13809 RVA: 0x000EB911 File Offset: 0x000E9B11
		public RefreshEventArgs(object componentChanged)
		{
			this.componentChanged = componentChanged;
			this.typeChanged = componentChanged.GetType();
		}

		// Token: 0x060035F2 RID: 13810 RVA: 0x000EB92C File Offset: 0x000E9B2C
		public RefreshEventArgs(Type typeChanged)
		{
			this.typeChanged = typeChanged;
		}

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x060035F3 RID: 13811 RVA: 0x000EB93B File Offset: 0x000E9B3B
		public object ComponentChanged
		{
			get
			{
				return this.componentChanged;
			}
		}

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x060035F4 RID: 13812 RVA: 0x000EB943 File Offset: 0x000E9B43
		public Type TypeChanged
		{
			get
			{
				return this.typeChanged;
			}
		}

		// Token: 0x04002A6F RID: 10863
		private object componentChanged;

		// Token: 0x04002A70 RID: 10864
		private Type typeChanged;
	}
}
