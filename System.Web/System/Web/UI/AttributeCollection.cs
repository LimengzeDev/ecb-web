using System;
using System.Collections;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x0200023D RID: 573
	public sealed class AttributeCollection
	{
		// Token: 0x06001AC5 RID: 6853 RVA: 0x00053E90 File Offset: 0x00052090
		public AttributeCollection(StateBag bag)
		{
			this._bag = bag;
		}

		// Token: 0x17000783 RID: 1923
		public string this[string key]
		{
			get
			{
				if (this._styleColl != null && StringUtil.EqualsIgnoreCase(key, "style"))
				{
					return this._styleColl.Value;
				}
				return this._bag[key] as string;
			}
			set
			{
				this.Add(key, value);
			}
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06001AC8 RID: 6856 RVA: 0x00053EDD File Offset: 0x000520DD
		public ICollection Keys
		{
			get
			{
				return this._bag.Keys;
			}
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06001AC9 RID: 6857 RVA: 0x00053EEA File Offset: 0x000520EA
		public int Count
		{
			get
			{
				return this._bag.Count;
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06001ACA RID: 6858 RVA: 0x00053EF7 File Offset: 0x000520F7
		public CssStyleCollection CssStyle
		{
			get
			{
				if (this._styleColl == null)
				{
					this._styleColl = new CssStyleCollection(this._bag);
				}
				return this._styleColl;
			}
		}

		// Token: 0x06001ACB RID: 6859 RVA: 0x00053F18 File Offset: 0x00052118
		public void Add(string key, string value)
		{
			if (this._styleColl != null && StringUtil.EqualsIgnoreCase(key, "style"))
			{
				this._styleColl.Value = value;
				return;
			}
			this._bag[key] = value;
		}

		// Token: 0x06001ACC RID: 6860 RVA: 0x00053F4C File Offset: 0x0005214C
		public override bool Equals(object o)
		{
			AttributeCollection attributeCollection = o as AttributeCollection;
			if (attributeCollection == null)
			{
				return false;
			}
			if (attributeCollection.Count != this._bag.Count)
			{
				return false;
			}
			foreach (object obj in this._bag)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (this[(string)dictionaryEntry.Key] != attributeCollection[(string)dictionaryEntry.Key])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001ACD RID: 6861 RVA: 0x00053FF4 File Offset: 0x000521F4
		public override int GetHashCode()
		{
			HashCodeCombiner hashCodeCombiner = new HashCodeCombiner();
			foreach (object obj in this._bag)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				hashCodeCombiner.AddObject(dictionaryEntry.Key);
				hashCodeCombiner.AddObject(dictionaryEntry.Value);
			}
			return hashCodeCombiner.CombinedHash32;
		}

		// Token: 0x06001ACE RID: 6862 RVA: 0x0005406C File Offset: 0x0005226C
		public void Remove(string key)
		{
			if (this._styleColl != null && StringUtil.EqualsIgnoreCase(key, "style"))
			{
				this._styleColl.Clear();
				return;
			}
			this._bag.Remove(key);
		}

		// Token: 0x06001ACF RID: 6863 RVA: 0x0005409B File Offset: 0x0005229B
		public void Clear()
		{
			this._bag.Clear();
			if (this._styleColl != null)
			{
				this._styleColl.Clear();
			}
		}

		// Token: 0x06001AD0 RID: 6864 RVA: 0x000540BC File Offset: 0x000522BC
		public void Render(HtmlTextWriter writer)
		{
			if (this._bag.Count > 0)
			{
				IDictionaryEnumerator enumerator = this._bag.GetEnumerator();
				while (enumerator.MoveNext())
				{
					StateItem stateItem = enumerator.Value as StateItem;
					if (stateItem != null)
					{
						string text = stateItem.Value as string;
						string text2 = enumerator.Key as string;
						if (text2 != null && text != null)
						{
							writer.WriteAttribute(text2, text, true);
						}
					}
				}
			}
		}

		// Token: 0x06001AD1 RID: 6865 RVA: 0x00054124 File Offset: 0x00052324
		public void AddAttributes(HtmlTextWriter writer)
		{
			if (this._bag.Count > 0)
			{
				IDictionaryEnumerator enumerator = this._bag.GetEnumerator();
				while (enumerator.MoveNext())
				{
					StateItem stateItem = enumerator.Value as StateItem;
					if (stateItem != null)
					{
						string text = stateItem.Value as string;
						string text2 = enumerator.Key as string;
						if (text2 != null && text != null)
						{
							writer.AddAttribute(text2, text, true);
						}
					}
				}
			}
		}

		// Token: 0x0400185B RID: 6235
		private StateBag _bag;

		// Token: 0x0400185C RID: 6236
		private CssStyleCollection _styleColl;
	}
}
