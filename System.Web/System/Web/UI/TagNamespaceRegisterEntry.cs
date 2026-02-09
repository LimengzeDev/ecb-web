using System;

namespace System.Web.UI
{
	// Token: 0x02000242 RID: 578
	internal class TagNamespaceRegisterEntry : RegisterDirectiveEntry
	{
		// Token: 0x06001AE6 RID: 6886 RVA: 0x000546A4 File Offset: 0x000528A4
		internal TagNamespaceRegisterEntry(string tagPrefix, string namespaceName, string assemblyName) : base(tagPrefix)
		{
			this._ns = namespaceName;
			this._assemblyName = assemblyName;
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06001AE7 RID: 6887 RVA: 0x000546BB File Offset: 0x000528BB
		internal string Namespace
		{
			get
			{
				return this._ns;
			}
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06001AE8 RID: 6888 RVA: 0x000546C3 File Offset: 0x000528C3
		internal string AssemblyName
		{
			get
			{
				return this._assemblyName;
			}
		}

		// Token: 0x04001873 RID: 6259
		private string _ns;

		// Token: 0x04001874 RID: 6260
		private string _assemblyName;
	}
}
