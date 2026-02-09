using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200004E RID: 78
	public interface IPayment_Records
	{
		// Token: 0x06000408 RID: 1032
		bool Exists(string OrderNo);

		// Token: 0x06000409 RID: 1033
		bool Add(Payment_Records model);

		// Token: 0x0600040A RID: 1034
		bool Update(Payment_Records model);

		// Token: 0x0600040B RID: 1035
		bool Delete(string OrderNo);

		// Token: 0x0600040C RID: 1036
		bool DeleteList(string OrderNolist);

		// Token: 0x0600040D RID: 1037
		Payment_Records GetModel(string OrderNo);

		// Token: 0x0600040E RID: 1038
		Payment_Records DataRowToModel(DataRow row);

		// Token: 0x0600040F RID: 1039
		DataSet GetList(string strWhere);

		// Token: 0x06000410 RID: 1040
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000411 RID: 1041
		int GetRecordCount(string strWhere);

		// Token: 0x06000412 RID: 1042
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
