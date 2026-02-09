using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace OA.Web.oa.Admin.GongWen
{
	// Token: 0x02000040 RID: 64
	public class OA_GongWen_Outer_NoAudit : AdminCommonJC
	{
		// Token: 0x0600019C RID: 412 RVA: 0x000245AB File Offset: 0x000227AB
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindData();
			}
		}

		// Token: 0x0600019D RID: 413 RVA: 0x000245BC File Offset: 0x000227BC
		private void BindData()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlSize.SelectedValue);
			string text = "OA_GongWen_Outer_NoAudit a left join aspnet_Membership b on a.Creator=b.UserId";
			string showField = "a.*,b.CName";
			string orderField = "a.CreateTime DESC";
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00024648 File Offset: 0x00022848
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				" a.ColumnId=",
				base.modelAreaUser.ColumnID,
				" and a.Creator='",
				base.UserId,
				"'"
			}));
			if (!string.IsNullOrEmpty(this.txtStart.Text.Trim()))
			{
				DateTime minValue = DateTime.MinValue;
				if (DateTime.TryParse(this.txtStart.Text.Trim(), out minValue))
				{
					stringBuilder.Append(" and a.CreateTime>=cast('" + minValue.AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59") + "' as DateTime)");
				}
			}
			if (!string.IsNullOrEmpty(this.txtEnd.Text.Trim()))
			{
				DateTime minValue2 = DateTime.MinValue;
				if (DateTime.TryParse(this.txtEnd.Text.Trim(), out minValue2))
				{
					stringBuilder.Append(" and a.CreateTime<=cast('" + minValue2.ToString("yyyy-MM-dd 23:59:59") + "' as DateTime)");
				}
			}
			if (!string.IsNullOrEmpty(this.txtKeyword.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and (a.Title like '%{0}%' or a.ReciveNo like '%{0}%')", DataSecurity.FilteSQLStrAll(this.txtKeyword.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600019F RID: 415 RVA: 0x000247A4 File Offset: 0x000229A4
		private void Exprot(string filePath, OA.Model.OA_GongWen_Outer_NoAudit model, bool download = false)
		{
			YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
			new OA.BLL.OA_GongWen_Outer_View();
			string xmlPath = base.Server.MapPath("/oa/Admin/template/GongWenOut.xml");
			WordMLHelper wordMLHelper = new WordMLHelper();
			wordMLHelper.CreateXmlDom(xmlPath);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			aspnet_Users.GetCName(model.Creator);
			dictionary.Add("ReciveUnit", StringHelper.ToHtml(model.ReciveUnit));
			dictionary.Add("ReciveNo", StringHelper.ToHtml(model.ReciveNo));
			dictionary.Add("Title", StringHelper.ToHtml(model.Title));
			dictionary.Add("DateTime", DateTime.Now.ToString("yyyy-MM-dd"));
			wordMLHelper.ReplaceNodeText(dictionary);
			string text = model.Title.Replace("/", "&#47;");
			if (text.Length > 50)
			{
				text = text.Substring(0, 50).TrimEnd(new char[]
				{
					'.'
				});
			}
			string text2 = text + ".doc";
			filePath = filePath + "/" + text2;
			wordMLHelper.Save(base.Server.MapPath(filePath));
			if (download)
			{
				MessageBox.ResponseScript(this, string.Concat(new string[]
				{
					"window.location.href='/admin/download.aspx?path=",
					DESEncrypt.Encrypt(filePath),
					"&name=",
					DESEncrypt.Encrypt(text2),
					"'"
				}));
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00024914 File Offset: 0x00022B14
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnEdit");
				LinkButton linkButton = (LinkButton)e.Row.FindControl("btnDel");
				LinkButton linkButton2 = (LinkButton)e.Row.FindControl("btnPrint");
				Label label = (Label)e.Row.FindControl("lblNoReceivers");
				HyperLink hyperLink2 = (HyperLink)e.Row.FindControl("btnViewReceipt");
				Guid gongwenId = new Guid(dataRowView["Id"].ToString());
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton2.CommandArgument = e.Row.RowIndex.ToString();
				DataSet receiptState = this.bll_gongwen_outer_view.GetReceiptState(gongwenId);
				if (receiptState != null && receiptState.Tables.Count > 0 && receiptState.Tables[0].Rows.Count > 0)
				{
					label.Visible = false;
					hyperLink2.Visible = true;
					hyperLink2.Text = receiptState.Tables[0].Rows[0]["readed"] + "/" + receiptState.Tables[0].Rows[0]["total"];
					return;
				}
				label.Visible = true;
				hyperLink2.Visible = false;
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00024AB0 File Offset: 0x00022CB0
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			int index = int.Parse(e.CommandArgument.ToString());
			Guid id = new Guid(this.gvInfo.DataKeys[index].Value.ToString());
			OA.BLL.OA_GongWen_Outer_NoAudit oa_GongWen_Outer_NoAudit = new OA.BLL.OA_GongWen_Outer_NoAudit();
			if (e.CommandName == "Del")
			{
				bool flag = oa_GongWen_Outer_NoAudit.Delete(id);
				if (flag)
				{
					MessageBox.ResponseScript(this, "showTips('true','删除成功！',1);");
				}
				else
				{
					MessageBox.ResponseScript(this, "showTips('false','删除失败！',2);");
				}
				this.BindData();
				return;
			}
			if (e.CommandName == "Print")
			{
				OA.Model.OA_GongWen_Outer_NoAudit model = oa_GongWen_Outer_NoAudit.GetModel(id);
				string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
				text += "/oa/gongwen/";
				string text2 = text + "/single/";
				string path = base.Server.MapPath(text);
				string path2 = base.Server.MapPath(text2);
				if (!Directory.Exists(path2))
				{
					Directory.CreateDirectory(path2);
				}
				else
				{
					Directory.GetFiles(path).ToList<string>().ForEach(new Action<string>(System.IO.File.Delete));
					Directory.GetFiles(path2).ToList<string>().ForEach(new Action<string>(System.IO.File.Delete));
				}
				this.Exprot(text2, model, true);
			}
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00024BFB File Offset: 0x00022DFB
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00024C03 File Offset: 0x00022E03
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x040002C9 RID: 713
		private OA.BLL.OA_GongWen_Outer_NoAudit_View bll_gongwen_outer_view = new OA.BLL.OA_GongWen_Outer_NoAudit_View();

		// Token: 0x040002CA RID: 714
		protected HtmlForm form1;

		// Token: 0x040002CB RID: 715
		protected DropDownList ddlSize;

		// Token: 0x040002CC RID: 716
		protected TextBox txtStart;

		// Token: 0x040002CD RID: 717
		protected TextBox txtEnd;

		// Token: 0x040002CE RID: 718
		protected TextBox txtKeyword;

		// Token: 0x040002CF RID: 719
		protected Button btnSearch;

		// Token: 0x040002D0 RID: 720
		protected HtmlInputButton btnAdd;

		// Token: 0x040002D1 RID: 721
		protected GridView gvInfo;

		// Token: 0x040002D2 RID: 722
		protected AspNetPager AspNetPager1;
	}
}
