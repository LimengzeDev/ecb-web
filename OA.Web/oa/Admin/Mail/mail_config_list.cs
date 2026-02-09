using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Model;
using OA.Modules.Page;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Mail
{
	// Token: 0x02000075 RID: 117
	public class mail_config_list : AdminCommonJC
	{
		// Token: 0x060002AB RID: 683 RVA: 0x00036218 File Offset: 0x00034418
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				if (base.Request.QueryString["tp"] != null)
				{
					this._type = base.Request.QueryString["tp"];
				}
				string type;
				if ((type = this._type) != null)
				{
					if (type == "list")
					{
						this.Bind();
						return;
					}
					if (!(type == "Delop"))
					{
						return;
					}
					this.Delete();
				}
			}
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00036294 File Offset: 0x00034494
		private void Bind()
		{
			if (base.Request.QueryString["page"] != null)
			{
				this._page = base.Request.QueryString["page"].ToString();
			}
			mail_config_list.FinanceTravels financeTravels = new mail_config_list.FinanceTravels();
			DataSet list = new OA.BLL.OA_MailConfig().GetList("ColumnID like '" + base.modelAreaUser.ColumnID + "%'");
			foreach (object obj in list.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				OA.Model.BM_Areas model = new OA.BLL.BM_Areas().GetModel((int)dataRow["ColumnID"]);
				this.sb.Append("<tr>");
				this.sb.Append("<td style=\"width: 40px;\"><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["ID"] + "\" /></td>");
				this.sb.Append("<td>" + dataRow["FileType"] + "</td>");
				this.sb.Append("<td>" + ((model != null) ? model.AreaName : string.Empty) + "</td>");
				this.sb.Append("<td>" + dataRow["FileType"] + "</td>");
				this.sb.Append("<td>" + dataRow["FileSize"] + "M</td>");
				this.sb.Append("<td>" + dataRow["MailSize"] + "M</td>");
				this.sb.Append("<td><a href=\"javascript:edit('" + dataRow["ID"].ToString() + "');\">修改</a> | ");
				this.sb.Append("<a href=\"javascript:delbyid(" + dataRow["ID"].ToString() + ");\">删除</a></td>");
				this.sb.Append("</tr>");
			}
			base.Response.Clear();
			financeTravels.Content = this.sb.ToString();
			financeTravels.totalCount = GetRecordByPageOrder.GetCount("Office_MailConfig", this._strWhere);
			financeTravels.totalPages = (financeTravels.totalCount + this._pageSize - 1) / this._pageSize;
			if (financeTravels.totalPages == 0)
			{
				financeTravels.Content = "<tr><td colspan=\"10\">没有配置信息</td></tr>";
				financeTravels.totalCount = 0;
				financeTravels.totalPages = 1;
			}
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0003655C File Offset: 0x0003475C
		private void Delete()
		{
			string text = "0";
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			OA.Model.OA_MailConfig oa_MailConfig = new OA.Model.OA_MailConfig();
			try
			{
				if (!string.IsNullOrEmpty(base.Request.Form["val"]))
				{
					text = "";
					this._idlist = StringPlus.SQLSafe(base.Request.Form["val"]);
					for (int i = 0; i < this._idlist.Split(new char[]
					{
						','
					}).Length; i++)
					{
						string text2 = this._idlist.Split(new char[]
						{
							','
						})[i];
						if (!string.IsNullOrEmpty(text2))
						{
							oa_MailConfig = new OA.BLL.OA_MailConfig().GetModel(Guid.Parse(text2));
							if (oa_MailConfig != null)
							{
								new OA.BLL.OA_MailConfig().Delete(oa_MailConfig.ID);
								text += "1";
							}
							else
							{
								text += "2";
							}
						}
					}
				}
				if (text == "0")
				{
					operateResult.Result = "操作失败！请重新尝试或刷新页面。";
					operateResult.rType = "error";
				}
				else if (text.Contains("2"))
				{
					operateResult.Result = "部分操作失败！可能是ID不存在。";
					operateResult.rType = "info";
				}
				else
				{
					operateResult.Result = "操作成功！";
					operateResult.rType = "success";
				}
			}
			catch (Exception ex)
			{
				operateResult.Result = "未知错误！" + ex.Message;
				operateResult.rType = "error";
			}
			base.Response.Write(JsonConvert.SerializeObject(operateResult));
			base.Response.End();
		}

		// Token: 0x040005E4 RID: 1508
		private string _idlist = "";

		// Token: 0x040005E5 RID: 1509
		private string _type = "";

		// Token: 0x040005E6 RID: 1510
		private string _page = "1";

		// Token: 0x040005E7 RID: 1511
		private string _strWhere = "1=1";

		// Token: 0x040005E8 RID: 1512
		private int _pageSize = 10;

		// Token: 0x040005E9 RID: 1513
		private StringBuilder sb = new StringBuilder();

		// Token: 0x040005EA RID: 1514
		protected HtmlForm form1;

		// Token: 0x040005EB RID: 1515
		protected Panel Panel1;

		// Token: 0x040005EC RID: 1516
		protected HtmlInputText inputName;

		// Token: 0x040005ED RID: 1517
		protected HtmlButton Button1;

		// Token: 0x02000076 RID: 118
		public class FinanceTravels
		{
			// Token: 0x1700001A RID: 26
			// (get) Token: 0x060002AF RID: 687 RVA: 0x00036766 File Offset: 0x00034966
			// (set) Token: 0x060002B0 RID: 688 RVA: 0x0003676E File Offset: 0x0003496E
			public string Content { get; set; }

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x060002B1 RID: 689 RVA: 0x00036777 File Offset: 0x00034977
			// (set) Token: 0x060002B2 RID: 690 RVA: 0x0003677F File Offset: 0x0003497F
			public int totalPages { get; set; }

			// Token: 0x1700001C RID: 28
			// (get) Token: 0x060002B3 RID: 691 RVA: 0x00036788 File Offset: 0x00034988
			// (set) Token: 0x060002B4 RID: 692 RVA: 0x00036790 File Offset: 0x00034990
			public int totalCount { get; set; }
		}
	}
}
