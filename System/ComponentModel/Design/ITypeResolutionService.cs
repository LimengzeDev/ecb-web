using System;
using System.Reflection;

namespace System.ComponentModel.Design
{
	// Token: 0x020005F9 RID: 1529
	public interface ITypeResolutionService
	{
		// Token: 0x0600384D RID: 14413
		Assembly GetAssembly(AssemblyName name);

		// Token: 0x0600384E RID: 14414
		Assembly GetAssembly(AssemblyName name, bool throwOnError);

		// Token: 0x0600384F RID: 14415
		Type GetType(string name);

		// Token: 0x06003850 RID: 14416
		Type GetType(string name, bool throwOnError);

		// Token: 0x06003851 RID: 14417
		Type GetType(string name, bool throwOnError, bool ignoreCase);

		// Token: 0x06003852 RID: 14418
		void ReferenceAssembly(AssemblyName name);

		// Token: 0x06003853 RID: 14419
		string GetPathOfAssembly(AssemblyName name);
	}
}
