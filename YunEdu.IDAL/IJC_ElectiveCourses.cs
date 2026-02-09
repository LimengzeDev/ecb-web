using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000013 RID: 19
	public interface IJC_ElectiveCourses
	{
		// Token: 0x060000ED RID: 237
		bool Exists(Guid ID);

		// Token: 0x060000EE RID: 238
		bool Add(JC_ElectiveCourses model);

		// Token: 0x060000EF RID: 239
		bool Update(JC_ElectiveCourses model);

		// Token: 0x060000F0 RID: 240
		bool Delete(Guid ID);

		// Token: 0x060000F1 RID: 241
		bool DeleteList(string IDlist);

		// Token: 0x060000F2 RID: 242
		JC_ElectiveCourses GetModel(Guid ID);

		// Token: 0x060000F3 RID: 243
		JC_ElectiveCourses DataRowToModel(DataRow row);

		// Token: 0x060000F4 RID: 244
		DataSet GetList(string strWhere);

		// Token: 0x060000F5 RID: 245
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060000F6 RID: 246
		int GetRecordCount(string strWhere);

		// Token: 0x060000F7 RID: 247
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
