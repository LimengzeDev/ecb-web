using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004C3 RID: 1219
	public class ServerValidateEventArgs : EventArgs
	{
		// Token: 0x06003CAF RID: 15535 RVA: 0x000C464B File Offset: 0x000C284B
		public ServerValidateEventArgs(string value, bool isValid)
		{
			this.isValid = isValid;
			this.value = value;
		}

		// Token: 0x170011B9 RID: 4537
		// (get) Token: 0x06003CB0 RID: 15536 RVA: 0x000C4661 File Offset: 0x000C2861
		public string Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x170011BA RID: 4538
		// (get) Token: 0x06003CB1 RID: 15537 RVA: 0x000C4669 File Offset: 0x000C2869
		// (set) Token: 0x06003CB2 RID: 15538 RVA: 0x000C4671 File Offset: 0x000C2871
		public bool IsValid
		{
			get
			{
				return this.isValid;
			}
			set
			{
				this.isValid = value;
			}
		}

		// Token: 0x04002390 RID: 9104
		private bool isValid;

		// Token: 0x04002391 RID: 9105
		private string value;
	}
}
