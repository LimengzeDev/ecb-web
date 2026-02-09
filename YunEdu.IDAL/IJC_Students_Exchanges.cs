using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000032 RID: 50
	public interface IJC_Students_Exchanges
	{
		// Token: 0x06000278 RID: 632
		int GetMaxId();

		// Token: 0x06000279 RID: 633
		bool Exists(int ExChangeId);

		// Token: 0x0600027A RID: 634
		int Add(JC_Students_Exchanges model);

		// Token: 0x0600027B RID: 635
		bool Update(JC_Students_Exchanges model);

		// Token: 0x0600027C RID: 636
		bool Delete(int ExChangeId);

		// Token: 0x0600027D RID: 637
		bool DeleteList(string ExChangeIdlist);

		// Token: 0x0600027E RID: 638
		JC_Students_Exchanges GetModel(int ExChangeId);

		// Token: 0x0600027F RID: 639
		JC_Students_Exchanges DataRowToModel(DataRow row);

		// Token: 0x06000280 RID: 640
		DataSet GetList(string strWhere);

		// Token: 0x06000281 RID: 641
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000282 RID: 642
		int GetRecordCount(string strWhere);

		// Token: 0x06000283 RID: 643
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x06000284 RID: 644
		bool TransferStudent(int columnid, Guid studentid, Guid gradeId, Guid classId);
	}
}
