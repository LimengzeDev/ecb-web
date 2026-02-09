using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200001A RID: 26
	public interface IJC_Leaves
	{
		// Token: 0x0600014F RID: 335
		bool Exists(Guid ID);

		// Token: 0x06000150 RID: 336
		bool Add(JC_Leaves model);

		// Token: 0x06000151 RID: 337
		bool Update(JC_Leaves model);

		// Token: 0x06000152 RID: 338
		bool Delete(Guid ID);

		// Token: 0x06000153 RID: 339
		bool DeleteList(string IDlist);

		// Token: 0x06000154 RID: 340
		JC_Leaves GetModel(Guid ID);

		// Token: 0x06000155 RID: 341
		JC_Leaves DataRowToModel(DataRow row);

		// Token: 0x06000156 RID: 342
		DataSet GetList(string strWhere);

		// Token: 0x06000157 RID: 343
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000158 RID: 344
		int GetRecordCount(string strWhere);

		// Token: 0x06000159 RID: 345
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x0600015A RID: 346
		bool AddStudent(JC_Leaves mode);

		// Token: 0x0600015B RID: 347
		bool AddTeacher(JC_Leaves mode);

		// Token: 0x0600015C RID: 348
		bool UpdateLeaves(JC_Leaves mode);
	}
}
