using System;

namespace System.Web.Compilation
{
	// Token: 0x0200080A RID: 2058
	internal abstract class BuildProviderInfo
	{
		// Token: 0x17001BF7 RID: 7159
		// (get) Token: 0x060062D3 RID: 25299
		internal abstract Type Type { get; }

		// Token: 0x17001BF8 RID: 7160
		// (get) Token: 0x060062D4 RID: 25300 RVA: 0x0015A300 File Offset: 0x00158500
		internal BuildProviderAppliesTo AppliesTo
		{
			get
			{
				if (this._appliesTo != (BuildProviderAppliesTo)0)
				{
					return this._appliesTo;
				}
				object[] customAttributes = this.Type.GetCustomAttributes(typeof(BuildProviderAppliesToAttribute), true);
				if (customAttributes != null && customAttributes.Length != 0)
				{
					this._appliesTo = ((BuildProviderAppliesToAttribute)customAttributes[0]).AppliesTo;
				}
				else
				{
					this._appliesTo = BuildProviderAppliesTo.All;
				}
				return this._appliesTo;
			}
		}

		// Token: 0x0400333D RID: 13117
		private BuildProviderAppliesTo _appliesTo;
	}
}
