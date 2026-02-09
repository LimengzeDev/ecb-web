using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x0200034B RID: 843
	[ConfigurationCollection(typeof(WebRequestModuleElement))]
	public sealed class WebRequestModuleElementCollection : ConfigurationElementCollection
	{
		// Token: 0x170007CE RID: 1998
		public WebRequestModuleElement this[int index]
		{
			get
			{
				return (WebRequestModuleElement)base.BaseGet(index);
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

		// Token: 0x170007CF RID: 1999
		public WebRequestModuleElement this[string name]
		{
			get
			{
				return (WebRequestModuleElement)base.BaseGet(name);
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

		// Token: 0x06001E36 RID: 7734 RVA: 0x0008D76D File Offset: 0x0008B96D
		public void Add(WebRequestModuleElement element)
		{
			this.BaseAdd(element);
		}

		// Token: 0x06001E37 RID: 7735 RVA: 0x0008D776 File Offset: 0x0008B976
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06001E38 RID: 7736 RVA: 0x0008D77E File Offset: 0x0008B97E
		protected override ConfigurationElement CreateNewElement()
		{
			return new WebRequestModuleElement();
		}

		// Token: 0x06001E39 RID: 7737 RVA: 0x0008D785 File Offset: 0x0008B985
		protected override object GetElementKey(ConfigurationElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return ((WebRequestModuleElement)element).Key;
		}

		// Token: 0x06001E3A RID: 7738 RVA: 0x0008D7A0 File Offset: 0x0008B9A0
		public int IndexOf(WebRequestModuleElement element)
		{
			return base.BaseIndexOf(element);
		}

		// Token: 0x06001E3B RID: 7739 RVA: 0x0008D7A9 File Offset: 0x0008B9A9
		public void Remove(WebRequestModuleElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			base.BaseRemove(element.Key);
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x0008D7C5 File Offset: 0x0008B9C5
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x06001E3D RID: 7741 RVA: 0x0008D7CE File Offset: 0x0008B9CE
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}
	}
}
