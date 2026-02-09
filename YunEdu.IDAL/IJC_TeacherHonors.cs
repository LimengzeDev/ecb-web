using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000036 RID: 54
	public interface IJC_TeacherHonors
	{
		// Token: 0x060002BC RID: 700
		bool Exists(Guid ID);

		// Token: 0x060002BD RID: 701
		bool Add(JC_TeacherHonors model);

		// Token: 0x060002BE RID: 702
		bool Update(JC_TeacherHonors model);

		// Token: 0x060002BF RID: 703
		bool Delete(Guid ID);

		// Token: 0x060002C0 RID: 704
		bool DeleteList(string IDlist);

		// Token: 0x060002C1 RID: 705
		JC_TeacherHonors GetModel(Guid ID);

		// Token: 0x060002C2 RID: 706
		JC_TeacherHonors DataRowToModel(DataRow row);

		// Token: 0x060002C3 RID: 707
		DataSet GetList(string strWhere);

		// Token: 0x060002C4 RID: 708
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060002C5 RID: 709
		int GetRecordCount(string strWhere);

		// Token: 0x060002C6 RID: 710
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
