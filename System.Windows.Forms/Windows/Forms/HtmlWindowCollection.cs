using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x02000276 RID: 630
	public class HtmlWindowCollection : ICollection, IEnumerable
	{
		// Token: 0x06002634 RID: 9780 RVA: 0x000B59E3 File Offset: 0x000B3BE3
		internal HtmlWindowCollection(HtmlShimManager shimManager, UnsafeNativeMethods.IHTMLFramesCollection2 collection)
		{
			this.htmlFramesCollection2 = collection;
			this.shimManager = shimManager;
		}

		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x06002635 RID: 9781 RVA: 0x000B59F9 File Offset: 0x000B3BF9
		private UnsafeNativeMethods.IHTMLFramesCollection2 NativeHTMLFramesCollection2
		{
			get
			{
				return this.htmlFramesCollection2;
			}
		}

		// Token: 0x17000944 RID: 2372
		public HtmlWindow this[int index]
		{
			get
			{
				if (index < 0 || index >= this.Count)
				{
					throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidBoundArgument", new object[]
					{
						"index",
						index,
						0,
						this.Count - 1
					}));
				}
				object obj = index;
				UnsafeNativeMethods.IHTMLWindow2 ihtmlwindow = this.NativeHTMLFramesCollection2.Item(ref obj) as UnsafeNativeMethods.IHTMLWindow2;
				if (ihtmlwindow == null)
				{
					return null;
				}
				return new HtmlWindow(this.shimManager, ihtmlwindow);
			}
		}

		// Token: 0x17000945 RID: 2373
		public HtmlWindow this[string windowId]
		{
			get
			{
				object obj = windowId;
				UnsafeNativeMethods.IHTMLWindow2 ihtmlwindow = null;
				try
				{
					ihtmlwindow = (this.htmlFramesCollection2.Item(ref obj) as UnsafeNativeMethods.IHTMLWindow2);
				}
				catch (COMException)
				{
					throw new ArgumentException(SR.GetString("InvalidArgument", new object[]
					{
						"windowId",
						windowId
					}));
				}
				if (ihtmlwindow == null)
				{
					return null;
				}
				return new HtmlWindow(this.shimManager, ihtmlwindow);
			}
		}

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x06002638 RID: 9784 RVA: 0x000B5AFC File Offset: 0x000B3CFC
		public int Count
		{
			get
			{
				return this.NativeHTMLFramesCollection2.GetLength();
			}
		}

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x06002639 RID: 9785 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x0600263A RID: 9786 RVA: 0x000069ED File Offset: 0x00004BED
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x0600263B RID: 9787 RVA: 0x000B5B0C File Offset: 0x000B3D0C
		void ICollection.CopyTo(Array dest, int index)
		{
			int count = this.Count;
			for (int i = 0; i < count; i++)
			{
				dest.SetValue(this[i], index++);
			}
		}

		// Token: 0x0600263C RID: 9788 RVA: 0x000B5B40 File Offset: 0x000B3D40
		public IEnumerator GetEnumerator()
		{
			HtmlWindow[] array = new HtmlWindow[this.Count];
			((ICollection)this).CopyTo(array, 0);
			return array.GetEnumerator();
		}

		// Token: 0x04001033 RID: 4147
		private UnsafeNativeMethods.IHTMLFramesCollection2 htmlFramesCollection2;

		// Token: 0x04001034 RID: 4148
		private HtmlShimManager shimManager;
	}
}
