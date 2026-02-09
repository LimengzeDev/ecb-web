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
using YunEdu.Model;

namespace OA.Web.oa.Admin.GongWen
{
	// Token: 0x02000034 RID: 52
	public class OA_GongWen_Handle_list : AdminCommonJC
	{
		// Token: 0x0600013D RID: 317 RVA: 0x0001E40F File Offset: 0x0001C60F
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.Issued));
				this.ddlStatus.Items.RemoveAt(1);
				this.dataBind();
			}
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0001E448 File Offset: 0x0001C648
		public void dataBind()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlSize.SelectedValue);
			string text = "dbo.OA_GongWen_New g";
			string showField = "g.*";
			string orderField = "CreateTime desc";
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = YunEdu.Common.GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = YunEdu.Common.GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0001E4D4 File Offset: 0x0001C6D4
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(string.Concat(new string[]
			{
				"Id in (select GongWenId from OA_GongWen_View_Record where ViewerType='",
				Convert.ToInt32(CommonEnum.ViewerType.lingdao).ToString(),
				"' and Viewer='",
				base.UserId,
				"')"
			}));
			if (this.ddlStatus.SelectedValue != "-1")
			{
				stringBuilder.Append(" and IssuedCode='" + this.ddlStatus.SelectedValue + "'");
			}
			if (this.txtStart.Text.Trim() != "")
			{
				stringBuilder.Append(" and CreateTime >='" + this.txtStart.Text.Trim() + "'");
			}
			if (this.txtEnd.Text.Trim() != "")
			{
				stringBuilder.Append(" and CreateTime <='" + Convert.ToDateTime(this.txtEnd.Text.Trim()).AddDays(1.0) + "'");
			}
			if (this.txtKeyWord.Text.Trim().Length > 0)
			{
				if (this.ddlType.SelectedValue == "1")
				{
					stringBuilder.AppendFormat(" and ReciveNo like '{0}%'", YunEdu.Common.DataSecurity.FilteSQLStrAll(this.txtKeyWord.Text.Trim()));
				}
				if (this.ddlType.SelectedValue == "2")
				{
					stringBuilder.AppendFormat(" and ReciveTitle like '{0}%'", YunEdu.Common.DataSecurity.FilteSQLStrAll(this.txtKeyWord.Text.Trim()));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0001E690 File Offset: 0x0001C890
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.modelGongWen = this.bllGongWen.GetModel(new Guid(dataRowView["ID"].ToString()));
				if (this.modelGongWen != null)
				{
					this.modelship = this.bllship.GetModel(this.modelGongWen.Creator);
					if (this.modelship != null)
					{
						Label label = (Label)e.Row.FindControl("lblCreator");
						label.Text = this.modelship.CName;
					}
					Label label2 = (Label)e.Row.FindControl("lblStatus");
					label2.Text = CommonEnum.GetIssuedDescription(this.modelGongWen.IssuedCode.ToString());
					HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnEdit");
					if (!this.bllGongWenView.Exists(string.Concat(new object[]
					{
						"GongWenId='",
						this.modelGongWen.Id,
						"' AND Viewer='",
						base.UserId,
						"' AND ViewerType='",
						Convert.ToInt32(CommonEnum.ViewerType.lingdao),
						"' AND IsRead=1"
					})))
					{
						hyperLink.Visible = true;
						return;
					}
					hyperLink.Visible = false;
				}
			}
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0001E803 File Offset: 0x0001CA03
		public string GetCNameLast(Guid gongwenId, CommonEnum.ViewerType viewType, string Code)
		{
			return this.bllGongWenView.GetNameStringLast(gongwenId, viewType, Code);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0001E813 File Offset: 0x0001CA13
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.dataBind();
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0001E81B File Offset: 0x0001CA1B
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.dataBind();
		}

		// Token: 0x06000144 RID: 324 RVA: 0x0001E824 File Offset: 0x0001CA24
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
					OA.Model.OA_GongWen_New model = this.bllGongWen.GetModel(id);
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
				string text4 = DateTime.Now.ToString("yyyy-MM-dd") + " 公文.zip";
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

		// Token: 0x06000145 RID: 325 RVA: 0x0001EA7C File Offset: 0x0001CC7C
		private void ExprotPurchase(string filePath, OA.Model.OA_GongWen_New model, bool download = false)
		{
			string xmlPath = base.Server.MapPath("/oa/Admin/template/GongWenInsend.xml");
			WordMLHelper wordMLHelper = new WordMLHelper();
			wordMLHelper.CreateXmlDom(xmlPath);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			this.bll_users.GetCName(model.Creator);
			dictionary.Add("RecivaUnit", YunEdu.Common.StringHelper.ToHtml(model.ReciveUnit));
			dictionary.Add("ReciVeNo", YunEdu.Common.StringHelper.ToHtml(model.ReciveNo));
			dictionary.Add("Title", YunEdu.Common.StringHelper.ToHtml(model.Title));
			DataTable dataTable = this.bllGongWenView.GetList("dbo.OA_GongWen_View_Record V LEFT  JOIN dbo.OA_GongWen_Operations O ON v.Id=o.KeyId", "*", string.Concat(new object[]
			{
				"V.GongWenId='",
				model.Id,
				"' AND ViewerType >='",
				Convert.ToInt32(CommonEnum.ViewerType.nibanren),
				"'AND V.Id IN (SELECT KeyId FROM OA_GongWen_Operations WHERE GongWenId='",
				model.Id,
				"' AND Issued=1  )"
			})).Tables[0];
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				CommonEnum.ViewerType viewerType = (CommonEnum.ViewerType)Enum.Parse(typeof(CommonEnum.ViewerType), dataRow["ViewerType"].ToString());
				string value = "";
				if (!string.IsNullOrEmpty(dataRow["Mark"].ToString()))
				{
					value = YunEdu.Common.StringHelper.ToHtml(dataRow["Mark"].ToString());
				}
				switch (viewerType)
				{
				case CommonEnum.ViewerType.nibanren:
					dictionary.Add("NiBanYiJian", value);
					flag = true;
					break;
				case CommonEnum.ViewerType.lingdao:
					if (dataRow["Viewer"].ToString() == base.UserId.ToString())
					{
						dictionary.Add("LingDaoPiShi", value);
						flag2 = true;
					}
					break;
				case CommonEnum.ViewerType.pibanren:
					if (dataRow["Creator"].ToString() == base.UserId.ToString())
					{
						dictionary.Add("BanLiQingKuang", value);
						flag3 = true;
					}
					break;
				case CommonEnum.ViewerType.banliren:
					if (dataRow["Creator"].ToString() == base.UserId.ToString())
					{
						dictionary.Add("PiBanYiJian", value);
						flag4 = true;
					}
					break;
				}
			}
			if (!flag)
			{
				dictionary.Add("NiBanYiJian", "");
			}
			if (!flag2)
			{
				dictionary.Add("LingDaoPiShi", "");
			}
			if (!flag3)
			{
				dictionary.Add("BanLiQingKuang", "");
			}
			if (!flag4)
			{
				dictionary.Add("PiBanYiJian", "");
			}
			wordMLHelper.ReplaceNodeText(dictionary);
			string text = (model.Title.Length > 50) ? (model.Title.Substring(0, 50) + ".doc") : (model.Title + ".doc");
			filePath = filePath + "/" + text;
			wordMLHelper.Save(base.Server.MapPath(filePath));
			if (download)
			{
				YunEdu.Common.MessageBox.ResponseScript(this, string.Concat(new string[]
				{
					"window.location.href='/admin/download.aspx?path=",
					DESEncrypt.Encrypt(filePath),
					"&name=",
					DESEncrypt.Encrypt(text),
					"'"
				}));
			}
		}

		// Token: 0x04000209 RID: 521
		private OA.Model.OA_GongWen_New modelGongWen = new OA.Model.OA_GongWen_New();

		// Token: 0x0400020A RID: 522
		private OA.BLL.OA_GongWen_New bllGongWen = new OA.BLL.OA_GongWen_New();

		// Token: 0x0400020B RID: 523
		private OA.Model.OA_GongWen_View_Record modelGongWenView = new OA.Model.OA_GongWen_View_Record();

		// Token: 0x0400020C RID: 524
		private OA.BLL.OA_GongWen_View_Record bllGongWenView = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x0400020D RID: 525
		private YunEdu.Model.aspnet_Membership modelship = new YunEdu.Model.aspnet_Membership();

		// Token: 0x0400020E RID: 526
		private YunEdu.BLL.aspnet_Membership bllship = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x0400020F RID: 527
		private OA.BLL.OA_GongWen_Operations bll_operations = new OA.BLL.OA_GongWen_Operations();

		// Token: 0x04000210 RID: 528
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000211 RID: 529
		private OA.BLL.OA_GongWen_Files_New bll_gongwen_file = new OA.BLL.OA_GongWen_Files_New();

		// Token: 0x04000212 RID: 530
		protected HtmlForm form1;

		// Token: 0x04000213 RID: 531
		protected DropDownList ddlSize;

		// Token: 0x04000214 RID: 532
		protected DropDownList ddlStatus;

		// Token: 0x04000215 RID: 533
		protected TextBox txtStart;

		// Token: 0x04000216 RID: 534
		protected TextBox txtEnd;

		// Token: 0x04000217 RID: 535
		protected DropDownList ddlType;

		// Token: 0x04000218 RID: 536
		protected TextBox txtKeyWord;

		// Token: 0x04000219 RID: 537
		protected Button btnSearch;

		// Token: 0x0400021A RID: 538
		protected Button btnPrint;

		// Token: 0x0400021B RID: 539
		protected GridView gvInfo;

		// Token: 0x0400021C RID: 540
		protected AspNetPager AspNetPager1;
	}
}
