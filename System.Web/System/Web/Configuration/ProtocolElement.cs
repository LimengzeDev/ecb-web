using System;
using System.Configuration;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x0200073D RID: 1853
	public sealed class ProtocolElement : ConfigurationElement
	{
		// Token: 0x06005953 RID: 22867 RVA: 0x00137514 File Offset: 0x00135714
		static ProtocolElement()
		{
			ProtocolElement._properties = new ConfigurationPropertyCollection();
			ProtocolElement._properties.Add(ProtocolElement._propName);
			ProtocolElement._properties.Add(ProtocolElement._propProcessHandlerType);
			ProtocolElement._properties.Add(ProtocolElement._propAppDomainHandlerType);
			ProtocolElement._properties.Add(ProtocolElement._propValidate);
		}

		// Token: 0x06005954 RID: 22868 RVA: 0x001375DB File Offset: 0x001357DB
		public ProtocolElement(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("name");
			}
			base[ProtocolElement._propName] = name;
		}

		// Token: 0x06005955 RID: 22869 RVA: 0x00117C72 File Offset: 0x00115E72
		public ProtocolElement()
		{
		}

		// Token: 0x170019DE RID: 6622
		// (get) Token: 0x06005956 RID: 22870 RVA: 0x00137602 File Offset: 0x00135802
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProtocolElement._properties;
			}
		}

		// Token: 0x170019DF RID: 6623
		// (get) Token: 0x06005957 RID: 22871 RVA: 0x00137609 File Offset: 0x00135809
		// (set) Token: 0x06005958 RID: 22872 RVA: 0x0013761B File Offset: 0x0013581B
		[ConfigurationProperty("name", IsRequired = true, IsKey = true)]
		[StringValidator(MinLength = 1)]
		public string Name
		{
			get
			{
				return (string)base[ProtocolElement._propName];
			}
			set
			{
				base[ProtocolElement._propName] = value;
			}
		}

		// Token: 0x170019E0 RID: 6624
		// (get) Token: 0x06005959 RID: 22873 RVA: 0x00137629 File Offset: 0x00135829
		// (set) Token: 0x0600595A RID: 22874 RVA: 0x0013763B File Offset: 0x0013583B
		[ConfigurationProperty("processHandlerType")]
		public string ProcessHandlerType
		{
			get
			{
				return (string)base[ProtocolElement._propProcessHandlerType];
			}
			set
			{
				base[ProtocolElement._propProcessHandlerType] = value;
			}
		}

		// Token: 0x170019E1 RID: 6625
		// (get) Token: 0x0600595B RID: 22875 RVA: 0x00137649 File Offset: 0x00135849
		// (set) Token: 0x0600595C RID: 22876 RVA: 0x0013765B File Offset: 0x0013585B
		[ConfigurationProperty("appDomainHandlerType")]
		public string AppDomainHandlerType
		{
			get
			{
				return (string)base[ProtocolElement._propAppDomainHandlerType];
			}
			set
			{
				base[ProtocolElement._propAppDomainHandlerType] = value;
			}
		}

		// Token: 0x170019E2 RID: 6626
		// (get) Token: 0x0600595D RID: 22877 RVA: 0x00137669 File Offset: 0x00135869
		// (set) Token: 0x0600595E RID: 22878 RVA: 0x0013767B File Offset: 0x0013587B
		[ConfigurationProperty("validate", DefaultValue = false)]
		public bool Validate
		{
			get
			{
				return (bool)base[ProtocolElement._propValidate];
			}
			set
			{
				base[ProtocolElement._propValidate] = value;
			}
		}

		// Token: 0x0600595F RID: 22879 RVA: 0x00137690 File Offset: 0x00135890
		private void ValidateTypes()
		{
			Type type;
			try
			{
				type = Type.GetType(this.ProcessHandlerType, true);
			}
			catch (Exception ex)
			{
				throw new ConfigurationErrorsException(ex.Message, ex, base.ElementInformation.Properties["ProcessHandlerType"].Source, base.ElementInformation.Properties["ProcessHandlerType"].LineNumber);
			}
			ConfigUtil.CheckAssignableType(typeof(ProcessProtocolHandler), type, this, "ProcessHandlerType");
			Type type2;
			try
			{
				type2 = Type.GetType(this.AppDomainHandlerType, true);
			}
			catch (Exception ex2)
			{
				throw new ConfigurationErrorsException(ex2.Message, ex2, base.ElementInformation.Properties["AppDomainHandlerType"].Source, base.ElementInformation.Properties["AppDomainHandlerType"].LineNumber);
			}
			ConfigUtil.CheckAssignableType(typeof(AppDomainProtocolHandler), type2, this, "AppDomainHandlerType");
		}

		// Token: 0x06005960 RID: 22880 RVA: 0x00137788 File Offset: 0x00135988
		protected override void PostDeserialize()
		{
			if (this.Validate)
			{
				this.ValidateTypes();
			}
		}

		// Token: 0x04002F59 RID: 12121
		private static readonly ConfigurationPropertyCollection _properties;

		// Token: 0x04002F5A RID: 12122
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002F5B RID: 12123
		private static readonly ConfigurationProperty _propProcessHandlerType = new ConfigurationProperty("processHandlerType", typeof(string), null);

		// Token: 0x04002F5C RID: 12124
		private static readonly ConfigurationProperty _propAppDomainHandlerType = new ConfigurationProperty("appDomainHandlerType", typeof(string), null);

		// Token: 0x04002F5D RID: 12125
		private static readonly ConfigurationProperty _propValidate = new ConfigurationProperty("validate", typeof(bool), false);
	}
}
