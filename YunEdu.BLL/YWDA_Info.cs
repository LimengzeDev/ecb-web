using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x020000A3 RID: 163
	public class YWDA_Info
	{
		// Token: 0x06000AC0 RID: 2752 RVA: 0x00034160 File Offset: 0x00033160
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x00034180 File Offset: 0x00033180
		public bool Add(YWDA_Info model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x000341A0 File Offset: 0x000331A0
		public bool Update(YWDA_Info model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x000341C0 File Offset: 0x000331C0
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x000341E0 File Offset: 0x000331E0
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(IDlist);
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x00034200 File Offset: 0x00033200
		public YWDA_Info GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x00034220 File Offset: 0x00033220
		public YWDA_Info GetModelByCache(Guid ID)
		{
			string cacheKey = "YWDA_InfoModel-" + ID;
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
			return (YWDA_Info)obj;
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x000342BC File Offset: 0x000332BC
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x000342DC File Offset: 0x000332DC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x000342FC File Offset: 0x000332FC
		public List<YWDA_Info> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x00034330 File Offset: 0x00033330
		public List<YWDA_Info> DataTableToList(DataTable dt)
		{
			List<YWDA_Info> list = new List<YWDA_Info>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YWDA_Info ywda_Info = this.dal.DataRowToModel(dt.Rows[i]);
					if (ywda_Info != null)
					{
						list.Add(ywda_Info);
					}
				}
			}
			return list;
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x000343A8 File Offset: 0x000333A8
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x000343C8 File Offset: 0x000333C8
		public int GetRecordCount(string ShowField, string strWhere)
		{
			return this.dal.GetRecordCount(ShowField, strWhere);
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x000343E8 File Offset: 0x000333E8
		public DataSet GetListByPage(string tblName, int PageSize, int PageIndex, string ShowField, string strWhere, string OrderField)
		{
			return this.dal.GetListByPage(tblName, PageSize, PageIndex, ShowField, strWhere, OrderField);
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x00034410 File Offset: 0x00033410
		public bool Delete(Guid UserId, Guid TermId, int Project)
		{
			return this.dal.Delete(UserId, TermId, Project);
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x00034430 File Offset: 0x00033430
		public bool Delete(Guid UserId, Guid TermId, int Project, DateTime dt)
		{
			return this.dal.Delete(UserId, TermId, Project, dt);
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x00034454 File Offset: 0x00033454
		public DataSet GetListByGroup(Guid Group)
		{
			return this.dal.GetListByGroup(Group);
		}

		// Token: 0x040000A2 RID: 162
		private readonly IYWDA_Info dal = DataAccess.CreateYWDA_Info();
	}
}
