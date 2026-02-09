using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200002B RID: 43
	public interface IJC_StudentAbnormal
	{
		// Token: 0x0600021E RID: 542
		bool Exists(Guid Id);

		// Token: 0x0600021F RID: 543
		bool Add(JC_StudentAbnormal model);

		// Token: 0x06000220 RID: 544
		bool Update(JC_StudentAbnormal model);

		// Token: 0x06000221 RID: 545
		bool Delete(Guid Id);

		// Token: 0x06000222 RID: 546
		bool DeleteList(string Idlist);

		// Token: 0x06000223 RID: 547
		JC_StudentAbnormal GetModel(Guid Id);

		// Token: 0x06000224 RID: 548
		JC_StudentAbnormal DataRowToModel(DataRow row);

		// Token: 0x06000225 RID: 549
		DataSet GetList(string strWhere);

		// Token: 0x06000226 RID: 550
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000227 RID: 551
		int GetRecordCount(string strWhere);

		// Token: 0x06000228 RID: 552
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
