using System;
using System.Collections;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x02000239 RID: 569
	internal class EnumValAlphaComparer : IComparer
	{
		// Token: 0x060021C6 RID: 8646 RVA: 0x000A5521 File Offset: 0x000A3721
		internal EnumValAlphaComparer()
		{
			this.m_compareInfo = CultureInfo.InvariantCulture.CompareInfo;
		}

		// Token: 0x060021C7 RID: 8647 RVA: 0x000A5539 File Offset: 0x000A3739
		public int Compare(object a, object b)
		{
			return this.m_compareInfo.Compare(a.ToString(), b.ToString());
		}

		// Token: 0x04000EB2 RID: 3762
		private CompareInfo m_compareInfo;

		// Token: 0x04000EB3 RID: 3763
		internal static readonly EnumValAlphaComparer Default = new EnumValAlphaComparer();
	}
}
