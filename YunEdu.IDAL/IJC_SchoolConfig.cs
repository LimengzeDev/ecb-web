using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000023 RID: 35
	public interface IJC_SchoolConfig
	{
		// Token: 0x060001C0 RID: 448
		bool Exists(Guid ID);

		// Token: 0x060001C1 RID: 449
		bool Add(JC_SchoolConfig model);

		// Token: 0x060001C2 RID: 450
		bool Update(JC_SchoolConfig model);

		// Token: 0x060001C3 RID: 451
		bool Delete(Guid ID);

		// Token: 0x060001C4 RID: 452
		bool DeleteList(string IDlist);

		// Token: 0x060001C5 RID: 453
		JC_SchoolConfig GetModel(Guid ID);

		// Token: 0x060001C6 RID: 454
		JC_SchoolConfig DataRowToModel(DataRow row);

		// Token: 0x060001C7 RID: 455
		DataSet GetList(string strWhere);

		// Token: 0x060001C8 RID: 456
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060001C9 RID: 457
		int GetRecordCount(string strWhere);

		// Token: 0x060001CA RID: 458
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060001CB RID: 459
		JC_SchoolConfig GetModel(string columnId, string enterSchoolYear);
	}
}
