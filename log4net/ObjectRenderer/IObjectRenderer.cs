using System;
using System.IO;

namespace log4net.ObjectRenderer
{
	// Token: 0x020000BA RID: 186
	public interface IObjectRenderer
	{
		// Token: 0x0600054E RID: 1358
		void RenderObject(RendererMap rendererMap, object obj, TextWriter writer);
	}
}
