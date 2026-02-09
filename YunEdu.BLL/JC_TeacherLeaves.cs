using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000044 RID: 68
	public class JC_TeacherLeaves
	{
		// Token: 0x06000467 RID: 1127 RVA: 0x000105D0 File Offset: 0x0000F5D0
		public bool Exists(Guid Id)
		{
			return this.dal.Exists(Id);
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x000105F0 File Offset: 0x0000F5F0
		public bool Add(JC_TeacherLeaves model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00010610 File Offset: 0x0000F610
		public bool Update(JC_TeacherLeaves model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00010630 File Offset: 0x0000F630
		public bool Delete(Guid Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00010650 File Offset: 0x0000F650
		public bool DeleteList(string Idlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(Idlist, 0L, ','));
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00010678 File Offset: 0x0000F678
		public JC_TeacherLeaves GetModel(Guid Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00010698 File Offset: 0x0000F698
		public JC_TeacherLeaves GetModelByCache(Guid Id)
		{
			string cacheKey = "JC_TeacherLeavesModel-" + Id;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(Id);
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
			return (JC_TeacherLeaves)obj;
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00010734 File Offset: 0x0000F734
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00010754 File Offset: 0x0000F754
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00010774 File Offset: 0x0000F774
		public List<JC_TeacherLeaves> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x000107A8 File Offset: 0x0000F7A8
		public List<JC_TeacherLeaves> DataTableToList(DataTable dt)
		{
			List<JC_TeacherLeaves> list = new List<JC_TeacherLeaves>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_TeacherLeaves jc_TeacherLeaves = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_TeacherLeaves != null)
					{
						list.Add(jc_TeacherLeaves);
					}
				}
			}
			return list;
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00010820 File Offset: 0x0000F820
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00010840 File Offset: 0x0000F840
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00010860 File Offset: 0x0000F860
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000043 RID: 67
		private readonly IJC_TeacherLeaves dal = DataAccess.CreateJC_TeacherLeaves();
	}
}
