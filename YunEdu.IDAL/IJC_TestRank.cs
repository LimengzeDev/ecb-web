using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200003B RID: 59
	public interface IJC_TestRank
	{
		// Token: 0x060002FB RID: 763
		bool Exists(Guid ID);

		// Token: 0x060002FC RID: 764
		bool Add(JC_TestRank model);

		// Token: 0x060002FD RID: 765
		bool Update(JC_TestRank model);

		// Token: 0x060002FE RID: 766
		bool Delete(Guid ID);

		// Token: 0x060002FF RID: 767
		bool DeleteList(string IDlist);

		// Token: 0x06000300 RID: 768
		JC_TestRank GetModel(Guid ID);

		// Token: 0x06000301 RID: 769
		JC_TestRank DataRowToModel(DataRow row);

		// Token: 0x06000302 RID: 770
		DataSet GetList(string strWhere);

		// Token: 0x06000303 RID: 771
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000304 RID: 772
		int GetRecordCount(string strWhere);

		// Token: 0x06000305 RID: 773
		bool DeleteByTestId(Guid testId);

		// Token: 0x06000306 RID: 774
		bool SetRank(Guid testId);

		// Token: 0x06000307 RID: 775
		DataTable GetRank(int top, string gradeId, string classId, string testList, out Dictionary<string, string> value);
	}
}
