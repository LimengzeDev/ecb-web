using System;
using NPOI.SS.UserModel;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000043 RID: 67
	public class XSSFAutoFilter : IAutoFilter
	{
		// Token: 0x0600029C RID: 668 RVA: 0x0000C8E4 File Offset: 0x0000AAE4
		public XSSFAutoFilter(XSSFSheet sheet)
		{
			this._sheet = sheet;
		}

		// Token: 0x04000104 RID: 260
		private XSSFSheet _sheet;
	}
}
