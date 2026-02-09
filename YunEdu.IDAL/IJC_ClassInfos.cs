using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200000B RID: 11
	public interface IJC_ClassInfos
	{
		// Token: 0x0600007F RID: 127
		bool Exists(Guid ID);

		// Token: 0x06000080 RID: 128
		bool Add(JC_ClassInfos model);

		// Token: 0x06000081 RID: 129
		bool Update(JC_ClassInfos model);

		// Token: 0x06000082 RID: 130
		bool Delete(Guid ID);

		// Token: 0x06000083 RID: 131
		bool DeleteList(string IDlist);

		// Token: 0x06000084 RID: 132
		JC_ClassInfos GetModel(Guid ID);

		// Token: 0x06000085 RID: 133
		JC_ClassInfos DataRowToModel(DataRow row);

		// Token: 0x06000086 RID: 134
		DataSet GetList(string strWhere, string Field, string SortOrder);

		// Token: 0x06000087 RID: 135
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000088 RID: 136
		int GetRecordCount(string strWhere);

		// Token: 0x06000089 RID: 137
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x0600008A RID: 138
		bool Update(string strSet, string strWhere);

		// Token: 0x0600008B RID: 139
		bool DeleteAll(Guid ClassID);

		// Token: 0x0600008C RID: 140
		JC_ClassInfos GetModel(string className, string schoolId);

		// Token: 0x0600008D RID: 141
		DataSet GetClassByTeacherNo(string TeacherNo);

		// Token: 0x0600008E RID: 142
		DataSet GetListByOrder(string ColumnID);

		// Token: 0x0600008F RID: 143
		string GetClassName(Guid id);
	}
}
