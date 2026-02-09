using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x020006C7 RID: 1735
	[AttributeUsage(AttributeTargets.Property)]
	internal sealed class RegexMatchTimeoutValidatorAttribute : ConfigurationValidatorAttribute
	{
		// Token: 0x170017E4 RID: 6116
		// (get) Token: 0x060053D2 RID: 21458 RVA: 0x00126700 File Offset: 0x00124900
		public override ConfigurationValidatorBase ValidatorInstance
		{
			get
			{
				return new RegexMatchTimeoutValidator();
			}
		}
	}
}
