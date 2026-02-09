using System;

namespace System.Data.Common
{
	// Token: 0x020002F8 RID: 760
	internal class DbProviderFactoryConfigSection
	{
		// Token: 0x06003080 RID: 12416 RVA: 0x0012FE0C File Offset: 0x0012F20C
		public DbProviderFactoryConfigSection(Type FactoryType, string FactoryName, string FactoryDescription)
		{
			try
			{
				this.factType = FactoryType;
				this.name = FactoryName;
				this.invariantName = this.factType.Namespace.ToString();
				this.description = FactoryDescription;
				this.assemblyQualifiedName = this.factType.AssemblyQualifiedName.ToString();
			}
			catch
			{
				this.factType = null;
				this.name = string.Empty;
				this.invariantName = string.Empty;
				this.description = string.Empty;
				this.assemblyQualifiedName = string.Empty;
			}
		}

		// Token: 0x06003081 RID: 12417 RVA: 0x0012FEB4 File Offset: 0x0012F2B4
		public DbProviderFactoryConfigSection(string FactoryName, string FactoryInvariantName, string FactoryDescription, string FactoryAssemblyQualifiedName)
		{
			this.factType = null;
			this.name = FactoryName;
			this.invariantName = FactoryInvariantName;
			this.description = FactoryDescription;
			this.assemblyQualifiedName = FactoryAssemblyQualifiedName;
		}

		// Token: 0x06003082 RID: 12418 RVA: 0x0012FEEC File Offset: 0x0012F2EC
		public bool IsNull()
		{
			return this.factType == null && this.invariantName == string.Empty;
		}

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06003083 RID: 12419 RVA: 0x0012FF1C File Offset: 0x0012F31C
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06003084 RID: 12420 RVA: 0x0012FF30 File Offset: 0x0012F330
		public string InvariantName
		{
			get
			{
				return this.invariantName;
			}
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06003085 RID: 12421 RVA: 0x0012FF44 File Offset: 0x0012F344
		public string Description
		{
			get
			{
				return this.description;
			}
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06003086 RID: 12422 RVA: 0x0012FF58 File Offset: 0x0012F358
		public string AssemblyQualifiedName
		{
			get
			{
				return this.assemblyQualifiedName;
			}
		}

		// Token: 0x04001D34 RID: 7476
		private Type factType;

		// Token: 0x04001D35 RID: 7477
		private string name;

		// Token: 0x04001D36 RID: 7478
		private string invariantName;

		// Token: 0x04001D37 RID: 7479
		private string description;

		// Token: 0x04001D38 RID: 7480
		private string assemblyQualifiedName;
	}
}
