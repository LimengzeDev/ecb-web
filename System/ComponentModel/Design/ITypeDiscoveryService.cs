using System;
using System.Collections;

namespace System.ComponentModel.Design
{
	// Token: 0x020005F8 RID: 1528
	public interface ITypeDiscoveryService
	{
		// Token: 0x0600384C RID: 14412
		ICollection GetTypes(Type baseType, bool excludeGlobalTypes);
	}
}
