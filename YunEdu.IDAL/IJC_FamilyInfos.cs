using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000014 RID: 20
	public interface IJC_FamilyInfos
	{
		// Token: 0x060000F8 RID: 248
		bool Exists(Guid ID);

		// Token: 0x060000F9 RID: 249
		bool Add(JC_FamilyInfos model);

		// Token: 0x060000FA RID: 250
		bool Update(JC_FamilyInfos model);

		// Token: 0x060000FB RID: 251
		bool Delete(Guid ID);

		// Token: 0x060000FC RID: 252
		bool DeleteList(string IDlist);

		// Token: 0x060000FD RID: 253
		JC_FamilyInfos GetModel(Guid ID);

		// Token: 0x060000FE RID: 254
		JC_FamilyInfos DataRowToModel(DataRow row);

		// Token: 0x060000FF RID: 255
		DataSet GetList(string strWhere);

		// Token: 0x06000100 RID: 256
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000101 RID: 257
		int GetRecordCount(string strWhere);

		// Token: 0x06000102 RID: 258
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x06000103 RID: 259
		DataSet GetFamily(int columnId, string keyword, List<string> classIdList);

		// Token: 0x06000104 RID: 260
		DataSet GetFamily(int columnId, string keyword, Guid gradeId);

		// Token: 0x06000105 RID: 261
		JC_FamilyInfos GetModelByUserId(string UserId);

		// Token: 0x06000106 RID: 262
		JC_FamilyInfos GetModel(string Name, string MobilePhone);

		// Token: 0x06000107 RID: 263
		JC_FamilyInfos GetModel(Guid ID, Guid StuId);

		// Token: 0x06000108 RID: 264
		DataSet GetListByStudentId(string strWhere);

		// Token: 0x06000109 RID: 265
		int GetRecordStuFamily(string strWhere);

		// Token: 0x0600010A RID: 266
		bool AddStuFamily(Guid StudentId, Guid FamilyId, string Relation);

		// Token: 0x0600010B RID: 267
		DataSet GetListByStudentId(Guid studentId);
	}
}
