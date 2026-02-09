using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000679 RID: 1657
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
	public sealed class ModelBinderProviderOptionsAttribute : Attribute
	{
		// Token: 0x1700172F RID: 5935
		// (get) Token: 0x060050A0 RID: 20640 RVA: 0x00116014 File Offset: 0x00114214
		// (set) Token: 0x060050A1 RID: 20641 RVA: 0x0011601C File Offset: 0x0011421C
		public bool FrontOfList { get; set; }
	}
}
