using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x02000325 RID: 805
	[ConfigurationCollection(typeof(AuthenticationModuleElement))]
	public sealed class AuthenticationModuleElementCollection : ConfigurationElementCollection
	{
		// Token: 0x17000717 RID: 1815
		public AuthenticationModuleElement this[int index]
		{
			get
			{
				return (AuthenticationModuleElement)base.BaseGet(index);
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

		// Token: 0x17000718 RID: 1816
		public AuthenticationModuleElement this[string name]
		{
			get
			{
				return (AuthenticationModuleElement)base.BaseGet(name);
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

		// Token: 0x06001CD8 RID: 7384 RVA: 0x0008A26E File Offset: 0x0008846E
		public void Add(AuthenticationModuleElement element)
		{
			this.BaseAdd(element);
		}

		// Token: 0x06001CD9 RID: 7385 RVA: 0x0008A277 File Offset: 0x00088477
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06001CDA RID: 7386 RVA: 0x0008A27F File Offset: 0x0008847F
		protected override ConfigurationElement CreateNewElement()
		{
			return new AuthenticationModuleElement();
		}

		// Token: 0x06001CDB RID: 7387 RVA: 0x0008A286 File Offset: 0x00088486
		protected override object GetElementKey(ConfigurationElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return ((AuthenticationModuleElement)element).Key;
		}

		// Token: 0x06001CDC RID: 7388 RVA: 0x0008A2A1 File Offset: 0x000884A1
		public int IndexOf(AuthenticationModuleElement element)
		{
			return base.BaseIndexOf(element);
		}

		// Token: 0x06001CDD RID: 7389 RVA: 0x0008A2AA File Offset: 0x000884AA
		public void Remove(AuthenticationModuleElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			base.BaseRemove(element.Key);
		}

		// Token: 0x06001CDE RID: 7390 RVA: 0x0008A2C6 File Offset: 0x000884C6
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x06001CDF RID: 7391 RVA: 0x0008A2CF File Offset: 0x000884CF
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}
	}
}
