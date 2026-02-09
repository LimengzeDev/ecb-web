using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000017 RID: 23
	public interface IJC_GradeSubjectConfig
	{
		// Token: 0x06000126 RID: 294
		bool Exists(Guid ID);

		// Token: 0x06000127 RID: 295
		bool Add(JC_GradeSubjectConfig model);

		// Token: 0x06000128 RID: 296
		bool Update(JC_GradeSubjectConfig model);

		// Token: 0x06000129 RID: 297
		bool Delete(Guid ID);

		// Token: 0x0600012A RID: 298
		bool DeleteList(string IDlist);

		// Token: 0x0600012B RID: 299
		JC_GradeSubjectConfig GetModel(Guid ID);

		// Token: 0x0600012C RID: 300
		JC_GradeSubjectConfig DataRowToModel(DataRow row);

		// Token: 0x0600012D RID: 301
		DataSet GetList(string strWhere);

		// Token: 0x0600012E RID: 302
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600012F RID: 303
		int GetRecordCount(string strWhere);

		// Token: 0x06000130 RID: 304
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x06000131 RID: 305
		DataSet GetSubjectByGradeID(string GradeID, string fldName, bool IsTestSubject);

		// Token: 0x06000132 RID: 306
		DataSet GetSubjectByClassID(string ClassID, string fldName, bool IsTestSubject);
	}
}
