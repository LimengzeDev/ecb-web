using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x0200071F RID: 1823
	[ConfigurationCollection(typeof(OutputCacheProfile))]
	public sealed class OutputCacheProfileCollection : ConfigurationElementCollection
	{
		// Token: 0x1700194F RID: 6479
		// (get) Token: 0x060057CF RID: 22479 RVA: 0x001335D1 File Offset: 0x001317D1
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return OutputCacheProfileCollection._properties;
			}
		}

		// Token: 0x060057D0 RID: 22480 RVA: 0x00123EA5 File Offset: 0x001220A5
		public OutputCacheProfileCollection() : base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x17001950 RID: 6480
		// (get) Token: 0x060057D1 RID: 22481 RVA: 0x001248C1 File Offset: 0x00122AC1
		public string[] AllKeys
		{
			get
			{
				return StringUtil.ObjectArrayToStringArray(base.BaseGetAllKeys());
			}
		}

		// Token: 0x17001951 RID: 6481
		public OutputCacheProfile this[string name]
		{
			get
			{
				return (OutputCacheProfile)base.BaseGet(name);
			}
		}

		// Token: 0x17001952 RID: 6482
		public OutputCacheProfile this[int index]
		{
			get
			{
				return (OutputCacheProfile)base.BaseGet(index);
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

		// Token: 0x060057D5 RID: 22485 RVA: 0x001335F4 File Offset: 0x001317F4
		protected override ConfigurationElement CreateNewElement()
		{
			return new OutputCacheProfile();
		}

		// Token: 0x060057D6 RID: 22486 RVA: 0x001335FB File Offset: 0x001317FB
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((OutputCacheProfile)element).Name;
		}

		// Token: 0x060057D7 RID: 22487 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(OutputCacheProfile name)
		{
			this.BaseAdd(name);
		}

		// Token: 0x060057D8 RID: 22488 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x060057D9 RID: 22489 RVA: 0x001335E6 File Offset: 0x001317E6
		public OutputCacheProfile Get(int index)
		{
			return (OutputCacheProfile)base.BaseGet(index);
		}

		// Token: 0x060057DA RID: 22490 RVA: 0x001335D8 File Offset: 0x001317D8
		public OutputCacheProfile Get(string name)
		{
			return (OutputCacheProfile)base.BaseGet(name);
		}

		// Token: 0x060057DB RID: 22491 RVA: 0x001248CE File Offset: 0x00122ACE
		public string GetKey(int index)
		{
			return (string)base.BaseGetKey(index);
		}

		// Token: 0x060057DC RID: 22492 RVA: 0x00117BED File Offset: 0x00115DED
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x060057DD RID: 22493 RVA: 0x00117BF6 File Offset: 0x00115DF6
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x060057DE RID: 22494 RVA: 0x001269FA File Offset: 0x00124BFA
		public void Set(OutputCacheProfile user)
		{
			base.BaseAdd(user, false);
		}

		// Token: 0x04002EA1 RID: 11937
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
