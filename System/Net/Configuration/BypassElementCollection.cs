using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x02000329 RID: 809
	[ConfigurationCollection(typeof(BypassElement))]
	public sealed class BypassElementCollection : ConfigurationElementCollection
	{
		// Token: 0x17000720 RID: 1824
		public BypassElement this[int index]
		{
			get
			{
				return (BypassElement)base.BaseGet(index);
			}
			set
			{
				if (base.BaseGet(index) != null)
				{
					base.BaseRemoveAt(index);
				}
				this.BaseAdd(index, value);
			}
		}

		// Token: 0x17000721 RID: 1825
		public BypassElement this[string name]
		{
			get
			{
				return (BypassElement)base.BaseGet(name);
			}
			set
			{
				if (base.BaseGet(name) != null)
				{
					base.BaseRemove(name);
				}
				this.BaseAdd(value);
			}
		}

		// Token: 0x06001CF5 RID: 7413 RVA: 0x0008A6B2 File Offset: 0x000888B2
		public void Add(BypassElement element)
		{
			this.BaseAdd(element);
		}

		// Token: 0x06001CF6 RID: 7414 RVA: 0x0008A6BB File Offset: 0x000888BB
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06001CF7 RID: 7415 RVA: 0x0008A6C3 File Offset: 0x000888C3
		protected override ConfigurationElement CreateNewElement()
		{
			return new BypassElement();
		}

		// Token: 0x06001CF8 RID: 7416 RVA: 0x0008A6CA File Offset: 0x000888CA
		protected override object GetElementKey(ConfigurationElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return ((BypassElement)element).Key;
		}

		// Token: 0x06001CF9 RID: 7417 RVA: 0x0008A6E5 File Offset: 0x000888E5
		public int IndexOf(BypassElement element)
		{
			return base.BaseIndexOf(element);
		}

		// Token: 0x06001CFA RID: 7418 RVA: 0x0008A6EE File Offset: 0x000888EE
		public void Remove(BypassElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			base.BaseRemove(element.Key);
		}

		// Token: 0x06001CFB RID: 7419 RVA: 0x0008A70A File Offset: 0x0008890A
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x06001CFC RID: 7420 RVA: 0x0008A713 File Offset: 0x00088913
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06001CFD RID: 7421 RVA: 0x0008A71C File Offset: 0x0008891C
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return false;
			}
		}
	}
}
