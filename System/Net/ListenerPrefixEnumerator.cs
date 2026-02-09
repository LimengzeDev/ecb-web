using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Net
{
	// Token: 0x020000FA RID: 250
	internal class ListenerPrefixEnumerator : IEnumerator<string>, IDisposable, IEnumerator
	{
		// Token: 0x060008FB RID: 2299 RVA: 0x00032AB2 File Offset: 0x00030CB2
		internal ListenerPrefixEnumerator(IEnumerator enumerator)
		{
			this.enumerator = enumerator;
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x00032AC1 File Offset: 0x00030CC1
		public string Current
		{
			get
			{
				return (string)this.enumerator.Current;
			}
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x00032AD3 File Offset: 0x00030CD3
		public bool MoveNext()
		{
			return this.enumerator.MoveNext();
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x00032AE0 File Offset: 0x00030CE0
		public void Dispose()
		{
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x00032AE2 File Offset: 0x00030CE2
		void IEnumerator.Reset()
		{
			this.enumerator.Reset();
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000900 RID: 2304 RVA: 0x00032AEF File Offset: 0x00030CEF
		object IEnumerator.Current
		{
			get
			{
				return this.enumerator.Current;
			}
		}

		// Token: 0x04000E04 RID: 3588
		private IEnumerator enumerator;
	}
}
