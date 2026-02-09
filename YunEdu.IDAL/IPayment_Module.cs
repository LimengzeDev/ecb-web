using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200004C RID: 76
	public interface IPayment_Module
	{
		// Token: 0x060003ED RID: 1005
		bool Exists(Guid Id);

		// Token: 0x060003EE RID: 1006
		bool Add(Payment_Module model);

		// Token: 0x060003EF RID: 1007
		bool Update(Payment_Module model);

		// Token: 0x060003F0 RID: 1008
		bool Delete(Guid Id);

		// Token: 0x060003F1 RID: 1009
		bool DeleteList(string Idlist);

		// Token: 0x060003F2 RID: 1010
		Payment_Module GetModel(Guid Id);

		// Token: 0x060003F3 RID: 1011
		Payment_Module DataRowToModel(DataRow row);

		// Token: 0x060003F4 RID: 1012
		DataSet GetList(string strWhere);

		// Token: 0x060003F5 RID: 1013
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060003F6 RID: 1014
		int GetRecordCount(string strWhere);

		// Token: 0x060003F7 RID: 1015
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060003F8 RID: 1016
		string GetMaxModuleCode();

		// Token: 0x060003F9 RID: 1017
		Payment_Module GetModel(string moduleCode);
	}
}
