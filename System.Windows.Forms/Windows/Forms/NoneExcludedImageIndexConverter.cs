using System;

namespace System.Windows.Forms
{
	// Token: 0x020002FB RID: 763
	internal sealed class NoneExcludedImageIndexConverter : ImageIndexConverter
	{
		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x06002E1A RID: 11802 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		protected override bool IncludeNoneAsStandardValue
		{
			get
			{
				return false;
			}
		}
	}
}
