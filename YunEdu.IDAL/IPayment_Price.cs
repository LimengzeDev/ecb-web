using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200004F RID: 79
	public interface IPayment_Price
	{
		// Token: 0x06000413 RID: 1043
		bool Exists(int Id);

		// Token: 0x06000414 RID: 1044
		int Add(Payment_Price model);

		// Token: 0x06000415 RID: 1045
		bool Update(Payment_Price model);

		// Token: 0x06000416 RID: 1046
		bool Delete(int Id);

		// Token: 0x06000417 RID: 1047
		bool DeleteList(string Idlist);

		// Token: 0x06000418 RID: 1048
		Payment_Price GetModel(int Id);

		// Token: 0x06000419 RID: 1049
		Payment_Price DataRowToModel(DataRow row);

		// Token: 0x0600041A RID: 1050
		DataSet GetList(string strWhere);

		// Token: 0x0600041B RID: 1051
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600041C RID: 1052
		int GetRecordCount(string strWhere);

		// Token: 0x0600041D RID: 1053
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x0600041E RID: 1054
		bool Update(string strSet, string strWhere);
	}
}
