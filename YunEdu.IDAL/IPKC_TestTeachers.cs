using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000054 RID: 84
	public interface IPKC_TestTeachers
	{
		// Token: 0x0600044E RID: 1102
		bool Exists(Guid TestTeacherId);

		// Token: 0x0600044F RID: 1103
		bool Add(PKC_TestTeachers model);

		// Token: 0x06000450 RID: 1104
		bool Update(PKC_TestTeachers model);

		// Token: 0x06000451 RID: 1105
		bool Delete(Guid TestTeacherId);

		// Token: 0x06000452 RID: 1106
		bool DeleteList(string TestTeacherIdlist);

		// Token: 0x06000453 RID: 1107
		PKC_TestTeachers GetModel(Guid TestTeacherId);

		// Token: 0x06000454 RID: 1108
		PKC_TestTeachers DataRowToModel(DataRow row);

		// Token: 0x06000455 RID: 1109
		DataSet GetList(string strWhere);

		// Token: 0x06000456 RID: 1110
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000457 RID: 1111
		int GetRecordCount(string strWhere);

		// Token: 0x06000458 RID: 1112
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x06000459 RID: 1113
		bool DeleteAll(Guid TestId);
	}
}
