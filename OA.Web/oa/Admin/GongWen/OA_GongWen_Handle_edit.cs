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
	// Token: 0x02000033 RID: 51
	public class OA_GongWen_Handle_edit : AdminCommonJC
	{
		// Token: 0x06000136 RID: 310 RVA: 0x0001DAF4 File Offset: 0x0001BCF4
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

		// Token: 0x06000137 RID: 311 RVA: 0x0001DB88 File Offset: 0x0001BD88
		public void Show()
		{
			this.modelGongWen = this.bllGongWen.GetModel(this.GongWenId);
			if (this.modelGongWen != null)
			{
				this.txtTitle.Text = YunEdu.Common.StringHelper.ToHtml(this.modelGongWen.ReciveTitle);
				this.txtGongWenNo.Text = YunEdu.Common.StringHelper.ToHtml(this.modelGongWen.ReciveNo);
				this.txtServiceUnit.Text = YunEdu.Common.StringHelper.ToHtml(this.modelGongWen.ReciveUnit);
				this.modelGongWenView = this.bllGongWenView.GetModel(this.modelGongWen.Id, CommonEnum.ViewerType.nibanren, this.modelGongWen.LevelIssued - 1, this.modelGongWen.Creator, "LevelIssued");
				if (this.modelGongWenView != null)
				{
					this.txtNiBan.Text = YunEdu.Common.StringHelper.ToHtml(this.modelGongWenView.Mark);
				}
				List<OA_UploadFile_Info> list = new List<OA_UploadFile_Info>();
				DataSet list2 = this.bll_gongwen_file.GetList("GongWenId='" + this.modelGongWen.Id + "' and TypeCode=2");
				if (list2.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in list2.Tables[0].Rows)
					{
						DataRow row = (DataRow)obj;
						OA.Model.OA_GongWen_Files_New oa_GongWen_Files_New = this.bll_gongwen_file.DataRowToModel(row);
						list.Add(new OA_UploadFile_Info
						{
							Name = oa_GongWen_Files_New.FileName,
							Path = oa_GongWen_Files_New.FilePath,
							Format = oa_GongWen_Files_New.FilePath.Substring(oa_GongWen_Files_New.FilePath.LastIndexOf('.'))
						});
					}
				}
				YunEdu.Common.MessageBox.ResponseScript(this, "$.uploadFile_List=JSON.parse('" + JsonConvert.SerializeObject(list) + "');");
			}
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0001DD7C File Offset: 0x0001BF7C
		private List<OA.Model.OA_GongWen_View_Record> GetViewers()
		{
			string value = string.Empty;
			List<OA.Model.OA_GongWen_View_Record> list = new List<OA.Model.OA_GongWen_View_Record>();
			if (!string.IsNullOrEmpty(this.hidpibanren.Value))
			{
				value = "[" + this.hidpibanren.Value.TrimEnd(new char[]
				{
					','
				}) + "]";
				List<Reciver> list2 = JsonConvert.DeserializeObject<List<Reciver>>(value);
				list.Add(new OA.Model.OA_GongWen_View_Record
				{
					Id = Guid.NewGuid(),
					Viewer = new Guid(list2[0].UserId),
					ViewerType = 8.ToString(),
					IsRead = 0,
					LevelIssued = 3,
					CreatTime = DateTime.Now,
					Creator = new Guid(base.UserId),
					ColumnId = base.modelAreaUser.ColumnID,
					ColumnPath = base.modelAreaUser.ColumnPath
				});
			}
			return list;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0001DE70 File Offset: 0x0001C070
		private List<OA.Model.OA_GongWen_Files_New> GetFiles()
		{
			List<OA.Model.OA_GongWen_Files_New> list = new List<OA.Model.OA_GongWen_Files_New>();
			if (!string.IsNullOrEmpty(this.hidUploadFile.Value))
			{
				List<OA_UploadFile_Info> list2 = JsonConvert.DeserializeObject<List<OA_UploadFile_Info>>(this.hidUploadFile.Value);
				foreach (OA_UploadFile_Info oa_UploadFile_Info in list2)
				{
					list.Add(new OA.Model.OA_GongWen_Files_New
					{
						FileName = oa_UploadFile_Info.Name,
						FilePath = oa_UploadFile_Info.Path,
						TypeCode = 2.ToString(),
						ColumnId = base.modelAreaUser.ColumnID,
						ColumnPath = base.modelAreaUser.ColumnPath
					});
				}
			}
			return list;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0001DF60 File Offset: 0x0001C160
		protected void btnSave_Click(object sender, EventArgs e)
		{
			this.btnSave.Enabled = false;
			if (!string.IsNullOrEmpty(this.txtContents.Text.Trim()) && !string.IsNullOrEmpty(this.hidpibanren.Value))
			{
				string mark = YunEdu.Common.StringHelper.ToText(this.txtContents.Text.Trim());
				try
				{
					this.modelGongWen = this.bllGongWen.GetModel(this.GongWenId);
					if (this.modelGongWen != null)
					{
						this.modelGongWenView = this.bllGongWenView.GetModel(this.modelGongWen.Id, CommonEnum.ViewerType.lingdao, 1, new Guid(base.UserId), "1");
						if (this.modelGongWenView != null)
						{
							this.modelGongWenView.Mark = mark;
							this.modelGongWenView.CheckResult = new int?(1);
							this.modelGongWenView.IsRead = 1;
							this.modelGongWenView.UpdateTime = new DateTime?(DateTime.Now);
						}
						if (this.modelGongWen.IssuedCode == Convert.ToInt32(CommonEnum.Issued.ToAudit).ToString())
						{
							this.modelGongWen.IssuedCode = Convert.ToInt32(CommonEnum.Issued.ToBanLi).ToString();
							this.modelGongWen.LevelIssued = this.modelGongWen.LevelIssued + 1;
						}
						List<OA.Model.OA_GongWen_View_Record> viewers = this.GetViewers();
						List<OA.Model.OA_GongWen_Files_New> files = this.GetFiles();
						bool flag = this.bllGongWen.UpdateIssuedGongWen(this.modelGongWen, this.modelGongWenView, viewers, files);
						if (flag)
						{
							OA.Model.OA_GongWen_Operations oa_GongWen_Operations = new OA.Model.OA_GongWen_Operations();
							oa_GongWen_Operations.Id = Guid.NewGuid();
							oa_GongWen_Operations.ColumnId = base.modelAreaUser.ColumnID;
							oa_GongWen_Operations.ColumnPath = base.modelAreaUser.ColumnPath;
							oa_GongWen_Operations.GongWenId = this.GongWenId;
							oa_GongWen_Operations.KeyId = this.modelGongWenView.Id.ToString();
							oa_GongWen_Operations.OperationCode = Convert.ToInt32(CommonEnum.OperationCode_issued.resevice).ToString();
							oa_GongWen_Operations.Issued = true;
							oa_GongWen_Operations.CreateTime = DateTime.Now;
							oa_GongWen_Operations.Creator = new Guid(base.UserId);
							new OA.BLL.OA_GongWen_Operations().Add(oa_GongWen_Operations);
							try
							{
								QySendMessageApi qySendMessageApi = new QySendMessageApi();
								YunEdu.BLL.aspnet_Modules_m aspnet_Modules_m = new YunEdu.BLL.aspnet_Modules_m();
								YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
								string text = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_batchrun_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
								IEnumerable<OA.Model.OA_GongWen_View_Record> source = from n in viewers
								where n.ViewerType == 8.ToString()
								select n;
								QyNewsMessage qyNewsMessage = new QyNewsMessage();
								QyArticlesNews qyArticlesNews = new QyArticlesNews();
								qyArticlesNews.title = "新公文批办";
								qyArticlesNews.description = "公文\"" + this.modelGongWen.Title + "\"，请查收并批办！";
								qyArticlesNews.picurl = "http://" + base.Request.Url.Authority + "/m/images/gongwen.jpg";
								qyArticlesNews.url = string.Concat(new object[]
								{
									"http://",
									base.Request.Url.Authority,
									"/m/oa/gongwen/gongwen_batchrun_edit.html?category=yun&MenuId=",
									text,
									"&id=",
									this.modelGongWen.Id
								});
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.公文流转, "");
								qyNewsMessage.touser = aspnet_Users.GetUserName(source.First<OA.Model.OA_GongWen_View_Record>().Viewer);
								qyNewsMessage.toparty = null;
								qyNewsMessage.totag = null;
								qySendMessageApi.SendMessage(qyNewsMessage);
							}
							catch (Exception)
							{
							}
						}
						YunEdu.Common.MessageBox.ResponseScript(this.Page, " showMessage('btnSave', 'true', '签收完成！', 1);");
					}
					return;
				}
				catch (Exception)
				{
					this.btnSave.Enabled = true;
					YunEdu.Common.MessageBox.ResponseScript(this.Page, " showMessage('btnSave', 'false', '签收失败！', 2);");
					return;
				}
			}
			this.btnSave.Enabled = true;
			YunEdu.Common.MessageBox.ResponseScript(this.Page, " showMessage('btnSave', 'false', '信息不全，请检查！', 2);");
		}

		// Token: 0x040001F7 RID: 503
		public Guid GongWenId = Guid.Empty;

		// Token: 0x040001F8 RID: 504
		private OA.Model.OA_GongWen_New modelGongWen = new OA.Model.OA_GongWen_New();

		// Token: 0x040001F9 RID: 505
		private OA.BLL.OA_GongWen_New bllGongWen = new OA.BLL.OA_GongWen_New();

		// Token: 0x040001FA RID: 506
		private OA.BLL.OA_GongWen_Files_New bll_gongwen_file = new OA.BLL.OA_GongWen_Files_New();

		// Token: 0x040001FB RID: 507
		private OA.Model.OA_GongWen_View_Record modelGongWenView = new OA.Model.OA_GongWen_View_Record();

		// Token: 0x040001FC RID: 508
		private OA.BLL.OA_GongWen_View_Record bllGongWenView = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x040001FD RID: 509
		private YunEdu.Model.aspnet_Membership modelship = new YunEdu.Model.aspnet_Membership();

		// Token: 0x040001FE RID: 510
		private YunEdu.BLL.aspnet_Membership bllship = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x040001FF RID: 511
		protected HtmlForm form1;

		// Token: 0x04000200 RID: 512
		protected TextBox txtTitle;

		// Token: 0x04000201 RID: 513
		protected TextBox txtGongWenNo;

		// Token: 0x04000202 RID: 514
		protected TextBox txtServiceUnit;

		// Token: 0x04000203 RID: 515
		protected TextBox txtNiBan;

		// Token: 0x04000204 RID: 516
		protected HiddenField hidpibanren;

		// Token: 0x04000205 RID: 517
		protected HiddenField hidUploadFile;

		// Token: 0x04000206 RID: 518
		protected TextBox txtContents;

		// Token: 0x04000207 RID: 519
		protected Button btnSave;
	}
}
