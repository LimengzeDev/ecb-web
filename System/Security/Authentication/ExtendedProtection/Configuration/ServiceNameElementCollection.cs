using System;
using System.Configuration;

namespace System.Security.Authentication.ExtendedProtection.Configuration
{
	// Token: 0x0200044A RID: 1098
	[ConfigurationCollection(typeof(ServiceNameElement))]
	public sealed class ServiceNameElementCollection : ConfigurationElementCollection
	{
		// Token: 0x170009F7 RID: 2551
		public ServiceNameElement this[int index]
		{
			get
			{
				return (ServiceNameElement)base.BaseGet(index);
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

		// Token: 0x170009F8 RID: 2552
		public ServiceNameElement this[string name]
		{
			get
			{
				return (ServiceNameElement)base.BaseGet(name);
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

		// Token: 0x060028A2 RID: 10402 RVA: 0x000BA4F2 File Offset: 0x000B86F2
		public void Add(ServiceNameElement element)
		{
			this.BaseAdd(element);
		}

		// Token: 0x060028A3 RID: 10403 RVA: 0x000BA4FB File Offset: 0x000B86FB
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x060028A4 RID: 10404 RVA: 0x000BA503 File Offset: 0x000B8703
		protected override ConfigurationElement CreateNewElement()
		{
			return new ServiceNameElement();
		}

		// Token: 0x060028A5 RID: 10405 RVA: 0x000BA50A File Offset: 0x000B870A
		protected override object GetElementKey(ConfigurationElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return ((ServiceNameElement)element).Key;
		}

		// Token: 0x060028A6 RID: 10406 RVA: 0x000BA525 File Offset: 0x000B8725
		public int IndexOf(ServiceNameElement element)
		{
			return base.BaseIndexOf(element);
		}

		// Token: 0x060028A7 RID: 10407 RVA: 0x000BA52E File Offset: 0x000B872E
		public void Remove(ServiceNameElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			base.BaseRemove(element.Key);
		}

		// Token: 0x060028A8 RID: 10408 RVA: 0x000BA54A File Offset: 0x000B874A
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x060028A9 RID: 10409 RVA: 0x000BA553 File Offset: 0x000B8753
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}
	}
}
