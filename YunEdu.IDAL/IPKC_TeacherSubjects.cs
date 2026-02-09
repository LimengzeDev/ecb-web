using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000052 RID: 82
	public interface IPKC_TeacherSubjects
	{
		// Token: 0x06000435 RID: 1077
		bool Exists(Guid ID);

		// Token: 0x06000436 RID: 1078
		bool Add(PKC_TeacherSubjects model);

		// Token: 0x06000437 RID: 1079
		bool Update(PKC_TeacherSubjects model);

		// Token: 0x06000438 RID: 1080
		bool Delete(Guid ID);

		// Token: 0x06000439 RID: 1081
		bool DeleteList(string IDlist);

		// Token: 0x0600043A RID: 1082
		PKC_TeacherSubjects GetModel(Guid ID);

		// Token: 0x0600043B RID: 1083
		PKC_TeacherSubjects DataRowToModel(DataRow row);

		// Token: 0x0600043C RID: 1084
		DataSet GetList(string strWhere);

		// Token: 0x0600043D RID: 1085
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600043E RID: 1086
		int GetRecordCount(string strWhere);

		// Token: 0x0600043F RID: 1087
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x06000440 RID: 1088
		bool DeleteAll(Guid testid);

		// Token: 0x06000441 RID: 1089
		bool DeleteByTeacherId(Guid TeacherId);

		// Token: 0x06000442 RID: 1090
		bool DeleteBySubject(Guid testid, Guid subjectid);
	}
}
