using System;
using System.Configuration;
using System.Web.UI;

namespace System.Web.Configuration
{
	// Token: 0x02000708 RID: 1800
	public sealed class IgnoreDeviceFilterElement : ConfigurationElement
	{
		// Token: 0x060056ED RID: 22253 RVA: 0x0012FECC File Offset: 0x0012E0CC
		static IgnoreDeviceFilterElement()
		{
			IgnoreDeviceFilterElement._properties = new ConfigurationPropertyCollection();
			IgnoreDeviceFilterElement._properties.Add(IgnoreDeviceFilterElement._propName);
		}

		// Token: 0x060056EE RID: 22254 RVA: 0x00117C72 File Offset: 0x00115E72
		internal IgnoreDeviceFilterElement()
		{
		}

		// Token: 0x060056EF RID: 22255 RVA: 0x0012FF38 File Offset: 0x0012E138
		public IgnoreDeviceFilterElement(string name)
		{
			base[IgnoreDeviceFilterElement._propName] = name;
		}

		// Token: 0x1700191D RID: 6429
		// (get) Token: 0x060056F0 RID: 22256 RVA: 0x0012FF4C File Offset: 0x0012E14C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return IgnoreDeviceFilterElement._properties;
			}
		}

		// Token: 0x1700191E RID: 6430
		// (get) Token: 0x060056F1 RID: 22257 RVA: 0x0012FF53 File Offset: 0x0012E153
		[ConfigurationProperty("name", IsRequired = true, IsKey = true)]
		[StringValidator(MinLength = 1)]
		public string Name
		{
			get
			{
				return (string)base[IgnoreDeviceFilterElement._propName];
			}
		}

		// Token: 0x1700191F RID: 6431
		// (get) Token: 0x060056F2 RID: 22258 RVA: 0x0012FF65 File Offset: 0x0012E165
		protected override ConfigurationElementProperty ElementProperty
		{
			get
			{
				return IgnoreDeviceFilterElement.s_elemProperty;
			}
		}

		// Token: 0x060056F3 RID: 22259 RVA: 0x0012FF6C File Offset: 0x0012E16C
		private static void ValidateElement(object value)
		{
			IgnoreDeviceFilterElement ignoreDeviceFilterElement = (IgnoreDeviceFilterElement)value;
			if (Util.ContainsWhiteSpace(ignoreDeviceFilterElement.Name))
			{
				throw new ConfigurationErrorsException(SR.GetString("Space_attribute", new object[]
				{
					"name"
				}));
			}
		}

		// Token: 0x04002E2D RID: 11821
		private static readonly ConfigurationElementProperty s_elemProperty = new ConfigurationElementProperty(new CallbackValidator(typeof(IgnoreDeviceFilterElement), new ValidatorCallback(IgnoreDeviceFilterElement.ValidateElement)));

		// Token: 0x04002E2E RID: 11822
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002E2F RID: 11823
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);
	}
}
