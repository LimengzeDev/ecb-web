using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x0200032C RID: 812
	[ConfigurationCollection(typeof(ConnectionManagementElement))]
	public sealed class ConnectionManagementElementCollection : ConfigurationElementCollection
	{
		// Token: 0x1700072E RID: 1838
		public ConnectionManagementElement this[int index]
		{
			get
			{
				return (ConnectionManagementElement)base.BaseGet(index);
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

		// Token: 0x1700072F RID: 1839
		public ConnectionManagementElement this[string name]
		{
			get
			{
				return (ConnectionManagementElement)base.BaseGet(name);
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

		// Token: 0x06001D14 RID: 7444 RVA: 0x0008A907 File Offset: 0x00088B07
		public void Add(ConnectionManagementElement element)
		{
			this.BaseAdd(element);
		}

		// Token: 0x06001D15 RID: 7445 RVA: 0x0008A910 File Offset: 0x00088B10
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06001D16 RID: 7446 RVA: 0x0008A918 File Offset: 0x00088B18
		protected override ConfigurationElement CreateNewElement()
		{
			return new ConnectionManagementElement();
		}

		// Token: 0x06001D17 RID: 7447 RVA: 0x0008A91F File Offset: 0x00088B1F
		protected override object GetElementKey(ConfigurationElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return ((ConnectionManagementElement)element).Key;
		}

		// Token: 0x06001D18 RID: 7448 RVA: 0x0008A93A File Offset: 0x00088B3A
		public int IndexOf(ConnectionManagementElement element)
		{
			return base.BaseIndexOf(element);
		}

		// Token: 0x06001D19 RID: 7449 RVA: 0x0008A943 File Offset: 0x00088B43
		public void Remove(ConnectionManagementElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			base.BaseRemove(element.Key);
		}

		// Token: 0x06001D1A RID: 7450 RVA: 0x0008A95F File Offset: 0x00088B5F
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x06001D1B RID: 7451 RVA: 0x0008A968 File Offset: 0x00088B68
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}
	}
}
