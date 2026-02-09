using System;
using System.Runtime.InteropServices;

namespace System.ComponentModel
{
	// Token: 0x0200055C RID: 1372
	[ComVisible(true)]
	public interface IContainer : IDisposable
	{
		// Token: 0x0600337E RID: 13182
		void Add(IComponent component);

		// Token: 0x0600337F RID: 13183
		void Add(IComponent component, string name);

		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x06003380 RID: 13184
		ComponentCollection Components { get; }

		// Token: 0x06003381 RID: 13185
		void Remove(IComponent component);
	}
}
