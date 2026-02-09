using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000034 RID: 52
	public interface IJC_Subjects
	{
		// Token: 0x06000290 RID: 656
		bool Exists(Guid ID);

		// Token: 0x06000291 RID: 657
		bool Add(JC_Subjects model);

		// Token: 0x06000292 RID: 658
		bool Update(JC_Subjects model);

		// Token: 0x06000293 RID: 659
		bool Delete(Guid ID);

		// Token: 0x06000294 RID: 660
		bool DeleteList(string IDlist);

		// Token: 0x06000295 RID: 661
		JC_Subjects GetModel(Guid ID);

		// Token: 0x06000296 RID: 662
		JC_Subjects DataRowToModel(DataRow row);

		// Token: 0x06000297 RID: 663
		DataSet GetList(string strWhere);

		// Token: 0x06000298 RID: 664
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000299 RID: 665
		int GetRecordCount(string strWhere);

		// Token: 0x0600029A RID: 666
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x0600029B RID: 667
		bool DeleteByClassID(Guid ClassId);

		// Token: 0x0600029C RID: 668
		DataSet GetSubjectByClassTeacherNo(string ClassID, string TeacherNo);

		// Token: 0x0600029D RID: 669
		DataSet GetTeachGrade(int columnId, string teacherNo);

		// Token: 0x0600029E RID: 670
		DataSet GetGradeByTeacher(int columnId, string teacherNo);

		// Token: 0x0600029F RID: 671
		DataSet GetTeachClass(int columnId, string teacherNo, string gradeId = "");

		// Token: 0x060002A0 RID: 672
		DataSet GetSubjects(Guid classId);

		// Token: 0x060002A1 RID: 673
		string GetTeachClassIds(int columnId, string teacherNo, string gradeId = "");

		// Token: 0x060002A2 RID: 674
		DataSet GetSubjects(int columnId, Guid gradeId, Guid classId);

		// Token: 0x060002A3 RID: 675
		DataSet GetTeachGrade(int columnId, string teacherNo, string schoolYear);

		// Token: 0x060002A4 RID: 676
		DataSet GetSubjects(int top, int columnId, Guid gradeId, Guid classId);

		// Token: 0x060002A5 RID: 677
		bool UpdateSubjectTeacher(Guid classId, string subjectCode, Guid teacherId);
	}
}
