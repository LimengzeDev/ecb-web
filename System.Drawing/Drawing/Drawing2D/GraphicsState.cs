using System;

namespace System.Drawing.Drawing2D
{
	// Token: 0x020000C2 RID: 194
	public sealed class GraphicsState : MarshalByRefObject
	{
		// Token: 0x06000AD8 RID: 2776 RVA: 0x00027C08 File Offset: 0x00025E08
		internal GraphicsState(int nativeState)
		{
			this.nativeState = nativeState;
		}

		// Token: 0x04000992 RID: 2450
		internal int nativeState;
	}
}
