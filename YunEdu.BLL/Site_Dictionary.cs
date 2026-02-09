using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.WebControls;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000082 RID: 130
	public class Site_Dictionary
	{
		// Token: 0x060008B9 RID: 2233 RVA: 0x00021F3C File Offset: 0x00020F3C
		public bool Exists(int DictTypeId, int DictValue)
		{
			return this.dal.Exists(DictTypeId, DictValue);
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x00021F5B File Offset: 0x00020F5B
		public void Add(YunEdu.Model.Site_Dictionary model)
		{
			this.dal.Add(model);
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x00021F6B File Offset: 0x00020F6B
		public void Update(YunEdu.Model.Site_Dictionary model)
		{
			this.dal.Update(model);
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x00021F7B File Offset: 0x00020F7B
		public void Delete(int DictionaryId)
		{
			this.dal.Delete(DictionaryId);
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x00021F8C File Offset: 0x00020F8C
		public YunEdu.Model.Site_Dictionary GetModel(int DictionaryId)
		{
			return this.dal.GetModel(DictionaryId);
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x00021FAC File Offset: 0x00020FAC
		public YunEdu.Model.Site_Dictionary GetModelByCache(int DictionaryId)
		{
			string cacheKey = "Site_DictionaryModel-" + DictionaryId;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(DictionaryId);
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
			return (YunEdu.Model.Site_Dictionary)obj;
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x00022048 File Offset: 0x00021048
		public List<YunEdu.Model.Site_Dictionary> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			List<YunEdu.Model.Site_Dictionary> list2 = new List<YunEdu.Model.Site_Dictionary>();
			int count = list.Tables[0].Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Site_Dictionary site_Dictionary = new YunEdu.Model.Site_Dictionary();
					if (list.Tables[0].Rows[i]["DictionaryId"].ToString() != "")
					{
						site_Dictionary.DictionaryId = int.Parse(list.Tables[0].Rows[i]["DictionaryId"].ToString());
					}
					if (list.Tables[0].Rows[i]["DictTypeId"].ToString() != "")
					{
						site_Dictionary.DictTypeId = int.Parse(list.Tables[0].Rows[i]["DictTypeId"].ToString());
					}
					site_Dictionary.DictText = list.Tables[0].Rows[i]["DictText"].ToString();
					if (list.Tables[0].Rows[i]["DictValue"].ToString() != "")
					{
						site_Dictionary.DictValue = list.Tables[0].Rows[i]["DictValue"].ToString();
					}
					list2.Add(site_Dictionary);
				}
			}
			return list2;
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x0002223C File Offset: 0x0002123C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x0002225C File Offset: 0x0002125C
		public DataSet GetAllList()
		{
			return this.GetList("", 0, "");
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x00022280 File Offset: 0x00021280
		public DataSet GetList(int PageSize, int PageIndex, string strWhere)
		{
			return this.dal.GetList(PageSize, PageIndex, strWhere);
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x000222A0 File Offset: 0x000212A0
		public DataSet GetList(string strWhere, int topNum, string orderByCondition)
		{
			return this.dal.GetList(DataSecurity.FilterSqlKeyword(strWhere), topNum, orderByCondition);
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x000222C8 File Offset: 0x000212C8
		public int GetListCount(string strWhere)
		{
			return this.dal.GetListCount(DataSecurity.FilterSqlKeyword(strWhere));
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x000222EC File Offset: 0x000212EC
		public void BindDropdownList(string _strWhere, DropDownList desDropdownlist, string selectValue, bool ShowAll)
		{
			desDropdownlist.Items.Clear();
			foreach (object obj in this.dal.GetList(_strWhere, 0, "DictValue asc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				ListItem listItem = new ListItem(dataRow["DictText"].ToString(), dataRow["DictValue"].ToString());
				desDropdownlist.Items.Add(listItem);
			}
			if (ShowAll)
			{
				ListItem listItem = new ListItem();
				listItem.Text = "==请选择==";
				listItem.Value = "0";
				desDropdownlist.Items.Insert(0, listItem);
			}
			if (!selectValue.Equals(""))
			{
				desDropdownlist.SelectedValue = selectValue;
			}
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x000223FC File Offset: 0x000213FC
		public void BindDropdownList(string strWhere, string tableName, DropDownList desDropdownlist, string selectValue, bool ShowAll)
		{
			desDropdownlist.DataSource = this.dal.GetList(tableName, strWhere);
			desDropdownlist.DataTextField = "DictText";
			desDropdownlist.DataValueField = "DictValue";
			desDropdownlist.DataBind();
			if (ShowAll)
			{
				ListItem listItem = new ListItem();
				listItem.Text = "==请选择==";
				listItem.Value = "0";
				desDropdownlist.Items.Insert(0, listItem);
			}
			if (!selectValue.Equals(""))
			{
				desDropdownlist.SelectedValue = selectValue;
			}
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x00022490 File Offset: 0x00021490
		public DataSet GetList(string tableName, string strWhere)
		{
			return this.dal.GetList(DataSecurity.FilterSqlKeyword(tableName), DataSecurity.FilterSqlKeyword(strWhere));
		}

		// Token: 0x04000081 RID: 129
		private readonly YunEdu.DAL.Site_Dictionary dal = new YunEdu.DAL.Site_Dictionary();
	}
}
