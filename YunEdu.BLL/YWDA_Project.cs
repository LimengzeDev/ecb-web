using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x020000A4 RID: 164
	public class YWDA_Project
	{
		// Token: 0x06000AD2 RID: 2770 RVA: 0x00034488 File Offset: 0x00033488
		public int GetMaxId()
		{
			return this.dal.GetMaxId();
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x000344A8 File Offset: 0x000334A8
		public bool Exists(int ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x000344C8 File Offset: 0x000334C8
		public int Add(YWDA_Project model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x000344E8 File Offset: 0x000334E8
		public bool Update(YWDA_Project model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x00034508 File Offset: 0x00033508
		public bool Delete(int ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x00034528 File Offset: 0x00033528
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x00034550 File Offset: 0x00033550
		public YWDA_Project GetModel(int ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x00034570 File Offset: 0x00033570
		public YWDA_Project GetModelByCache(int ID)
		{
			string cacheKey = "YWDA_ProjectModel-" + ID;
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
			return (YWDA_Project)obj;
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x0003460C File Offset: 0x0003360C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0003462C File Offset: 0x0003362C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x0003464C File Offset: 0x0003364C
		public List<YWDA_Project> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x00034680 File Offset: 0x00033680
		public List<YWDA_Project> DataTableToList(DataTable dt)
		{
			List<YWDA_Project> list = new List<YWDA_Project>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YWDA_Project ywda_Project = this.dal.DataRowToModel(dt.Rows[i]);
					if (ywda_Project != null)
					{
						list.Add(ywda_Project);
					}
				}
			}
			return list;
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x000346F8 File Offset: 0x000336F8
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x00034718 File Offset: 0x00033718
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x00034738 File Offset: 0x00033738
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x040000A3 RID: 163
		private readonly IYWDA_Project dal = DataAccess.CreateYWDA_Project();
	}
}
