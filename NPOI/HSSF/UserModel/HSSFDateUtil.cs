using System;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000116 RID: 278
	public class HSSFDateUtil : DateUtil
	{
		// Token: 0x0600073F RID: 1855 RVA: 0x00019986 File Offset: 0x00017B86
		protected new static int AbsoluteDay(DateTime cal, bool use1904windowing)
		{
			return DateUtil.AbsoluteDay(cal, use1904windowing);
		}
	}
}
