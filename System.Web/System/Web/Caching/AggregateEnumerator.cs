using System;
using System.Collections;

namespace System.Web.Caching
{
	// Token: 0x02000873 RID: 2163
	internal class AggregateEnumerator : IDictionaryEnumerator, IEnumerator
	{
		// Token: 0x060065F2 RID: 26098 RVA: 0x001674DE File Offset: 0x001656DE
		internal AggregateEnumerator(IDictionaryEnumerator[] enumerators)
		{
			this._enumerators = enumerators;
		}

		// Token: 0x060065F3 RID: 26099 RVA: 0x001674F0 File Offset: 0x001656F0
		public bool MoveNext()
		{
			bool flag;
			for (;;)
			{
				flag = this._enumerators[this._iCurrent].MoveNext();
				if (flag || this._iCurrent == this._enumerators.Length - 1)
				{
					break;
				}
				this._iCurrent++;
			}
			return flag;
		}

		// Token: 0x060065F4 RID: 26100 RVA: 0x00167538 File Offset: 0x00165738
		public void Reset()
		{
			for (int i = 0; i <= this._iCurrent; i++)
			{
				this._enumerators[i].Reset();
			}
			this._iCurrent = 0;
		}

		// Token: 0x17001C88 RID: 7304
		// (get) Token: 0x060065F5 RID: 26101 RVA: 0x0016756A File Offset: 0x0016576A
		public object Current
		{
			get
			{
				return this._enumerators[this._iCurrent].Current;
			}
		}

		// Token: 0x17001C89 RID: 7305
		// (get) Token: 0x060065F6 RID: 26102 RVA: 0x0016757E File Offset: 0x0016577E
		public object Key
		{
			get
			{
				return this._enumerators[this._iCurrent].Key;
			}
		}

		// Token: 0x17001C8A RID: 7306
		// (get) Token: 0x060065F7 RID: 26103 RVA: 0x00167592 File Offset: 0x00165792
		public object Value
		{
			get
			{
				return this._enumerators[this._iCurrent].Value;
			}
		}

		// Token: 0x17001C8B RID: 7307
		// (get) Token: 0x060065F8 RID: 26104 RVA: 0x001675A6 File Offset: 0x001657A6
		public DictionaryEntry Entry
		{
			get
			{
				return this._enumerators[this._iCurrent].Entry;
			}
		}

		// Token: 0x04003486 RID: 13446
		private IDictionaryEnumerator[] _enumerators;

		// Token: 0x04003487 RID: 13447
		private int _iCurrent;
	}
}
