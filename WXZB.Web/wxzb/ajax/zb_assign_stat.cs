using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WXZB.Web.wxzb.ajax
{
	// Token: 0x02000009 RID: 9
	public class zb_assign_stat : IHttpHandler
	{
		// Token: 0x06000024 RID: 36 RVA: 0x00004700 File Offset: 0x00002900
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "AssignStat"))
				{
					if (text2 == "export")
					{
						this.ExportExcel(context);
					}
				}
				else
				{
					this.GetAssignStat(context);
				}
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x0000475C File Offset: 0x0000295C
		public void GetAssignStat(HttpContext context)
		{
			string s = string.Empty;
			Guid projectId;
			Guid.TryParse(context.Request.QueryString["projectId"], out projectId);
			string text = context.Request.QueryString["columnId"];
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = 1 == 0;
			WXZB.BLL.ZB_Assign_Record zb_Assign_Record = new WXZB.BLL.ZB_Assign_Record();
			WXZB.BLL.ZB_TypeInfo zb_TypeInfo = new WXZB.BLL.ZB_TypeInfo();
			List<string> list = new List<string>();
			string value = string.Empty;
			string value2 = string.Empty;
			string value3 = string.Empty;
			if (string.IsNullOrEmpty(text))
			{
				DataSet dataSet = zb_Assign_Record.AssignStat(projectId);
				if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					stringBuilder.Append("<table class='stat'>");
					stringBuilder.Append("<thead>");
					stringBuilder.Append("<tr>");
					stringBuilder.Append("<th>分类/学校</th>");
					for (int i = 2; i < dataSet.Tables[0].Columns.Count; i++)
					{
						if (i + 1 == dataSet.Tables[0].Columns.Count)
						{
							stringBuilder.Append("<th>" + dataSet.Tables[0].Columns[i].ColumnName + "</th>");
						}
						else
						{
							WXZB.Model.ZB_TypeInfo model = zb_TypeInfo.GetModel(int.Parse(dataSet.Tables[0].Columns[i].ColumnName));
							string str = string.Empty;
							if (model != null)
							{
								str = model.TypeName;
							}
							stringBuilder.Append("<th>" + str + "</th>");
						}
					}
					stringBuilder.Append("</tr>");
					stringBuilder.Append("</thead>");
					foreach (object obj in dataSet.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						StringBuilder stringBuilder2 = new StringBuilder();
						stringBuilder2.Append("<tr>");
						for (int j = 1; j < dataSet.Tables[0].Columns.Count; j++)
						{
							string str2 = (dataRow[j] != null) ? dataRow[j].ToString() : "";
							if (dataSet.Tables[0].Columns[j].ColumnName == "AreaName")
							{
								stringBuilder2.Append("<td class='s-n'>" + str2 + "</td>");
							}
							else
							{
								stringBuilder2.Append("<td><span>" + str2 + "</span></td>");
							}
						}
						stringBuilder2.Append("</tr>");
						string text2 = dataRow["AreaName"].ToString();
						if (text2 == null)
						{
							goto IL_37C;
						}
						if (!(text2 == "总量"))
						{
							if (!(text2 == "总计"))
							{
								if (!(text2 == "未分配"))
								{
									goto IL_37C;
								}
								value3 = stringBuilder2.ToString();
							}
							else
							{
								value2 = stringBuilder2.ToString();
							}
						}
						else
						{
							value = stringBuilder2.ToString();
						}
						continue;
						IL_37C:
						list.Add(stringBuilder2.ToString());
					}
					stringBuilder.Append("<tbody>");
					stringBuilder.Append(value);
					foreach (string value4 in list)
					{
						stringBuilder.Append(value4);
					}
					stringBuilder.Append(value2);
					stringBuilder.Append(value3);
					stringBuilder.Append("</tbody>");
					stringBuilder.Append("</table>");
					s = stringBuilder.ToString();
				}
			}
			else
			{
				DataSet dataSet = zb_Assign_Record.AssignStat(projectId, int.Parse(text));
				if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					stringBuilder.Append("<table class='stat'>");
					stringBuilder.Append("<thead>");
					stringBuilder.Append("<tr>");
					stringBuilder.Append("<th>分类/学校</th>");
					for (int i = 2; i < dataSet.Tables[0].Columns.Count; i++)
					{
						if (i + 1 == dataSet.Tables[0].Columns.Count)
						{
							stringBuilder.Append("<th>" + dataSet.Tables[0].Columns[i].ColumnName + "</th>");
						}
						else
						{
							stringBuilder.Append("<th>" + zb_TypeInfo.GetModel(int.Parse(dataSet.Tables[0].Columns[i].ColumnName)).TypeName + "</th>");
						}
					}
					stringBuilder.Append("</tr>");
					stringBuilder.Append("</thead>");
					foreach (object obj2 in dataSet.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj2;
						StringBuilder stringBuilder2 = new StringBuilder();
						stringBuilder2.Append("<tr>");
						for (int j = 1; j < dataSet.Tables[0].Columns.Count; j++)
						{
							string str2 = (dataRow[j] != null) ? dataRow[j].ToString() : "";
							if (dataSet.Tables[0].Columns[j].ColumnName == "AreaName")
							{
								stringBuilder2.Append("<td class='s-n'>" + str2 + "</td>");
							}
							else
							{
								stringBuilder2.Append("<td><span>" + str2 + "</span></td>");
							}
						}
						stringBuilder2.Append("</tr>");
						list.Add(stringBuilder2.ToString());
					}
					stringBuilder.Append("<tbody>");
					foreach (string value4 in list)
					{
						stringBuilder.Append(value4);
					}
					stringBuilder.Append("</tbody>");
					stringBuilder.Append("</table>");
					s = stringBuilder.ToString();
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00004F50 File Offset: 0x00003150
		public void ExportExcel(HttpContext context)
		{
			string empty = string.Empty;
			StringBuilder stringBuilder = new StringBuilder();
			Guid guid;
			Guid.TryParse(context.Request.QueryString["projectId"], out guid);
			string text = context.Request.QueryString["columnId"];
			bool flag = 1 == 0;
			YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
			YunEdu.Model.BM_Areas bm_Areas2 = new YunEdu.Model.BM_Areas();
			WXZB.BLL.ZB_Assign_Record zb_Assign_Record = new WXZB.BLL.ZB_Assign_Record();
			WXZB.BLL.ZB_TypeInfo zb_TypeInfo = new WXZB.BLL.ZB_TypeInfo();
			DataSet dataSet = null;
			if (string.IsNullOrEmpty(text))
			{
				dataSet = zb_Assign_Record.AssignStat(guid);
				if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					DataRow dataRow = dataSet.Tables[0].NewRow();
					DataRow dataRow2 = dataSet.Tables[0].NewRow();
					DataRow dataRow3 = dataSet.Tables[0].NewRow();
					DataRow[] array = dataSet.Tables[0].Select("AreaName='总量' and ColumnId=0");
					if (array != null && array.Length > 0)
					{
						dataRow.ItemArray = array[0].ItemArray;
						dataSet.Tables[0].Rows.Remove(array[0]);
					}
					array = dataSet.Tables[0].Select("AreaName='总计' and ColumnId=0");
					if (array != null && array.Length > 0)
					{
						dataRow2.ItemArray = array[0].ItemArray;
						dataSet.Tables[0].Rows.Remove(array[0]);
					}
					array = dataSet.Tables[0].Select("AreaName='未分配' and ColumnId=0");
					if (array != null && array.Length > 0)
					{
						dataRow3.ItemArray = array[0].ItemArray;
						dataSet.Tables[0].Rows.Remove(array[0]);
					}
					dataSet.Tables[0].Rows.InsertAt(dataRow, 0);
					dataSet.Tables[0].Rows.Add(dataRow2);
					dataSet.Tables[0].Rows.Add(dataRow3);
				}
			}
			else
			{
				bm_Areas2 = bm_Areas.GetModel(int.Parse(text));
				if (bm_Areas2 != null)
				{
					dataSet = zb_Assign_Record.AssignStat(guid, bm_Areas2.ColumnID);
				}
			}
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				dataSet.Tables[0].Columns.Remove("ColumnId");
				List<string> list = new List<string>();
				list.Add("分类/学校");
				for (int i = 1; i < dataSet.Tables[0].Columns.Count - 1; i++)
				{
					list.Add(zb_TypeInfo.GetModel(int.Parse(dataSet.Tables[0].Columns[i].ColumnName)).TypeName);
				}
				list.Add("总计");
				string str = new WXZB.BLL.ZB_Project().GetModel(guid).ProjectName + "-" + (string.IsNullOrEmpty(text) ? "" : bm_Areas2.AreaName) + "-装备调拨记录统计.xls";
				string text2 = CodeTable.GetDirectoryTemp(this._ac.modelAreaUser.ColumnPath, this._ac.UserName, CodeTable.FileType.files) + str;
				DataToExcel.ExportEasy(dataSet.Tables[0], string.Join(",", list), text2, context.Server.MapPath("/"));
				context.Response.Write(text2);
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00005384 File Offset: 0x00003584
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000038 RID: 56
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
