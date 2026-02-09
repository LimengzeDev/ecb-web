using System;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x02000603 RID: 1539
	[AttributeUsage(AttributeTargets.Class, Inherited = false)]
	public sealed class DefaultSerializationProviderAttribute : Attribute
	{
		// Token: 0x06003891 RID: 14481 RVA: 0x000F0FF9 File Offset: 0x000EF1F9
		public DefaultSerializationProviderAttribute(Type providerType)
		{
			if (providerType == null)
			{
				throw new ArgumentNullException("providerType");
			}
			this._providerTypeName = providerType.AssemblyQualifiedName;
		}

		// Token: 0x06003892 RID: 14482 RVA: 0x000F1021 File Offset: 0x000EF221
		public DefaultSerializationProviderAttribute(string providerTypeName)
		{
			if (providerTypeName == null)
			{
				throw new ArgumentNullException("providerTypeName");
			}
			this._providerTypeName = providerTypeName;
		}

		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x06003893 RID: 14483 RVA: 0x000F103E File Offset: 0x000EF23E
		public string ProviderTypeName
		{
			get
			{
				return this._providerTypeName;
			}
		}

		// Token: 0x04002B51 RID: 11089
		private string _providerTypeName;
	}
}
