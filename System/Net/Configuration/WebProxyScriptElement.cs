using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x02000349 RID: 841
	public sealed class WebProxyScriptElement : ConfigurationElement
	{
		// Token: 0x06001E21 RID: 7713 RVA: 0x0008D490 File Offset: 0x0008B690
		public WebProxyScriptElement()
		{
			this.properties.Add(this.autoConfigUrlRetryInterval);
			this.properties.Add(this.downloadTimeout);
		}

		// Token: 0x06001E22 RID: 7714 RVA: 0x0008D540 File Offset: 0x0008B740
		protected override void PostDeserialize()
		{
			if (base.EvaluationContext.IsMachineLevel)
			{
				return;
			}
			try
			{
				ExceptionHelper.WebPermissionUnrestricted.Demand();
			}
			catch (Exception inner)
			{
				throw new ConfigurationErrorsException(SR.GetString("net_config_element_permission", new object[]
				{
					"webProxyScript"
				}), inner);
			}
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06001E23 RID: 7715 RVA: 0x0008D598 File Offset: 0x0008B798
		// (set) Token: 0x06001E24 RID: 7716 RVA: 0x0008D5AB File Offset: 0x0008B7AB
		[ConfigurationProperty("autoConfigUrlRetryInterval", DefaultValue = 600)]
		public int AutoConfigUrlRetryInterval
		{
			get
			{
				return (int)base[this.autoConfigUrlRetryInterval];
			}
			set
			{
				base[this.autoConfigUrlRetryInterval] = value;
			}
		}

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06001E25 RID: 7717 RVA: 0x0008D5BF File Offset: 0x0008B7BF
		// (set) Token: 0x06001E26 RID: 7718 RVA: 0x0008D5D2 File Offset: 0x0008B7D2
		[ConfigurationProperty("downloadTimeout", DefaultValue = "00:01:00")]
		public TimeSpan DownloadTimeout
		{
			get
			{
				return (TimeSpan)base[this.downloadTimeout];
			}
			set
			{
				base[this.downloadTimeout] = value;
			}
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06001E27 RID: 7719 RVA: 0x0008D5E6 File Offset: 0x0008B7E6
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x04001C99 RID: 7321
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C9A RID: 7322
		private readonly ConfigurationProperty autoConfigUrlRetryInterval = new ConfigurationProperty("autoConfigUrlRetryInterval", typeof(int), 600, null, new WebProxyScriptElement.RetryIntervalValidator(), ConfigurationPropertyOptions.None);

		// Token: 0x04001C9B RID: 7323
		private readonly ConfigurationProperty downloadTimeout = new ConfigurationProperty("downloadTimeout", typeof(TimeSpan), TimeSpan.FromMinutes(1.0), null, new TimeSpanValidator(new TimeSpan(0, 0, 0), TimeSpan.MaxValue, false), ConfigurationPropertyOptions.None);

		// Token: 0x020007C5 RID: 1989
		private class RetryIntervalValidator : ConfigurationValidatorBase
		{
			// Token: 0x0600436F RID: 17263 RVA: 0x0011C036 File Offset: 0x0011A236
			public override bool CanValidate(Type type)
			{
				return type == typeof(int);
			}

			// Token: 0x06004370 RID: 17264 RVA: 0x0011C048 File Offset: 0x0011A248
			public override void Validate(object value)
			{
				int num = (int)value;
				if (num < 0)
				{
					throw new ArgumentOutOfRangeException("value", num, SR.GetString("ArgumentOutOfRange_Bounds_Lower_Upper", new object[]
					{
						0,
						int.MaxValue
					}));
				}
			}
		}
	}
}
