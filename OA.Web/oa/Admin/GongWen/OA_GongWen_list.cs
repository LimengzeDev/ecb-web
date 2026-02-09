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
	// Token: 0x02000037 RID: 55
	public class OA_GongWen_list : AdminCommonJC
	{
		// Token: 0x0600015B RID: 347 RVA: 0x0001FDBA File Offset: 0x0001DFBA
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.Inside));
				this.BindData();
			}
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0001FDE0 File Offset: 0x0001DFE0
		private void BindData()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlSize.SelectedValue);
			string text = "OA_GongWen_New a left join aspnet_Membership b on a.Creator=b.UserId";
			string showField = "a.*,b.CName";
			string orderField = "a.CreateTime DESC";
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = YunEdu.Common.GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = YunEdu.Common.GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0001FE6C File Offset: 0x0001E06C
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
			if (this.ddlStatus.SelectedValue != "-1")
			{
				stringBuilder.Append(" and a.InsidenCode=" + this.ddlStatus.SelectedValue);
			}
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
				stringBuilder.AppendFormat(" and (a.Title like '%{0}%' or a.GongWenNo like '%{0}%')", YunEdu.Common.DataSecurity.FilteSQLStrAll(this.txtKeyword.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0001FFFC File Offset: 0x0001E1FC
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnEdit");
				HyperLink hyperLink2 = (HyperLink)e.Row.FindControl("btnIssued");
				LinkButton linkButton = (LinkButton)e.Row.FindControl("btnDel");
				LinkButton linkButton2 = (LinkButton)e.Row.FindControl("btnPrint");
				Label label = (Label)e.Row.FindControl("lblChecker");
				Label label2 = (Label)e.Row.FindControl("lblMainReciver");
				Label label3 = (Label)e.Row.FindControl("lblOtherReciver");
				Label label4 = (Label)e.Row.FindControl("lblQianFa");
				Label label5 = (Label)e.Row.FindControl("lblStatus");
				string text = (dataRowView["InsidenCode"] != null) ? dataRowView["InsidenCode"].ToString() : "";
				bool flag = false;
				if (dataRowView["Issued"] != null && dataRowView["Issued"].ToString() != "")
				{
					flag = (dataRowView["Issued"].ToString() == "1" || dataRowView["Issued"].ToString().ToLower() == "true");
				}
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton2.CommandArgument = e.Row.RowIndex.ToString();
				label.Text = this.bll_view_record.GetViewerInfoStrLast(new Guid(dataRowView["Id"].ToString()), CommonEnum.ViewerType.hegaoren, true)[0];
				label.Attributes["title"] = label.Text;
				label2.Text = this.bll_view_record.GetViewerInfoStrLast(new Guid(dataRowView["Id"].ToString()), CommonEnum.ViewerType.zhusongren, true)[0];
				label2.Attributes["title"] = label2.Text;
				label3.Text = this.bll_view_record.GetViewerInfoStrLast(new Guid(dataRowView["Id"].ToString()), CommonEnum.ViewerType.chaosongren, true)[0];
				label3.Attributes["title"] = label3.Text;
				if (text == 4.ToString() || text == 5.ToString() || text == 3.ToString())
				{
					label4.Text = this.bll_view_record.GetViewerInfoStrLast(new Guid(dataRowView["Id"].ToString()), CommonEnum.ViewerType.qianfa, true)[0];
					label4.Attributes["title"] = label4.Text;
				}
				label5.Text = CommonEnum.GetInsideDescription(text);
				if (flag)
				{
					hyperLink.Visible = false;
					linkButton2.Visible = true;
					return;
				}
				if (text == 1.ToString())
				{
					int num = 0;
					if (dataRowView["LevelInside"] != null && dataRowView["LevelInside"].ToString() != "")
					{
						int.TryParse(dataRowView["LevelInside"].ToString(), out num);
					}
					if (num > 1)
					{
						hyperLink.Visible = false;
						return;
					}
					hyperLink.Visible = true;
					linkButton.Visible = true;
					return;
				}
				else
				{
					if (text == 2.ToString())
					{
						hyperLink.Visible = true;
						linkButton.Visible = true;
						return;
					}
					hyperLink.Visible = false;
					if (text == 5.ToString())
					{
						hyperLink2.Visible = true;
						linkButton2.Visible = true;
					}
				}
			}
		}

		// Token: 0x0600015F RID: 351 RVA: 0x000203E8 File Offset: 0x0001E5E8
		protected void btnPrint_Click(object sender, EventArgs e)
		{
			List<OA.Model.OA_GongWen_New> list = new List<OA.Model.OA_GongWen_New>();
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
					OA.Model.OA_GongWen_New model = this.bll_gongwen.GetModel(id);
					if (model != null)
					{
						list.Add(model);
					}
				}
			}
			if (list.Count == 0)
			{
				YunEdu.Common.MessageBox.ResponseScript(this, "showTips('false','请选择要打印的公文！',0);");
				return;
			}
			string text = YunEdu.Common.CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, YunEdu.Common.CodeTable.FileType.files);
			text += "/oa/gongwen/";
			string text2 = text + "/single/";
			string path = base.Server.MapPath(text);
			string text3 = base.Server.MapPath(text2);
			if (!Directory.Exists(text3))
			{
				Directory.CreateDirectory(text3);
			}
			else
			{
				Directory.GetFiles(path).ToList<string>().ForEach(new Action<string>(System.IO.File.Delete));
				Directory.GetFiles(text3).ToList<string>().ForEach(new Action<string>(System.IO.File.Delete));
			}
			bool flag = list.Count == 1;
			foreach (OA.Model.OA_GongWen_New model2 in list)
			{
				this.ExprotPurchase(text2, model2, flag);
			}
			if (!flag)
			{
				string text4 = DateTime.Now.ToString("yyyy-MM-dd") + "公文.zip";
				string text5 = text + "/" + text4;
				ZipHelper.PackFiles(base.Server.MapPath(text5), text3);
				YunEdu.Common.MessageBox.ResponseScript(this, string.Concat(new string[]
				{
					"window.location.href='/admin/download.aspx?path=",
					DESEncrypt.Encrypt(text5),
					"&name=",
					DESEncrypt.Encrypt(text4),
					"'"
				}));
			}
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00020640 File Offset: 0x0001E840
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
			OA.Model.OA_GongWen_View_Record viewer = this.bll_view_record.GetViewer(model.Id, CommonEnum.ViewerType.hegaoren, true);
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
			OA.Model.OA_GongWen_View_Record viewer2 = this.bll_view_record.GetViewer(model.Id, CommonEnum.ViewerType.qianfa, true);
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
			dictionary.Add("ZhuSong", this.bll_view_record.GetViewerInfoStrLast(model.Id, CommonEnum.ViewerType.zhusongren, true)[0]);
			dictionary.Add("ChaoSong", this.bll_view_record.GetViewerInfoStrLast(model.Id, CommonEnum.ViewerType.chaosongren, true)[0]);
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

		// Token: 0x06000161 RID: 353 RVA: 0x00020AC4 File Offset: 0x0001ECC4
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00020ACC File Offset: 0x0001ECCC
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00020AD4 File Offset: 0x0001ECD4
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			int index = int.Parse(e.CommandArgument.ToString());
			Guid id = new Guid(this.gvInfo.DataKeys[index].Value.ToString());
			if (e.CommandName == "Del")
			{
				bool flag = this.bll_gongwen.Delete(id);
				if (flag)
				{
					YunEdu.Common.MessageBox.ResponseScript(this, "showTips('true','删除成功！',1);");
				}
				else
				{
					YunEdu.Common.MessageBox.ResponseScript(this, "showTips('false','删除失败！',2);");
				}
				this.BindData();
				return;
			}
			if (e.CommandName == "Print")
			{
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

		// Token: 0x0400023F RID: 575
		private OA.BLL.OA_GongWen_New bll_gongwen = new OA.BLL.OA_GongWen_New();

		// Token: 0x04000240 RID: 576
		private OA.BLL.OA_GongWen_View_Record bll_view_record = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x04000241 RID: 577
		private OA.BLL.OA_GongWen_Files_New bll_gongwen_file = new OA.BLL.OA_GongWen_Files_New();

		// Token: 0x04000242 RID: 578
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000243 RID: 579
		protected HtmlForm form1;

		// Token: 0x04000244 RID: 580
		protected DropDownList ddlSize;

		// Token: 0x04000245 RID: 581
		protected DropDownList ddlStatus;

		// Token: 0x04000246 RID: 582
		protected TextBox txtStart;

		// Token: 0x04000247 RID: 583
		protected TextBox txtEnd;

		// Token: 0x04000248 RID: 584
		protected TextBox txtKeyword;

		// Token: 0x04000249 RID: 585
		protected Button btnSearch;

		// Token: 0x0400024A RID: 586
		protected HtmlInputButton btnAdd;

		// Token: 0x0400024B RID: 587
		protected GridView gvInfo;

		// Token: 0x0400024C RID: 588
		protected AspNetPager AspNetPager1;
	}
}
