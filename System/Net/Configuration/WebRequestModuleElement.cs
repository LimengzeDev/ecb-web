using System;
using System.ComponentModel;
using System.Configuration;
using System.Globalization;

namespace System.Net.Configuration
{
	// Token: 0x0200034A RID: 842
	public sealed class WebRequestModuleElement : ConfigurationElement
	{
		// Token: 0x06001E28 RID: 7720 RVA: 0x0008D5F0 File Offset: 0x0008B7F0
		public WebRequestModuleElement()
		{
			this.properties.Add(this.prefix);
			this.properties.Add(this.type);
		}

		// Token: 0x06001E29 RID: 7721 RVA: 0x0008D66E File Offset: 0x0008B86E
		public WebRequestModuleElement(string prefix, string type) : this()
		{
			this.Prefix = prefix;
			base[this.type] = new WebRequestModuleElement.TypeAndName(type);
		}

		// Token: 0x06001E2A RID: 7722 RVA: 0x0008D68F File Offset: 0x0008B88F
		public WebRequestModuleElement(string prefix, Type type) : this()
		{
			this.Prefix = prefix;
			this.Type = type;
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06001E2B RID: 7723 RVA: 0x0008D6A5 File Offset: 0x0008B8A5
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06001E2C RID: 7724 RVA: 0x0008D6AD File Offset: 0x0008B8AD
		// (set) Token: 0x06001E2D RID: 7725 RVA: 0x0008D6C0 File Offset: 0x0008B8C0
		[ConfigurationProperty("prefix", IsRequired = true, IsKey = true)]
		public string Prefix
		{
			get
			{
				return (string)base[this.prefix];
			}
			set
			{
				base[this.prefix] = value;
			}
		}

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x06001E2E RID: 7726 RVA: 0x0008D6D0 File Offset: 0x0008B8D0
		// (set) Token: 0x06001E2F RID: 7727 RVA: 0x0008D6FA File Offset: 0x0008B8FA
		[ConfigurationProperty("type")]
		[TypeConverter(typeof(WebRequestModuleElement.TypeTypeConverter))]
		public Type Type
		{
			get
			{
				WebRequestModuleElement.TypeAndName typeAndName = (WebRequestModuleElement.TypeAndName)base[this.type];
				if (typeAndName != null)
				{
					return typeAndName.type;
				}
				return null;
			}
			set
			{
				base[this.type] = new WebRequestModuleElement.TypeAndName(value);
			}
		}

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06001E30 RID: 7728 RVA: 0x0008D70E File Offset: 0x0008B90E
		internal string Key
		{
			get
			{
				return this.Prefix;
			}
		}

		// Token: 0x04001C9C RID: 7324
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C9D RID: 7325
		private readonly ConfigurationProperty prefix = new ConfigurationProperty("prefix", typeof(string), null, ConfigurationPropertyOptions.IsKey);

		// Token: 0x04001C9E RID: 7326
		private readonly ConfigurationProperty type = new ConfigurationProperty("type", typeof(WebRequestModuleElement.TypeAndName), null, new WebRequestModuleElement.TypeTypeConverter(), null, ConfigurationPropertyOptions.None);

		// Token: 0x020007C6 RID: 1990
		private class TypeAndName
		{
			// Token: 0x06004372 RID: 17266 RVA: 0x0011C09F File Offset: 0x0011A29F
			public TypeAndName(string name)
			{
				this.type = Type.GetType(name, true, true);
				this.name = name;
			}

			// Token: 0x06004373 RID: 17267 RVA: 0x0011C0BC File Offset: 0x0011A2BC
			public TypeAndName(Type type)
			{
				this.type = type;
			}

			// Token: 0x06004374 RID: 17268 RVA: 0x0011C0CB File Offset: 0x0011A2CB
			public override int GetHashCode()
			{
				return this.type.GetHashCode();
			}

			// Token: 0x06004375 RID: 17269 RVA: 0x0011C0D8 File Offset: 0x0011A2D8
			public override bool Equals(object comparand)
			{
				return this.type.Equals(((WebRequestModuleElement.TypeAndName)comparand).type);
			}

			// Token: 0x0400345D RID: 13405
			public readonly Type type;

			// Token: 0x0400345E RID: 13406
			public readonly string name;
		}

		// Token: 0x020007C7 RID: 1991
		private class TypeTypeConverter : TypeConverter
		{
			// Token: 0x06004376 RID: 17270 RVA: 0x0011C0F0 File Offset: 0x0011A2F0
			public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
			{
				return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
			}

			// Token: 0x06004377 RID: 17271 RVA: 0x0011C10E File Offset: 0x0011A30E
			public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
			{
				if (value is string)
				{
					return new WebRequestModuleElement.TypeAndName((string)value);
				}
				return base.ConvertFrom(context, culture, value);
			}

			// Token: 0x06004378 RID: 17272 RVA: 0x0011C130 File Offset: 0x0011A330
			public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
			{
				if (!(destinationType == typeof(string)))
				{
					return base.ConvertTo(context, culture, value, destinationType);
				}
				WebRequestModuleElement.TypeAndName typeAndName = (WebRequestModuleElement.TypeAndName)value;
				if (typeAndName.name != null)
				{
					return typeAndName.name;
				}
				return typeAndName.type.AssemblyQualifiedName;
			}
		}
	}
}
