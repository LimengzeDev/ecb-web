using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000028 RID: 40
	public class JC_HomeworkUser
	{
		// Token: 0x06000288 RID: 648 RVA: 0x0000ABE4 File Offset: 0x00009BE4
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000AC04 File Offset: 0x00009C04
		public bool Add(JC_HomeworkUser model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000AC24 File Offset: 0x00009C24
		public bool Update(JC_HomeworkUser model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000AC44 File Offset: 0x00009C44
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000AC64 File Offset: 0x00009C64
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000AC8C File Offset: 0x00009C8C
		public JC_HomeworkUser GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000ACAC File Offset: 0x00009CAC
		public JC_HomeworkUser GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_HomeworkUserModel-" + ID;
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
			return (JC_HomeworkUser)obj;
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000AD48 File Offset: 0x00009D48
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000AD68 File Offset: 0x00009D68
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000AD88 File Offset: 0x00009D88
		public List<JC_HomeworkUser> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0000ADBC File Offset: 0x00009DBC
		public List<JC_HomeworkUser> DataTableToList(DataTable dt)
		{
			List<JC_HomeworkUser> list = new List<JC_HomeworkUser>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_HomeworkUser jc_HomeworkUser = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_HomeworkUser != null)
					{
						list.Add(jc_HomeworkUser);
					}
				}
			}
			return list;
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000AE34 File Offset: 0x00009E34
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000AE54 File Offset: 0x00009E54
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000AE74 File Offset: 0x00009E74
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000027 RID: 39
		private readonly IJC_HomeworkUser dal = DataAccess.CreateJC_HomeworkUser();
	}
}
