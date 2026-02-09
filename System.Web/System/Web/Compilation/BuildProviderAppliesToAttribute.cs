using System;

namespace System.Web.Compilation
{
	// Token: 0x0200080C RID: 2060
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public sealed class BuildProviderAppliesToAttribute : Attribute
	{
		// Token: 0x060062D6 RID: 25302 RVA: 0x0015A35C File Offset: 0x0015855C
		public BuildProviderAppliesToAttribute(BuildProviderAppliesTo appliesTo)
		{
			this._appliesTo = appliesTo;
		}

		// Token: 0x17001BF9 RID: 7161
		// (get) Token: 0x060062D7 RID: 25303 RVA: 0x0015A36B File Offset: 0x0015856B
		public BuildProviderAppliesTo AppliesTo
		{
			get
			{
				return this._appliesTo;
			}
		}

		// Token: 0x04003343 RID: 13123
		private BuildProviderAppliesTo _appliesTo;
	}
}
