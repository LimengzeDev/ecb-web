using System;

namespace System.Configuration
{
	// Token: 0x020000A1 RID: 161
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]
	public sealed class SettingsProviderAttribute : Attribute
	{
		// Token: 0x060005A1 RID: 1441 RVA: 0x00022A19 File Offset: 0x00020C19
		public SettingsProviderAttribute(string providerTypeName)
		{
			this._providerTypeName = providerTypeName;
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x00022A28 File Offset: 0x00020C28
		public SettingsProviderAttribute(Type providerType)
		{
			if (providerType != null)
			{
				this._providerTypeName = providerType.AssemblyQualifiedName;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x00022A45 File Offset: 0x00020C45
		public string ProviderTypeName
		{
			get
			{
				return this._providerTypeName;
			}
		}

		// Token: 0x04000C36 RID: 3126
		private readonly string _providerTypeName;
	}
}
