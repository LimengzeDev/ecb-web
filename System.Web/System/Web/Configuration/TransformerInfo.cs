using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x02000762 RID: 1890
	public sealed class TransformerInfo : ConfigurationElement
	{
		// Token: 0x06005B26 RID: 23334 RVA: 0x0013C6D8 File Offset: 0x0013A8D8
		static TransformerInfo()
		{
			TransformerInfo._properties = new ConfigurationPropertyCollection();
			TransformerInfo._properties.Add(TransformerInfo._propName);
			TransformerInfo._properties.Add(TransformerInfo._propType);
		}

		// Token: 0x06005B27 RID: 23335 RVA: 0x00117C72 File Offset: 0x00115E72
		internal TransformerInfo()
		{
		}

		// Token: 0x06005B28 RID: 23336 RVA: 0x0013C750 File Offset: 0x0013A950
		public TransformerInfo(string name, string type) : this()
		{
			this.Name = name;
			this.Type = type;
		}

		// Token: 0x17001AB0 RID: 6832
		// (get) Token: 0x06005B29 RID: 23337 RVA: 0x0013C766 File Offset: 0x0013A966
		// (set) Token: 0x06005B2A RID: 23338 RVA: 0x0013C778 File Offset: 0x0013A978
		[ConfigurationProperty("name", IsRequired = true, DefaultValue = "", IsKey = true)]
		[StringValidator(MinLength = 1)]
		public string Name
		{
			get
			{
				return (string)base[TransformerInfo._propName];
			}
			set
			{
				base[TransformerInfo._propName] = value;
			}
		}

		// Token: 0x17001AB1 RID: 6833
		// (get) Token: 0x06005B2B RID: 23339 RVA: 0x0013C786 File Offset: 0x0013A986
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return TransformerInfo._properties;
			}
		}

		// Token: 0x17001AB2 RID: 6834
		// (get) Token: 0x06005B2C RID: 23340 RVA: 0x0013C78D File Offset: 0x0013A98D
		// (set) Token: 0x06005B2D RID: 23341 RVA: 0x0013C79F File Offset: 0x0013A99F
		[ConfigurationProperty("type", IsRequired = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string Type
		{
			get
			{
				return (string)base[TransformerInfo._propType];
			}
			set
			{
				base[TransformerInfo._propType] = value;
			}
		}

		// Token: 0x06005B2E RID: 23342 RVA: 0x0013C7B0 File Offset: 0x0013A9B0
		public override bool Equals(object o)
		{
			if (o == this)
			{
				return true;
			}
			TransformerInfo transformerInfo = o as TransformerInfo;
			return StringUtil.Equals(this.Name, transformerInfo.Name) && StringUtil.Equals(this.Type, transformerInfo.Type);
		}

		// Token: 0x06005B2F RID: 23343 RVA: 0x0013C7F0 File Offset: 0x0013A9F0
		public override int GetHashCode()
		{
			return this.Name.GetHashCode() ^ this.Type.GetHashCode();
		}

		// Token: 0x04003022 RID: 12322
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04003023 RID: 12323
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04003024 RID: 12324
		private static readonly ConfigurationProperty _propType = new ConfigurationProperty("type", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsTypeStringTransformationRequired);
	}
}
