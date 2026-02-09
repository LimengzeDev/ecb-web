using System;
using System.Collections;

namespace System.Web.Util
{
	// Token: 0x020001F5 RID: 501
	internal class DoubleLinkListEnumerator : IEnumerator
	{
		// Token: 0x060018E0 RID: 6368 RVA: 0x0004CBDD File Offset: 0x0004ADDD
		internal DoubleLinkListEnumerator(DoubleLinkList list)
		{
			this._list = list;
			this._current = list;
		}

		// Token: 0x060018E1 RID: 6369 RVA: 0x0004CBF3 File Offset: 0x0004ADF3
		public void Reset()
		{
			this._current = this._list;
		}

		// Token: 0x060018E2 RID: 6370 RVA: 0x0004CC01 File Offset: 0x0004AE01
		public bool MoveNext()
		{
			if (this._current.Next == this._list)
			{
				this._current = null;
				return false;
			}
			this._current = this._current.Next;
			return true;
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x060018E3 RID: 6371 RVA: 0x0004CC31 File Offset: 0x0004AE31
		public object Current
		{
			get
			{
				if (this._current == null || this._current == this._list)
				{
					throw new InvalidOperationException();
				}
				return this._current.Item;
			}
		}

		// Token: 0x060018E4 RID: 6372 RVA: 0x0004CC5A File Offset: 0x0004AE5A
		internal DoubleLink GetDoubleLink()
		{
			return this._current;
		}

		// Token: 0x04001791 RID: 6033
		private DoubleLinkList _list;

		// Token: 0x04001792 RID: 6034
		private DoubleLink _current;
	}
}
