using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000046 RID: 70
	public interface IKQ_Records
	{
		// Token: 0x060003A6 RID: 934
		bool Exists(Guid KQ_ID);

		// Token: 0x060003A7 RID: 935
		bool Add(KQ_Records model);

		// Token: 0x060003A8 RID: 936
		bool Update(KQ_Records model);

		// Token: 0x060003A9 RID: 937
		bool Delete(Guid KQ_ID);

		// Token: 0x060003AA RID: 938
		bool DeleteList(string KQ_IDlist);

		// Token: 0x060003AB RID: 939
		KQ_Records GetModel(Guid KQ_ID);

		// Token: 0x060003AC RID: 940
		KQ_Records DataRowToModel(DataRow row);

		// Token: 0x060003AD RID: 941
		DataSet GetList(string strWhere);

		// Token: 0x060003AE RID: 942
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060003AF RID: 943
		int GetRecordCount(string strWhere);

		// Token: 0x060003B0 RID: 944
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
