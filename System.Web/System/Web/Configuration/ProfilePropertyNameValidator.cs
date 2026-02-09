using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x02000732 RID: 1842
	internal sealed class ProfilePropertyNameValidator : ConfigurationValidatorBase
	{
		// Token: 0x060058DA RID: 22746 RVA: 0x00136803 File Offset: 0x00134A03
		public override bool CanValidate(Type type)
		{
			return type == typeof(string);
		}

		// Token: 0x060058DB RID: 22747 RVA: 0x00136818 File Offset: 0x00134A18
		public override void Validate(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			string text = value as string;
			if (text != null)
			{
				text = text.Trim();
			}
			if (string.IsNullOrEmpty(text))
			{
				throw new ArgumentException(SR.GetString("Profile_name_can_not_be_empty"));
			}
			if (text.Contains("."))
			{
				throw new ArgumentException(SR.GetString("Profile_name_can_not_contain_period"));
			}
		}

		// Token: 0x04002F30 RID: 12080
		internal static ProfilePropertyNameValidator SingletonInstance = new ProfilePropertyNameValidator();
	}
}
