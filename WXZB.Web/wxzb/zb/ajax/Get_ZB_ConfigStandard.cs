using System;
using System.Data;
using System.Text;
using System.Web;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace WXZB.Web.wxzb.zb.ajax
{
	// Token: 0x02000059 RID: 89
	public class Get_ZB_ConfigStandard : IHttpHandler
	{
		// Token: 0x06000215 RID: 533 RVA: 0x0002820C File Offset: 0x0002640C
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			this._EduStageCode = context.Request.QueryString["EduStageCode"].ToString();
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				if (text2 != null)
				{
					if (!(text2 == "GetZB_Standard"))
					{
						if (!(text2 == "ZB_Not_Standard"))
						{
							if (!(text2 == "GetZB_StandardInfo"))
							{
								if (text2 == "GetZB_Not_StandardInfo")
								{
									this.GetZB_Not_StandardInfo(context);
								}
							}
							else
							{
								this.GetZB_StandardInfo(context);
							}
						}
						else
						{
							this.ZB_Not_Standard(context);
						}
					}
					else
					{
						this.GetZB_Standard(context);
					}
				}
			}
		}

		// Token: 0x06000216 RID: 534 RVA: 0x000282C4 File Offset: 0x000264C4
		private void GetZB_Standard(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dataTable = this.bll_Device.GetStandard(new AdminCommonJC().modelAreaUser.ColumnID.ToString(), this._EduStageCode, true).Tables[0];
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				stringBuilder.Append("<tr><td colspan=\"5\" class=\" title\">达标校装备详情</td></tr>");
				stringBuilder.Append("<tr>");
				stringBuilder.Append("<td>学校名称</td>");
				stringBuilder.Append("<td>一级类别</td>");
				stringBuilder.Append("<td>标准数量</td>");
				stringBuilder.Append("<td>现存数量</td>");
				stringBuilder.Append("<td>操作</td>");
				stringBuilder.Append("</tr>");
				int num = 0;
				foreach (object obj in dataTable.DefaultView.ToTable(true, new string[]
				{
					"AreaName"
				}).Rows)
				{
					DataRow dataRow = (DataRow)obj;
					num++;
					stringBuilder.Append("<tr id=\"trStandard_" + num.ToString("000") + "\" class=\"trStandard\">");
					stringBuilder.Append("<td colspan=\"5\"><span>" + dataRow[0] + "</span><img src=\"../css/images/unfold.png\"></td>");
					stringBuilder.Append("</tr>");
					int num2 = 0;
					dataTable.DefaultView.RowFilter = "AreaName='" + dataRow[0] + "'";
					foreach (object obj2 in dataTable.DefaultView.ToTable().Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						num2++;
						stringBuilder.Append(string.Concat(new object[]
						{
							"<tr class='tdStandard' id=\"tdStandard_",
							num.ToString("000"),
							"_",
							num2,
							"\" style=\"color:#666;\">"
						}));
						stringBuilder.Append("<td class='typename'><span>" + dataRow2["AreaName"] + "</span></td>");
						stringBuilder.Append("<td class='typename'><span>" + dataRow2["TypeName"] + "</span></td>");
						stringBuilder.Append("<td class='number'><span>" + dataRow2["standardCount"] + "</span></td>");
						stringBuilder.Append("<td class='number'><span>" + dataRow2["existsCount"] + "</span></td>");
						stringBuilder.Append(string.Concat(new object[]
						{
							"<td> <a class='aType' href='javascript:0;' onclick=\"Edit('",
							dataRow2["ColumnId"],
							"','",
							dataRow2["ParentID"],
							"','",
							this._EduStageCode,
							"','Pass')\">详情</a></td>"
						}));
						stringBuilder.Append("</tr>");
					}
				}
			}
			else
			{
				stringBuilder.Append("<tr><td colspan=\"5\" class=\" title\">暂无数据！</td></tr>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00028674 File Offset: 0x00026874
		private void ZB_Not_Standard(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dataTable = this.bll_Device.GetStandard(new AdminCommonJC().modelAreaUser.ColumnID.ToString(), this._EduStageCode, false).Tables[0];
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				stringBuilder.Append("<tr><td colspan=\"6\" class=\" title\">各校达标情况</td></tr>");
				stringBuilder.Append("<tr>");
				stringBuilder.Append("<td>学校名称</td>");
				stringBuilder.Append("<td>一级类别</td>");
				stringBuilder.Append("<td>标准数量</td>");
				stringBuilder.Append("<td>现存数量</td>");
				stringBuilder.Append("<td>差缺</td>");
				stringBuilder.Append("<td>操作</td>");
				stringBuilder.Append("</tr>");
				int num = 0;
				foreach (object obj in dataTable.DefaultView.ToTable(true, new string[]
				{
					"AreaName"
				}).Rows)
				{
					DataRow dataRow = (DataRow)obj;
					num++;
					stringBuilder.Append("<tr id=\"trStandard_" + num.ToString("000") + "\" class=\"trStandard\">");
					stringBuilder.Append("<td colspan=\"6\"><span>" + dataRow[0] + "</span><img src=\"../css/images/unfold.png\"></td>");
					stringBuilder.Append("</tr>");
					int num2 = 0;
					dataTable.DefaultView.RowFilter = "AreaName='" + dataRow[0] + "'";
					foreach (object obj2 in dataTable.DefaultView.ToTable().Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						num2++;
						stringBuilder.Append(string.Concat(new object[]
						{
							"<tr class='tdStandard' id=\"tdStandard_",
							num.ToString("000"),
							"_",
							num2,
							"\" ",
							(int.Parse(dataRow2["balance"].ToString()) > 0) ? "style=\"color:red;\"" : "style=\"color:#666;\"",
							">"
						}));
						stringBuilder.Append("<td class='typename'><span>" + dataRow2["AreaName"].ToString() + "</span></td>");
						stringBuilder.Append("<td class='typename'><span>" + dataRow2["TypeName"].ToString() + "</span></td>");
						stringBuilder.Append("<td class='number'><span>" + dataRow2["standardCount"].ToString() + "</span></td>");
						stringBuilder.Append("<td class='number'><span>" + dataRow2["existsCount"].ToString() + "</span></td>");
						stringBuilder.Append("<td class='number'><span>" + dataRow2["balance"].ToString() + "</span></td>");
						stringBuilder.Append(string.Concat(new string[]
						{
							"<td> <a class='aType' href='javascript:0;' onclick=\"Edit('",
							dataRow2["ColumnId"].ToString(),
							"','",
							dataRow2["ParentID"].ToString(),
							"','",
							this._EduStageCode,
							"','NotPass')\">详情</a></td>"
						}));
						stringBuilder.Append("</tr>");
					}
				}
			}
			else
			{
				stringBuilder.Append("<tr><td colspan=\"6\" class=\" title\">暂无数据！</td></tr>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00028AA8 File Offset: 0x00026CA8
		private void GetZB_StandardInfo(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataTable childStandard = this.bll_Device.GetChildStandard(context.Request.QueryString["ColumnId"], this._EduStageCode, context.Request.QueryString["TypeId"]);
			if (childStandard != null && childStandard.Rows.Count > 0)
			{
				stringBuilder.Append("<tr><td colspan=\"3\" class=\" title\">" + context.Request.QueryString["TypeName"] + "</td></tr>");
				stringBuilder.Append("<tr>");
				stringBuilder.Append("<td>类别名称</td>");
				stringBuilder.Append("<td>标准数量</td>");
				stringBuilder.Append("<td>现存数量</td>");
				stringBuilder.Append("</tr>");
				foreach (object obj in childStandard.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("<tr>");
					stringBuilder.Append("<td class='typename'><span>" + dataRow["TypeName"].ToString() + "</span></td>");
					stringBuilder.Append("<td class='number'><span>" + dataRow["标准数量"].ToString() + "</span></td>");
					stringBuilder.Append("<td class='number'><span>" + dataRow["现存数量"].ToString() + "</span></td>");
					stringBuilder.Append("</tr>");
				}
			}
			else
			{
				stringBuilder.Append("<tr><td colspan=\"3\" class=\" title\">暂无数据！</td></tr>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00028C8C File Offset: 0x00026E8C
		private void GetZB_Not_StandardInfo(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			DataTable childStandard = this.bll_Device.GetChildStandard(context.Request.QueryString["ColumnId"], this._EduStageCode, context.Request.QueryString["TypeId"]);
			if (childStandard != null && childStandard.Rows.Count > 0)
			{
				stringBuilder.Append("<tr><td colspan=\"4\" class=\" title\">" + context.Request.QueryString["TypeName"] + "</td></tr>");
				stringBuilder.Append("<tr>");
				stringBuilder.Append("<td>类别名称</td>");
				stringBuilder.Append("<td>标准数量</td>");
				stringBuilder.Append("<td>现存数量</td>");
				stringBuilder.Append("<td>差缺</td>");
				stringBuilder.Append("</tr>");
				foreach (object obj in childStandard.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (Convert.ToInt32(dataRow["标准数量"].ToString()) - Convert.ToInt32(dataRow["现存数量"].ToString()) >= 0)
					{
						num = Convert.ToInt32(dataRow["标准数量"].ToString()) - Convert.ToInt32(dataRow["现存数量"].ToString());
					}
					stringBuilder.Append("<tr " + ((num > 0) ? "style=\"color:red;\"" : "") + ">");
					stringBuilder.Append("<td class='typename'><span>" + dataRow["TypeName"].ToString() + "</span></td>");
					stringBuilder.Append("<td class='number'><span>" + dataRow["标准数量"].ToString() + "</span></td>");
					stringBuilder.Append("<td class='number'><span>" + dataRow["现存数量"].ToString() + "</span></td>");
					stringBuilder.Append("<td class='number'><span>" + num.ToString() + "</span></td>");
					stringBuilder.Append("</tr>");
					num = 0;
				}
			}
			else
			{
				stringBuilder.Append("<tr><td colspan=\"4\" class=\" title\">暂无数据！</td></tr>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600021A RID: 538 RVA: 0x00028F2C File Offset: 0x0002712C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040004BF RID: 1215
		private YunEdu.Model.BM_Areas model_Areas = new YunEdu.Model.BM_Areas();

		// Token: 0x040004C0 RID: 1216
		private YunEdu.BLL.BM_Areas bll_Areas = new YunEdu.BLL.BM_Areas();

		// Token: 0x040004C1 RID: 1217
		private WXZB.Model.ZB_TypeInfo model_Type = new WXZB.Model.ZB_TypeInfo();

		// Token: 0x040004C2 RID: 1218
		private WXZB.BLL.ZB_TypeInfo bll_Type = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x040004C3 RID: 1219
		private WXZB.Model.ZB_DeviceInfo model_Device = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x040004C4 RID: 1220
		private WXZB.BLL.ZB_DeviceInfo bll_Device = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x040004C5 RID: 1221
		private WXZB.Model.ZB_BaseNum model_BaseNum = new WXZB.Model.ZB_BaseNum();

		// Token: 0x040004C6 RID: 1222
		private WXZB.BLL.ZB_BaseNum bll_BaseNum = new WXZB.BLL.ZB_BaseNum();

		// Token: 0x040004C7 RID: 1223
		private WXZB.Model.ZB_ReportRule model_ReportRule = new WXZB.Model.ZB_ReportRule();

		// Token: 0x040004C8 RID: 1224
		private WXZB.BLL.ZB_ReportRule bll_ReportRule = new WXZB.BLL.ZB_ReportRule();

		// Token: 0x040004C9 RID: 1225
		private string _EduStageCode;
	}
}
