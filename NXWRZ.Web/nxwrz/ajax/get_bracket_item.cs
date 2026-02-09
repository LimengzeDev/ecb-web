using System;
using System.Data;
using System.Text;
using System.Web;
using NXWRZ.BLL;
using NXWRZ.Model;

namespace NXWRZ.Web.nxwrz.ajax
{
	// Token: 0x02000009 RID: 9
	public class get_bracket_item : IHttpHandler
	{
		// Token: 0x0600002A RID: 42 RVA: 0x00008C00 File Offset: 0x00006E00
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			context.Response.ContentEncoding = Encoding.UTF8;
			this.UserId = new Guid(context.Request["UserId"].ToString());
			string a;
			if ((a = context.Request["type"]) != null)
			{
				if (a == "1")
				{
					this.Getbracket(context);
					return;
				}
				if (!(a == "2"))
				{
					return;
				}
				this.Getbracket_show(context);
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00008C8C File Offset: 0x00006E8C
		private void Getbracket(HttpContext context)
		{
			DataTable dataTable = this.bll_bracket.GetList(0, "Creator='" + context.Request["UserId"].ToString() + "'", "CreateTime DESC").Tables[0];
			int num = Convert.ToInt32(context.Request.QueryString["Id"]);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<tr id='trbracket'>");
			stringBuilder.Append(" <td><span class='red'>*</span>分档比例：<input  Names='Bracke' type='text' id='txtRate" + num + "' style='width:50px;' class='_Rate' ><span class='red'>%</span></td>");
			stringBuilder.Append(string.Concat(new object[]
			{
				" <td><span class='red'>*</span>分档得分：<input name='txtScore",
				num,
				"' type='text' id='txtScore",
				num,
				"' style='width:50px;'><span onclick='deleteTr(this)' style=' float: right; margin-top: -5px; margin-right: -3px; cursor: pointer;'><img src='images/Del.png'></span></td>"
			}));
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00008D74 File Offset: 0x00006F74
		private void Getbracket_show(HttpContext context)
		{
			string text = context.Request["BracketId"].ToString();
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = context.Request["ItemId"].ToString();
				DataTable dataTable = this.bll_bracket_ite.GetList(0, string.Concat(new string[]
				{
					"ItemId='",
					text2,
					"' and BracketId='",
					text,
					"'"
				}), "Score DESC").Tables[0];
				StringBuilder stringBuilder = new StringBuilder();
				if (dataTable.Rows.Count > 0 && dataTable != null)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.Index++;
						stringBuilder.Append("<tr id='trbracket'>");
						stringBuilder.Append(string.Concat(new object[]
						{
							" <td><span class='red'>*</span>分档比例：<input Names='Bracke' type='text' id='txtRate",
							this.Index,
							"' value='",
							dataRow["Rate"].ToString(),
							"' style='width:50px;' class='_Rate' ><span class='red'>%</span></td>"
						}));
						stringBuilder.Append(string.Concat(new object[]
						{
							" <td><span class='red'>*</span>分档得分：<input name='txtScore",
							this.Index,
							"' type='text' id='txtScore",
							this.Index,
							"' value='",
							dataRow["Score"].ToString(),
							"' style='width:50px;'><span onclick='deleteTr(this)' style=' float: right; margin-top: -5px; margin-right: -3px; cursor: pointer;'><img src='images/Del.png'></span></td>"
						}));
					}
					context.Response.Write(string.Concat(new string[]
					{
						"{\"TableHtml\":\"",
						stringBuilder.ToString(),
						"\",\"_Index\":",
						this.Index.ToString(),
						"}"
					}));
				}
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00008FA4 File Offset: 0x000071A4
		private void Getbracket_showById(HttpContext context)
		{
			this.model_bracket = this.bll_bracket.GetModel(new Guid(context.Request["BracketId"].ToString()));
			if (this.model_bracket != null)
			{
				string text = context.Request["ItemId"].ToString();
				DataTable dataTable = this.bll_bracket_ite.GetList(0, string.Concat(new object[]
				{
					"ItemId='",
					text,
					"' and  BracketId='",
					this.model_bracket.Id,
					"'"
				}), "BracketId").Tables[0];
				StringBuilder stringBuilder = new StringBuilder();
				if (dataTable.Rows.Count > 0 && dataTable != null)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.Index++;
						stringBuilder.Append("<tr id='trbracket'>");
						stringBuilder.Append(string.Concat(new object[]
						{
							" <td><span class='red'>*</span>分档比例：<input Names='Bracke' type='text' id='txtRate",
							this.Index,
							"' value='",
							dataRow["Rate"].ToString(),
							"' style='width:50px;' class='_Rate' ><span class='red'>%</span></td>"
						}));
						stringBuilder.Append(string.Concat(new object[]
						{
							" <td><span class='red'>*</span>分档得分：<input name='txtScore",
							this.Index,
							"' type='text' id='txtScore",
							this.Index,
							"' value='",
							dataRow["Score"].ToString(),
							"' style='width:50px;'><span onclick='deleteTr(this)' style=' float: right; margin-top: -5px; margin-right: -3px; cursor: pointer;'><img src='images/Del.png'></span></td>"
						}));
					}
					context.Response.Write(string.Concat(new string[]
					{
						"{\"TableHtml\":\"",
						stringBuilder.ToString(),
						"\",\"_Index\":",
						this.Index.ToString(),
						"}"
					}));
				}
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000091F4 File Offset: 0x000073F4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000033 RID: 51
		private NXWRZ.Model.nxwrz_bracket model_bracket = new NXWRZ.Model.nxwrz_bracket();

		// Token: 0x04000034 RID: 52
		private NXWRZ.BLL.nxwrz_bracket bll_bracket = new NXWRZ.BLL.nxwrz_bracket();

		// Token: 0x04000035 RID: 53
		private NXWRZ.Model.nxwrz_bracket_item model_bracket_item = new NXWRZ.Model.nxwrz_bracket_item();

		// Token: 0x04000036 RID: 54
		private NXWRZ.BLL.nxwrz_bracket_item bll_bracket_ite = new NXWRZ.BLL.nxwrz_bracket_item();

		// Token: 0x04000037 RID: 55
		public Guid UserId = Guid.Empty;

		// Token: 0x04000038 RID: 56
		private int Index;
	}
}
