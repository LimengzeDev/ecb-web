using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000037 RID: 55
	public interface IJC_TeacherLeaves
	{
		// Token: 0x060002C7 RID: 711
		bool Exists(Guid Id);

		// Token: 0x060002C8 RID: 712
		bool Add(JC_TeacherLeaves model);

		// Token: 0x060002C9 RID: 713
		bool Update(JC_TeacherLeaves model);

		// Token: 0x060002CA RID: 714
		bool Delete(Guid Id);

		// Token: 0x060002CB RID: 715
		bool DeleteList(string Idlist);

		// Token: 0x060002CC RID: 716
		JC_TeacherLeaves GetModel(Guid Id);

		// Token: 0x060002CD RID: 717
		JC_TeacherLeaves DataRowToModel(DataRow row);

		// Token: 0x060002CE RID: 718
		DataSet GetList(string strWhere);

		// Token: 0x060002CF RID: 719
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060002D0 RID: 720
		int GetRecordCount(string strWhere);

		// Token: 0x060002D1 RID: 721
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
