using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200001E RID: 30
	public interface IJC_MessageRead
	{
		// Token: 0x06000187 RID: 391
		bool Exists(Guid MessageId, Guid UserId);

		// Token: 0x06000188 RID: 392
		bool Add(JC_MessageRead model);

		// Token: 0x06000189 RID: 393
		bool Update(JC_MessageRead model);

		// Token: 0x0600018A RID: 394
		bool Delete(Guid MessageId, Guid UserId);

		// Token: 0x0600018B RID: 395
		JC_MessageRead GetModel(Guid MessageId, Guid UserId);

		// Token: 0x0600018C RID: 396
		JC_MessageRead DataRowToModel(DataRow row);

		// Token: 0x0600018D RID: 397
		DataSet GetList(string strWhere);

		// Token: 0x0600018E RID: 398
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600018F RID: 399
		int GetRecordCount(string strWhere);

		// Token: 0x06000190 RID: 400
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
