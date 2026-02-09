using System;
using System.Threading;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000688 RID: 1672
	internal sealed class SharedReference
	{
		// Token: 0x06003DD3 RID: 15827 RVA: 0x000FCB68 File Offset: 0x000FAD68
		internal object Get()
		{
			if (Interlocked.Exchange(ref this._locked, 1) == 0)
			{
				object target = this._ref.Target;
				this._locked = 0;
				return target;
			}
			return null;
		}

		// Token: 0x06003DD4 RID: 15828 RVA: 0x000FCB99 File Offset: 0x000FAD99
		internal void Cache(object obj)
		{
			if (Interlocked.Exchange(ref this._locked, 1) == 0)
			{
				this._ref.Target = obj;
				this._locked = 0;
			}
		}

		// Token: 0x04002CCF RID: 11471
		private WeakReference _ref = new WeakReference(null);

		// Token: 0x04002CD0 RID: 11472
		private int _locked;
	}
}
