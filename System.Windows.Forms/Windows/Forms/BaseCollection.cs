using System;
using System.Collections;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x0200011E RID: 286
	public class BaseCollection : MarshalByRefObject, ICollection, IEnumerable
	{
		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000763 RID: 1891 RVA: 0x000164C6 File Offset: 0x000146C6
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public virtual int Count
		{
			get
			{
				return this.List.Count;
			}
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x000164D3 File Offset: 0x000146D3
		public void CopyTo(Array ar, int index)
		{
			this.List.CopyTo(ar, index);
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x000164E2 File Offset: 0x000146E2
		public IEnumerator GetEnumerator()
		{
			return this.List.GetEnumerator();
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x000069ED File Offset: 0x00004BED
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000769 RID: 1897 RVA: 0x0000DE8C File Offset: 0x0000C08C
		protected virtual ArrayList List
		{
			get
			{
				return null;
			}
		}
	}
}
