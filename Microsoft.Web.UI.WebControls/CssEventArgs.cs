using System;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000007 RID: 7
	public class CssEventArgs : EventArgs
	{
		// Token: 0x06000061 RID: 97 RVA: 0x000034BC File Offset: 0x000024BC
		public CssEventArgs(string name, string value)
		{
			this.Name = name;
			this.Value = value;
		}

		// Token: 0x04000010 RID: 16
		public readonly string Name;

		// Token: 0x04000011 RID: 17
		public readonly string Value;
	}
}
