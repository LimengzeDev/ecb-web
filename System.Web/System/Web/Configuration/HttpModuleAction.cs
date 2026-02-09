using System;
using System.Configuration;
using System.Web.Configuration.Common;
using System.Web.Security;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x020006FB RID: 1787
	public sealed class HttpModuleAction : ConfigurationElement
	{
		// Token: 0x0600564E RID: 22094 RVA: 0x0012E3E0 File Offset: 0x0012C5E0
		static HttpModuleAction()
		{
			HttpModuleAction._properties = new ConfigurationPropertyCollection();
			HttpModuleAction._properties.Add(HttpModuleAction._propName);
			HttpModuleAction._properties.Add(HttpModuleAction._propType);
		}

		// Token: 0x0600564F RID: 22095 RVA: 0x00117C72 File Offset: 0x00115E72
		internal HttpModuleAction()
		{
		}

		// Token: 0x06005650 RID: 22096 RVA: 0x0012E47B File Offset: 0x0012C67B
		public HttpModuleAction(string name, string type) : this()
		{
			this.Name = name;
			this.Type = type;
			this._modualEntry = null;
		}

		// Token: 0x170018E8 RID: 6376
		// (get) Token: 0x06005651 RID: 22097 RVA: 0x0012E498 File Offset: 0x0012C698
		internal string Key
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x170018E9 RID: 6377
		// (get) Token: 0x06005652 RID: 22098 RVA: 0x0012E4A0 File Offset: 0x0012C6A0
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return HttpModuleAction._properties;
			}
		}

		// Token: 0x170018EA RID: 6378
		// (get) Token: 0x06005653 RID: 22099 RVA: 0x0012E4A7 File Offset: 0x0012C6A7
		// (set) Token: 0x06005654 RID: 22100 RVA: 0x0012E4B9 File Offset: 0x0012C6B9
		[ConfigurationProperty("name", IsRequired = true, IsKey = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string Name
		{
			get
			{
				return (string)base[HttpModuleAction._propName];
			}
			set
			{
				base[HttpModuleAction._propName] = value;
			}
		}

		// Token: 0x170018EB RID: 6379
		// (get) Token: 0x06005655 RID: 22101 RVA: 0x0012E4C7 File Offset: 0x0012C6C7
		// (set) Token: 0x06005656 RID: 22102 RVA: 0x0012E4D9 File Offset: 0x0012C6D9
		[ConfigurationProperty("type", IsRequired = true, DefaultValue = "")]
		public string Type
		{
			get
			{
				return (string)base[HttpModuleAction._propType];
			}
			set
			{
				base[HttpModuleAction._propType] = value;
			}
		}

		// Token: 0x170018EC RID: 6380
		// (get) Token: 0x06005657 RID: 22103 RVA: 0x0012E4E7 File Offset: 0x0012C6E7
		internal string FileName
		{
			get
			{
				return base.ElementInformation.Properties["name"].Source;
			}
		}

		// Token: 0x170018ED RID: 6381
		// (get) Token: 0x06005658 RID: 22104 RVA: 0x0012E503 File Offset: 0x0012C703
		internal int LineNumber
		{
			get
			{
				return base.ElementInformation.Properties["name"].LineNumber;
			}
		}

		// Token: 0x170018EE RID: 6382
		// (get) Token: 0x06005659 RID: 22105 RVA: 0x0012E520 File Offset: 0x0012C720
		internal ModulesEntry Entry
		{
			get
			{
				ModulesEntry modualEntry;
				try
				{
					if (this._modualEntry == null)
					{
						this._modualEntry = new ModulesEntry(this.Name, this.Type, HttpModuleAction._propType.Name, this);
					}
					modualEntry = this._modualEntry;
				}
				catch (Exception ex)
				{
					throw new ConfigurationErrorsException(ex.Message, base.ElementInformation.Properties[HttpModuleAction._propType.Name].Source, base.ElementInformation.Properties[HttpModuleAction._propType.Name].LineNumber);
				}
				return modualEntry;
			}
		}

		// Token: 0x0600565A RID: 22106 RVA: 0x0012E5BC File Offset: 0x0012C7BC
		internal static bool IsSpecialModule(string className)
		{
			return ModulesEntry.IsTypeMatch(typeof(DefaultAuthenticationModule), className);
		}

		// Token: 0x0600565B RID: 22107 RVA: 0x0012E5CE File Offset: 0x0012C7CE
		internal static bool IsSpecialModuleName(string name)
		{
			return StringUtil.EqualsIgnoreCase(name, "DefaultAuthentication");
		}

		// Token: 0x170018EF RID: 6383
		// (get) Token: 0x0600565C RID: 22108 RVA: 0x0012E5DB File Offset: 0x0012C7DB
		protected override ConfigurationElementProperty ElementProperty
		{
			get
			{
				return HttpModuleAction.s_elemProperty;
			}
		}

		// Token: 0x0600565D RID: 22109 RVA: 0x0012E5E4 File Offset: 0x0012C7E4
		private static void Validate(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("httpModule");
			}
			HttpModuleAction httpModuleAction = (HttpModuleAction)value;
			if (HttpModuleAction.IsSpecialModule(httpModuleAction.Type))
			{
				throw new ConfigurationErrorsException(SR.GetString("Special_module_cannot_be_added_manually", new object[]
				{
					httpModuleAction.Type
				}), httpModuleAction.ElementInformation.Properties["type"].Source, httpModuleAction.ElementInformation.Properties["type"].LineNumber);
			}
			if (HttpModuleAction.IsSpecialModuleName(httpModuleAction.Name))
			{
				throw new ConfigurationErrorsException(SR.GetString("Special_module_cannot_be_added_manually", new object[]
				{
					httpModuleAction.Name
				}), httpModuleAction.ElementInformation.Properties["name"].Source, httpModuleAction.ElementInformation.Properties["name"].LineNumber);
			}
		}

		// Token: 0x04002DD2 RID: 11730
		private static readonly ConfigurationElementProperty s_elemProperty = new ConfigurationElementProperty(new CallbackValidator(typeof(HttpModuleAction), new ValidatorCallback(HttpModuleAction.Validate)));

		// Token: 0x04002DD3 RID: 11731
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002DD4 RID: 11732
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002DD5 RID: 11733
		private static readonly ConfigurationProperty _propType = new ConfigurationProperty("type", typeof(string), string.Empty, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsTypeStringTransformationRequired);

		// Token: 0x04002DD6 RID: 11734
		private ModulesEntry _modualEntry;
	}
}
