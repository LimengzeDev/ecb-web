using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace OA.Web.oa.Admin.GongWen
{
	// Token: 0x0200004E RID: 78
	public class OA_GongWen_view_list : AdminCommonJC
	{
		// Token: 0x060001FC RID: 508 RVA: 0x0002A94B File Offset: 0x00028B4B
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.Inside));
				this.Bind();
			}
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0002A970 File Offset: 0x00028B70
		private void Bind()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlSize.SelectedValue);
			string text = "OA_GongWen_New a LEFT JOIN aspnet_Membership b ON a.Creator = b.UserId";
			string showField = "a.*,b.CName";
			string orderField = "a.CreateTime DESC";
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = YunEdu.Common.GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = YunEdu.Common.GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0002A9FC File Offset: 0x00028BFC
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("a.ColumnID='" + base.modelAreaUser.ColumnID + "'");
			if (this.chkRelationMySelf.Checked)
			{
				stringBuilder.AppendFormat("  AND (a.Creator='{0}' or EXISTS(SELECT * FROM OA_GongWen_View_Record WHERE GongWenId = a.Id and Viewer='{0}')) ", base.UserId);
			}
			if (this.ddlstyle.SelectedValue == "2" && !string.IsNullOrEmpty(this.txtbox.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and charindex('{0}',Title)>0 ", YunEdu.Common.DataSecurity.FilteSQLStrAll(this.txtbox.Text.Trim()));
			}
			if (this.ddlstyle.SelectedValue == "1" && !string.IsNullOrEmpty(this.txtbox.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and charindex('{0}',GongWenNo)>0 ", YunEdu.Common.DataSecurity.FilteSQLStrAll(this.txtbox.Text.Trim()));
			}
			if (this.ddlType.SelectedValue == "1")
			{
				if (this.ddlStatus.SelectedValue != "-1")
				{
					stringBuilder.Append(" and InsidenCode='" + this.ddlStatus.SelectedValue + "'");
				}
			}
			else
			{
				stringBuilder.Append(" and Issued=1");
				if (this.ddlStatus.SelectedValue != "-1")
				{
					stringBuilder.Append(" and IssuedCode='" + this.ddlStatus.SelectedValue + "'");
				}
			}
			if (this.txtStart.Text != "")
			{
				DateTime minValue = DateTime.MinValue;
				if (DateTime.TryParse(this.txtStart.Text.Trim(), out minValue) || minValue < DateTime.Now.AddDays(1.0))
				{
					stringBuilder.Append(" and '" + minValue + "'  < CreateTime   ");
				}
			}
			if (this.txtEnd.Text != "")
			{
				DateTime minValue2 = DateTime.MinValue;
				if (DateTime.TryParse(this.txtEnd.Text.Trim(), out minValue2) || minValue2 < DateTime.Now.AddDays(1.0))
				{
					stringBuilder.Append(" and CreateTime < '" + minValue2.AddDays(1.0) + "' ");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0002AC78 File Offset: 0x00028E78
		private void ExprotPurchase(string filePath, OA.Model.OA_GongWen_New model, bool download = false)
		{
			string xmlPath = base.Server.MapPath("/oa/Admin/template/GongWenInside.xml");
			WordMLHelper wordMLHelper = new WordMLHelper();
			wordMLHelper.CreateXmlDom(xmlPath);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string cname = this.bll_users.GetCName(model.Creator);
			dictionary.Add("Title", YunEdu.Common.StringHelper.ToHtml(model.Title));
			dictionary.Add("GongWenNo", YunEdu.Common.StringHelper.ToHtml(model.GongWenNo));
			dictionary.Add("Creator", cname);
			dictionary.Add("CreatTime", model.CreateTime.ToString("yyyy年MM月dd日"));
			OA.Model.OA_GongWen_View_Record viewer = this.bll_gongwen_record.GetViewer(model.Id, CommonEnum.ViewerType.hegaoren, true);
			if (viewer != null)
			{
				dictionary.Add("HeGaoRen", this.bll_users.GetCName(viewer.Viewer));
				dictionary.Add("HeGaoTime", (viewer.UpdateTime != null) ? viewer.UpdateTime.Value.ToString("yyyy年MM月dd日") : "    年  月  日");
			}
			else
			{
				dictionary.Add("HeGaoRen", "");
				dictionary.Add("HeGaoTime", "    年  月  日");
			}
			OA.Model.OA_GongWen_View_Record viewer2 = this.bll_gongwen_record.GetViewer(model.Id, CommonEnum.ViewerType.qianfa, true);
			if (viewer2 != null)
			{
				dictionary.Add("QFUser", this.bll_users.GetCName(viewer2.Viewer));
				dictionary.Add("QFTime", (viewer2.UpdateTime != null) ? viewer2.UpdateTime.Value.ToString("yyyy年MM月dd日") : "    年  月  日");
			}
			else
			{
				dictionary.Add("QFUser", "");
				dictionary.Add("QFTime", "    年  月  日");
			}
			dictionary.Add("ZhuSong", this.bll_gongwen_record.GetViewerInfoStrLast(model.Id, CommonEnum.ViewerType.zhusongren, true)[0]);
			dictionary.Add("ChaoSong", this.bll_gongwen_record.GetViewerInfoStrLast(model.Id, CommonEnum.ViewerType.chaosongren, true)[0]);
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			DataSet list = this.bll_gongwen_file.GetList("GongWenId='" + model.Id + "'");
			if (list.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow row = (DataRow)obj;
					OA.Model.OA_GongWen_Files_New oa_GongWen_Files_New = this.bll_gongwen_file.DataRowToModel(row);
					dictionary2[oa_GongWen_Files_New.FilePath] = oa_GongWen_Files_New.FileName + oa_GongWen_Files_New.FilePath.Substring(oa_GongWen_Files_New.FilePath.LastIndexOf('.'));
				}
			}
			dictionary.Add("Files", string.Join("\n", dictionary2.Values));
			dictionary.Add("Range", YunEdu.Common.StringHelper.ToHtml(model.Range));
			dictionary.Add("Proofing", "校对：" + YunEdu.Common.StringHelper.ToHtml(model.Proofing));
			dictionary.Add("Num", "份数：" + YunEdu.Common.StringHelper.ToHtml(model.Num));
			dictionary.Add("ServiceUnit", model.ServiceUnit);
			dictionary.Add("DeliveryTime", (model.DeliveryTime != null) ? ("发文时间：             " + model.DeliveryTime.Value.ToString("yyyy年MM月dd日")) : "发文时间：       年  月  日");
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
				YunEdu.Common.MessageBox.ResponseScript(this, string.Concat(new string[]
				{
					"window.location.href='/admin/download.aspx?path=",
					DESEncrypt.Encrypt(filePath),
					"&name=",
					DESEncrypt.Encrypt(text2),
					"'"
				}));
			}
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0002B0FC File Offset: 0x000292FC
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				LinkButton linkButton = (LinkButton)e.Row.FindControl("btnPrint");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				Label label = (Label)e.Row.FindControl("lblhegaoren");
				Label label2 = (Label)e.Row.FindControl("lblqianfauser");
				Label label3 = (Label)e.Row.FindControl("lblMainReciver");
				Label label4 = (Label)e.Row.FindControl("lblOtherReciver");
				Label label5 = (Label)e.Row.FindControl("lblStatus");
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnEdit");
				this.model_gongwen = this.bll_gongwen.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_gongwen != null)
				{
					string value = (dataRowView["InsidenCode"] != null) ? dataRowView["InsidenCode"].ToString() : "";
					int.Parse(dataRowView["LevelInside"].ToString());
					label5.Text = CommonEnum.GetInsideDescription(value);
					label.Text = this.bll_gongwen_record.GetNameStringLast(new Guid(dataRowView["Id"].ToString()), CommonEnum.ViewerType.hegaoren, "LevelInside");
					label.Attributes["title"] = label.Text;
					label3.Text = this.bll_gongwen_record.GetNameStringLast(new Guid(dataRowView["Id"].ToString()), CommonEnum.ViewerType.zhusongren, "LevelInside");
					label3.Attributes["title"] = label3.Text;
					label4.Text = this.bll_gongwen_record.GetNameStringLast(new Guid(dataRowView["Id"].ToString()), CommonEnum.ViewerType.chaosongren, "LevelInside");
					label4.Attributes["title"] = label4.Text;
					if (this.model_gongwen.InsidenCode == Convert.ToString(4) || this.model_gongwen.InsidenCode == Convert.ToString(5))
					{
						label2.Text = this.bll_gongwen_record.GetNameStringLast(new Guid(dataRowView["Id"].ToString()), CommonEnum.ViewerType.qianfa, "LevelInside");
						label2.Attributes["title"] = label2.Text;
					}
					if (this.model_gongwen.Issued)
					{
						linkButton.Visible = true;
						return;
					}
					if (this.model_gongwen.InsidenCode == 5.ToString())
					{
						linkButton.Visible = true;
					}
				}
			}
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0002B3D3 File Offset: 0x000295D3
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0002B3DB File Offset: 0x000295DB
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0002B3E3 File Offset: 0x000295E3
		protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0002B3EC File Offset: 0x000295EC
		protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.ddlType.SelectedValue == "1")
			{
				CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.Inside));
			}
			else
			{
				CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.Issued));
			}
			this.Bind();
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0002B444 File Offset: 0x00029644
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Print")
			{
				int index = int.Parse(e.CommandArgument.ToString());
				Guid id = new Guid(this.gvInfo.DataKeys[index].Value.ToString());
				OA.Model.OA_GongWen_New model = this.bll_gongwen.GetModel(id);
				string text = YunEdu.Common.CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, YunEdu.Common.CodeTable.FileType.files);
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
				this.ExprotPurchase(text2, model, true);
			}
		}

		// Token: 0x040003A6 RID: 934
		private OA.Model.OA_GongWen_New model_gongwen = new OA.Model.OA_GongWen_New();

		// Token: 0x040003A7 RID: 935
		private OA.BLL.OA_GongWen_New bll_gongwen = new OA.BLL.OA_GongWen_New();

		// Token: 0x040003A8 RID: 936
		private OA.BLL.OA_GongWen_Files_New bll_gongwen_file = new OA.BLL.OA_GongWen_Files_New();

		// Token: 0x040003A9 RID: 937
		private OA.Model.OA_GongWen_View_Record model_gongwen_record = new OA.Model.OA_GongWen_View_Record();

		// Token: 0x040003AA RID: 938
		private OA.BLL.OA_GongWen_View_Record bll_gongwen_record = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x040003AB RID: 939
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();

		// Token: 0x040003AC RID: 940
		protected HtmlForm form1;

		// Token: 0x040003AD RID: 941
		protected Panel PnlButtons;

		// Token: 0x040003AE RID: 942
		protected DropDownList ddlSize;

		// Token: 0x040003AF RID: 943
		protected DropDownList ddlType;

		// Token: 0x040003B0 RID: 944
		protected DropDownList ddlStatus;

		// Token: 0x040003B1 RID: 945
		protected Label Label2;

		// Token: 0x040003B2 RID: 946
		protected TextBox txtStart;

		// Token: 0x040003B3 RID: 947
		protected TextBox txtEnd;

		// Token: 0x040003B4 RID: 948
		protected DropDownList ddlstyle;

		// Token: 0x040003B5 RID: 949
		protected TextBox txtbox;

		// Token: 0x040003B6 RID: 950
		protected Button btnSearch;

		// Token: 0x040003B7 RID: 951
		protected CheckBox chkRelationMySelf;

		// Token: 0x040003B8 RID: 952
		protected GridView gvInfo;

		// Token: 0x040003B9 RID: 953
		protected AspNetPager AspNetPager1;
	}
}
