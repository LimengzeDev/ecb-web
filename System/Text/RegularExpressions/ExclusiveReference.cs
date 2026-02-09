using System;
using System.Threading;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000687 RID: 1671
	internal sealed class ExclusiveReference
	{
		// Token: 0x06003DD0 RID: 15824 RVA: 0x000FCAC0 File Offset: 0x000FACC0
		internal object Get()
		{
			if (Interlocked.Exchange(ref this._locked, 1) != 0)
			{
				return null;
			}
			object @ref = this._ref;
			if (@ref == null)
			{
				this._locked = 0;
				return null;
			}
			this._obj = @ref;
			return @ref;
		}

		// Token: 0x06003DD1 RID: 15825 RVA: 0x000FCAF8 File Offset: 0x000FACF8
		internal void Release(object obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (this._obj == obj)
			{
				this._obj = null;
				this._locked = 0;
				return;
			}
			if (this._obj == null && Interlocked.Exchange(ref this._locked, 1) == 0)
			{
				if (this._ref == null)
				{
					this._ref = (RegexRunner)obj;
				}
				this._locked = 0;
				return;
			}
		}

		// Token: 0x04002CCC RID: 11468
		private RegexRunner _ref;

		// Token: 0x04002CCD RID: 11469
		private object _obj;

		// Token: 0x04002CCE RID: 11470
		private int _locked;
	}
}
