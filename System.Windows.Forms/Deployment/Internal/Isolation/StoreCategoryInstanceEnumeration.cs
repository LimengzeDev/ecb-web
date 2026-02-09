using System;
using System.Collections;
using System.Security;

namespace System.Deployment.Internal.Isolation
{
	// Token: 0x02000037 RID: 55
	internal class StoreCategoryInstanceEnumeration : IEnumerator
	{
		// Token: 0x0600010B RID: 267 RVA: 0x00006D10 File Offset: 0x00004F10
		[SecuritySafeCritical]
		public StoreCategoryInstanceEnumeration(IEnumSTORE_CATEGORY_INSTANCE pI)
		{
			this._enum = pI;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x000069ED File Offset: 0x00004BED
		public IEnumerator GetEnumerator()
		{
			return this;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00006D1F File Offset: 0x00004F1F
		private STORE_CATEGORY_INSTANCE GetCurrent()
		{
			if (!this._fValid)
			{
				throw new InvalidOperationException();
			}
			return this._current;
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00006D35 File Offset: 0x00004F35
		object IEnumerator.Current
		{
			get
			{
				return this.GetCurrent();
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00006D42 File Offset: 0x00004F42
		public STORE_CATEGORY_INSTANCE Current
		{
			get
			{
				return this.GetCurrent();
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00006D4C File Offset: 0x00004F4C
		[SecuritySafeCritical]
		public bool MoveNext()
		{
			STORE_CATEGORY_INSTANCE[] array = new STORE_CATEGORY_INSTANCE[1];
			uint num = this._enum.Next(1U, array);
			if (num == 1U)
			{
				this._current = array[0];
			}
			return this._fValid = (num == 1U);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00006D8C File Offset: 0x00004F8C
		[SecuritySafeCritical]
		public void Reset()
		{
			this._fValid = false;
			this._enum.Reset();
		}

		// Token: 0x04000129 RID: 297
		private IEnumSTORE_CATEGORY_INSTANCE _enum;

		// Token: 0x0400012A RID: 298
		private bool _fValid;

		// Token: 0x0400012B RID: 299
		private STORE_CATEGORY_INSTANCE _current;
	}
}
