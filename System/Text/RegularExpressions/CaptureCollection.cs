using System;
using System.Collections;

namespace System.Text.RegularExpressions
{
	// Token: 0x0200068B RID: 1675
	[__DynamicallyInvokable]
	[Serializable]
	public class CaptureCollection : ICollection, IEnumerable
	{
		// Token: 0x06003DE3 RID: 15843 RVA: 0x000FD1A1 File Offset: 0x000FB3A1
		internal CaptureCollection(Group group)
		{
			this._group = group;
			this._capcount = this._group._capcount;
		}

		// Token: 0x17000EA6 RID: 3750
		// (get) Token: 0x06003DE4 RID: 15844 RVA: 0x000FD1C1 File Offset: 0x000FB3C1
		public object SyncRoot
		{
			get
			{
				return this._group;
			}
		}

		// Token: 0x17000EA7 RID: 3751
		// (get) Token: 0x06003DE5 RID: 15845 RVA: 0x000FD1C9 File Offset: 0x000FB3C9
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000EA8 RID: 3752
		// (get) Token: 0x06003DE6 RID: 15846 RVA: 0x000FD1CC File Offset: 0x000FB3CC
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000EA9 RID: 3753
		// (get) Token: 0x06003DE7 RID: 15847 RVA: 0x000FD1CF File Offset: 0x000FB3CF
		[__DynamicallyInvokable]
		public int Count
		{
			[__DynamicallyInvokable]
			get
			{
				return this._capcount;
			}
		}

		// Token: 0x17000EAA RID: 3754
		[__DynamicallyInvokable]
		public Capture this[int i]
		{
			[__DynamicallyInvokable]
			get
			{
				return this.GetCapture(i);
			}
		}

		// Token: 0x06003DE9 RID: 15849 RVA: 0x000FD1E0 File Offset: 0x000FB3E0
		public void CopyTo(Array array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			int num = arrayIndex;
			for (int i = 0; i < this.Count; i++)
			{
				array.SetValue(this[i], num);
				num++;
			}
		}

		// Token: 0x06003DEA RID: 15850 RVA: 0x000FD220 File Offset: 0x000FB420
		[__DynamicallyInvokable]
		public IEnumerator GetEnumerator()
		{
			return new CaptureEnumerator(this);
		}

		// Token: 0x06003DEB RID: 15851 RVA: 0x000FD228 File Offset: 0x000FB428
		internal Capture GetCapture(int i)
		{
			if (i == this._capcount - 1 && i >= 0)
			{
				return this._group;
			}
			if (i >= this._capcount || i < 0)
			{
				throw new ArgumentOutOfRangeException("i");
			}
			if (this._captures == null)
			{
				this._captures = new Capture[this._capcount];
				for (int j = 0; j < this._capcount - 1; j++)
				{
					this._captures[j] = new Capture(this._group._text, this._group._caps[j * 2], this._group._caps[j * 2 + 1]);
				}
			}
			return this._captures[i];
		}

		// Token: 0x04002CDE RID: 11486
		internal Group _group;

		// Token: 0x04002CDF RID: 11487
		internal int _capcount;

		// Token: 0x04002CE0 RID: 11488
		internal Capture[] _captures;
	}
}
