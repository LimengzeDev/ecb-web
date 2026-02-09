using System;

namespace System.Web.UI
{
	// Token: 0x02000315 RID: 789
	internal class NamespaceEntry : SourceLineInfo
	{
		// Token: 0x060024F3 RID: 9459 RVA: 0x0007A353 File Offset: 0x00078553
		internal NamespaceEntry()
		{
		}

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x060024F4 RID: 9460 RVA: 0x0007A35B File Offset: 0x0007855B
		// (set) Token: 0x060024F5 RID: 9461 RVA: 0x0007A363 File Offset: 0x00078563
		internal string Namespace
		{
			get
			{
				return this._namespace;
			}
			set
			{
				this._namespace = value;
			}
		}

		// Token: 0x04001D59 RID: 7513
		private string _namespace;
	}
}
