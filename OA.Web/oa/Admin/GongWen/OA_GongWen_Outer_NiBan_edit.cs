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
	// Token: 0x0200003F RID: 63
	public class OA_GongWen_Outer_NiBan_edit : AdminCommonJC
	{
		// Token: 0x06000196 RID: 406 RVA: 0x00023CA4 File Offset: 0x00021EA4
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

		// Token: 0x06000197 RID: 407 RVA: 0x00023D10 File Offset: 0x00021F10
		public void Show()
		{
			this.model_gongwen_out = this.bll_gongwen_out.GetModel(this.GongWenId);
			if (this.model_gongwen_out != null)
			{
				this.txtTitle.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen_out.Title);
				this.txtReciveNo.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen_out.ReciveNo);
				this.txtReciveUnit.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen_out.ReciveUnit);
				this.txtMarks.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen_out.Mark);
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

		// Token: 0x06000198 RID: 408 RVA: 0x00023EC0 File Offset: 0x000220C0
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
				for (int i = 0; i < list2.Count; i++)
				{
					list.Add(new OA.Model.OA_GongWen_Outer_View
					{
						Id = Guid.NewGuid(),
						ColumnId = base.modelAreaUser.ColumnID,
						ColumnPath = base.modelAreaUser.ColumnPath,
						Viewer = new Guid(list2[i].UserId),
						ViewerType = ((this.rbtSendType.SelectedValue == "1") ? 2.ToString() : 3.ToString()),
						Node = ((this.rbtSendType.SelectedValue == "1") ? 2 : 3),
						IsRead = 0,
						CreatTime = DateTime.Now,
						Creator = new Guid(base.UserId)
					});
				}
			}
			return list;
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00024010 File Offset: 0x00022210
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
						Node = 1,
						CreateUser = new Guid(base.UserId),
						CreateTime = DateTime.Now,
						ColumnId = base.modelAreaUser.ColumnID,
						ColumnPath = base.modelAreaUser.ColumnPath
					});
				}
			}
			return list;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x000240F0 File Offset: 0x000222F0
		protected void btnSave_Click(object sender, EventArgs e)
		{
			bool flag = false;
			this.model_gongwen_out = this.bll_gongwen_out.GetModel(this.GongWenId);
			if (this.model_gongwen_out != null && this.model_gongwen_out.Node == 1)
			{
				List<OA.Model.OA_GongWen_Outer_View> nextViewers = this.GetNextViewers();
				List<OA.Model.OA_GongWen_Outer_Files> files = this.GetFiles();
				OA.Model.OA_GongWen_Outer_View viewers = this.bll_gongwen_out_view.GetViewers(this.model_gongwen_out.Id, CommonEnum.OuterNode.NiBan, new Guid(base.UserId));
				viewers.Mark = YunEdu.Common.StringHelper.ToText(this.txtNiBan.Text.Trim());
				viewers.IsRead = 1;
				viewers.UpdateTime = new DateTime?(DateTime.Now);
				this.model_gongwen_out.Mark = YunEdu.Common.StringHelper.ToText(this.txtMarks.Text.Trim());
				this.model_gongwen_out.Node = ((this.rbtSendType.SelectedValue == "1") ? 2 : 3);
				flag = this.bll_gongwen_out.MoveNext(this.model_gongwen_out, viewers, nextViewers, files);
				if (flag)
				{
					try
					{
						QySendMessageApi qySendMessageApi = new QySendMessageApi();
						YunEdu.BLL.aspnet_Modules_m aspnet_Modules_m = new YunEdu.BLL.aspnet_Modules_m();
						YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
						string description = string.Empty;
						string empty = string.Empty;
						string empty2 = string.Empty;
						string text = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_check_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
						string url = string.Empty;
						if (this.rbtSendType.SelectedValue == "1")
						{
							description = "新的外部来文\"" + this.model_gongwen_out.Title + "\"，请阅示！";
							url = string.Concat(new object[]
							{
								"http://",
								base.Request.Url.Authority,
								"/m/oa/gongwen/gongwen_outer_yueshi_edit.html?category=yun&MenuId=",
								text,
								"&id=",
								this.model_gongwen_out.Id
							});
							CommonEnum.OuterNode.YueShi.ToString() + "-" + this.model_gongwen_out.Id;
						}
						else
						{
							description = "新的外部来文\"" + this.model_gongwen_out.Title + "\"，请批办！";
							url = string.Concat(new object[]
							{
								"http://",
								base.Request.Url.Authority,
								"/m/oa/gongwen/gongwen_outer_piban_edit.html?category=yun&MenuId=",
								text,
								"&id=",
								this.model_gongwen_out.Id
							});
							CommonEnum.OuterNode.PiBan.ToString() + "-" + this.model_gongwen_out.Id;
						}
						string text2 = string.Empty;
						List<string> list = new List<string>();
						int num = 0;
						foreach (OA.Model.OA_GongWen_Outer_View oa_GongWen_Outer_View in nextViewers)
						{
							num++;
							list.Add(oa_GongWen_Outer_View.Viewer.ToString());
							text2 = text2 + aspnet_Users.GetUserName(oa_GongWen_Outer_View.Viewer) + "|";
							if (num % 100 == 0 || num == nextViewers.Count<OA.Model.OA_GongWen_Outer_View>())
							{
								QyNewsMessage qyNewsMessage = new QyNewsMessage();
								QyArticlesNews qyArticlesNews = new QyArticlesNews();
								qyArticlesNews.title = "新的外部来文";
								qyArticlesNews.description = description;
								qyArticlesNews.picurl = "http://" + base.Request.Url.Authority + "/m/images/gongwen.jpg";
								qyArticlesNews.url = url;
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

		// Token: 0x040002B7 RID: 695
		public Guid GongWenId = Guid.Empty;

		// Token: 0x040002B8 RID: 696
		private OA.BLL.OA_GongWen_Outer bll_gongwen_out = new OA.BLL.OA_GongWen_Outer();

		// Token: 0x040002B9 RID: 697
		private OA.BLL.OA_GongWen_Outer_Files bll_gongwen_file = new OA.BLL.OA_GongWen_Outer_Files();

		// Token: 0x040002BA RID: 698
		private OA.BLL.OA_GongWen_Outer_View bll_gongwen_out_view = new OA.BLL.OA_GongWen_Outer_View();

		// Token: 0x040002BB RID: 699
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x040002BC RID: 700
		private OA.Model.OA_GongWen_Outer model_gongwen_out = new OA.Model.OA_GongWen_Outer();

		// Token: 0x040002BD RID: 701
		private OA.Model.OA_GongWen_Outer_View model_gongwen_out_view = new OA.Model.OA_GongWen_Outer_View();

		// Token: 0x040002BE RID: 702
		private YunEdu.Model.aspnet_Membership model_membership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x040002BF RID: 703
		protected HtmlForm form1;

		// Token: 0x040002C0 RID: 704
		protected TextBox txtReciveUnit;

		// Token: 0x040002C1 RID: 705
		protected TextBox txtReciveNo;

		// Token: 0x040002C2 RID: 706
		protected TextBox txtTitle;

		// Token: 0x040002C3 RID: 707
		protected RadioButtonList rbtSendType;

		// Token: 0x040002C4 RID: 708
		protected HiddenField hidpibanren;

		// Token: 0x040002C5 RID: 709
		protected HiddenField hidUploadFile;

		// Token: 0x040002C6 RID: 710
		protected TextBox txtNiBan;

		// Token: 0x040002C7 RID: 711
		protected TextBox txtMarks;

		// Token: 0x040002C8 RID: 712
		protected Button btnSave;
	}
}
