using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.WebControls;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200000F RID: 15
	public class Cms_Columns
	{
		// Token: 0x060000EA RID: 234 RVA: 0x00004894 File Offset: 0x00003894
		public int GetMaxId()
		{
			return this.dal.GetMaxId();
		}

		// Token: 0x060000EB RID: 235 RVA: 0x000048B4 File Offset: 0x000038B4
		public bool Exists(int ColumnID)
		{
			return this.dal.Exists(ColumnID);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x000048D4 File Offset: 0x000038D4
		public bool Add(YunEdu.Model.Cms_Columns model, int schoolId)
		{
			return this.dal.Add(model, schoolId);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000048F4 File Offset: 0x000038F4
		public bool Update(YunEdu.Model.Cms_Columns model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00004914 File Offset: 0x00003914
		public bool Delete(int ColumnID)
		{
			return this.dal.Delete(ColumnID);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00004934 File Offset: 0x00003934
		public YunEdu.Model.Cms_Columns GetModel(int ColumnID)
		{
			return this.dal.GetModel(ColumnID);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00004954 File Offset: 0x00003954
		public YunEdu.Model.Cms_Columns GetModelByCache(int ColumnID)
		{
			string cacheKey = "Cms_ColumnsModel-" + ColumnID;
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
			return (YunEdu.Model.Cms_Columns)obj;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x000049F0 File Offset: 0x000039F0
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00004A10 File Offset: 0x00003A10
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00004A30 File Offset: 0x00003A30
		public List<YunEdu.Model.Cms_Columns> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00004A64 File Offset: 0x00003A64
		public List<YunEdu.Model.Cms_Columns> GetModelList(int Top, string strWhere, string filedOrder)
		{
			DataSet list = this.dal.GetList(Top, strWhere, filedOrder);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00004A98 File Offset: 0x00003A98
		public List<YunEdu.Model.Cms_Columns> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.Cms_Columns> list = new List<YunEdu.Model.Cms_Columns>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Cms_Columns cms_Columns = this.dal.DataRowToModel(dt.Rows[i]);
					if (cms_Columns != null)
					{
						list.Add(cms_Columns);
					}
				}
			}
			return list;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00004B10 File Offset: 0x00003B10
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00004B30 File Offset: 0x00003B30
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00004B50 File Offset: 0x00003B50
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00004B74 File Offset: 0x00003B74
		public bool MoveUp(int ColumnID)
		{
			return this.dal.MoveUp(ColumnID);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00004B94 File Offset: 0x00003B94
		public bool MoveDown(int ColumnID)
		{
			return this.dal.MoveDown(ColumnID);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00004BB4 File Offset: 0x00003BB4
		public void BindColumnList(string strWhere, DropDownList ddlColumnId, string SelectedValue, bool showAll)
		{
			ddlColumnId.Items.Clear();
			foreach (object obj in GetRecordByPageOrder.GetListByVW("cms_columns", 0, "columnid,columnName,ColumnSpace,ColumnOrder,ColumnDock,CountNum,ColumnPath,childNum,ColumnDepth", strWhere, "columnorder asc", null).Tables[0].Rows)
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
			if (showAll)
			{
				ListItem item2 = new ListItem("选择栏目", "0");
				ddlColumnId.Items.Insert(0, item2);
			}
			if (!SelectedValue.Equals(""))
			{
				ddlColumnId.SelectedValue = SelectedValue;
			}
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00004D10 File Offset: 0x00003D10
		public string GenTreeView(string ColumnId, string ColumnPath, string SiteId, bool IsShowNum, bool UrlReWrite)
		{
			int num = 0;
			string text = "<ul id=\"browser\" class=\"filetree\">";
			int num2 = 0;
			DataSet list = this.dal.GetList(string.Concat(new string[]
			{
				"columnId<>",
				ColumnId,
				"and  columnPath like '",
				ColumnPath,
				"|%' and  applicationId='",
				SiteId,
				"' and ColumnDock not like '1,%'"
			}));
			int count = list.Tables[0].Rows.Count;
			foreach (object obj in list.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				num++;
				int num3 = int.Parse(dataRow["childNum"].ToString());
				if (num3 == 0)
				{
					int num4 = int.Parse(dataRow["ColumnDepth"].ToString());
					if (num4 <= num2)
					{
						text += "</ul></li>";
						num2--;
					}
					if (IsShowNum)
					{
						if (UrlReWrite)
						{
							string text2 = text;
							text = string.Concat(new string[]
							{
								text2,
								"<li><span class=\"file\"><a href=\"/columns/",
								dataRow["ColumnID"].ToString(),
								".html\">",
								dataRow["ColumnName"].ToString(),
								"(",
								dataRow["CountNum"].ToString(),
								")</a></span></li>"
							});
						}
						else
						{
							string text2 = text;
							text = string.Concat(new string[]
							{
								text2,
								"<li><span class=\"file\"><a href=\"/column.aspx?pid=",
								ColumnId,
								"&id=",
								SiteId,
								"&cid=",
								dataRow["ColumnID"].ToString(),
								"\">",
								dataRow["ColumnName"].ToString(),
								"(",
								dataRow["CountNum"].ToString(),
								")</a></span></li>"
							});
						}
					}
					else if (UrlReWrite)
					{
						string text2 = text;
						text = string.Concat(new string[]
						{
							text2,
							"<li><span class=\"file\"><a href=\"/columns/",
							dataRow["ColumnID"].ToString(),
							".html\">",
							dataRow["ColumnName"].ToString(),
							"</a></span></li>"
						});
					}
					else
					{
						string text2 = text;
						text = string.Concat(new string[]
						{
							text2,
							"<li><span class=\"file\"><a href=\"/column.aspx?pid=",
							ColumnId,
							"&id=",
							SiteId,
							"&cid=",
							dataRow["ColumnID"].ToString(),
							"\">",
							dataRow["ColumnName"].ToString(),
							"</a></span></li>"
						});
					}
					if (count == num)
					{
						text += "</ul></li>";
					}
				}
				else
				{
					int num5 = int.Parse(dataRow["ColumnDepth"].ToString());
					for (int i = 0; i <= num2 - num5; i++)
					{
						text += "</ul></li>";
					}
					num2 = num5;
					if (IsShowNum)
					{
						if (UrlReWrite)
						{
							string text2 = text;
							text = string.Concat(new string[]
							{
								text2,
								"<li><span class=\"folder\"><a onclick=\"window.location='/columns/",
								dataRow["ColumnID"].ToString(),
								".html'\" >",
								dataRow["ColumnName"].ToString(),
								"(",
								dataRow["CountNum"].ToString(),
								")</a></span>"
							});
						}
						else
						{
							string text2 = text;
							text = string.Concat(new string[]
							{
								text2,
								"<li><span class=\"folder\"><a onclick=\"window.location='/column.aspx?pid=",
								ColumnId,
								"&cid=",
								dataRow["ColumnID"].ToString(),
								"'\" >",
								dataRow["ColumnName"].ToString(),
								"(",
								dataRow["CountNum"].ToString(),
								")</a></span>"
							});
						}
					}
					else if (UrlReWrite)
					{
						string text2 = text;
						text = string.Concat(new string[]
						{
							text2,
							"<li><span class=\"folder\"><a onclick=\"window.location='/columns/",
							dataRow["ColumnID"].ToString(),
							".html'\" >",
							dataRow["ColumnID"].ToString(),
							"'\" >",
							dataRow["ColumnName"].ToString(),
							"</a></span>"
						});
					}
					else
					{
						string text2 = text;
						text = string.Concat(new string[]
						{
							text2,
							"<li><span class=\"folder\"><a onclick=\"window.location='/column.aspx?pid=",
							ColumnId,
							"&cid=",
							dataRow["ColumnID"].ToString(),
							"'\" >",
							dataRow["ColumnName"].ToString(),
							"</a></span>"
						});
					}
					text = text + "<ul id=\"folder" + dataRow["ColumnId"].ToString() + "\">";
				}
			}
			return text + "</ul>";
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00005370 File Offset: 0x00004370
		public Guid GetSiteId(int schoolId)
		{
			return this.dal.GetSiteId(schoolId);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00005390 File Offset: 0x00004390
		public int GetSchoolId(Guid siteId)
		{
			return this.dal.GetSchoolId(siteId);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x000053B0 File Offset: 0x000043B0
		public void ReCountColumn(string strWhere)
		{
			YunEdu.Model.Cms_Columns cms_Columns = new YunEdu.Model.Cms_Columns();
			YunEdu.BLL.Cms_Contents cms_Contents = new YunEdu.BLL.Cms_Contents();
			foreach (object obj in this.dal.GetList(strWhere).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				int columnID = int.Parse(dataRow["ColumnId"].ToString());
				cms_Columns = this.dal.GetModel(columnID);
				string strWhere2;
				if (cms_Columns.ChildNum != 0)
				{
					string text = cms_Columns.ColumnPath + "|%";
					strWhere2 = string.Concat(new string[]
					{
						"columnId=",
						columnID.ToString(),
						" or columnPath like '",
						text,
						"'"
					});
				}
				else
				{
					strWhere2 = "columnId=" + columnID.ToString();
				}
				cms_Columns.CountNum = new int?(cms_Contents.GetRecordCount(strWhere2));
				cms_Columns.ColumnOrderId = cms_Columns.ColumnID;
				this.dal.Update(cms_Columns);
			}
		}

		// Token: 0x0400000E RID: 14
		private readonly YunEdu.DAL.Cms_Columns dal = new YunEdu.DAL.Cms_Columns();
	}
}
