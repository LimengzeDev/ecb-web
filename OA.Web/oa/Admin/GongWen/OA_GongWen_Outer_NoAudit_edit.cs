using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
	// Token: 0x02000041 RID: 65
	public class OA_GongWen_Outer_NoAudit_edit : AdminCommonJC
	{
		// Token: 0x060001A5 RID: 421 RVA: 0x00024C20 File Offset: 0x00022E20
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.GongWenId);
			}
			if (!base.IsPostBack && this.GongWenId != Guid.Empty)
			{
				this.Show();
			}
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00024C8C File Offset: 0x00022E8C
		public void Show()
		{
			this.model_gongwen_out = this.bll_gongwen_out.GetModel(this.GongWenId);
			if (this.model_gongwen_out != null)
			{
				this.txtTitle.Text = StringHelper.ToHtml(this.model_gongwen_out.Title);
				this.txtReciveNo.Text = StringHelper.ToHtml(this.model_gongwen_out.ReciveNo);
				this.txtReciveUnit.Text = StringHelper.ToHtml(this.model_gongwen_out.ReciveUnit);
				this.txtContents.Text = this.model_gongwen_out.Content;
				this.chkIsNeedReceipt.Checked = (this.model_gongwen_out.IsNeedReceipt == 1);
				this.chkIsAllowForwarding.Checked = (this.model_gongwen_out.IsAllowForwarding == 1);
				string[] viewerInfoStr = this.bll_gongwen_out_view.GetViewerInfoStr(this.model_gongwen_out.Id);
				this.hidpibanren.Value = viewerInfoStr[1];
				List<OA_UploadFile_Info> list = new List<OA_UploadFile_Info>();
				DataSet list2 = this.bll_gongwen_file.GetList("GongWenId='" + this.model_gongwen_out.Id + "'");
				if (list2.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in list2.Tables[0].Rows)
					{
						DataRow row = (DataRow)obj;
						OA.Model.OA_GongWen_Outer_NoAudit_Files oa_GongWen_Outer_NoAudit_Files = this.bll_gongwen_file.DataRowToModel(row);
						list.Add(new OA_UploadFile_Info
						{
							Name = oa_GongWen_Outer_NoAudit_Files.FileName,
							Path = oa_GongWen_Outer_NoAudit_Files.FilePath,
							Format = oa_GongWen_Outer_NoAudit_Files.FilePath.Substring(oa_GongWen_Outer_NoAudit_Files.FilePath.LastIndexOf('.'))
						});
					}
				}
				MessageBox.ResponseScript(this, "$.uploadFile_List=JSON.parse('" + JsonConvert.SerializeObject(list) + "');");
			}
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00024E94 File Offset: 0x00023094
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

		// Token: 0x060001A8 RID: 424 RVA: 0x00024FB8 File Offset: 0x000231B8
		private List<OA.Model.OA_GongWen_Outer_NoAudit_Files> GetFiles()
		{
			List<OA.Model.OA_GongWen_Outer_NoAudit_Files> list = new List<OA.Model.OA_GongWen_Outer_NoAudit_Files>();
			if (!string.IsNullOrEmpty(this.hidUploadFile.Value))
			{
				List<OA_UploadFile_Info> list2 = JsonConvert.DeserializeObject<List<OA_UploadFile_Info>>(this.hidUploadFile.Value);
				foreach (OA_UploadFile_Info oa_UploadFile_Info in list2)
				{
					list.Add(new OA.Model.OA_GongWen_Outer_NoAudit_Files
					{
						FileName = oa_UploadFile_Info.Name,
						FilePath = oa_UploadFile_Info.Path,
						CreateUser = new Guid(base.UserId),
						CreateTime = DateTime.Now,
						ColumnId = base.modelAreaUser.ColumnID,
						ColumnPath = base.modelAreaUser.ColumnPath
					});
				}
			}
			return list;
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00025090 File Offset: 0x00023290
		private void SetData(OA.Model.OA_GongWen_Outer_NoAudit model)
		{
			model.ReciveUnit = StringHelper.ToText(this.txtReciveUnit.Text.Trim().Replace("\n", "").Replace("\r", ""));
			model.ReciveNo = StringHelper.ToText(this.txtReciveNo.Text.Trim().Replace("\n", "").Replace("\r", ""));
			model.Title = StringHelper.ToText(this.txtTitle.Text.Trim().Replace("\n", "").Replace("\r", ""));
			model.IsNeedReceipt = (this.chkIsNeedReceipt.Checked ? 1 : 0);
			model.IsAllowForwarding = (this.chkIsAllowForwarding.Checked ? 1 : 0);
			model.Content = this.txtContents.Text;
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00025188 File Offset: 0x00023388
		private void AddGongWen()
		{
			this.model_gongwen_out = new OA.Model.OA_GongWen_Outer_NoAudit();
			this.SetData(this.model_gongwen_out);
			if (!string.IsNullOrEmpty(this.model_gongwen_out.ReciveNo) && this.bll_gongwen_out.Exists(Guid.Empty, this.model_gongwen_out.ReciveNo, base.modelAreaUser.ColumnID))
			{
				MessageBox.ResponseScript(this, "showMessage('btnSave','false','来文字号已存在！',0)");
				return;
			}
			this.model_gongwen_out.ColumnId = base.modelAreaUser.ColumnID;
			this.model_gongwen_out.ColumnPath = base.modelAreaUser.ColumnPath;
			this.model_gongwen_out.Creator = new Guid(base.UserId);
			this.model_gongwen_out.CreateTime = DateTime.Now;
			List<OA.Model.OA_GongWen_Outer_NoAudit_View> viewers = this.GetViewers();
			List<OA.Model.OA_GongWen_Outer_NoAudit_Files> files = this.GetFiles();
			bool flag = this.bll_gongwen_out.Add(this.model_gongwen_out, viewers, files);
			if (flag)
			{
				this.SendMessage(this.model_gongwen_out, viewers);
				MessageBox.ResponseScript(this, "showMessage('btnSave','true','保存成功！',1)");
				return;
			}
			MessageBox.ResponseScript(this, "showMessage('btnSave','false','保存失败！',2)");
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00025290 File Offset: 0x00023490
		private void EditGongWen()
		{
			bool flag = false;
			this.model_gongwen_out = this.bll_gongwen_out.GetModel(this.GongWenId);
			if (this.model_gongwen_out != null)
			{
				this.SetData(this.model_gongwen_out);
				if (!string.IsNullOrEmpty(this.model_gongwen_out.ReciveNo) && this.bll_gongwen_out.Exists(this.model_gongwen_out.Id, this.model_gongwen_out.ReciveNo, base.modelAreaUser.ColumnID))
				{
					MessageBox.ResponseScript(this, "showMessage('btnSave','false','来文字号已存在！',0)");
					return;
				}
				List<OA.Model.OA_GongWen_Outer_NoAudit_View> viewers = this.GetViewers();
				List<OA.Model.OA_GongWen_Outer_NoAudit_Files> files = this.GetFiles();
				flag = this.bll_gongwen_out.Update(this.model_gongwen_out, viewers, files);
				if (flag)
				{
					this.SendMessage(this.model_gongwen_out, viewers);
				}
			}
			if (flag)
			{
				MessageBox.ResponseScript(this, "showMessage('btnSave','true','保存成功！',1)");
				return;
			}
			MessageBox.ResponseScript(this, "showMessage('btnSave','false','保存失败！',2)");
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00025368 File Offset: 0x00023568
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

		// Token: 0x060001AD RID: 429 RVA: 0x00025574 File Offset: 0x00023774
		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (this.GongWenId != Guid.Empty)
			{
				this.EditGongWen();
				return;
			}
			this.AddGongWen();
		}

		// Token: 0x040002D3 RID: 723
		public Guid GongWenId = Guid.Empty;

		// Token: 0x040002D4 RID: 724
		private OA.BLL.OA_GongWen_Outer_NoAudit bll_gongwen_out = new OA.BLL.OA_GongWen_Outer_NoAudit();

		// Token: 0x040002D5 RID: 725
		private OA.BLL.OA_GongWen_Outer_NoAudit_Files bll_gongwen_file = new OA.BLL.OA_GongWen_Outer_NoAudit_Files();

		// Token: 0x040002D6 RID: 726
		private OA.BLL.OA_GongWen_Outer_NoAudit_View bll_gongwen_out_view = new OA.BLL.OA_GongWen_Outer_NoAudit_View();

		// Token: 0x040002D7 RID: 727
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x040002D8 RID: 728
		private OA.Model.OA_GongWen_Outer_NoAudit model_gongwen_out = new OA.Model.OA_GongWen_Outer_NoAudit();

		// Token: 0x040002D9 RID: 729
		private OA.Model.OA_GongWen_Outer_NoAudit_View model_gongwen_out_view = new OA.Model.OA_GongWen_Outer_NoAudit_View();

		// Token: 0x040002DA RID: 730
		private YunEdu.Model.aspnet_Membership model_membership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x040002DB RID: 731
		protected HtmlForm form1;

		// Token: 0x040002DC RID: 732
		protected TextBox txtReciveUnit;

		// Token: 0x040002DD RID: 733
		protected TextBox txtReciveNo;

		// Token: 0x040002DE RID: 734
		protected TextBox txtTitle;

		// Token: 0x040002DF RID: 735
		protected HiddenField hidpibanren;

		// Token: 0x040002E0 RID: 736
		protected CheckBox chkIsNeedReceipt;

		// Token: 0x040002E1 RID: 737
		protected CheckBox chkIsAllowForwarding;

		// Token: 0x040002E2 RID: 738
		protected HiddenField hidUploadFile;

		// Token: 0x040002E3 RID: 739
		protected TextBox txtContents;

		// Token: 0x040002E4 RID: 740
		protected Button btnSave;
	}
}
