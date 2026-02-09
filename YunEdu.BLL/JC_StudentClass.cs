using System;
using System.Data;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000038 RID: 56
	public class JC_StudentClass
	{
		// Token: 0x06000391 RID: 913 RVA: 0x0000E134 File Offset: 0x0000D134
		public bool Add(JC_StudentClass model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0000E154 File Offset: 0x0000D154
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0000E174 File Offset: 0x0000D174
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0000E194 File Offset: 0x0000D194
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0000E1B4 File Offset: 0x0000D1B4
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x04000037 RID: 55
		private readonly IJC_StudentClass dal = DataAccess.CreateJC_StudentClass();
	}
}
