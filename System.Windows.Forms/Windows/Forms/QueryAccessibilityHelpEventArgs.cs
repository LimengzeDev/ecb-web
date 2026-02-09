using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x02000326 RID: 806
	[ComVisible(true)]
	public class QueryAccessibilityHelpEventArgs : EventArgs
	{
		// Token: 0x0600320B RID: 12811 RVA: 0x000888D3 File Offset: 0x00086AD3
		public QueryAccessibilityHelpEventArgs()
		{
		}

		// Token: 0x0600320C RID: 12812 RVA: 0x000EA1BF File Offset: 0x000E83BF
		public QueryAccessibilityHelpEventArgs(string helpNamespace, string helpString, string helpKeyword)
		{
			this.helpNamespace = helpNamespace;
			this.helpString = helpString;
			this.helpKeyword = helpKeyword;
		}

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x0600320D RID: 12813 RVA: 0x000EA1DC File Offset: 0x000E83DC
		// (set) Token: 0x0600320E RID: 12814 RVA: 0x000EA1E4 File Offset: 0x000E83E4
		public string HelpNamespace
		{
			get
			{
				return this.helpNamespace;
			}
			set
			{
				this.helpNamespace = value;
			}
		}

		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x0600320F RID: 12815 RVA: 0x000EA1ED File Offset: 0x000E83ED
		// (set) Token: 0x06003210 RID: 12816 RVA: 0x000EA1F5 File Offset: 0x000E83F5
		public string HelpString
		{
			get
			{
				return this.helpString;
			}
			set
			{
				this.helpString = value;
			}
		}

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x06003211 RID: 12817 RVA: 0x000EA1FE File Offset: 0x000E83FE
		// (set) Token: 0x06003212 RID: 12818 RVA: 0x000EA206 File Offset: 0x000E8406
		public string HelpKeyword
		{
			get
			{
				return this.helpKeyword;
			}
			set
			{
				this.helpKeyword = value;
			}
		}

		// Token: 0x04001E33 RID: 7731
		private string helpNamespace;

		// Token: 0x04001E34 RID: 7732
		private string helpString;

		// Token: 0x04001E35 RID: 7733
		private string helpKeyword;
	}
}
