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
	// Token: 0x0200004A RID: 74
	public class OA_GongWen_Outer_YueShi_edit : AdminCommonJC
	{
		// Token: 0x060001E2 RID: 482 RVA: 0x000285A4 File Offset: 0x000267A4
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

		// Token: 0x060001E3 RID: 483 RVA: 0x00028610 File Offset: 0x00026810
		public void Show()
		{
			this.model_gongwen_out = this.bll_gongwen_out.GetModel(this.GongWenId);
			if (this.model_gongwen_out != null)
			{
				this.txtTitle.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen_out.Title);
				this.txtReciveNo.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen_out.ReciveNo);
				this.txtReciveUnit.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen_out.ReciveUnit);
				this.txtNiBan.Text = YunEdu.Common.StringHelper.ToHtml(this.bll_gongwen_out_view.GetViewers(this.model_gongwen_out.Id, CommonEnum.OuterNode.NiBan)[0].Mark);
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

		// Token: 0x060001E4 RID: 484 RVA: 0x000287F4 File Offset: 0x000269F4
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
						ViewerType = 3.ToString(),
						Node = 3,
						IsRead = 0,
						CreatTime = DateTime.Now,
						Creator = new Guid(base.UserId)
					});
				}
			}
			return list;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00028908 File Offset: 0x00026B08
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
						Node = 2,
						CreateUser = new Guid(base.UserId),
						CreateTime = DateTime.Now,
						ColumnId = base.modelAreaUser.ColumnID,
						ColumnPath = base.modelAreaUser.ColumnPath
					});
				}
			}
			return list;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x000289E8 File Offset: 0x00026BE8
		protected void btnSave_Click(object sender, EventArgs e)
		{
			bool flag = false;
			this.model_gongwen_out = this.bll_gongwen_out.GetModel(this.GongWenId);
			if (this.model_gongwen_out != null && this.model_gongwen_out.Node == 2)
			{
				List<OA.Model.OA_GongWen_Outer_View> nextViewers = this.GetNextViewers();
				List<OA.Model.OA_GongWen_Outer_Files> files = this.GetFiles();
				OA.Model.OA_GongWen_Outer_View viewers = this.bll_gongwen_out_view.GetViewers(this.model_gongwen_out.Id, CommonEnum.OuterNode.YueShi, new Guid(base.UserId));
				viewers.JZMark = YunEdu.Common.StringHelper.ToText(this.txtYueShi.Text.Trim());
				viewers.IsRead = 1;
				viewers.UpdateTime = new DateTime?(DateTime.Now);
				this.model_gongwen_out.Mark = YunEdu.Common.StringHelper.ToText(this.txtMarks.Text.Trim());
				this.model_gongwen_out.Node = 3;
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
						string description = "新的外部来文\"" + this.model_gongwen_out.Title + "\"，请批办！";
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
									"/m/oa/gongwen/gongwen_outer_piban_edit.html?category=yun&MenuId=",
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

		// Token: 0x04000356 RID: 854
		public Guid GongWenId = Guid.Empty;

		// Token: 0x04000357 RID: 855
		private OA.BLL.OA_GongWen_Outer bll_gongwen_out = new OA.BLL.OA_GongWen_Outer();

		// Token: 0x04000358 RID: 856
		private OA.BLL.OA_GongWen_Outer_Files bll_gongwen_file = new OA.BLL.OA_GongWen_Outer_Files();

		// Token: 0x04000359 RID: 857
		private OA.BLL.OA_GongWen_Outer_View bll_gongwen_out_view = new OA.BLL.OA_GongWen_Outer_View();

		// Token: 0x0400035A RID: 858
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x0400035B RID: 859
		private OA.Model.OA_GongWen_Outer model_gongwen_out = new OA.Model.OA_GongWen_Outer();

		// Token: 0x0400035C RID: 860
		private OA.Model.OA_GongWen_Outer_View model_gongwen_out_view = new OA.Model.OA_GongWen_Outer_View();

		// Token: 0x0400035D RID: 861
		private YunEdu.Model.aspnet_Membership model_membership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x0400035E RID: 862
		protected HtmlForm form1;

		// Token: 0x0400035F RID: 863
		protected TextBox txtReciveUnit;

		// Token: 0x04000360 RID: 864
		protected TextBox txtReciveNo;

		// Token: 0x04000361 RID: 865
		protected TextBox txtTitle;

		// Token: 0x04000362 RID: 866
		protected HiddenField hidpibanren;

		// Token: 0x04000363 RID: 867
		protected HiddenField hidUploadFile;

		// Token: 0x04000364 RID: 868
		protected TextBox txtNiBan;

		// Token: 0x04000365 RID: 869
		protected TextBox txtYueShi;

		// Token: 0x04000366 RID: 870
		protected TextBox txtMarks;

		// Token: 0x04000367 RID: 871
		protected Button btnSave;
	}
}
