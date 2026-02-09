using System;
using System.Data;
using System.Text;
using System.Web;
using XSBD.BLL;

namespace XSBD.Web.xsbd.ajax
{
	// Token: 0x02000002 RID: 2
	public class Handler1 : IHttpHandler
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			context.Response.ContentEncoding = Encoding.UTF8;
			string text = context.Request["type"];
			if (text != null)
			{
				if (!(text == "1"))
				{
					if (text == "2")
					{
						this.Getstudent(context);
					}
				}
				else
				{
					this.Getstudent_show(context);
				}
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020C4 File Offset: 0x000002C4
		private void Getstudent(HttpContext context)
		{
			DataTable dataTable = this.bll_BD_StudentInfo.Get_Site_list(" DictTypeId=26").Tables[0];
			int num = Convert.ToInt32(context.Request.QueryString["Id"]);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<tr id='statistics'>");
			stringBuilder.Append(" <td class='td_left'>");
			stringBuilder.Append(string.Concat(new object[]
			{
				" <select name='ddlRelationCode",
				num,
				"' id='ddlRelationCode",
				num,
				"'>"
			}));
			stringBuilder.Append(" <option value='-1'>==称呼==</option>");
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append(string.Concat(new object[]
				{
					" <option value='",
					dataRow["DictValue"],
					"'>",
					dataRow["DictText"],
					"</option>"
				}));
			}
			stringBuilder.Append(" </select>");
			stringBuilder.Append(" </td>");
			stringBuilder.Append(" <td class='td_left'>");
			stringBuilder.Append(string.Concat(new object[]
			{
				" <input name='txtFamilyName",
				num,
				"' type='text' id='txtFamilyName",
				num,
				"' class='txt'>"
			}));
			stringBuilder.Append(" </td>");
			stringBuilder.Append(" <td colspan='3' class='td_left'>");
			stringBuilder.Append(string.Concat(new object[]
			{
				" <input name='txtWorkUnit",
				num,
				"' type='text' id='txtWorkUnit",
				num,
				"' class='txt_three'>"
			}));
			stringBuilder.Append(" </td>");
			stringBuilder.Append(" <td class='td_left' colspan='2'>");
			stringBuilder.Append(string.Concat(new object[]
			{
				" <input name='txtDuty",
				num,
				"' type='text' id='txtDuty",
				num,
				"' class='txt_two'>"
			}));
			stringBuilder.Append(" </td>");
			stringBuilder.Append(" <td class='td_left' colspan='2'>");
			stringBuilder.Append(string.Concat(new object[]
			{
				" <input name='txtTel",
				num,
				"' type='text' id='txtTel",
				num,
				"' class='txt_two'>"
			}));
			stringBuilder.Append(" </td>");
			stringBuilder.Append("  <td style='border: none; cursor: pointer;'><span class='img_del' onclick='deleteTr(this)'><img src='css/images/del.png' /></span></td>");
			stringBuilder.Append("</tr>");
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000023DC File Offset: 0x000005DC
		private void Getstudent_show(HttpContext context)
		{
			int num = Convert.ToInt32(context.Request.QueryString["Number"]);
			Guid guid = new Guid(context.Request.QueryString["StudentId"]);
			int num2 = 0;
			DataTable dataTable = this.bll_BD_StudentInfo.Get_Site_list(" DictTypeId=26").Tables[0];
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dataTable2 = this.bll_BD_FamilyInfos.GetList(" StudentId ='" + guid + "' ORDER BY RelationCode ").Tables[0];
			foreach (object obj in dataTable2.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				num2++;
				if (num2 > 1)
				{
					stringBuilder.Append("<tr id='statistics'>");
					stringBuilder.Append(" <td class='td_left'>");
					stringBuilder.Append(string.Concat(new object[]
					{
						" <select name='ddlRelationCode",
						num2,
						"' id='ddlRelationCode",
						num2,
						"'>"
					}));
					stringBuilder.Append(" <option value='-1'>==称呼==</option>");
					foreach (object obj2 in dataTable.Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						if (dataRow["RelationCode"].ToString() == dataRow2["DictValue"].ToString())
						{
							stringBuilder.Append(string.Concat(new object[]
							{
								" <option value='",
								dataRow2["DictValue"],
								"' selected='true' >",
								dataRow2["DictText"],
								"</option>"
							}));
						}
						else
						{
							stringBuilder.Append(string.Concat(new object[]
							{
								" <option value='",
								dataRow2["DictValue"],
								"' >",
								dataRow2["DictText"],
								"</option>"
							}));
						}
					}
					stringBuilder.Append(" </select>");
					stringBuilder.Append(" </td>");
					stringBuilder.Append(" <td class='td_left'>");
					stringBuilder.Append(string.Concat(new object[]
					{
						" <input name='txtFamilyName",
						num2,
						"' type='text' id='txtFamilyName",
						num2,
						"' value='",
						dataRow["Name"].ToString(),
						"' class='txt'>"
					}));
					stringBuilder.Append(" </td>");
					stringBuilder.Append(" <td colspan='3' class='td_left'>");
					stringBuilder.Append(string.Concat(new object[]
					{
						" <input name='txtWorkUnit",
						num2,
						"' value='",
						dataRow["WorkUnit"].ToString(),
						"' type='text' id='txtWorkUnit",
						num2,
						"' class='txt_three'>"
					}));
					stringBuilder.Append(" </td>");
					stringBuilder.Append(" <td class='td_left' colspan='2' >");
					stringBuilder.Append(string.Concat(new object[]
					{
						" <input name='txtDuty",
						num2,
						"' type='text' value='",
						dataRow["Duty"].ToString(),
						"' id='txtDuty",
						num2,
						"' class='txt_two'>"
					}));
					stringBuilder.Append(" </td>");
					stringBuilder.Append(" <td class='td_left' colspan='2'>");
					stringBuilder.Append(string.Concat(new object[]
					{
						" <input name='txtTel",
						num2,
						"' type='text' value='",
						dataRow["TelPhone"].ToString(),
						"' id='txtTel",
						num2,
						"' class='txt_two'>"
					}));
					stringBuilder.Append(" </td>");
					stringBuilder.Append("  <td style='border: none; cursor: pointer;'><span class='img_del'  onclick='deleteTr(this)'><img src='css/images/del.png' /></span></td>");
					stringBuilder.Append("</tr>");
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000004 RID: 4 RVA: 0x000028EC File Offset: 0x00000AEC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000001 RID: 1
		private BD_FamilyInfos bll_BD_FamilyInfos = new BD_FamilyInfos();

		// Token: 0x04000002 RID: 2
		private BD_StudentInfo bll_BD_StudentInfo = new BD_StudentInfo();
	}
}
