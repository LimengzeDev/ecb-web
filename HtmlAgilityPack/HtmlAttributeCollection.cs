using System;
using System.Collections;
using System.Collections.Generic;

namespace HtmlAgilityPack
{
	// Token: 0x02000021 RID: 33
	public class HtmlAttributeCollection : IList<HtmlAttribute>, ICollection<HtmlAttribute>, IEnumerable<HtmlAttribute>, IEnumerable
	{
		// Token: 0x060001AF RID: 431 RVA: 0x000110DF File Offset: 0x0000F2DF
		internal HtmlAttributeCollection(HtmlNode ownernode)
		{
			this._ownernode = ownernode;
		}

		// Token: 0x17000068 RID: 104
		public HtmlAttribute this[string name]
		{
			get
			{
				if (name == null)
				{
					throw new ArgumentNullException("name");
				}
				if (!this.Hashitems.ContainsKey(name.ToLower()))
				{
					return null;
				}
				return this.Hashitems[name.ToLower()];
			}
			set
			{
				this.Append(value);
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00011144 File Offset: 0x0000F344
		public int Count
		{
			get
			{
				return this.items.Count;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x00011151 File Offset: 0x0000F351
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700006B RID: 107
		public HtmlAttribute this[int index]
		{
			get
			{
				return this.items[index];
			}
			set
			{
				this.items[index] = value;
			}
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00011171 File Offset: 0x0000F371
		public void Add(HtmlAttribute item)
		{
			this.Append(item);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0001117B File Offset: 0x0000F37B
		void ICollection<HtmlAttribute>.Clear()
		{
			this.items.Clear();
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00011188 File Offset: 0x0000F388
		public bool Contains(HtmlAttribute item)
		{
			return this.items.Contains(item);
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00011196 File Offset: 0x0000F396
		public void CopyTo(HtmlAttribute[] array, int arrayIndex)
		{
			this.items.CopyTo(array, arrayIndex);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x000111A5 File Offset: 0x0000F3A5
		IEnumerator<HtmlAttribute> IEnumerable<HtmlAttribute>.GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		// Token: 0x060001BB RID: 443 RVA: 0x000111B7 File Offset: 0x0000F3B7
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		// Token: 0x060001BC RID: 444 RVA: 0x000111C9 File Offset: 0x0000F3C9
		public int IndexOf(HtmlAttribute item)
		{
			return this.items.IndexOf(item);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x000111D8 File Offset: 0x0000F3D8
		public void Insert(int index, HtmlAttribute item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			this.Hashitems[item.Name] = item;
			item._ownernode = this._ownernode;
			this.items.Insert(index, item);
			this._ownernode._innerchanged = true;
			this._ownernode._outerchanged = true;
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00011236 File Offset: 0x0000F436
		bool ICollection<HtmlAttribute>.Remove(HtmlAttribute item)
		{
			return this.items.Remove(item);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00011244 File Offset: 0x0000F444
		public void RemoveAt(int index)
		{
			HtmlAttribute htmlAttribute = this.items[index];
			this.Hashitems.Remove(htmlAttribute.Name);
			this.items.RemoveAt(index);
			this._ownernode._innerchanged = true;
			this._ownernode._outerchanged = true;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00011294 File Offset: 0x0000F494
		public void Add(string name, string value)
		{
			this.Append(name, value);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x000112A0 File Offset: 0x0000F4A0
		public HtmlAttribute Append(HtmlAttribute newAttribute)
		{
			if (newAttribute == null)
			{
				throw new ArgumentNullException("newAttribute");
			}
			this.Hashitems[newAttribute.Name] = newAttribute;
			newAttribute._ownernode = this._ownernode;
			this.items.Add(newAttribute);
			this._ownernode._innerchanged = true;
			this._ownernode._outerchanged = true;
			return newAttribute;
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00011300 File Offset: 0x0000F500
		public HtmlAttribute Append(string name)
		{
			HtmlAttribute newAttribute = this._ownernode._ownerdocument.CreateAttribute(name);
			return this.Append(newAttribute);
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00011328 File Offset: 0x0000F528
		public HtmlAttribute Append(string name, string value)
		{
			HtmlAttribute newAttribute = this._ownernode._ownerdocument.CreateAttribute(name, value);
			return this.Append(newAttribute);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00011350 File Offset: 0x0000F550
		public bool Contains(string name)
		{
			for (int i = 0; i < this.items.Count; i++)
			{
				if (this.items[i].Name.Equals(name.ToLower()))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00011394 File Offset: 0x0000F594
		public HtmlAttribute Prepend(HtmlAttribute newAttribute)
		{
			this.Insert(0, newAttribute);
			return newAttribute;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x000113A0 File Offset: 0x0000F5A0
		public void Remove(HtmlAttribute attribute)
		{
			if (attribute == null)
			{
				throw new ArgumentNullException("attribute");
			}
			int attributeIndex = this.GetAttributeIndex(attribute);
			if (attributeIndex == -1)
			{
				throw new IndexOutOfRangeException();
			}
			this.RemoveAt(attributeIndex);
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x000113D4 File Offset: 0x0000F5D4
		public void Remove(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			string b = name.ToLower();
			for (int i = 0; i < this.items.Count; i++)
			{
				HtmlAttribute htmlAttribute = this.items[i];
				if (htmlAttribute.Name == b)
				{
					this.RemoveAt(i);
				}
			}
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0001142E File Offset: 0x0000F62E
		public void RemoveAll()
		{
			this.Hashitems.Clear();
			this.items.Clear();
			this._ownernode._innerchanged = true;
			this._ownernode._outerchanged = true;
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x000115B8 File Offset: 0x0000F7B8
		public IEnumerable<HtmlAttribute> AttributesWithName(string attributeName)
		{
			attributeName = attributeName.ToLower();
			for (int i = 0; i < this.items.Count; i++)
			{
				if (this.items[i].Name.Equals(attributeName))
				{
					yield return this.items[i];
				}
			}
			yield break;
		}

		// Token: 0x060001CA RID: 458 RVA: 0x000115DC File Offset: 0x0000F7DC
		public void Remove()
		{
			foreach (HtmlAttribute htmlAttribute in this.items)
			{
				htmlAttribute.Remove();
			}
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00011630 File Offset: 0x0000F830
		internal void Clear()
		{
			this.Hashitems.Clear();
			this.items.Clear();
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00011648 File Offset: 0x0000F848
		internal int GetAttributeIndex(HtmlAttribute attribute)
		{
			if (attribute == null)
			{
				throw new ArgumentNullException("attribute");
			}
			for (int i = 0; i < this.items.Count; i++)
			{
				if (this.items[i] == attribute)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0001168C File Offset: 0x0000F88C
		internal int GetAttributeIndex(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			string b = name.ToLower();
			for (int i = 0; i < this.items.Count; i++)
			{
				if (this.items[i].Name == b)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x040000AE RID: 174
		internal Dictionary<string, HtmlAttribute> Hashitems = new Dictionary<string, HtmlAttribute>();

		// Token: 0x040000AF RID: 175
		private HtmlNode _ownernode;

		// Token: 0x040000B0 RID: 176
		private List<HtmlAttribute> items = new List<HtmlAttribute>();
	}
}
