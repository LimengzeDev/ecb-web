using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200004B RID: 75
	public interface IPayment_GroupModule
	{
		// Token: 0x060003E1 RID: 993
		bool Exists(Guid Id);

		// Token: 0x060003E2 RID: 994
		bool Add(Payment_GroupModule model);

		// Token: 0x060003E3 RID: 995
		bool Update(Payment_GroupModule model);

		// Token: 0x060003E4 RID: 996
		bool Delete(Guid Id);

		// Token: 0x060003E5 RID: 997
		bool DeleteList(string Idlist);

		// Token: 0x060003E6 RID: 998
		Payment_GroupModule GetModel(Guid Id);

		// Token: 0x060003E7 RID: 999
		Payment_GroupModule DataRowToModel(DataRow row);

		// Token: 0x060003E8 RID: 1000
		DataSet GetList(string strWhere);

		// Token: 0x060003E9 RID: 1001
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060003EA RID: 1002
		int GetRecordCount(string strWhere);

		// Token: 0x060003EB RID: 1003
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060003EC RID: 1004
		bool Update(string strSet, string strWhere);
	}
}
