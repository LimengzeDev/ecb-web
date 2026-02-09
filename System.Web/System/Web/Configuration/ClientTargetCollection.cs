using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x020006B9 RID: 1721
	[ConfigurationCollection(typeof(ClientTarget))]
	public sealed class ClientTargetCollection : ConfigurationElementCollection
	{
		// Token: 0x06005339 RID: 21305 RVA: 0x00123EA5 File Offset: 0x001220A5
		public ClientTargetCollection() : base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x170017AD RID: 6061
		// (get) Token: 0x0600533A RID: 21306 RVA: 0x001248BA File Offset: 0x00122ABA
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ClientTargetCollection._properties;
			}
		}

		// Token: 0x170017AE RID: 6062
		// (get) Token: 0x0600533B RID: 21307 RVA: 0x001248C1 File Offset: 0x00122AC1
		public string[] AllKeys
		{
			get
			{
				return StringUtil.ObjectArrayToStringArray(base.BaseGetAllKeys());
			}
		}

		// Token: 0x0600533C RID: 21308 RVA: 0x001248CE File Offset: 0x00122ACE
		public string GetKey(int index)
		{
			return (string)base.BaseGetKey(index);
		}

		// Token: 0x0600533D RID: 21309 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(ClientTarget clientTarget)
		{
			this.BaseAdd(clientTarget);
		}

		// Token: 0x0600533E RID: 21310 RVA: 0x00117BED File Offset: 0x00115DED
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x0600533F RID: 21311 RVA: 0x001248DC File Offset: 0x00122ADC
		public void Remove(ClientTarget clientTarget)
		{
			base.BaseRemove(this.GetElementKey(clientTarget));
		}

		// Token: 0x06005340 RID: 21312 RVA: 0x00117BF6 File Offset: 0x00115DF6
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x170017AF RID: 6063
		public ClientTarget this[string name]
		{
			get
			{
				return (ClientTarget)base.BaseGet(name);
			}
		}

		// Token: 0x170017B0 RID: 6064
		public ClientTarget this[int index]
		{
			get
			{
				return (ClientTarget)base.BaseGet(index);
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

		// Token: 0x06005344 RID: 21316 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06005345 RID: 21317 RVA: 0x00124907 File Offset: 0x00122B07
		protected override ConfigurationElement CreateNewElement()
		{
			return new ClientTarget();
		}

		// Token: 0x06005346 RID: 21318 RVA: 0x0012490E File Offset: 0x00122B0E
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((ClientTarget)element).Alias;
		}

		// Token: 0x04002BA6 RID: 11174
		private static readonly ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
