using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000035 RID: 53
	public interface IJC_TeacherDept
	{
		// Token: 0x060002A6 RID: 678
		bool Exists(Guid ID);

		// Token: 0x060002A7 RID: 679
		bool Add(JC_TeacherDept model);

		// Token: 0x060002A8 RID: 680
		bool Update(JC_TeacherDept model);

		// Token: 0x060002A9 RID: 681
		bool Delete(Guid ID);

		// Token: 0x060002AA RID: 682
		bool DeleteList(string IDlist);

		// Token: 0x060002AB RID: 683
		JC_TeacherDept GetModel(Guid ID);

		// Token: 0x060002AC RID: 684
		JC_TeacherDept DataRowToModel(DataRow row);

		// Token: 0x060002AD RID: 685
		DataSet GetList(string strWhere);

		// Token: 0x060002AE RID: 686
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060002AF RID: 687
		int GetRecordCount(string strWhere);

		// Token: 0x060002B0 RID: 688
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060002B1 RID: 689
		DataSet GetListByDeptId(string deptId, string month, string name);

		// Token: 0x060002B2 RID: 690
		DataSet GetListByDeptId(string deptId, string name);

		// Token: 0x060002B3 RID: 691
		DataSet GetListByDeptId(string deptId);

		// Token: 0x060002B4 RID: 692
		bool DeleteByTeacherNo(string teacherNo, string deptId);

		// Token: 0x060002B5 RID: 693
		DataSet GetUserInfos(int columnId, int deptId);

		// Token: 0x060002B6 RID: 694
		DataSet GetUserInfos(int columnId, string keyword);

		// Token: 0x060002B7 RID: 695
		DataSet GetDeptUsers(int columnId, string deptPath);

		// Token: 0x060002B8 RID: 696
		DataSet GetUserInfosBySchoolId(int schoolId);

		// Token: 0x060002B9 RID: 697
		DataSet GetTeacherDepts(string teacherNo);

		// Token: 0x060002BA RID: 698
		DataSet GetTeacherBySchoolId(int schoolId);

		// Token: 0x060002BB RID: 699
		DataSet GetOrgUserInfos(string where);
	}
}
