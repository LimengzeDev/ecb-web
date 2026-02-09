using System;
using System.Collections;

namespace System.Windows.Forms
{
	// Token: 0x0200026C RID: 620
	public sealed class HtmlElementCollection : ICollection, IEnumerable
	{
		// Token: 0x06002596 RID: 9622 RVA: 0x000B45D3 File Offset: 0x000B27D3
		internal HtmlElementCollection(HtmlShimManager shimManager)
		{
			this.htmlElementCollection = null;
			this.elementsArray = null;
			this.shimManager = shimManager;
		}

		// Token: 0x06002597 RID: 9623 RVA: 0x000B45F0 File Offset: 0x000B27F0
		internal HtmlElementCollection(HtmlShimManager shimManager, UnsafeNativeMethods.IHTMLElementCollection elements)
		{
			this.htmlElementCollection = elements;
			this.elementsArray = null;
			this.shimManager = shimManager;
		}

		// Token: 0x06002598 RID: 9624 RVA: 0x000B460D File Offset: 0x000B280D
		internal HtmlElementCollection(HtmlShimManager shimManager, HtmlElement[] array)
		{
			this.htmlElementCollection = null;
			this.elementsArray = array;
			this.shimManager = shimManager;
		}

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x06002599 RID: 9625 RVA: 0x000B462A File Offset: 0x000B282A
		private UnsafeNativeMethods.IHTMLElementCollection NativeHtmlElementCollection
		{
			get
			{
				return this.htmlElementCollection;
			}
		}

		// Token: 0x17000915 RID: 2325
		public HtmlElement this[int index]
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
				if (this.NativeHtmlElementCollection != null)
				{
					UnsafeNativeMethods.IHTMLElement ihtmlelement = this.NativeHtmlElementCollection.Item(index, 0) as UnsafeNativeMethods.IHTMLElement;
					if (ihtmlelement == null)
					{
						return null;
					}
					return new HtmlElement(this.shimManager, ihtmlelement);
				}
				else
				{
					if (this.elementsArray != null)
					{
						return this.elementsArray[index];
					}
					return null;
				}
			}
		}

		// Token: 0x17000916 RID: 2326
		public HtmlElement this[string elementId]
		{
			get
			{
				if (this.NativeHtmlElementCollection != null)
				{
					UnsafeNativeMethods.IHTMLElement ihtmlelement = this.NativeHtmlElementCollection.Item(elementId, 0) as UnsafeNativeMethods.IHTMLElement;
					if (ihtmlelement == null)
					{
						return null;
					}
					return new HtmlElement(this.shimManager, ihtmlelement);
				}
				else
				{
					if (this.elementsArray != null)
					{
						int num = this.elementsArray.Length;
						for (int i = 0; i < num; i++)
						{
							HtmlElement htmlElement = this.elementsArray[i];
							if (htmlElement.Id == elementId)
							{
								return htmlElement;
							}
						}
						return null;
					}
					return null;
				}
			}
		}

		// Token: 0x0600259C RID: 9628 RVA: 0x000B4754 File Offset: 0x000B2954
		public HtmlElementCollection GetElementsByName(string name)
		{
			int count = this.Count;
			HtmlElement[] array = new HtmlElement[count];
			int num = 0;
			for (int i = 0; i < count; i++)
			{
				HtmlElement htmlElement = this[i];
				if (htmlElement.GetAttribute("name") == name)
				{
					array[num] = htmlElement;
					num++;
				}
			}
			if (num == 0)
			{
				return new HtmlElementCollection(this.shimManager);
			}
			HtmlElement[] array2 = new HtmlElement[num];
			for (int j = 0; j < num; j++)
			{
				array2[j] = array[j];
			}
			return new HtmlElementCollection(this.shimManager, array2);
		}

		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x0600259D RID: 9629 RVA: 0x000B47E0 File Offset: 0x000B29E0
		public int Count
		{
			get
			{
				if (this.NativeHtmlElementCollection != null)
				{
					return this.NativeHtmlElementCollection.GetLength();
				}
				if (this.elementsArray != null)
				{
					return this.elementsArray.Length;
				}
				return 0;
			}
		}

		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x0600259E RID: 9630 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x0600259F RID: 9631 RVA: 0x000069ED File Offset: 0x00004BED
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060025A0 RID: 9632 RVA: 0x000B4808 File Offset: 0x000B2A08
		void ICollection.CopyTo(Array dest, int index)
		{
			int count = this.Count;
			for (int i = 0; i < count; i++)
			{
				dest.SetValue(this[i], index++);
			}
		}

		// Token: 0x060025A1 RID: 9633 RVA: 0x000B483C File Offset: 0x000B2A3C
		public IEnumerator GetEnumerator()
		{
			HtmlElement[] array = new HtmlElement[this.Count];
			((ICollection)this).CopyTo(array, 0);
			return array.GetEnumerator();
		}

		// Token: 0x04001014 RID: 4116
		private UnsafeNativeMethods.IHTMLElementCollection htmlElementCollection;

		// Token: 0x04001015 RID: 4117
		private HtmlElement[] elementsArray;

		// Token: 0x04001016 RID: 4118
		private HtmlShimManager shimManager;
	}
}
