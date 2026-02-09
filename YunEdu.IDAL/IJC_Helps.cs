using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000018 RID: 24
	public interface IJC_Helps
	{
		// Token: 0x06000133 RID: 307
		bool Exists(Guid Id);

		// Token: 0x06000134 RID: 308
		bool Add(JC_Helps model);

		// Token: 0x06000135 RID: 309
		bool Update(JC_Helps model);

		// Token: 0x06000136 RID: 310
		bool Delete(Guid Id);

		// Token: 0x06000137 RID: 311
		bool DeleteList(string Idlist);

		// Token: 0x06000138 RID: 312
		JC_Helps GetModel(Guid Id);

		// Token: 0x06000139 RID: 313
		JC_Helps DataRowToModel(DataRow row);

		// Token: 0x0600013A RID: 314
		DataSet GetList(string strWhere);

		// Token: 0x0600013B RID: 315
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600013C RID: 316
		int GetRecordCount(string strWhere);

		// Token: 0x0600013D RID: 317
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x0600013E RID: 318
		bool Exists(string ModuleId);

		// Token: 0x0600013F RID: 319
		bool Exists(string ModuleId, Guid RoleId);

		// Token: 0x06000140 RID: 320
		JC_Helps GetModel(string ModuleId);

		// Token: 0x06000141 RID: 321
		JC_Helps GetModel(string ModuleId, Guid RoleId);
	}
}
