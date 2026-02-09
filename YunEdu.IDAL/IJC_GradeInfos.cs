using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000015 RID: 21
	public interface IJC_GradeInfos
	{
		// Token: 0x0600010C RID: 268
		bool Exists(Guid ID);

		// Token: 0x0600010D RID: 269
		bool Add(JC_GradeInfos model);

		// Token: 0x0600010E RID: 270
		bool Update(JC_GradeInfos model);

		// Token: 0x0600010F RID: 271
		bool Delete(Guid ID);

		// Token: 0x06000110 RID: 272
		bool DeleteList(string IDlist);

		// Token: 0x06000111 RID: 273
		JC_GradeInfos GetModel(Guid ID);

		// Token: 0x06000112 RID: 274
		JC_GradeInfos DataRowToModel(DataRow row);

		// Token: 0x06000113 RID: 275
		DataSet GetList(string strWhere);

		// Token: 0x06000114 RID: 276
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000115 RID: 277
		int GetRecordCount(string strWhere);

		// Token: 0x06000116 RID: 278
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x06000117 RID: 279
		bool Update(string strSet, string strWhere);

		// Token: 0x06000118 RID: 280
		DataSet GetGradeBySchoolYear(string Schoolid, string SchoolYear);

		// Token: 0x06000119 RID: 281
		DataSet GetGradeBySchoolId(string schoolId);

		// Token: 0x0600011A RID: 282
		JC_GradeInfos GetGrade(int columnId, string gradeCode);
	}
}
