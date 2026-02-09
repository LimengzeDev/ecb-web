using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000039 RID: 57
	public class JC_StudentComment
	{
		// Token: 0x06000397 RID: 919 RVA: 0x0000E1E8 File Offset: 0x0000D1E8
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0000E208 File Offset: 0x0000D208
		public bool Add(JC_StudentComment model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0000E228 File Offset: 0x0000D228
		public bool Update(JC_StudentComment model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600039A RID: 922 RVA: 0x0000E248 File Offset: 0x0000D248
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0000E268 File Offset: 0x0000D268
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0000E290 File Offset: 0x0000D290
		public JC_StudentComment GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0000E2B0 File Offset: 0x0000D2B0
		public JC_StudentComment GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_StudentCommentModel-" + ID;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(ID);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						YunEdu.Common.DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (JC_StudentComment)obj;
		}

		// Token: 0x0600039E RID: 926 RVA: 0x0000E34C File Offset: 0x0000D34C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0000E36C File Offset: 0x0000D36C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0000E38C File Offset: 0x0000D38C
		public List<JC_StudentComment> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0000E3C0 File Offset: 0x0000D3C0
		public List<JC_StudentComment> DataTableToList(DataTable dt)
		{
			List<JC_StudentComment> list = new List<JC_StudentComment>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_StudentComment jc_StudentComment = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_StudentComment != null)
					{
						list.Add(jc_StudentComment);
					}
				}
			}
			return list;
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x0000E438 File Offset: 0x0000D438
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0000E458 File Offset: 0x0000D458
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0000E478 File Offset: 0x0000D478
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0000E49C File Offset: 0x0000D49C
		public bool DeleteByStudentId(Guid studentId)
		{
			return this.dal.DeleteByStudentId(studentId);
		}

		// Token: 0x04000038 RID: 56
		private readonly IJC_StudentComment dal = DataAccess.CreateJC_StudentComment();
	}
}
