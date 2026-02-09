using System;

namespace System.Web.Util
{
	// Token: 0x020001F3 RID: 499
	internal class DoubleLink
	{
		// Token: 0x060018D4 RID: 6356 RVA: 0x0004CAC0 File Offset: 0x0004ACC0
		internal DoubleLink()
		{
			this._prev = this;
			this._next = this;
		}

		// Token: 0x060018D5 RID: 6357 RVA: 0x0004CAE3 File Offset: 0x0004ACE3
		internal DoubleLink(object item) : this()
		{
			this.Item = item;
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x060018D6 RID: 6358 RVA: 0x0004CAF2 File Offset: 0x0004ACF2
		internal DoubleLink Next
		{
			get
			{
				return this._next;
			}
		}

		// Token: 0x060018D7 RID: 6359 RVA: 0x0004CAFA File Offset: 0x0004ACFA
		internal void InsertAfter(DoubleLink after)
		{
			this._prev = after;
			this._next = after._next;
			after._next = this;
			this._next._prev = this;
		}

		// Token: 0x060018D8 RID: 6360 RVA: 0x0004CB22 File Offset: 0x0004AD22
		internal void InsertBefore(DoubleLink before)
		{
			this._prev = before._prev;
			this._next = before;
			before._prev = this;
			this._prev._next = this;
		}

		// Token: 0x060018D9 RID: 6361 RVA: 0x0004CB4C File Offset: 0x0004AD4C
		internal void Remove()
		{
			this._prev._next = this._next;
			this._next._prev = this._prev;
			this._prev = this;
			this._next = this;
		}

		// Token: 0x0400178E RID: 6030
		internal DoubleLink _next;

		// Token: 0x0400178F RID: 6031
		internal DoubleLink _prev;

		// Token: 0x04001790 RID: 6032
		internal object Item;
	}
}
