using System;
using System.Collections;

namespace HtmlAgilityPack
{
	// Token: 0x0200000B RID: 11
	public class MixedCodeDocumentFragmentList : IEnumerable
	{
		// Token: 0x060000C1 RID: 193 RVA: 0x00006318 File Offset: 0x00004518
		internal MixedCodeDocumentFragmentList(MixedCodeDocument doc)
		{
			this._doc = doc;
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00006332 File Offset: 0x00004532
		public MixedCodeDocument Doc
		{
			get
			{
				return this._doc;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x0000633A File Offset: 0x0000453A
		public int Count
		{
			get
			{
				return this._items.Count;
			}
		}

		// Token: 0x17000040 RID: 64
		public MixedCodeDocumentFragment this[int index]
		{
			get
			{
				return this._items[index] as MixedCodeDocumentFragment;
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000635A File Offset: 0x0000455A
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00006362 File Offset: 0x00004562
		public void Append(MixedCodeDocumentFragment newFragment)
		{
			if (newFragment == null)
			{
				throw new ArgumentNullException("newFragment");
			}
			this._items.Add(newFragment);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000637F File Offset: 0x0000457F
		public MixedCodeDocumentFragmentList.MixedCodeDocumentFragmentEnumerator GetEnumerator()
		{
			return new MixedCodeDocumentFragmentList.MixedCodeDocumentFragmentEnumerator(this._items);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000638C File Offset: 0x0000458C
		public void Prepend(MixedCodeDocumentFragment newFragment)
		{
			if (newFragment == null)
			{
				throw new ArgumentNullException("newFragment");
			}
			this._items.Insert(0, newFragment);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000063AC File Offset: 0x000045AC
		public void Remove(MixedCodeDocumentFragment fragment)
		{
			if (fragment == null)
			{
				throw new ArgumentNullException("fragment");
			}
			int fragmentIndex = this.GetFragmentIndex(fragment);
			if (fragmentIndex == -1)
			{
				throw new IndexOutOfRangeException();
			}
			this.RemoveAt(fragmentIndex);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x000063E0 File Offset: 0x000045E0
		public void RemoveAll()
		{
			this._items.Clear();
		}

		// Token: 0x060000CB RID: 203 RVA: 0x000063ED File Offset: 0x000045ED
		public void RemoveAt(int index)
		{
			this._items.RemoveAt(index);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000063FB File Offset: 0x000045FB
		internal void Clear()
		{
			this._items.Clear();
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00006408 File Offset: 0x00004608
		internal int GetFragmentIndex(MixedCodeDocumentFragment fragment)
		{
			if (fragment == null)
			{
				throw new ArgumentNullException("fragment");
			}
			for (int i = 0; i < this._items.Count; i++)
			{
				if (this._items[i] == fragment)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x04000042 RID: 66
		private MixedCodeDocument _doc;

		// Token: 0x04000043 RID: 67
		private ArrayList _items = new ArrayList();

		// Token: 0x0200000C RID: 12
		public class MixedCodeDocumentFragmentEnumerator : IEnumerator
		{
			// Token: 0x060000CE RID: 206 RVA: 0x0000644B File Offset: 0x0000464B
			internal MixedCodeDocumentFragmentEnumerator(ArrayList items)
			{
				this._items = items;
				this._index = -1;
			}

			// Token: 0x17000041 RID: 65
			// (get) Token: 0x060000CF RID: 207 RVA: 0x00006461 File Offset: 0x00004661
			public MixedCodeDocumentFragment Current
			{
				get
				{
					return (MixedCodeDocumentFragment)this._items[this._index];
				}
			}

			// Token: 0x17000042 RID: 66
			// (get) Token: 0x060000D0 RID: 208 RVA: 0x00006479 File Offset: 0x00004679
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x060000D1 RID: 209 RVA: 0x00006481 File Offset: 0x00004681
			public bool MoveNext()
			{
				this._index++;
				return this._index < this._items.Count;
			}

			// Token: 0x060000D2 RID: 210 RVA: 0x000064A4 File Offset: 0x000046A4
			public void Reset()
			{
				this._index = -1;
			}

			// Token: 0x04000044 RID: 68
			private int _index;

			// Token: 0x04000045 RID: 69
			private ArrayList _items;
		}
	}
}
