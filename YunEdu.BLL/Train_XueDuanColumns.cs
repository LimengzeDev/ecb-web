using System;
using System.Data;
using System.Web.UI.WebControls;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000072 RID: 114
	public class Train_XueDuanColumns
	{
		// Token: 0x06000785 RID: 1925 RVA: 0x0001B768 File Offset: 0x0001A768
		public int GetMaxId()
		{
			return this.dal.GetMaxId();
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x0001B788 File Offset: 0x0001A788
		public bool Exists(int ColumnID)
		{
			return this.dal.Exists(ColumnID);
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x0001B7A8 File Offset: 0x0001A7A8
		public int Add(YunEdu.Model.Train_XueDuanColumns model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x0001B7C6 File Offset: 0x0001A7C6
		public void Update(YunEdu.Model.Train_XueDuanColumns model)
		{
			this.dal.Update(model);
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x0001B7D8 File Offset: 0x0001A7D8
		public int Delete(int ColumnID)
		{
			return this.dal.Delete(ColumnID);
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x0001B7F8 File Offset: 0x0001A7F8
		public YunEdu.Model.Train_XueDuanColumns GetModel(int ColumnID)
		{
			return this.dal.GetModel(ColumnID);
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x0001B818 File Offset: 0x0001A818
		public YunEdu.Model.Train_XueDuanColumns GetModelByColumnName(Guid ApplicationId, string ColumnName)
		{
			return this.dal.GetModelByColumnName(ApplicationId, ColumnName);
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x0001B838 File Offset: 0x0001A838
		public YunEdu.Model.Train_XueDuanColumns GetModelByCache(int ColumnID)
		{
			string cacheKey = "Train_XueDuanColumnsModel-" + ColumnID;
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
			return (YunEdu.Model.Train_XueDuanColumns)obj;
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x0001B8D4 File Offset: 0x0001A8D4
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(DataSecurity.FilterSqlKeyword(strWhere));
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x0001B8F8 File Offset: 0x0001A8F8
		public DataSet GetList(string strWhere, int TopNum, string OrderByCondition)
		{
			return this.dal.GetList(DataSecurity.FilterSqlKeyword(strWhere), TopNum, OrderByCondition);
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x0001B920 File Offset: 0x0001A920
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x0001B940 File Offset: 0x0001A940
		public int MoveUpOrDown(int ColumnID, bool UpOrDown)
		{
			return this.dal.MoveUpOrDown(ColumnID, UpOrDown);
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x0001B960 File Offset: 0x0001A960
		public int DeleteAll(int ColumnID)
		{
			return this.dal.DeleteAll(ColumnID);
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x0001B980 File Offset: 0x0001A980
		public int GetListCount(string strWhere)
		{
			return this.dal.GetListCount(DataSecurity.FilterSqlKeyword(strWhere));
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x0001B9A4 File Offset: 0x0001A9A4
		public DataSet GetList(string tblName, string pkFieldName, int PageSize, int PageIndex, string strWhere, bool orderType, string orderConditon)
		{
			return this.dal.GetList(tblName, pkFieldName, PageSize, PageIndex, DataSecurity.FilterSqlKeyword(strWhere), orderType, orderConditon);
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x0001B9D4 File Offset: 0x0001A9D4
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

		// Token: 0x06000795 RID: 1941 RVA: 0x0001BB3C File Offset: 0x0001AB3C
		public void BindColumnListText(string strWhere, DropDownList ddlColumnId, string SelectedValue)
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
			ListItem item2 = new ListItem("取消学段学科设置", "0");
			ddlColumnId.Items.Insert(0, item2);
			ListItem item3 = new ListItem("选择学段学科", "0");
			ddlColumnId.Items.Insert(0, item3);
			if (!SelectedValue.Equals(""))
			{
				ListItem listItem = ddlColumnId.Items.FindByValue(SelectedValue);
				if (listItem != null)
				{
					listItem.Selected = true;
				}
			}
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x0001BCC4 File Offset: 0x0001ACC4
		public void ReCountColumn(string strWhere, string strOrderCondition)
		{
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x0001BCC8 File Offset: 0x0001ACC8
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

		// Token: 0x06000798 RID: 1944 RVA: 0x0001BE30 File Offset: 0x0001AE30
		public string GetColumnIdSqlWhere(int columnId)
		{
			YunEdu.Model.Train_XueDuanColumns train_XueDuanColumns = new YunEdu.Model.Train_XueDuanColumns();
			train_XueDuanColumns = this.GetModel(columnId);
			string result;
			if (train_XueDuanColumns != null)
			{
				if (train_XueDuanColumns.ChildNum != 0)
				{
					string text = train_XueDuanColumns.ColumnPath + "|%";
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

		// Token: 0x06000799 RID: 1945 RVA: 0x0001BEE4 File Offset: 0x0001AEE4
		public bool GetColumnIdHaveChild(int columnId)
		{
			YunEdu.Model.Train_XueDuanColumns train_XueDuanColumns = new YunEdu.Model.Train_XueDuanColumns();
			train_XueDuanColumns = this.GetModel(columnId);
			return train_XueDuanColumns != null && train_XueDuanColumns.ChildNum != 0;
		}

		// Token: 0x04000071 RID: 113
		private readonly YunEdu.DAL.Train_XueDuanColumns dal = new YunEdu.DAL.Train_XueDuanColumns();
	}
}
