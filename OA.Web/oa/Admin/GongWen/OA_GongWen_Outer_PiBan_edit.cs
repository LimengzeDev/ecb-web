using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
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
	// Token: 0x02000047 RID: 71
	public class OA_GongWen_Outer_PiBan_edit : AdminCommonJC
	{
		// Token: 0x060001CE RID: 462 RVA: 0x00026D3C File Offset: 0x00024F3C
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

		// Token: 0x060001CF RID: 463 RVA: 0x00026DA8 File Offset: 0x00024FA8
		public void Show()
		{
			this.model_gongwen_out = this.bll_gongwen_out.GetModel(this.GongWenId);
			if (this.model_gongwen_out != null)
			{
				this.txtTitle.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen_out.Title);
				this.txtReciveNo.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen_out.ReciveNo);
				this.txtReciveUnit.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen_out.ReciveUnit);
				this.txtMarks.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen_out.Mark);
				this.txtNiBan.Text = YunEdu.Common.StringHelper.ToHtml(this.bll_gongwen_out_view.GetViewers(this.model_gongwen_out.Id, CommonEnum.OuterNode.NiBan)[0].Mark);
				List<OA.Model.OA_GongWen_Outer_View> viewers = this.bll_gongwen_out_view.GetViewers(this.model_gongwen_out.Id, CommonEnum.OuterNode.YueShi);
				if (viewers.Count > 0)
				{
					this.txtYueShi.Text = YunEdu.Common.StringHelper.ToHtml(viewers[0].JZMark);
					this.txtYueShi.ReadOnly = true;
					this.yueshi_important.Visible = false;
				}
				List<OA_UploadFile_Info> list = new List<OA_UploadFile_Info>();
				DataSet list2 = this.bll_gongwen_file.GetList("GongWenId='" + this.model_gongwen_out.Id + "'");
				if (list2.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in list2.Tables[0].Rows)
					{
						DataRow row = (DataRow)obj;
						OA.Model.OA_GongWen_Outer_Files oa_GongWen_Outer_Files = this.bll_gongwen_file.DataRowToModel(row);
						list.Add(new OA_UploadFile_Info
						{
							Name = oa_GongWen_Outer_Files.FileName,
							Path = oa_GongWen_Outer_Files.FilePath,
							Format = oa_GongWen_Outer_Files.FilePath.Substring(oa_GongWen_Outer_Files.FilePath.LastIndexOf('.'))
						});
					}
				}
				YunEdu.Common.MessageBox.ResponseScript(this, "$.uploadFile_List=JSON.parse('" + JsonConvert.SerializeObject(list) + "');");
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00026FE4 File Offset: 0x000251E4
		private List<OA.Model.OA_GongWen_Outer_View> GetNextViewers()
		{
			string value = string.Empty;
			List<OA.Model.OA_GongWen_Outer_View> list = new List<OA.Model.OA_GongWen_Outer_View>();
			if (!string.IsNullOrEmpty(this.hidpibanren.Value))
			{
				value = "[" + this.hidpibanren.Value.TrimEnd(new char[]
				{
					','
				}) + "]";
				List<Reciver> list2 = JsonConvert.DeserializeObject<List<Reciver>>(value);
				YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
				foreach (Reciver reciver in list2)
				{
					OA.Model.OA_GongWen_Outer_View viewers = this.bll_gongwen_out_view.GetViewers(this.model_gongwen_out.Id, CommonEnum.OuterNode.ChengBan, new Guid(reciver.UserId));
					if (viewers != null)
					{
						this._isExits = true;
						this._exitsList.Add(reciver.Name);
					}
					else
					{
						YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(reciver.UserId));
						list.Add(new OA.Model.OA_GongWen_Outer_View
						{
							Id = Guid.NewGuid(),
							Viewer = model.UserId,
							ColumnId = model.ColumnID,
							ColumnPath = model.ColumnPath,
							ViewerType = 4.ToString(),
							Node = 4,
							IsRead = 0,
							CreatTime = DateTime.Now,
							Creator = new Guid(base.UserId)
						});
					}
				}
			}
			return list;
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00027174 File Offset: 0x00025374
		private List<OA.Model.OA_GongWen_Outer_Files> GetFiles()
		{
			List<OA.Model.OA_GongWen_Outer_Files> list = new List<OA.Model.OA_GongWen_Outer_Files>();
			if (!string.IsNullOrEmpty(this.hidUploadFile.Value))
			{
				List<OA_UploadFile_Info> list2 = JsonConvert.DeserializeObject<List<OA_UploadFile_Info>>(this.hidUploadFile.Value);
				foreach (OA_UploadFile_Info oa_UploadFile_Info in list2)
				{
					list.Add(new OA.Model.OA_GongWen_Outer_Files
					{
						FileName = oa_UploadFile_Info.Name,
						FilePath = oa_UploadFile_Info.Path,
						Node = 3,
						CreateUser = new Guid(base.UserId),
						CreateTime = DateTime.Now,
						ColumnId = base.modelAreaUser.ColumnID,
						ColumnPath = base.modelAreaUser.ColumnPath
					});
				}
			}
			return list;
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00027254 File Offset: 0x00025454
		protected void btnSave_Click(object sender, EventArgs e)
		{
			bool flag = false;
			this.model_gongwen_out = this.bll_gongwen_out.GetModel(this.GongWenId);
			if (this.model_gongwen_out != null && this.model_gongwen_out.Node == 3)
			{
				List<OA.Model.OA_GongWen_Outer_View> nextViewers = this.GetNextViewers();
				if (this._isExits)
				{
					YunEdu.Common.MessageBox.ResponseScript(this, "showMessage('btnSave','false','" + string.Join(",", this._exitsList) + "已接收到办理此公文的通知，请不要重复通知！',0)");
					return;
				}
				List<OA.Model.OA_GongWen_Outer_Files> files = this.GetFiles();
				OA.Model.OA_GongWen_Outer_View viewers = this.bll_gongwen_out_view.GetViewers(this.model_gongwen_out.Id, CommonEnum.OuterNode.PiBan, new Guid(base.UserId));
				if (this.bll_gongwen_out_view.GetViewers(this.model_gongwen_out.Id, CommonEnum.OuterNode.YueShi).Count == 0)
				{
					viewers.JZMark = YunEdu.Common.StringHelper.ToText(this.txtYueShi.Text.Trim());
				}
				viewers.FJZMark = YunEdu.Common.StringHelper.ToText(this.txtPiBan.Text.Trim());
				viewers.IsRead = 1;
				viewers.UpdateTime = new DateTime?(DateTime.Now);
				this.model_gongwen_out.Mark = YunEdu.Common.StringHelper.ToText(this.txtMarks.Text.Trim());
				if (this.bll_gongwen_out_view.GetPiBanNotWriteCount(this.model_gongwen_out.Id, new Guid(base.UserId)) == 0)
				{
					this.model_gongwen_out.Node = 4;
				}
				flag = this.bll_gongwen_out.MoveNext(this.model_gongwen_out, viewers, nextViewers, files);
				if (flag)
				{
					try
					{
						QySendMessageApi qySendMessageApi = new QySendMessageApi();
						YunEdu.BLL.aspnet_Modules_m aspnet_Modules_m = new YunEdu.BLL.aspnet_Modules_m();
						YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
						string text = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_outer_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
						string text2 = string.Empty;
						List<string> list = new List<string>();
						int num = 0;
						string title = "新的外部来文";
						string description = "新的外部来文\"" + this.model_gongwen_out.Title + "\"，请办理！";
						foreach (OA.Model.OA_GongWen_Outer_View oa_GongWen_Outer_View in nextViewers)
						{
							num++;
							list.Add(oa_GongWen_Outer_View.Viewer.ToString());
							text2 = text2 + aspnet_Users.GetUserName(oa_GongWen_Outer_View.Viewer) + "|";
							if (num % 100 == 0 || num == nextViewers.Count<OA.Model.OA_GongWen_Outer_View>())
							{
								QyNewsMessage qyNewsMessage = new QyNewsMessage();
								QyArticlesNews qyArticlesNews = new QyArticlesNews();
								qyArticlesNews.title = title;
								qyArticlesNews.description = description;
								qyArticlesNews.picurl = "http://" + base.Request.Url.Authority + "/m/images/gongwen.jpg";
								qyArticlesNews.url = string.Concat(new object[]
								{
									"http://",
									base.Request.Url.Authority,
									"/m/oa/gongwen/gongwen_outer_banli_edit.html?category=yun&MenuId=",
									text,
									"&id=",
									this.model_gongwen_out.Id
								});
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId((AgentList)34, "");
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
			}
			if (flag)
			{
				YunEdu.Common.MessageBox.ResponseScript(this, "showMessage('btnSave','true','保存成功！',1)");
				return;
			}
			YunEdu.Common.MessageBox.ResponseScript(this, "showMessage('btnSave','false','保存失败！',2)");
		}

		// Token: 0x04000323 RID: 803
		public Guid GongWenId = Guid.Empty;

		// Token: 0x04000324 RID: 804
		private OA.BLL.OA_GongWen_Outer bll_gongwen_out = new OA.BLL.OA_GongWen_Outer();

		// Token: 0x04000325 RID: 805
		private OA.BLL.OA_GongWen_Outer_Files bll_gongwen_file = new OA.BLL.OA_GongWen_Outer_Files();

		// Token: 0x04000326 RID: 806
		private OA.BLL.OA_GongWen_Outer_View bll_gongwen_out_view = new OA.BLL.OA_GongWen_Outer_View();

		// Token: 0x04000327 RID: 807
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000328 RID: 808
		private OA.Model.OA_GongWen_Outer model_gongwen_out = new OA.Model.OA_GongWen_Outer();

		// Token: 0x04000329 RID: 809
		private OA.Model.OA_GongWen_Outer_View model_gongwen_out_view = new OA.Model.OA_GongWen_Outer_View();

		// Token: 0x0400032A RID: 810
		private YunEdu.Model.aspnet_Membership model_membership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x0400032B RID: 811
		private bool _isExits;

		// Token: 0x0400032C RID: 812
		private List<string> _exitsList = new List<string>();

		// Token: 0x0400032D RID: 813
		protected HtmlForm form1;

		// Token: 0x0400032E RID: 814
		protected TextBox txtReciveUnit;

		// Token: 0x0400032F RID: 815
		protected TextBox txtReciveNo;

		// Token: 0x04000330 RID: 816
		protected TextBox txtTitle;

		// Token: 0x04000331 RID: 817
		protected HiddenField hidpibanren;

		// Token: 0x04000332 RID: 818
		protected HiddenField hidUploadFile;

		// Token: 0x04000333 RID: 819
		protected TextBox txtNiBan;

		// Token: 0x04000334 RID: 820
		protected HtmlGenericControl yueshi_important;

		// Token: 0x04000335 RID: 821
		protected TextBox txtYueShi;

		// Token: 0x04000336 RID: 822
		protected TextBox txtPiBan;

		// Token: 0x04000337 RID: 823
		protected TextBox txtMarks;

		// Token: 0x04000338 RID: 824
		protected Button btnSave;
	}
}
