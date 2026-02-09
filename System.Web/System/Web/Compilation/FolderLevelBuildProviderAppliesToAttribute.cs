using System;

namespace System.Web.Compilation
{
	// Token: 0x0200083E RID: 2110
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public sealed class FolderLevelBuildProviderAppliesToAttribute : Attribute
	{
		// Token: 0x06006496 RID: 25750 RVA: 0x001606AF File Offset: 0x0015E8AF
		public FolderLevelBuildProviderAppliesToAttribute(FolderLevelBuildProviderAppliesTo appliesTo)
		{
			this._appliesTo = appliesTo;
		}

		// Token: 0x17001C53 RID: 7251
		// (get) Token: 0x06006497 RID: 25751 RVA: 0x001606BE File Offset: 0x0015E8BE
		public FolderLevelBuildProviderAppliesTo AppliesTo
		{
			get
			{
				return this._appliesTo;
			}
		}

		// Token: 0x040033EA RID: 13290
		private FolderLevelBuildProviderAppliesTo _appliesTo;
	}
}
