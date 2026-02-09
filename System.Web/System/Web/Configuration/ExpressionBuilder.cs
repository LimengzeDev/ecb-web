using System;
using System.Configuration;
using System.Web.Compilation;

namespace System.Web.Configuration
{
	// Token: 0x020006D7 RID: 1751
	public sealed class ExpressionBuilder : ConfigurationElement
	{
		// Token: 0x06005452 RID: 21586 RVA: 0x0012784C File Offset: 0x00125A4C
		static ExpressionBuilder()
		{
			ExpressionBuilder._properties = new ConfigurationPropertyCollection();
			ExpressionBuilder._properties.Add(ExpressionBuilder._propExpressionPrefix);
			ExpressionBuilder._properties.Add(ExpressionBuilder._propType);
		}

		// Token: 0x06005453 RID: 21587 RVA: 0x00117C72 File Offset: 0x00115E72
		internal ExpressionBuilder()
		{
		}

		// Token: 0x06005454 RID: 21588 RVA: 0x001278C4 File Offset: 0x00125AC4
		public ExpressionBuilder(string expressionPrefix, string theType)
		{
			this.ExpressionPrefix = expressionPrefix;
			this.Type = theType;
		}

		// Token: 0x17001802 RID: 6146
		// (get) Token: 0x06005455 RID: 21589 RVA: 0x001278DA File Offset: 0x00125ADA
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ExpressionBuilder._properties;
			}
		}

		// Token: 0x17001803 RID: 6147
		// (get) Token: 0x06005456 RID: 21590 RVA: 0x001278E1 File Offset: 0x00125AE1
		// (set) Token: 0x06005457 RID: 21591 RVA: 0x001278F3 File Offset: 0x00125AF3
		[ConfigurationProperty("expressionPrefix", IsRequired = true, IsKey = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string ExpressionPrefix
		{
			get
			{
				return (string)base[ExpressionBuilder._propExpressionPrefix];
			}
			set
			{
				base[ExpressionBuilder._propExpressionPrefix] = value;
			}
		}

		// Token: 0x17001804 RID: 6148
		// (get) Token: 0x06005458 RID: 21592 RVA: 0x00127901 File Offset: 0x00125B01
		// (set) Token: 0x06005459 RID: 21593 RVA: 0x00127913 File Offset: 0x00125B13
		[ConfigurationProperty("type", IsRequired = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string Type
		{
			get
			{
				return (string)base[ExpressionBuilder._propType];
			}
			set
			{
				base[ExpressionBuilder._propType] = value;
			}
		}

		// Token: 0x17001805 RID: 6149
		// (get) Token: 0x0600545A RID: 21594 RVA: 0x00127921 File Offset: 0x00125B21
		internal Type TypeInternal
		{
			get
			{
				return CompilationUtil.LoadTypeWithChecks(this.Type, typeof(ExpressionBuilder), null, this, "type");
			}
		}

		// Token: 0x04002C45 RID: 11333
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002C46 RID: 11334
		private static readonly ConfigurationProperty _propExpressionPrefix = new ConfigurationProperty("expressionPrefix", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002C47 RID: 11335
		private static readonly ConfigurationProperty _propType = new ConfigurationProperty("type", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsTypeStringTransformationRequired);
	}
}
