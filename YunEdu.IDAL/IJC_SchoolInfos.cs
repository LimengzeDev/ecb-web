using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000025 RID: 37
	public interface IJC_SchoolInfos
	{
		// Token: 0x060001D8 RID: 472
		int GetMaxId();

		// Token: 0x060001D9 RID: 473
		bool Exists(int ColumnID);

		// Token: 0x060001DA RID: 474
		bool Add(JC_SchoolInfos model);

		// Token: 0x060001DB RID: 475
		bool Update(JC_SchoolInfos model);

		// Token: 0x060001DC RID: 476
		bool Delete(int ColumnID);

		// Token: 0x060001DD RID: 477
		bool DeleteList(string ColumnIDlist);

		// Token: 0x060001DE RID: 478
		JC_SchoolInfos GetModel(int ColumnID);

		// Token: 0x060001DF RID: 479
		JC_SchoolInfos DataRowToModel(DataRow row);

		// Token: 0x060001E0 RID: 480
		DataSet GetList(string strWhere);

		// Token: 0x060001E1 RID: 481
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060001E2 RID: 482
		int GetRecordCount(string strWhere);

		// Token: 0x060001E3 RID: 483
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
