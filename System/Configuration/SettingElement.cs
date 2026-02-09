using System;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x020000B9 RID: 185
	public sealed class SettingElement : ConfigurationElement
	{
		// Token: 0x06000624 RID: 1572 RVA: 0x00023E64 File Offset: 0x00022064
		static SettingElement()
		{
			SettingElement._properties = new ConfigurationPropertyCollection();
			SettingElement._properties.Add(SettingElement._propName);
			SettingElement._properties.Add(SettingElement._propSerializeAs);
			SettingElement._properties.Add(SettingElement._propValue);
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x00023F0C File Offset: 0x0002210C
		public SettingElement()
		{
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00023F14 File Offset: 0x00022114
		public SettingElement(string name, SettingsSerializeAs serializeAs) : this()
		{
			this.Name = name;
			this.SerializeAs = serializeAs;
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x00023F2A File Offset: 0x0002212A
		internal string Key
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00023F34 File Offset: 0x00022134
		public override bool Equals(object settings)
		{
			SettingElement settingElement = settings as SettingElement;
			return settingElement != null && base.Equals(settings) && object.Equals(settingElement.Value, this.Value);
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00023F67 File Offset: 0x00022167
		public override int GetHashCode()
		{
			return base.GetHashCode() ^ this.Value.GetHashCode();
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x00023F7B File Offset: 0x0002217B
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return SettingElement._properties;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600062B RID: 1579 RVA: 0x00023F82 File Offset: 0x00022182
		// (set) Token: 0x0600062C RID: 1580 RVA: 0x00023F94 File Offset: 0x00022194
		[ConfigurationProperty("name", IsRequired = true, IsKey = true, DefaultValue = "")]
		public string Name
		{
			get
			{
				return (string)base[SettingElement._propName];
			}
			set
			{
				base[SettingElement._propName] = value;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x00023FA2 File Offset: 0x000221A2
		// (set) Token: 0x0600062E RID: 1582 RVA: 0x00023FB4 File Offset: 0x000221B4
		[ConfigurationProperty("serializeAs", IsRequired = true, DefaultValue = SettingsSerializeAs.String)]
		public SettingsSerializeAs SerializeAs
		{
			get
			{
				return (SettingsSerializeAs)base[SettingElement._propSerializeAs];
			}
			set
			{
				base[SettingElement._propSerializeAs] = value;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x00023FC7 File Offset: 0x000221C7
		// (set) Token: 0x06000630 RID: 1584 RVA: 0x00023FD9 File Offset: 0x000221D9
		[ConfigurationProperty("value", IsRequired = true, DefaultValue = null)]
		public SettingValueElement Value
		{
			get
			{
				return (SettingValueElement)base[SettingElement._propValue];
			}
			set
			{
				base[SettingElement._propValue] = value;
			}
		}

		// Token: 0x04000C5F RID: 3167
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04000C60 RID: 3168
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), "", ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04000C61 RID: 3169
		private static readonly ConfigurationProperty _propSerializeAs = new ConfigurationProperty("serializeAs", typeof(SettingsSerializeAs), SettingsSerializeAs.String, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x04000C62 RID: 3170
		private static readonly ConfigurationProperty _propValue = new ConfigurationProperty("value", typeof(SettingValueElement), null, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x04000C63 RID: 3171
		private static XmlDocument doc = new XmlDocument();
	}
}
