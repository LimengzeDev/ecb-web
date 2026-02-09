using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x020006D4 RID: 1748
	public sealed class EventMappingSettings : ConfigurationElement
	{
		// Token: 0x170017F8 RID: 6136
		// (get) Token: 0x0600541A RID: 21530 RVA: 0x00126E8B File Offset: 0x0012508B
		// (set) Token: 0x0600541B RID: 21531 RVA: 0x00126E93 File Offset: 0x00125093
		internal Type RealType
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x0600541C RID: 21532 RVA: 0x00126E9C File Offset: 0x0012509C
		static EventMappingSettings()
		{
			EventMappingSettings._properties = new ConfigurationPropertyCollection();
			EventMappingSettings._properties.Add(EventMappingSettings._propName);
			EventMappingSettings._properties.Add(EventMappingSettings._propType);
			EventMappingSettings._properties.Add(EventMappingSettings._propStartEventCode);
			EventMappingSettings._properties.Add(EventMappingSettings._propEndEventCode);
		}

		// Token: 0x0600541D RID: 21533 RVA: 0x00117C72 File Offset: 0x00115E72
		internal EventMappingSettings()
		{
		}

		// Token: 0x0600541E RID: 21534 RVA: 0x00126F80 File Offset: 0x00125180
		public EventMappingSettings(string name, string type, int startEventCode, int endEventCode) : this()
		{
			this.Name = name;
			this.Type = type;
			this.StartEventCode = startEventCode;
			this.EndEventCode = endEventCode;
		}

		// Token: 0x0600541F RID: 21535 RVA: 0x00126FA5 File Offset: 0x001251A5
		public EventMappingSettings(string name, string type) : this()
		{
			this.Name = name;
			this.Type = type;
		}

		// Token: 0x170017F9 RID: 6137
		// (get) Token: 0x06005420 RID: 21536 RVA: 0x00126FBB File Offset: 0x001251BB
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return EventMappingSettings._properties;
			}
		}

		// Token: 0x170017FA RID: 6138
		// (get) Token: 0x06005421 RID: 21537 RVA: 0x00126FC2 File Offset: 0x001251C2
		// (set) Token: 0x06005422 RID: 21538 RVA: 0x00126FD4 File Offset: 0x001251D4
		[ConfigurationProperty("name", IsRequired = true, IsKey = true, DefaultValue = "")]
		public string Name
		{
			get
			{
				return (string)base[EventMappingSettings._propName];
			}
			set
			{
				base[EventMappingSettings._propName] = value;
			}
		}

		// Token: 0x170017FB RID: 6139
		// (get) Token: 0x06005423 RID: 21539 RVA: 0x00126FE2 File Offset: 0x001251E2
		// (set) Token: 0x06005424 RID: 21540 RVA: 0x00126FF4 File Offset: 0x001251F4
		[ConfigurationProperty("type", IsRequired = true, DefaultValue = "")]
		public string Type
		{
			get
			{
				return (string)base[EventMappingSettings._propType];
			}
			set
			{
				base[EventMappingSettings._propType] = value;
			}
		}

		// Token: 0x170017FC RID: 6140
		// (get) Token: 0x06005425 RID: 21541 RVA: 0x00127002 File Offset: 0x00125202
		// (set) Token: 0x06005426 RID: 21542 RVA: 0x00127014 File Offset: 0x00125214
		[ConfigurationProperty("startEventCode", DefaultValue = 0)]
		[IntegerValidator(MinValue = 0)]
		public int StartEventCode
		{
			get
			{
				return (int)base[EventMappingSettings._propStartEventCode];
			}
			set
			{
				base[EventMappingSettings._propStartEventCode] = value;
			}
		}

		// Token: 0x170017FD RID: 6141
		// (get) Token: 0x06005427 RID: 21543 RVA: 0x00127027 File Offset: 0x00125227
		// (set) Token: 0x06005428 RID: 21544 RVA: 0x00127039 File Offset: 0x00125239
		[ConfigurationProperty("endEventCode", DefaultValue = 2147483647)]
		[IntegerValidator(MinValue = 0)]
		public int EndEventCode
		{
			get
			{
				return (int)base[EventMappingSettings._propEndEventCode];
			}
			set
			{
				base[EventMappingSettings._propEndEventCode] = value;
			}
		}

		// Token: 0x04002C3A RID: 11322
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002C3B RID: 11323
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002C3C RID: 11324
		private static readonly ConfigurationProperty _propType = new ConfigurationProperty("type", typeof(string), string.Empty, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsTypeStringTransformationRequired);

		// Token: 0x04002C3D RID: 11325
		private static readonly ConfigurationProperty _propStartEventCode = new ConfigurationProperty("startEventCode", typeof(int), 0, null, StdValidatorsAndConverters.PositiveIntegerValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002C3E RID: 11326
		private static readonly ConfigurationProperty _propEndEventCode = new ConfigurationProperty("endEventCode", typeof(int), int.MaxValue, null, StdValidatorsAndConverters.PositiveIntegerValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002C3F RID: 11327
		private Type _type;
	}
}
