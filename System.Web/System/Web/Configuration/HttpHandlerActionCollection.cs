using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x020006F9 RID: 1785
	[ConfigurationCollection(typeof(HttpHandlerAction), CollectionType = ConfigurationElementCollectionType.AddRemoveClearMapAlternate)]
	public sealed class HttpHandlerActionCollection : ConfigurationElementCollection
	{
		// Token: 0x0600563A RID: 22074 RVA: 0x00123EA5 File Offset: 0x001220A5
		public HttpHandlerActionCollection() : base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x170018E2 RID: 6370
		// (get) Token: 0x0600563B RID: 22075 RVA: 0x0012E258 File Offset: 0x0012C458
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return HttpHandlerActionCollection._properties;
			}
		}

		// Token: 0x170018E3 RID: 6371
		// (get) Token: 0x0600563C RID: 22076 RVA: 0x0012E25F File Offset: 0x0012C45F
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.AddRemoveClearMapAlternate;
			}
		}

		// Token: 0x170018E4 RID: 6372
		// (get) Token: 0x0600563D RID: 22077 RVA: 0x0000782E File Offset: 0x00005A2E
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170018E5 RID: 6373
		public HttpHandlerAction this[int index]
		{
			get
			{
				return (HttpHandlerAction)base.BaseGet(index);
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

		// Token: 0x06005640 RID: 22080 RVA: 0x0012E270 File Offset: 0x0012C470
		public int IndexOf(HttpHandlerAction action)
		{
			return base.BaseIndexOf(action);
		}

		// Token: 0x06005641 RID: 22081 RVA: 0x001269FA File Offset: 0x00124BFA
		public void Add(HttpHandlerAction httpHandlerAction)
		{
			base.BaseAdd(httpHandlerAction, false);
		}

		// Token: 0x06005642 RID: 22082 RVA: 0x0012E279 File Offset: 0x0012C479
		public void Remove(HttpHandlerAction action)
		{
			base.BaseRemove(action.Key);
		}

		// Token: 0x06005643 RID: 22083 RVA: 0x00117BF6 File Offset: 0x00115DF6
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06005644 RID: 22084 RVA: 0x0012E287 File Offset: 0x0012C487
		public void Remove(string verb, string path)
		{
			base.BaseRemove("verb=" + verb + " | path=" + path);
		}

		// Token: 0x06005645 RID: 22085 RVA: 0x0012E2A0 File Offset: 0x0012C4A0
		protected override ConfigurationElement CreateNewElement()
		{
			return new HttpHandlerAction();
		}

		// Token: 0x06005646 RID: 22086 RVA: 0x0012E2A7 File Offset: 0x0012C4A7
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((HttpHandlerAction)element).Key;
		}

		// Token: 0x06005647 RID: 22087 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x04002DCE RID: 11726
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
