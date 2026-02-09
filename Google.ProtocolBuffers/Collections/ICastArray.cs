using System;
using System.Collections.Generic;

namespace Google.ProtocolBuffers.Collections
{
	// Token: 0x02000018 RID: 24
	internal interface ICastArray
	{
		// Token: 0x0600010A RID: 266
		IEnumerable<TItemType> CastArray<TItemType>();
	}
}
