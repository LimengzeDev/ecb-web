using System;
using System.Collections;

namespace System.ComponentModel.Design
{
	// Token: 0x020005E2 RID: 1506
	public interface IComponentDiscoveryService
	{
		// Token: 0x060037D9 RID: 14297
		ICollection GetComponentTypes(IDesignerHost designerHost, Type baseType);
	}
}
