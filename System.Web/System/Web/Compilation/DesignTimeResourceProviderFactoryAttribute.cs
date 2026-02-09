using System;

namespace System.Web.Compilation
{
	// Token: 0x02000838 RID: 2104
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class DesignTimeResourceProviderFactoryAttribute : Attribute
	{
		// Token: 0x0600647D RID: 25725 RVA: 0x001603DA File Offset: 0x0015E5DA
		public DesignTimeResourceProviderFactoryAttribute(Type factoryType)
		{
			this._factoryTypeName = factoryType.AssemblyQualifiedName;
		}

		// Token: 0x0600647E RID: 25726 RVA: 0x001603EE File Offset: 0x0015E5EE
		public DesignTimeResourceProviderFactoryAttribute(string factoryTypeName)
		{
			this._factoryTypeName = factoryTypeName;
		}

		// Token: 0x17001C4C RID: 7244
		// (get) Token: 0x0600647F RID: 25727 RVA: 0x001603FD File Offset: 0x0015E5FD
		public string FactoryTypeName
		{
			get
			{
				return this._factoryTypeName;
			}
		}

		// Token: 0x06006480 RID: 25728 RVA: 0x00160405 File Offset: 0x0015E605
		public override bool IsDefaultAttribute()
		{
			return this._factoryTypeName == null;
		}

		// Token: 0x040033DE RID: 13278
		private string _factoryTypeName;
	}
}
