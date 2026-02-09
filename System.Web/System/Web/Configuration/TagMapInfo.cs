using System;
using System.Configuration;
using System.Web.Util;
using System.Xml;

namespace System.Web.Configuration
{
	// Token: 0x0200075C RID: 1884
	public sealed class TagMapInfo : ConfigurationElement
	{
		// Token: 0x06005AEA RID: 23274 RVA: 0x0013BE7C File Offset: 0x0013A07C
		static TagMapInfo()
		{
			TagMapInfo._properties = new ConfigurationPropertyCollection();
			TagMapInfo._properties.Add(TagMapInfo._propTagTypeName);
			TagMapInfo._properties.Add(TagMapInfo._propMappedTagTypeName);
		}

		// Token: 0x06005AEB RID: 23275 RVA: 0x00117C72 File Offset: 0x00115E72
		internal TagMapInfo()
		{
		}

		// Token: 0x06005AEC RID: 23276 RVA: 0x0013BEF3 File Offset: 0x0013A0F3
		public TagMapInfo(string tagTypeName, string mappedTagTypeName) : this()
		{
			this.TagType = tagTypeName;
			this.MappedTagType = mappedTagTypeName;
		}

		// Token: 0x06005AED RID: 23277 RVA: 0x0013BF0C File Offset: 0x0013A10C
		public override bool Equals(object o)
		{
			TagMapInfo tagMapInfo = o as TagMapInfo;
			return StringUtil.Equals(this.TagType, tagMapInfo.TagType) && StringUtil.Equals(this.MappedTagType, tagMapInfo.MappedTagType);
		}

		// Token: 0x06005AEE RID: 23278 RVA: 0x0013BF46 File Offset: 0x0013A146
		public override int GetHashCode()
		{
			return this.TagType.GetHashCode() ^ this.MappedTagType.GetHashCode();
		}

		// Token: 0x17001A99 RID: 6809
		// (get) Token: 0x06005AEF RID: 23279 RVA: 0x0013BF5F File Offset: 0x0013A15F
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return TagMapInfo._properties;
			}
		}

		// Token: 0x17001A9A RID: 6810
		// (get) Token: 0x06005AF0 RID: 23280 RVA: 0x0013BF66 File Offset: 0x0013A166
		// (set) Token: 0x06005AF1 RID: 23281 RVA: 0x0013BF78 File Offset: 0x0013A178
		[ConfigurationProperty("mappedTagType")]
		[StringValidator(MinLength = 1)]
		public string MappedTagType
		{
			get
			{
				return (string)base[TagMapInfo._propMappedTagTypeName];
			}
			set
			{
				base[TagMapInfo._propMappedTagTypeName] = value;
			}
		}

		// Token: 0x17001A9B RID: 6811
		// (get) Token: 0x06005AF2 RID: 23282 RVA: 0x0013BF86 File Offset: 0x0013A186
		// (set) Token: 0x06005AF3 RID: 23283 RVA: 0x0013BF98 File Offset: 0x0013A198
		[ConfigurationProperty("tagType", IsRequired = true, IsKey = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string TagType
		{
			get
			{
				return (string)base[TagMapInfo._propTagTypeName];
			}
			set
			{
				base[TagMapInfo._propTagTypeName] = value;
			}
		}

		// Token: 0x06005AF4 RID: 23284 RVA: 0x0013BFA8 File Offset: 0x0013A1A8
		private void Verify()
		{
			if (string.IsNullOrEmpty(this.TagType))
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_required_attribute_missing", new object[]
				{
					"tagType"
				}));
			}
			if (string.IsNullOrEmpty(this.MappedTagType))
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_required_attribute_missing", new object[]
				{
					"mappedTagType"
				}));
			}
		}

		// Token: 0x06005AF5 RID: 23285 RVA: 0x0013C00B File Offset: 0x0013A20B
		protected override bool SerializeElement(XmlWriter writer, bool serializeCollectionKey)
		{
			this.Verify();
			return base.SerializeElement(writer, serializeCollectionKey);
		}

		// Token: 0x04003009 RID: 12297
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x0400300A RID: 12298
		private static readonly ConfigurationProperty _propTagTypeName = new ConfigurationProperty("tagType", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x0400300B RID: 12299
		private static readonly ConfigurationProperty _propMappedTagTypeName = new ConfigurationProperty("mappedTagType", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired);
	}
}
