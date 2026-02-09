using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x02000769 RID: 1897
	[ConfigurationCollection(typeof(UrlMapping))]
	public sealed class UrlMappingCollection : ConfigurationElementCollection
	{
		// Token: 0x06005B7A RID: 23418 RVA: 0x00123EA5 File Offset: 0x001220A5
		public UrlMappingCollection() : base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x17001AD2 RID: 6866
		// (get) Token: 0x06005B7B RID: 23419 RVA: 0x0013D189 File Offset: 0x0013B389
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return UrlMappingCollection._properties;
			}
		}

		// Token: 0x17001AD3 RID: 6867
		// (get) Token: 0x06005B7C RID: 23420 RVA: 0x001248C1 File Offset: 0x00122AC1
		public string[] AllKeys
		{
			get
			{
				return StringUtil.ObjectArrayToStringArray(base.BaseGetAllKeys());
			}
		}

		// Token: 0x06005B7D RID: 23421 RVA: 0x001248CE File Offset: 0x00122ACE
		public string GetKey(int index)
		{
			return (string)base.BaseGetKey(index);
		}

		// Token: 0x06005B7E RID: 23422 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(UrlMapping urlMapping)
		{
			this.BaseAdd(urlMapping);
		}

		// Token: 0x06005B7F RID: 23423 RVA: 0x00117BED File Offset: 0x00115DED
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x06005B80 RID: 23424 RVA: 0x001248DC File Offset: 0x00122ADC
		public void Remove(UrlMapping urlMapping)
		{
			base.BaseRemove(this.GetElementKey(urlMapping));
		}

		// Token: 0x06005B81 RID: 23425 RVA: 0x00117BF6 File Offset: 0x00115DF6
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x17001AD4 RID: 6868
		public UrlMapping this[string name]
		{
			get
			{
				return (UrlMapping)base.BaseGet(name);
			}
		}

		// Token: 0x17001AD5 RID: 6869
		public UrlMapping this[int index]
		{
			get
			{
				return (UrlMapping)base.BaseGet(index);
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

		// Token: 0x06005B85 RID: 23429 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06005B86 RID: 23430 RVA: 0x0013D1AC File Offset: 0x0013B3AC
		protected override ConfigurationElement CreateNewElement()
		{
			return new UrlMapping();
		}

		// Token: 0x06005B87 RID: 23431 RVA: 0x0013D1B3 File Offset: 0x0013B3B3
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((UrlMapping)element).Url;
		}

		// Token: 0x04003038 RID: 12344
		private static readonly ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
