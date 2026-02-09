using System;
using System.Collections;

namespace System.Web
{
	// Token: 0x020000BE RID: 190
	internal class HttpStaticObjectsEnumerator : IDictionaryEnumerator, IEnumerator
	{
		// Token: 0x06000D3B RID: 3387 RVA: 0x00025130 File Offset: 0x00023330
		internal HttpStaticObjectsEnumerator(IDictionaryEnumerator e)
		{
			this._enum = e;
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x0002513F File Offset: 0x0002333F
		public void Reset()
		{
			this._enum.Reset();
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x0002514C File Offset: 0x0002334C
		public bool MoveNext()
		{
			return this._enum.MoveNext();
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06000D3E RID: 3390 RVA: 0x00025159 File Offset: 0x00023359
		public object Key
		{
			get
			{
				return this._enum.Key;
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06000D3F RID: 3391 RVA: 0x00025168 File Offset: 0x00023368
		public object Value
		{
			get
			{
				HttpStaticObjectsEntry httpStaticObjectsEntry = (HttpStaticObjectsEntry)this._enum.Value;
				if (httpStaticObjectsEntry == null)
				{
					return null;
				}
				return httpStaticObjectsEntry.Instance;
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06000D40 RID: 3392 RVA: 0x00025191 File Offset: 0x00023391
		public object Current
		{
			get
			{
				return this.Entry;
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06000D41 RID: 3393 RVA: 0x0002519E File Offset: 0x0002339E
		public DictionaryEntry Entry
		{
			get
			{
				return new DictionaryEntry(this._enum.Key, this.Value);
			}
		}

		// Token: 0x040004E8 RID: 1256
		private IDictionaryEnumerator _enum;
	}
}
