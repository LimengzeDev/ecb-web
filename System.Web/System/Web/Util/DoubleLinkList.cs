using System;

namespace System.Web.Util
{
	// Token: 0x020001F4 RID: 500
	internal class DoubleLinkList : DoubleLink
	{
		// Token: 0x060018DA RID: 6362 RVA: 0x0004CB8B File Offset: 0x0004AD8B
		internal DoubleLinkList()
		{
		}

		// Token: 0x060018DB RID: 6363 RVA: 0x0004CB93 File Offset: 0x0004AD93
		internal bool IsEmpty()
		{
			return this._next == this;
		}

		// Token: 0x060018DC RID: 6364 RVA: 0x0004CB9E File Offset: 0x0004AD9E
		internal virtual void InsertHead(DoubleLink entry)
		{
			entry.InsertAfter(this);
		}

		// Token: 0x060018DD RID: 6365 RVA: 0x0004CBA7 File Offset: 0x0004ADA7
		internal virtual void InsertTail(DoubleLink entry)
		{
			entry.InsertBefore(this);
		}

		// Token: 0x060018DE RID: 6366 RVA: 0x0004CBB0 File Offset: 0x0004ADB0
		internal DoubleLinkListEnumerator GetEnumerator()
		{
			return new DoubleLinkListEnumerator(this);
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x060018DF RID: 6367 RVA: 0x0004CBB8 File Offset: 0x0004ADB8
		internal int Length
		{
			get
			{
				int num = 0;
				DoubleLinkListEnumerator enumerator = this.GetEnumerator();
				while (enumerator.MoveNext())
				{
					num++;
				}
				return num;
			}
		}
	}
}
