using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.WebControls;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000083 RID: 131
	public class Site_DictType
	{
		// Token: 0x060008C9 RID: 2249 RVA: 0x000224D0 File Offset: 0x000214D0
		public int GetMaxId()
		{
			return this.dal.GetMaxId();
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x000224F0 File Offset: 0x000214F0
		public bool Exists(int DictTypeId)
		{
			return this.dal.Exists(DictTypeId);
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x0002250E File Offset: 0x0002150E
		public void Add(YunEdu.Model.Site_DictType model)
		{
			this.dal.Add(model);
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x0002251E File Offset: 0x0002151E
		public void Update(YunEdu.Model.Site_DictType model)
		{
			this.dal.Update(model);
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x0002252E File Offset: 0x0002152E
		public void Delete(int DictTypeId)
		{
			this.dal.Delete(DictTypeId);
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x00022540 File Offset: 0x00021540
		public YunEdu.Model.Site_DictType GetModel(int DictTypeId)
		{
			return this.dal.GetModel(DictTypeId);
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x00022560 File Offset: 0x00021560
		public YunEdu.Model.Site_DictType GetModelByCache(int DictTypeId)
		{
			string cacheKey = "Site_DictTypeModel-" + DictTypeId;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(DictTypeId);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (YunEdu.Model.Site_DictType)obj;
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x000225FC File Offset: 0x000215FC
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x0002261C File Offset: 0x0002161C
		public List<YunEdu.Model.Site_DictType> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			List<YunEdu.Model.Site_DictType> list2 = new List<YunEdu.Model.Site_DictType>();
			int count = list.Tables[0].Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Site_DictType site_DictType = new YunEdu.Model.Site_DictType();
					if (list.Tables[0].Rows[i]["DictTypeId"].ToString() != "")
					{
						site_DictType.DictTypeId = int.Parse(list.Tables[0].Rows[i]["DictTypeId"].ToString());
					}
					site_DictType.DictTypeTitle = list.Tables[0].Rows[i]["DictTypeTitle"].ToString();
					site_DictType.DictTypeNo = list.Tables[0].Rows[i]["DictTypeNo"].ToString();
					list2.Add(site_DictType);
				}
			}
			return list2;
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x00022764 File Offset: 0x00021764
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x00022784 File Offset: 0x00021784
		public DataSet GetList(string strWhere, int topNum, string orderByCondition)
		{
			return this.dal.GetList(DataSecurity.FilterSqlKeyword(strWhere), topNum, orderByCondition);
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x000227AC File Offset: 0x000217AC
		public int GetListCount(string strWhere)
		{
			return this.dal.GetListCount(DataSecurity.FilterSqlKeyword(strWhere));
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x000227D0 File Offset: 0x000217D0
		public DataSet GetList(int PageSize, int PageIndex, string strWhere)
		{
			return this.dal.GetList(PageSize, PageIndex, strWhere);
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x000227F0 File Offset: 0x000217F0
		public void BindDropdownList(DropDownList desDropdownlist, string selectValue, bool ShowAll)
		{
			desDropdownlist.DataSource = this.dal.GetList("");
			desDropdownlist.DataTextField = "DictTypeTitle";
			desDropdownlist.DataValueField = "DictTypeId";
			desDropdownlist.DataBind();
			if (!selectValue.Equals(""))
			{
				desDropdownlist.SelectedValue = selectValue;
			}
			if (ShowAll)
			{
				ListItem listItem = new ListItem();
				listItem.Text = "全部分类";
				listItem.Value = "0";
				desDropdownlist.Items.Insert(0, listItem);
			}
		}

		// Token: 0x04000082 RID: 130
		private readonly YunEdu.DAL.Site_DictType dal = new YunEdu.DAL.Site_DictType();
	}
}
