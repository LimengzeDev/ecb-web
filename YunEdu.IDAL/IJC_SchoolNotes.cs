using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000027 RID: 39
	public interface IJC_SchoolNotes
	{
		// Token: 0x060001EF RID: 495
		bool Exists(Guid ID);

		// Token: 0x060001F0 RID: 496
		bool Add(JC_SchoolNotes model);

		// Token: 0x060001F1 RID: 497
		bool Update(JC_SchoolNotes model);

		// Token: 0x060001F2 RID: 498
		bool Delete(Guid ID);

		// Token: 0x060001F3 RID: 499
		bool DeleteList(string IDlist);

		// Token: 0x060001F4 RID: 500
		JC_SchoolNotes GetModel(Guid ID);

		// Token: 0x060001F5 RID: 501
		JC_SchoolNotes DataRowToModel(DataRow row);

		// Token: 0x060001F6 RID: 502
		DataSet GetList(string strWhere);

		// Token: 0x060001F7 RID: 503
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060001F8 RID: 504
		int GetRecordCount(string strWhere);

		// Token: 0x060001F9 RID: 505
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
