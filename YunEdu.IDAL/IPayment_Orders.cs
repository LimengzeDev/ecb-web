using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200004D RID: 77
	public interface IPayment_Orders
	{
		// Token: 0x060003FA RID: 1018
		bool Exists(Guid Id);

		// Token: 0x060003FB RID: 1019
		bool Add(Payment_Orders model);

		// Token: 0x060003FC RID: 1020
		bool Update(Payment_Orders model);

		// Token: 0x060003FD RID: 1021
		bool Delete(Guid Id);

		// Token: 0x060003FE RID: 1022
		bool DeleteList(string Idlist);

		// Token: 0x060003FF RID: 1023
		Payment_Orders GetModel(Guid Id);

		// Token: 0x06000400 RID: 1024
		Payment_Orders DataRowToModel(DataRow row);

		// Token: 0x06000401 RID: 1025
		DataSet GetList(string strWhere);

		// Token: 0x06000402 RID: 1026
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000403 RID: 1027
		int GetRecordCount(string strWhere);

		// Token: 0x06000404 RID: 1028
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x06000405 RID: 1029
		DataSet GetMyOrders(Guid userId);

		// Token: 0x06000406 RID: 1030
		Payment_Orders GetModel(string orderNo);

		// Token: 0x06000407 RID: 1031
		void SetOrderEnd(Dictionary<string, object> data);
	}
}
