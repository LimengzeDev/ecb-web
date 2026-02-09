using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000039 RID: 57
	public interface IJC_TeacherTimetable
	{
		// Token: 0x060002DD RID: 733
		bool Exists(Guid ID);

		// Token: 0x060002DE RID: 734
		bool Add(JC_TeacherTimetable model);

		// Token: 0x060002DF RID: 735
		bool Update(JC_TeacherTimetable model);

		// Token: 0x060002E0 RID: 736
		bool Delete(Guid ID);

		// Token: 0x060002E1 RID: 737
		bool DeleteList(string IDlist);

		// Token: 0x060002E2 RID: 738
		JC_TeacherTimetable GetModel(Guid ID);

		// Token: 0x060002E3 RID: 739
		JC_TeacherTimetable DataRowToModel(DataRow row);

		// Token: 0x060002E4 RID: 740
		DataSet GetList(string strWhere);

		// Token: 0x060002E5 RID: 741
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060002E6 RID: 742
		int GetRecordCount(string strWhere);

		// Token: 0x060002E7 RID: 743
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060002E8 RID: 744
		JC_TeacherTimetable GetModel(Guid ClassID, Guid TermID, int Weekday, int Class);

		// Token: 0x060002E9 RID: 745
		DataTable GetTeacherTimetable(Guid TermID, string TeacherNo);

		// Token: 0x060002EA RID: 746
		DataTable GetAllTeacherTimetable(int ColumnId);
	}
}
