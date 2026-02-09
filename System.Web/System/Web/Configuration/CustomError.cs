using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x020006CB RID: 1739
	public sealed class CustomError : ConfigurationElement
	{
		// Token: 0x060053DC RID: 21468 RVA: 0x001267E8 File Offset: 0x001249E8
		static CustomError()
		{
			CustomError._properties = new ConfigurationPropertyCollection();
			CustomError._properties.Add(CustomError._propStatusCode);
			CustomError._properties.Add(CustomError._propRedirect);
		}

		// Token: 0x060053DD RID: 21469 RVA: 0x00117C72 File Offset: 0x00115E72
		internal CustomError()
		{
		}

		// Token: 0x060053DE RID: 21470 RVA: 0x00126866 File Offset: 0x00124A66
		public CustomError(int statusCode, string redirect) : this()
		{
			this.StatusCode = statusCode;
			this.Redirect = redirect;
		}

		// Token: 0x060053DF RID: 21471 RVA: 0x0012687C File Offset: 0x00124A7C
		public override bool Equals(object customError)
		{
			CustomError customError2 = customError as CustomError;
			return customError2 != null && customError2.StatusCode == this.StatusCode && customError2.Redirect == this.Redirect;
		}

		// Token: 0x060053E0 RID: 21472 RVA: 0x001268B4 File Offset: 0x00124AB4
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes(this.StatusCode, this.Redirect.GetHashCode());
		}

		// Token: 0x170017E5 RID: 6117
		// (get) Token: 0x060053E1 RID: 21473 RVA: 0x001268CC File Offset: 0x00124ACC
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return CustomError._properties;
			}
		}

		// Token: 0x170017E6 RID: 6118
		// (get) Token: 0x060053E2 RID: 21474 RVA: 0x001268D3 File Offset: 0x00124AD3
		// (set) Token: 0x060053E3 RID: 21475 RVA: 0x001268E5 File Offset: 0x00124AE5
		[ConfigurationProperty("statusCode", IsRequired = true, IsKey = true)]
		[IntegerValidator(MinValue = 100, MaxValue = 999)]
		public int StatusCode
		{
			get
			{
				return (int)base[CustomError._propStatusCode];
			}
			set
			{
				base[CustomError._propStatusCode] = value;
			}
		}

		// Token: 0x170017E7 RID: 6119
		// (get) Token: 0x060053E4 RID: 21476 RVA: 0x001268F8 File Offset: 0x00124AF8
		// (set) Token: 0x060053E5 RID: 21477 RVA: 0x0012690A File Offset: 0x00124B0A
		[ConfigurationProperty("redirect", IsRequired = true)]
		[StringValidator(MinLength = 1)]
		public string Redirect
		{
			get
			{
				return (string)base[CustomError._propRedirect];
			}
			set
			{
				base[CustomError._propRedirect] = value;
			}
		}

		// Token: 0x04002C1E RID: 11294
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002C1F RID: 11295
		private static readonly ConfigurationProperty _propStatusCode = new ConfigurationProperty("statusCode", typeof(int), null, null, new IntegerValidator(100, 999), ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002C20 RID: 11296
		private static readonly ConfigurationProperty _propRedirect = new ConfigurationProperty("redirect", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired);
	}
}
