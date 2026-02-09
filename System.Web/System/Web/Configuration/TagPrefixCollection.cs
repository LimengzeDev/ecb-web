using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x0200075D RID: 1885
	[ConfigurationCollection(typeof(TagPrefixInfo), AddItemName = "add", CollectionType = ConfigurationElementCollectionType.BasicMap)]
	public sealed class TagPrefixCollection : ConfigurationElementCollection
	{
		// Token: 0x06005AF7 RID: 23287 RVA: 0x00123EA5 File Offset: 0x001220A5
		public TagPrefixCollection() : base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x17001A9C RID: 6812
		// (get) Token: 0x06005AF8 RID: 23288 RVA: 0x0013C027 File Offset: 0x0013A227
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return TagPrefixCollection._properties;
			}
		}

		// Token: 0x17001A9D RID: 6813
		public TagPrefixInfo this[int index]
		{
			get
			{
				return (TagPrefixInfo)base.BaseGet(index);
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

		// Token: 0x17001A9E RID: 6814
		// (get) Token: 0x06005AFB RID: 23291 RVA: 0x0000782E File Offset: 0x00005A2E
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		// Token: 0x17001A9F RID: 6815
		// (get) Token: 0x06005AFC RID: 23292 RVA: 0x0000782E File Offset: 0x00005A2E
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06005AFD RID: 23293 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(TagPrefixInfo tagPrefixInformation)
		{
			this.BaseAdd(tagPrefixInformation);
		}

		// Token: 0x06005AFE RID: 23294 RVA: 0x001248DC File Offset: 0x00122ADC
		public void Remove(TagPrefixInfo tagPrefixInformation)
		{
			base.BaseRemove(this.GetElementKey(tagPrefixInformation));
		}

		// Token: 0x06005AFF RID: 23295 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06005B00 RID: 23296 RVA: 0x0013C03C File Offset: 0x0013A23C
		protected override ConfigurationElement CreateNewElement()
		{
			return new TagPrefixInfo();
		}

		// Token: 0x17001AA0 RID: 6816
		// (get) Token: 0x06005B01 RID: 23297 RVA: 0x00124B78 File Offset: 0x00122D78
		protected override string ElementName
		{
			get
			{
				return "add";
			}
		}

		// Token: 0x06005B02 RID: 23298 RVA: 0x0013C044 File Offset: 0x0013A244
		protected override object GetElementKey(ConfigurationElement element)
		{
			TagPrefixInfo tagPrefixInfo = (TagPrefixInfo)element;
			if (string.IsNullOrEmpty(tagPrefixInfo.TagName))
			{
				return string.Concat(new string[]
				{
					tagPrefixInfo.TagPrefix,
					":",
					tagPrefixInfo.Namespace,
					":",
					string.IsNullOrEmpty(tagPrefixInfo.Assembly) ? string.Empty : tagPrefixInfo.Assembly
				});
			}
			return tagPrefixInfo.TagPrefix + ":" + tagPrefixInfo.TagName;
		}

		// Token: 0x0400300C RID: 12300
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
