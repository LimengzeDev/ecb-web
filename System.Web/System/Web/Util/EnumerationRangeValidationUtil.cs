using System;
using System.Web.UI.WebControls;

namespace System.Web.Util
{
	// Token: 0x020001F7 RID: 503
	internal static class EnumerationRangeValidationUtil
	{
		// Token: 0x060018F0 RID: 6384 RVA: 0x0004CC75 File Offset: 0x0004AE75
		public static void ValidateRepeatLayout(RepeatLayout value)
		{
			if (value < RepeatLayout.Table || value > RepeatLayout.OrderedList)
			{
				throw new ArgumentOutOfRangeException("value");
			}
		}
	}
}
