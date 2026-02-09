using System;

namespace System.Drawing.Drawing2D
{
	// Token: 0x020000BF RID: 191
	public sealed class GraphicsContainer : MarshalByRefObject
	{
		// Token: 0x06000A64 RID: 2660 RVA: 0x00025EDA File Offset: 0x000240DA
		internal GraphicsContainer(int graphicsContainer)
		{
			this.nativeGraphicsContainer = graphicsContainer;
		}

		// Token: 0x0400098F RID: 2447
		internal int nativeGraphicsContainer;
	}
}
