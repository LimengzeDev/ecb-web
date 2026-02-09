using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace OA.Web.oa.Admin.GongWen
{
	// Token: 0x02000038 RID: 56
	public class OA_GongWen_OfficeCheck_edit : AdminCommonJC
	{
		// Token: 0x06000165 RID: 357 RVA: 0x00020C58 File Offset: 0x0001EE58
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.GongWenId);
			}
			this.Session["path"] = YunEdu.Common.CodeTable.GetDirectory(base.modelAreaUser.ColumnPath, base.UserName, YunEdu.Common.CodeTable.FileType.files);
			if (!base.IsPostBack && this.GongWenId != Guid.Empty)
			{
				this.Show();
			}
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00020CEC File Offset: 0x0001EEEC
		public void Show()
		{
			this.modelGongWen = this.bllGongWen.GetModel(this.GongWenId);
			if (this.modelGongWen != null)
			{
				this.txtTitle.Text = YunEdu.Common.StringHelper.ToHtml(this.modelGongWen.Title);
				this.txtGongWenNo.Text = YunEdu.Common.StringHelper.ToHtml(this.modelGongWen.GongWenNo);
				if (!string.IsNullOrEmpty(this.modelGongWen.GongWenNo))
				{
					this.txtGongWenNo.ReadOnly = true;
				}
				this.txtServiceUnit.Text = YunEdu.Common.StringHelper.ToHtml(this.modelGongWen.ServiceUnit);
				this.txtRange.Text = YunEdu.Common.StringHelper.ToHtml(this.modelGongWen.Range);
				this.txtProofing.Text = YunEdu.Common.StringHelper.ToHtml(this.modelGongWen.Proofing);
				this.txtNum.Text = YunEdu.Common.StringHelper.ToHtml(this.modelGongWen.Num);
				this.lblGongWenConent.Text = this.modelGongWen.GongWenConent;
				DataTable dataTable = YunEdu.Common.GetRecordByPageOrder.GetModel("dbo.OA_GongWen_View_Record V LEFT JOIN dbo.aspnet_Membership m ON v.Viewer=m.UserId", "m.UserId,m.CName,ViewerType", "GongWenId='" + this.GongWenId + "' ORDER BY ViewerType", null).Tables[0];
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				string text = "";
				string text2 = "";
				Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
				string text3 = "";
				string text4 = "";
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (Convert.ToInt32(dataRow["ViewerType"].ToString()) == Convert.ToInt32(CommonEnum.ViewerType.bangongshi) && !dictionary.ContainsKey(dataRow["UserId"].ToString()))
					{
						dictionary.Add(dataRow["UserId"].ToString(), dataRow["CName"].ToString());
						text = text + dataRow["UserId"].ToString() + ",";
						text2 = text2 + dataRow["CName"].ToString() + ",";
					}
					if (Convert.ToInt32(dataRow["ViewerType"].ToString()) == Convert.ToInt32(CommonEnum.ViewerType.zhusongren))
					{
						this.txtzhusong.Text = dataRow["CName"].ToString();
						this.hidzhusongren.Value = dataRow["UserId"].ToString();
					}
					if (Convert.ToInt32(dataRow["ViewerType"].ToString()) == Convert.ToInt32(CommonEnum.ViewerType.chaosongren) && !dictionary2.ContainsKey(dataRow["UserId"].ToString()))
					{
						dictionary2.Add(dataRow["UserId"].ToString(), dataRow["CName"].ToString());
						text3 = text3 + dataRow["UserId"].ToString() + ",";
						text4 = text4 + dataRow["CName"].ToString() + ",";
					}
				}
				if (text != "" && text2 != "")
				{
					this.txtjieshouren.Text = text2.Substring(0, text2.Length - 1);
					this.hidjieshouren.Value = text.Substring(0, text.Length - 1);
				}
				if (text3 != "" && text4 != "")
				{
					this.txtchaosong.Text = text4.Substring(0, text4.Length - 1);
					this.hidchaosongren.Value = text3.Substring(0, text3.Length - 1);
				}
				this.modelGongWenView = this.bllGongWenView.GetModel(this.modelGongWen.Id, CommonEnum.ViewerType.bangongshi, this.modelGongWen.LevelInside, new Guid(base.UserId), "LevelInside");
				if (this.modelGongWenView != null)
				{
					this.txtContents.Text = YunEdu.Common.StringHelper.ToHtml(this.modelGongWenView.Mark);
				}
				StringBuilder stringBuilder = new StringBuilder();
				DataSet list = new OA.BLL.OA_GongWen_Files_New().GetList("GongWenId='" + this.GongWenId + "'");
				foreach (object obj2 in list.Tables[0].Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					stringBuilder.Append("<dl>");
					stringBuilder.AppendFormat("<dt>{0} ", dataRow2["FileName"].ToString());
					stringBuilder.AppendFormat(" <a href=\"{0}\" target=_blank>下载</a></dt>", dataRow2["FilePath"].ToString());
					stringBuilder.Append("</dl>");
				}
				if (stringBuilder.Length == 0)
				{
					stringBuilder.Append("<dd><dl class=\"dl0\"><dt>暂无文件</dt></dl></dd>");
				}
				this.Literalflie.Text = stringBuilder.ToString();
			}
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00021258 File Offset: 0x0001F458
		protected void btnSave_Click(object sender, EventArgs e)
		{
			this.btnSave.Enabled = false;
			if (!string.IsNullOrEmpty(this.txtContents.Text.Trim()) && !string.IsNullOrEmpty(this.txtGongWenNo.Text.Trim()))
			{
				string mark = YunEdu.Common.StringHelper.ToText(this.txtContents.Text.Trim());
				try
				{
					this.modelGongWen = this.bllGongWen.GetModel(this.GongWenId);
					if (this.modelGongWen != null)
					{
						this.modelGongWenView = this.bllGongWenView.GetModel(this.modelGongWen.Id, CommonEnum.ViewerType.bangongshi, this.modelGongWen.LevelInside, new Guid(base.UserId), "LevelInside");
						if (this.modelGongWenView != null)
						{
							this.modelGongWenView.Mark = mark;
							this.modelGongWenView.CheckResult = new int?(1);
							this.modelGongWenView.IsRead = 1;
							this.modelGongWenView.IsOver = new int?(1);
							this.modelGongWenView.UpdateTime = new DateTime?(DateTime.Now);
							this.bllGongWenView.Update(this.modelGongWenView);
							if (this.modelGongWen.InsidenCode != Convert.ToInt32(CommonEnum.Inside.End).ToString())
							{
								if (this.bllGongWen.Exists(this.modelGongWen.Id, this.txtGongWenNo.Text.Trim(), base.modelAreaUser.ColumnID))
								{
									YunEdu.Common.MessageBox.ResponseScript(this.Page, " showMessage('btnSave', 'false', '文件号已存在！', 2);");
									return;
								}
								this.modelGongWen.GongWenNo = this.txtGongWenNo.Text.Trim();
								this.modelGongWen.InsidenCode = Convert.ToInt32(CommonEnum.Inside.End).ToString();
								this.bllGongWen.Update(this.modelGongWen);
								OA.Model.OA_GongWen_Operations oa_GongWen_Operations = new OA.Model.OA_GongWen_Operations();
								oa_GongWen_Operations.Id = Guid.NewGuid();
								oa_GongWen_Operations.ColumnId = base.modelAreaUser.ColumnID;
								oa_GongWen_Operations.ColumnPath = base.modelAreaUser.ColumnPath;
								oa_GongWen_Operations.GongWenId = this.GongWenId;
								oa_GongWen_Operations.KeyId = this.modelGongWenView.Id.ToString();
								oa_GongWen_Operations.OperationCode = Convert.ToInt32(CommonEnum.OperationCode_inside.qianfapass).ToString();
								oa_GongWen_Operations.Issued = false;
								oa_GongWen_Operations.CreateTime = DateTime.Now;
								oa_GongWen_Operations.Creator = new Guid(base.UserId);
								new OA.BLL.OA_GongWen_Operations().Add(oa_GongWen_Operations);
								try
								{
									QySendMessageApi qySendMessageApi = new QySendMessageApi();
									new YunEdu.BLL.aspnet_Modules_m();
									YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
									QyNewsMessage qyNewsMessage = new QyNewsMessage();
									QyArticlesNews qyArticlesNews = new QyArticlesNews();
									qyArticlesNews.title = "公文流转结束";
									qyArticlesNews.description = "你添加的公文\"" + this.modelGongWen.Title + "\"已流转结束，请查看！";
									qyArticlesNews.picurl = "http://" + base.Request.Url.Authority + "/m/images/gongwen.jpg";
									qyArticlesNews.url = string.Concat(new object[]
									{
										"http://",
										base.Request.Url.Authority,
										"/m/oa/gongwen/gongwen_view.html?category=yun&id=",
										this.modelGongWen.Id
									});
									qyNewsMessage.news.articles.Add(qyArticlesNews);
									qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.公文流转, "");
									qyNewsMessage.touser = aspnet_Users.GetUserName(this.modelGongWen.Creator);
									qyNewsMessage.toparty = null;
									qyNewsMessage.totag = null;
									qySendMessageApi.SendMessage(qyNewsMessage);
								}
								catch (Exception)
								{
								}
							}
						}
						YunEdu.Common.MessageBox.ResponseScript(this.Page, " showMessage('btnSave', 'true', '操作完成！', 1);");
					}
					return;
				}
				catch (Exception)
				{
					this.btnSave.Enabled = true;
					YunEdu.Common.MessageBox.ResponseScript(this.Page, " showMessage('btnSave', 'false', '操作失败！', 2);");
					return;
				}
			}
			this.btnSave.Enabled = true;
			YunEdu.Common.MessageBox.ResponseScript(this.Page, " showMessage('btnSave', 'false', '信息不全，请检查！', 2);");
		}

		// Token: 0x0400024D RID: 589
		public Guid GongWenId = Guid.Empty;

		// Token: 0x0400024E RID: 590
		private OA.Model.OA_GongWen_New modelGongWen = new OA.Model.OA_GongWen_New();

		// Token: 0x0400024F RID: 591
		private OA.BLL.OA_GongWen_New bllGongWen = new OA.BLL.OA_GongWen_New();

		// Token: 0x04000250 RID: 592
		private OA.Model.OA_GongWen_View_Record modelGongWenView = new OA.Model.OA_GongWen_View_Record();

		// Token: 0x04000251 RID: 593
		private OA.BLL.OA_GongWen_View_Record bllGongWenView = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x04000252 RID: 594
		private YunEdu.Model.UserInfos modelUserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x04000253 RID: 595
		private YunEdu.BLL.UserInfos bllUserInFo = new YunEdu.BLL.UserInfos();

		// Token: 0x04000254 RID: 596
		protected HtmlForm form1;

		// Token: 0x04000255 RID: 597
		protected TextBox txtTitle;

		// Token: 0x04000256 RID: 598
		protected TextBox txtGongWenNo;

		// Token: 0x04000257 RID: 599
		protected TextBox txtServiceUnit;

		// Token: 0x04000258 RID: 600
		protected TextBox txtjieshouren;

		// Token: 0x04000259 RID: 601
		protected HiddenField hidjieshouren;

		// Token: 0x0400025A RID: 602
		protected TextBox txtzhusong;

		// Token: 0x0400025B RID: 603
		protected HiddenField hidzhusongren;

		// Token: 0x0400025C RID: 604
		protected TextBox txtchaosong;

		// Token: 0x0400025D RID: 605
		protected HiddenField hidchaosongren;

		// Token: 0x0400025E RID: 606
		protected TextBox txtRange;

		// Token: 0x0400025F RID: 607
		protected TextBox txtProofing;

		// Token: 0x04000260 RID: 608
		protected TextBox txtNum;

		// Token: 0x04000261 RID: 609
		protected Literal Literalflie;

		// Token: 0x04000262 RID: 610
		protected Literal lblGongWenConent;

		// Token: 0x04000263 RID: 611
		protected TextBox txtContents;

		// Token: 0x04000264 RID: 612
		protected Button btnSave;
	}
}
