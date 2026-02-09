using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000024 RID: 36
	public interface IJC_SchoolHonors
	{
		// Token: 0x060001CC RID: 460
		bool Exists(Guid ID);

		// Token: 0x060001CD RID: 461
		bool Add(JC_SchoolHonors model);

		// Token: 0x060001CE RID: 462
		bool Update(JC_SchoolHonors model);

		// Token: 0x060001CF RID: 463
		bool Delete(Guid ID);

		// Token: 0x060001D0 RID: 464
		bool DeleteList(string IDlist);

		// Token: 0x060001D1 RID: 465
		JC_SchoolHonors GetModel(Guid ID);

		// Token: 0x060001D2 RID: 466
		JC_SchoolHonors DataRowToModel(DataRow row);

		// Token: 0x060001D3 RID: 467
		DataSet GetList(string strWhere);

		// Token: 0x060001D4 RID: 468
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060001D5 RID: 469
		int GetRecordCount(string strWhere);

		// Token: 0x060001D6 RID: 470
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060001D7 RID: 471
		DataSet GetList(string strWhere, string filedName);
	}
}
