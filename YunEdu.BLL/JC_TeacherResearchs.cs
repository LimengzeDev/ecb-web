using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000045 RID: 69
	public class JC_TeacherResearchs
	{
		// Token: 0x06000476 RID: 1142 RVA: 0x00010898 File Offset: 0x0000F898
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x000108B8 File Offset: 0x0000F8B8
		public bool Add(JC_TeacherResearchs model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x000108D8 File Offset: 0x0000F8D8
		public bool Update(JC_TeacherResearchs model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x000108F8 File Offset: 0x0000F8F8
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00010918 File Offset: 0x0000F918
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00010940 File Offset: 0x0000F940
		public JC_TeacherResearchs GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00010960 File Offset: 0x0000F960
		public JC_TeacherResearchs GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_TeacherResearchsModel-" + ID;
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
			return (JC_TeacherResearchs)obj;
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x000109FC File Offset: 0x0000F9FC
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00010A1C File Offset: 0x0000FA1C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00010A3C File Offset: 0x0000FA3C
		public List<JC_TeacherResearchs> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00010A70 File Offset: 0x0000FA70
		public List<JC_TeacherResearchs> DataTableToList(DataTable dt)
		{
			List<JC_TeacherResearchs> list = new List<JC_TeacherResearchs>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_TeacherResearchs jc_TeacherResearchs = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_TeacherResearchs != null)
					{
						list.Add(jc_TeacherResearchs);
					}
				}
			}
			return list;
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00010AE8 File Offset: 0x0000FAE8
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00010B08 File Offset: 0x0000FB08
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00010B28 File Offset: 0x0000FB28
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000044 RID: 68
		private readonly IJC_TeacherResearchs dal = DataAccess.CreateJC_TeacherResearchs();
	}
}
