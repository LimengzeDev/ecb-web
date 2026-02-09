using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000030 RID: 48
	public class JC_SchoolHonors
	{
		// Token: 0x06000314 RID: 788 RVA: 0x0000CA50 File Offset: 0x0000BA50
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0000CA70 File Offset: 0x0000BA70
		public bool Add(JC_SchoolHonors model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0000CA90 File Offset: 0x0000BA90
		public bool Update(JC_SchoolHonors model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0000CAB0 File Offset: 0x0000BAB0
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0000CAD0 File Offset: 0x0000BAD0
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0000CAF8 File Offset: 0x0000BAF8
		public JC_SchoolHonors GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0000CB18 File Offset: 0x0000BB18
		public JC_SchoolHonors GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_SchoolHonorsModel-" + ID;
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
			return (JC_SchoolHonors)obj;
		}

		// Token: 0x0600031B RID: 795 RVA: 0x0000CBB4 File Offset: 0x0000BBB4
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0000CBD4 File Offset: 0x0000BBD4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0000CBF4 File Offset: 0x0000BBF4
		public List<JC_SchoolHonors> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0000CC28 File Offset: 0x0000BC28
		public List<JC_SchoolHonors> DataTableToList(DataTable dt)
		{
			List<JC_SchoolHonors> list = new List<JC_SchoolHonors>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_SchoolHonors jc_SchoolHonors = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_SchoolHonors != null)
					{
						list.Add(jc_SchoolHonors);
					}
				}
			}
			return list;
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0000CCA0 File Offset: 0x0000BCA0
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0000CCC0 File Offset: 0x0000BCC0
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000321 RID: 801 RVA: 0x0000CCE0 File Offset: 0x0000BCE0
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0000CD04 File Offset: 0x0000BD04
		public DataSet GetList(string strWhere, string filedName)
		{
			return this.dal.GetList(strWhere, filedName);
		}

		// Token: 0x0400002F RID: 47
		private readonly IJC_SchoolHonors dal = DataAccess.CreateJC_SchoolHonors();
	}
}
