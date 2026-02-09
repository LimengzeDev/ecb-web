using System;
using System.Data;
using System.Web.UI.WebControls;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200006F RID: 111
	public class Train_InfoColumns
	{
		// Token: 0x06000750 RID: 1872 RVA: 0x0001A3BC File Offset: 0x000193BC
		public int GetMaxId()
		{
			return this.dal.GetMaxId();
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x0001A3DC File Offset: 0x000193DC
		public bool Exists(int ColumnID)
		{
			return this.dal.Exists(ColumnID);
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x0001A3FC File Offset: 0x000193FC
		public int Add(YunEdu.Model.Train_InfoColumns model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x0001A41A File Offset: 0x0001941A
		public void Update(YunEdu.Model.Train_InfoColumns model)
		{
			this.dal.Update(model);
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x0001A42C File Offset: 0x0001942C
		public int Delete(int ColumnID)
		{
			return this.dal.Delete(ColumnID);
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x0001A44C File Offset: 0x0001944C
		public YunEdu.Model.Train_InfoColumns GetModel(int ColumnID)
		{
			return this.dal.GetModel(ColumnID);
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x0001A46C File Offset: 0x0001946C
		public YunEdu.Model.Train_InfoColumns GetModelByColumnName(Guid ApplicationId, string ColumnName)
		{
			return this.dal.GetModelByColumnName(ApplicationId, ColumnName);
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x0001A48C File Offset: 0x0001948C
		public YunEdu.Model.Train_InfoColumns GetModelByCache(int ColumnID)
		{
			string cacheKey = "Train_InfoColumnsModel-" + ColumnID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(ColumnID);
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
			return (YunEdu.Model.Train_InfoColumns)obj;
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x0001A528 File Offset: 0x00019528
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(DataSecurity.FilterSqlKeyword(strWhere));
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x0001A54C File Offset: 0x0001954C
		public DataSet GetList(string strWhere, int TopNum, string OrderByCondition)
		{
			return this.dal.GetList(DataSecurity.FilterSqlKeyword(strWhere), TopNum, OrderByCondition);
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x0001A574 File Offset: 0x00019574
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x0001A594 File Offset: 0x00019594
		public int MoveUpOrDown(int ColumnID, bool UpOrDown)
		{
			return this.dal.MoveUpOrDown(ColumnID, UpOrDown);
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x0001A5B4 File Offset: 0x000195B4
		public int DeleteAll(int ColumnID)
		{
			return this.dal.DeleteAll(ColumnID);
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x0001A5D4 File Offset: 0x000195D4
		public int GetListCount(string strWhere)
		{
			return this.dal.GetListCount(DataSecurity.FilterSqlKeyword(strWhere));
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x0001A5F8 File Offset: 0x000195F8
		public DataSet GetList(string tblName, string pkFieldName, int PageSize, int PageIndex, string strWhere, bool orderType, string orderConditon)
		{
			return this.dal.GetList(tblName, pkFieldName, PageSize, PageIndex, DataSecurity.FilterSqlKeyword(strWhere), orderType, orderConditon);
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x0001A628 File Offset: 0x00019628
		public void BindColumnList(string strWhere, DropDownList ddlColumnId, string SelectedValue)
		{
			ddlColumnId.Items.Clear();
			foreach (object obj in this.dal.GetList(strWhere, 10000, "columnOrder asc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string text = dataRow["ColumnName"].ToString();
				string str = "";
				for (int i = 2; i <= Convert.ToInt32(dataRow["ColumnDepth"]); i++)
				{
					str += "---";
				}
				text = str + text;
				ListItem item = new ListItem(text, dataRow["ColumnId"].ToString());
				ddlColumnId.Items.Add(item);
			}
			ListItem item2 = new ListItem("不选择栏目", "0");
			ddlColumnId.Items.Insert(0, item2);
			if (!SelectedValue.Equals(""))
			{
				ListItem listItem = ddlColumnId.Items.FindByValue(SelectedValue);
				if (listItem != null)
				{
					listItem.Selected = true;
				}
			}
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x0001A790 File Offset: 0x00019790
		public void ReCountColumn(string strWhere, string strOrderCondition)
		{
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x0001A794 File Offset: 0x00019794
		public void BindDropdownList(DropDownList desDropdownlist, string selectValue, bool ShowAll, string strWhere)
		{
			desDropdownlist.Items.Clear();
			foreach (object obj in this.dal.GetList(strWhere, 0, "columnOrder asc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string text = dataRow["ColumnName"].ToString();
				string str = "";
				for (int i = 2; i <= Convert.ToInt32(dataRow["ColumnDepth"]); i++)
				{
					str += "---";
				}
				text = str + text;
				ListItem listItem = new ListItem(text, dataRow["ColumnId"].ToString());
				desDropdownlist.Items.Add(listItem);
			}
			if (ShowAll)
			{
				ListItem listItem = new ListItem();
				listItem.Text = "--选择类别--";
				listItem.Value = "0";
				desDropdownlist.Items.Insert(0, listItem);
			}
			if (!selectValue.Equals(""))
			{
				desDropdownlist.SelectedValue = selectValue;
			}
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x0001A8FC File Offset: 0x000198FC
		public string GetColumnIdSqlWhere(int columnId)
		{
			YunEdu.Model.Train_InfoColumns train_InfoColumns = new YunEdu.Model.Train_InfoColumns();
			train_InfoColumns = this.GetModel(columnId);
			string result;
			if (train_InfoColumns != null)
			{
				if (train_InfoColumns.ChildNum != 0)
				{
					string text = train_InfoColumns.ColumnPath + "|%";
					result = string.Concat(new string[]
					{
						" and (columnid=",
						columnId.ToString(),
						" or columnPath like '",
						text,
						"')"
					});
				}
				else
				{
					result = " and columnid=" + columnId.ToString();
				}
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x0001A9B0 File Offset: 0x000199B0
		public bool GetColumnIdHaveChild(int columnId)
		{
			YunEdu.Model.Train_InfoColumns train_InfoColumns = new YunEdu.Model.Train_InfoColumns();
			train_InfoColumns = this.GetModel(columnId);
			return train_InfoColumns != null && train_InfoColumns.ChildNum != 0;
		}

		// Token: 0x0400006E RID: 110
		private readonly YunEdu.DAL.Train_InfoColumns dal = new YunEdu.DAL.Train_InfoColumns();
	}
}
