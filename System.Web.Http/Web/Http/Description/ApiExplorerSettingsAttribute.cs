using System;

namespace System.Web.Http.Description
{
	// Token: 0x0200002B RID: 43
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
	public sealed class ApiExplorerSettingsAttribute : Attribute
	{
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000EA RID: 234 RVA: 0x000058AD File Offset: 0x00003AAD
		// (set) Token: 0x060000EB RID: 235 RVA: 0x000058B5 File Offset: 0x00003AB5
		public bool IgnoreApi { get; set; }
	}
}
