using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000021 RID: 33
	public interface IJC_Salarys
	{
		// Token: 0x060001AA RID: 426
		bool Exists(Guid Id);

		// Token: 0x060001AB RID: 427
		bool Add(JC_Salarys model);

		// Token: 0x060001AC RID: 428
		bool Update(JC_Salarys model);

		// Token: 0x060001AD RID: 429
		bool Delete(Guid Id);

		// Token: 0x060001AE RID: 430
		bool DeleteList(string Idlist);

		// Token: 0x060001AF RID: 431
		JC_Salarys GetModel(Guid Id);

		// Token: 0x060001B0 RID: 432
		JC_Salarys DataRowToModel(DataRow row);

		// Token: 0x060001B1 RID: 433
		DataSet GetList(string strWhere);

		// Token: 0x060001B2 RID: 434
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060001B3 RID: 435
		int GetRecordCount(string strWhere);

		// Token: 0x060001B4 RID: 436
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
