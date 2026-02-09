using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000038 RID: 56
	public interface IJC_TeacherResearchs
	{
		// Token: 0x060002D2 RID: 722
		bool Exists(Guid ID);

		// Token: 0x060002D3 RID: 723
		bool Add(JC_TeacherResearchs model);

		// Token: 0x060002D4 RID: 724
		bool Update(JC_TeacherResearchs model);

		// Token: 0x060002D5 RID: 725
		bool Delete(Guid ID);

		// Token: 0x060002D6 RID: 726
		bool DeleteList(string IDlist);

		// Token: 0x060002D7 RID: 727
		JC_TeacherResearchs GetModel(Guid ID);

		// Token: 0x060002D8 RID: 728
		JC_TeacherResearchs DataRowToModel(DataRow row);

		// Token: 0x060002D9 RID: 729
		DataSet GetList(string strWhere);

		// Token: 0x060002DA RID: 730
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060002DB RID: 731
		int GetRecordCount(string strWhere);

		// Token: 0x060002DC RID: 732
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
