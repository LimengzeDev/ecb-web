using System;

namespace System.Configuration
{
	// Token: 0x020000A3 RID: 163
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]
	public sealed class SpecialSettingAttribute : Attribute
	{
		// Token: 0x060005A6 RID: 1446 RVA: 0x00022A64 File Offset: 0x00020C64
		public SpecialSettingAttribute(SpecialSetting specialSetting)
		{
			this._specialSetting = specialSetting;
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x00022A73 File Offset: 0x00020C73
		public SpecialSetting SpecialSetting
		{
			get
			{
				return this._specialSetting;
			}
		}

		// Token: 0x04000C38 RID: 3128
		private readonly SpecialSetting _specialSetting;
	}
}
