using System;

namespace Microsoft.Web.Infrastructure.DynamicModuleHelper
{
	// Token: 0x0200000D RID: 13
	internal sealed class DynamicModuleRegistryEntry
	{
		// Token: 0x06000032 RID: 50 RVA: 0x0000295A File Offset: 0x00000B5A
		public DynamicModuleRegistryEntry(string name, string type)
		{
			this.Name = name;
			this.Type = type;
		}

		// Token: 0x04000015 RID: 21
		public readonly string Name;

		// Token: 0x04000016 RID: 22
		public readonly string Type;
	}
}
