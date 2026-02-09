using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200000F RID: 15
	public interface IJC_Department
	{
		// Token: 0x060000B8 RID: 184
		int GetMaxId();

		// Token: 0x060000B9 RID: 185
		bool Exists(int ID);

		// Token: 0x060000BA RID: 186
		bool Add(JC_Department model);

		// Token: 0x060000BB RID: 187
		bool Add(JC_Department model, ref int deptId);

		// Token: 0x060000BC RID: 188
		bool Update(JC_Department model);

		// Token: 0x060000BD RID: 189
		bool Delete(int ID);

		// Token: 0x060000BE RID: 190
		bool DeleteList(string IDlist);

		// Token: 0x060000BF RID: 191
		JC_Department GetModel(int ID);

		// Token: 0x060000C0 RID: 192
		JC_Department DataRowToModel(DataRow row);

		// Token: 0x060000C1 RID: 193
		DataSet GetList(string strWhere);

		// Token: 0x060000C2 RID: 194
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060000C3 RID: 195
		int GetRecordCount(string strWhere);

		// Token: 0x060000C4 RID: 196
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060000C5 RID: 197
		bool DeleteByColumnId(int columnId);

		// Token: 0x060000C6 RID: 198
		DataSet GetList(int columnId);

		// Token: 0x060000C7 RID: 199
		DataSet GetList(int columnId, int parentId);

		// Token: 0x060000C8 RID: 200
		DataSet GetListByDepth(int columnId, int depth);
	}
}
