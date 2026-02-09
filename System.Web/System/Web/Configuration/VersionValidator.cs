using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x0200076D RID: 1901
	internal sealed class VersionValidator : ConfigurationValidatorBase
	{
		// Token: 0x06005BA1 RID: 23457 RVA: 0x0013D6B2 File Offset: 0x0013B8B2
		public VersionValidator(Version minimumVersion)
		{
			this._minimumVersion = minimumVersion;
		}

		// Token: 0x06005BA2 RID: 23458 RVA: 0x0013D6C1 File Offset: 0x0013B8C1
		public override bool CanValidate(Type type)
		{
			return typeof(Version).Equals(type);
		}

		// Token: 0x06005BA3 RID: 23459 RVA: 0x0013D6D3 File Offset: 0x0013B8D3
		public override void Validate(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if ((Version)value < this._minimumVersion)
			{
				throw new ArgumentOutOfRangeException("value", SR.GetString("Config_control_rendering_compatibility_version_is_less_than_minimum_version"));
			}
		}

		// Token: 0x04003042 RID: 12354
		private readonly Version _minimumVersion;
	}
}
