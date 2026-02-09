using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200002C RID: 44
	public interface IJC_StudentClass
	{
		// Token: 0x06000229 RID: 553
		bool Add(JC_StudentClass model);

		// Token: 0x0600022A RID: 554
		DataSet GetList(string strWhere);

		// Token: 0x0600022B RID: 555
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600022C RID: 556
		int GetRecordCount(string strWhere);
	}
}
