using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using OA.BLL;
using OA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace OA.Web.oa.Admin.GongWen
{
	// Token: 0x02000043 RID: 67
	public class OA_GongWen_Outer_NoAudit_Receive : AdminCommonJC
	{
		// Token: 0x060001B4 RID: 436 RVA: 0x00025870 File Offset: 0x00023A70
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.GongWenId);
			}
			this.Session["path"] = CodeTable.GetDirectory(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
			if (!base.IsPostBack && this.GongWenId != Guid.Empty)
			{
				this.Show();
			}
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00025904 File Offset: 0x00023B04
		public void Show()
		{
			this.model_gongwen_outer = this.bll_gongwen_outer.GetModel(this.GongWenId);
			if (this.model_gongwen_outer != null)
			{
				this.txtTitle.Text = StringHelper.ToHtml(this.model_gongwen_outer.Title);
				this.txtGongWenNo.Text = StringHelper.ToHtml(this.model_gongwen_outer.ReciveNo);
				this.txtServiceUnit.Text = StringHelper.ToHtml(this.model_gongwen_outer.ReciveUnit);
				this.txtContents.Text = this.model_gongwen_outer.Content;
				StringBuilder stringBuilder = new StringBuilder();
				new List<OA_UploadFile_Info>();
				DataSet list = this.bll_gongwen_outer_file.GetList("GongWenId='" + this.model_gongwen_outer.Id + "'");
				if (list.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("<dl>");
						stringBuilder.AppendFormat("<dt>{0} ", dataRow["FileName"].ToString() + "." + dataRow["FilePath"].ToString().Split(new char[]
						{
							'.'
						}).Last<string>());
						stringBuilder.AppendFormat(" <a href=\"{0}\" target=_blank>下载</a></dt>", dataRow["FilePath"].ToString());
						stringBuilder.Append("</dl>");
					}
				}
				if (stringBuilder.Length == 0)
				{
					stringBuilder.Append("<dd><dl class=\"dl0\"><dt>暂无文件</dt></dl></dd>");
				}
				this.litFiles.Text = stringBuilder.ToString();
				if (this.model_gongwen_outer.IsNeedReceipt == 1)
				{
					this.trMark.Visible = true;
				}
				else
				{
					this.trMark.Visible = false;
				}
				if (this.model_gongwen_outer.IsAllowForwarding == 1)
				{
					this.trForward.Visible = true;
				}
				else
				{
					this.trForward.Visible = false;
				}
				if (this.model_gongwen_outer.IsNeedReceipt == 1 || this.model_gongwen_outer.IsAllowForwarding == 1)
				{
					this.btnSave.Visible = true;
				}
				else
				{
					this.btnSave.Visible = false;
				}
				if (this.model_gongwen_outer.IsNeedReceipt == 0 && this.model_gongwen_outer.IsAllowForwarding == 0)
				{
					OA.Model.OA_GongWen_Outer_NoAudit_View viewers = this.bll_gongwen_outer_view.GetViewers(this.model_gongwen_outer.Id, new Guid(base.UserId));
					if (viewers.IsRead == 0)
					{
						viewers.IsRead = 1;
						viewers.ReadTime = new DateTime?(DateTime.Now);
						viewers.UpdateTime = new DateTime?(DateTime.Now);
						this.bll_gongwen_outer_view.Update(viewers);
						this._needFresh = "1";
					}
				}
			}
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00025BFC File Offset: 0x00023DFC
		private List<OA.Model.OA_GongWen_Outer_NoAudit_View> GetViewers()
		{
			string value = string.Empty;
			List<OA.Model.OA_GongWen_Outer_NoAudit_View> list = new List<OA.Model.OA_GongWen_Outer_NoAudit_View>();
			if (!string.IsNullOrEmpty(this.hidpibanren.Value))
			{
				value = "[" + this.hidpibanren.Value.TrimEnd(new char[]
				{
					','
				}) + "]";
				List<Reciver> list2 = JsonConvert.DeserializeObject<List<Reciver>>(value);
				foreach (Reciver reciver in list2)
				{
					YunEdu.Model.aspnet_Membership model = this.bll_membership.GetModel(new Guid(reciver.UserId));
					if (model != null)
					{
						list.Add(new OA.Model.OA_GongWen_Outer_NoAudit_View
						{
							ColumnId = model.ColumnID,
							ColumnPath = model.ColumnPath,
							Viewer = model.UserId,
							IsRead = 0,
							CreatTime = DateTime.Now,
							Creator = new Guid(base.UserId)
						});
					}
				}
			}
			return list;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00025D20 File Offset: 0x00023F20
		protected void btnSave_Click(object sender, EventArgs e)
		{
			this.btnSave.Enabled = false;
			if (!string.IsNullOrEmpty(this.txtMark.Text.Trim()))
			{
				string mark = StringHelper.ToText(this.txtMark.Text.Trim());
				try
				{
					this.model_gongwen_outer = this.bll_gongwen_outer.GetModel(this.GongWenId);
					if (this.model_gongwen_outer != null)
					{
						this.model_gongwen_outer_view = this.bll_gongwen_outer_view.GetViewers(this.model_gongwen_outer.Id, new Guid(base.UserId));
						if (this.model_gongwen_outer_view != null)
						{
							this.model_gongwen_outer_view.Mark = mark;
							this.model_gongwen_outer_view.IsRead = 1;
							this.model_gongwen_outer_view.ReadTime = new DateTime?(DateTime.Now);
							this.model_gongwen_outer_view.UpdateTime = this.model_gongwen_outer_view.ReadTime;
							bool flag = this.bll_gongwen_outer_view.Update(this.model_gongwen_outer_view);
							List<OA.Model.OA_GongWen_Outer_NoAudit_View> viewers = this.GetViewers();
							if (viewers.Count > 0)
							{
								foreach (OA.Model.OA_GongWen_Outer_NoAudit_View oa_GongWen_Outer_NoAudit_View in viewers)
								{
									oa_GongWen_Outer_NoAudit_View.GongWenId = this.model_gongwen_outer_view.GongWenId;
									this.bll_gongwen_outer_view.Add(oa_GongWen_Outer_NoAudit_View);
								}
							}
							if (flag)
							{
								this.SendMessage(this.model_gongwen_outer, viewers);
							}
						}
						MessageBox.ResponseScript(this.Page, " showMessage('btnSave', 'true', '签收完成！', 1);");
					}
					else
					{
						this.btnSave.Enabled = true;
						MessageBox.ResponseScript(this.Page, " showMessage('btnSave', 'false', '未找到公文信息！', 2);");
					}
					return;
				}
				catch (Exception)
				{
					this.btnSave.Enabled = true;
					MessageBox.ResponseScript(this.Page, " showMessage('btnSave', 'false', '签收失败！', 2);");
					return;
				}
			}
			this.btnSave.Enabled = true;
			MessageBox.ResponseScript(this.Page, " showMessage('btnSave', 'false', '信息不全，请检查！', 2);");
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00025F1C File Offset: 0x0002411C
		private void SendMessage(OA.Model.OA_GongWen_Outer_NoAudit model, List<OA.Model.OA_GongWen_Outer_NoAudit_View> users)
		{
			try
			{
				QySendMessageApi qySendMessageApi = new QySendMessageApi();
				YunEdu.BLL.aspnet_Modules_m aspnet_Modules_m = new YunEdu.BLL.aspnet_Modules_m();
				YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
				string text = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_outer_noaudit_receive_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
				string text2 = string.Empty;
				int num = 0;
				foreach (OA.Model.OA_GongWen_Outer_NoAudit_View oa_GongWen_Outer_NoAudit_View in users)
				{
					num++;
					text2 = text2 + aspnet_Users.GetUserName(oa_GongWen_Outer_NoAudit_View.Viewer) + "|";
					if (num % 100 == 0 || num == users.Count<OA.Model.OA_GongWen_Outer_NoAudit_View>())
					{
						QyNewsMessage qyNewsMessage = new QyNewsMessage();
						QyArticlesNews qyArticlesNews = new QyArticlesNews();
						qyArticlesNews.title = "新的外部来文";
						qyArticlesNews.description = "新的外部来文\"" + model.Title + "\"，请签收！";
						qyArticlesNews.picurl = "http://" + base.Request.Url.Authority + "/m/images/gongwen.jpg";
						qyArticlesNews.url = string.Concat(new object[]
						{
							"http://",
							base.Request.Url.Authority,
							"/m/oa/gongwen/gongwen_outer_noaudit_receive.html?category=yun&MenuId=",
							text,
							"&id=",
							model.Id,
							"&IsPush=1"
						});
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.公文流转, "");
						qyNewsMessage.touser = text2;
						qyNewsMessage.toparty = null;
						qyNewsMessage.totag = null;
						qySendMessageApi.SendMessage(qyNewsMessage);
						text2 = "";
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x040002EB RID: 747
		public Guid GongWenId = Guid.Empty;

		// Token: 0x040002EC RID: 748
		protected string _needFresh = "0";

		// Token: 0x040002ED RID: 749
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x040002EE RID: 750
		private OA.BLL.OA_GongWen_Outer_NoAudit bll_gongwen_outer = new OA.BLL.OA_GongWen_Outer_NoAudit();

		// Token: 0x040002EF RID: 751
		private OA.BLL.OA_GongWen_Outer_NoAudit_View bll_gongwen_outer_view = new OA.BLL.OA_GongWen_Outer_NoAudit_View();

		// Token: 0x040002F0 RID: 752
		private OA.BLL.OA_GongWen_Outer_NoAudit_Files bll_gongwen_outer_file = new OA.BLL.OA_GongWen_Outer_NoAudit_Files();

		// Token: 0x040002F1 RID: 753
		private OA.Model.OA_GongWen_Outer_NoAudit model_gongwen_outer = new OA.Model.OA_GongWen_Outer_NoAudit();

		// Token: 0x040002F2 RID: 754
		private OA.Model.OA_GongWen_Outer_NoAudit_View model_gongwen_outer_view = new OA.Model.OA_GongWen_Outer_NoAudit_View();

		// Token: 0x040002F3 RID: 755
		private YunEdu.Model.aspnet_Membership model_membership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x040002F4 RID: 756
		protected HtmlForm form1;

		// Token: 0x040002F5 RID: 757
		protected TextBox txtTitle;

		// Token: 0x040002F6 RID: 758
		protected TextBox txtGongWenNo;

		// Token: 0x040002F7 RID: 759
		protected TextBox txtServiceUnit;

		// Token: 0x040002F8 RID: 760
		protected Literal litFiles;

		// Token: 0x040002F9 RID: 761
		protected TextBox txtContents;

		// Token: 0x040002FA RID: 762
		protected HtmlTableRow trMark;

		// Token: 0x040002FB RID: 763
		protected TextBox txtMark;

		// Token: 0x040002FC RID: 764
		protected HtmlTableRow trForward;

		// Token: 0x040002FD RID: 765
		protected HiddenField hidpibanren;

		// Token: 0x040002FE RID: 766
		protected Button btnSave;
	}
}
