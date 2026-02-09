using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200003D RID: 61
	public interface IJC_Timetable
	{
		// Token: 0x06000315 RID: 789
		bool Exists(Guid ID);

		// Token: 0x06000316 RID: 790
		bool Add(JC_Timetable model);

		// Token: 0x06000317 RID: 791
		bool Update(JC_Timetable model);

		// Token: 0x06000318 RID: 792
		bool Delete(Guid TermID, Guid ClassID);

		// Token: 0x06000319 RID: 793
		bool DeleteList(string IDlist);

		// Token: 0x0600031A RID: 794
		JC_Timetable GetModel(Guid ID);

		// Token: 0x0600031B RID: 795
		JC_Timetable DataRowToModel(DataRow row);

		// Token: 0x0600031C RID: 796
		DataSet GetList(string strWhere);

		// Token: 0x0600031D RID: 797
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600031E RID: 798
		int GetRecordCount(string strWhere);

		// Token: 0x0600031F RID: 799
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x06000320 RID: 800
		DataSet GetTimetableInfos(string ClassID);

		// Token: 0x06000321 RID: 801
		DataTable GetTimetable(Guid ClassID, Guid TermID);

		// Token: 0x06000322 RID: 802
		DataTable GetTimetableByStudent(Guid StudentId, Guid TermID);
	}
}
