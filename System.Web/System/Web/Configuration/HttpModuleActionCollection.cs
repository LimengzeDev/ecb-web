using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x020006FC RID: 1788
	[ConfigurationCollection(typeof(HttpModuleAction))]
	public sealed class HttpModuleActionCollection : ConfigurationElementCollection
	{
		// Token: 0x170018F0 RID: 6384
		// (get) Token: 0x0600565F RID: 22111 RVA: 0x0012E6D2 File Offset: 0x0012C8D2
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return HttpModuleActionCollection._properties;
			}
		}

		// Token: 0x06005660 RID: 22112 RVA: 0x00123EA5 File Offset: 0x001220A5
		public HttpModuleActionCollection() : base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x170018F1 RID: 6385
		public HttpModuleAction this[int index]
		{
			get
			{
				return (HttpModuleAction)base.BaseGet(index);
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

		// Token: 0x06005663 RID: 22115 RVA: 0x0012E270 File Offset: 0x0012C470
		public int IndexOf(HttpModuleAction action)
		{
			return base.BaseIndexOf(action);
		}

		// Token: 0x06005664 RID: 22116 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(HttpModuleAction httpModule)
		{
			this.BaseAdd(httpModule);
		}

		// Token: 0x06005665 RID: 22117 RVA: 0x0012E6E7 File Offset: 0x0012C8E7
		public void Remove(HttpModuleAction action)
		{
			base.BaseRemove(action.Key);
		}

		// Token: 0x06005666 RID: 22118 RVA: 0x00117BED File Offset: 0x00115DED
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x06005667 RID: 22119 RVA: 0x00117BF6 File Offset: 0x00115DF6
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06005668 RID: 22120 RVA: 0x0012E6F5 File Offset: 0x0012C8F5
		protected override ConfigurationElement CreateNewElement()
		{
			return new HttpModuleAction();
		}

		// Token: 0x06005669 RID: 22121 RVA: 0x0012E6FC File Offset: 0x0012C8FC
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((HttpModuleAction)element).Key;
		}

		// Token: 0x0600566A RID: 22122 RVA: 0x0012E70C File Offset: 0x0012C90C
		protected override bool IsElementRemovable(ConfigurationElement element)
		{
			HttpModuleAction httpModuleAction = (HttpModuleAction)element;
			if (base.BaseIndexOf(httpModuleAction) != -1)
			{
				return true;
			}
			if (HttpModuleAction.IsSpecialModuleName(httpModuleAction.Name))
			{
				throw new ConfigurationErrorsException(SR.GetString("Special_module_cannot_be_removed_manually", new object[]
				{
					httpModuleAction.Name
				}), httpModuleAction.FileName, httpModuleAction.LineNumber);
			}
			throw new ConfigurationErrorsException(SR.GetString("Module_not_in_app", new object[]
			{
				httpModuleAction.Name
			}), httpModuleAction.FileName, httpModuleAction.LineNumber);
		}

		// Token: 0x0600566B RID: 22123 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x04002DD7 RID: 11735
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
