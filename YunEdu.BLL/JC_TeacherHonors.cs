using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000043 RID: 67
	public class JC_TeacherHonors
	{
		// Token: 0x06000458 RID: 1112 RVA: 0x00010308 File Offset: 0x0000F308
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00010328 File Offset: 0x0000F328
		public bool Add(JC_TeacherHonors model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00010348 File Offset: 0x0000F348
		public bool Update(JC_TeacherHonors model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00010368 File Offset: 0x0000F368
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00010388 File Offset: 0x0000F388
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x000103B0 File Offset: 0x0000F3B0
		public JC_TeacherHonors GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x000103D0 File Offset: 0x0000F3D0
		public JC_TeacherHonors GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_TeacherHonorsModel-" + ID;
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
			return (JC_TeacherHonors)obj;
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x0001046C File Offset: 0x0000F46C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x0001048C File Offset: 0x0000F48C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x000104AC File Offset: 0x0000F4AC
		public List<JC_TeacherHonors> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x000104E0 File Offset: 0x0000F4E0
		public List<JC_TeacherHonors> DataTableToList(DataTable dt)
		{
			List<JC_TeacherHonors> list = new List<JC_TeacherHonors>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_TeacherHonors jc_TeacherHonors = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_TeacherHonors != null)
					{
						list.Add(jc_TeacherHonors);
					}
				}
			}
			return list;
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x00010558 File Offset: 0x0000F558
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00010578 File Offset: 0x0000F578
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00010598 File Offset: 0x0000F598
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000042 RID: 66
		private readonly IJC_TeacherHonors dal = DataAccess.CreateJC_TeacherHonors();
	}
}
