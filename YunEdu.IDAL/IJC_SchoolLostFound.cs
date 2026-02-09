using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000026 RID: 38
	public interface IJC_SchoolLostFound
	{
		// Token: 0x060001E4 RID: 484
		bool Exists(Guid ID);

		// Token: 0x060001E5 RID: 485
		bool Add(JC_SchoolLostFound model);

		// Token: 0x060001E6 RID: 486
		bool Update(JC_SchoolLostFound model);

		// Token: 0x060001E7 RID: 487
		bool Delete(Guid ID);

		// Token: 0x060001E8 RID: 488
		bool DeleteList(string IDlist);

		// Token: 0x060001E9 RID: 489
		JC_SchoolLostFound GetModel(Guid ID);

		// Token: 0x060001EA RID: 490
		JC_SchoolLostFound DataRowToModel(DataRow row);

		// Token: 0x060001EB RID: 491
		DataSet GetList(string strWhere);

		// Token: 0x060001EC RID: 492
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060001ED RID: 493
		int GetRecordCount(string strWhere);

		// Token: 0x060001EE RID: 494
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
