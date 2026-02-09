using System;
using System.Collections.Generic;
using System.Data;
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
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace OA.Web.oa.Admin.GongWen
{
	// Token: 0x02000032 RID: 50
	public class OA_GongWen_edit : AdminCommonJC
	{
		// Token: 0x0600012B RID: 299 RVA: 0x0001CCAC File Offset: 0x0001AEAC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				string text = base.Request.QueryString["gongwenId"];
				if (!string.IsNullOrEmpty(text))
				{
					this.ShowEditInfo(text);
				}
			}
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0001CCE8 File Offset: 0x0001AEE8
		private void ShowEditInfo(string id)
		{
			Guid id2;
			if (Guid.TryParse(id, out id2))
			{
				OA.Model.OA_GongWen_New model = this.bll_gongwen.GetModel(id2);
				if (model != null)
				{
					this.hidGongWenId.Value = model.Id.ToString();
					this.txtTitle.Text = YunEdu.Common.StringHelper.ToHtml(model.Title);
					this.txtGongWenNo.Text = YunEdu.Common.StringHelper.ToHtml(model.GongWenNo);
					this.txtServiceUnit.Text = YunEdu.Common.StringHelper.ToHtml(model.ServiceUnit);
					this.txtRange.Text = YunEdu.Common.StringHelper.ToHtml(model.Range);
					this.txtProofing.Text = YunEdu.Common.StringHelper.ToHtml(model.Proofing);
					this.txtNum.Text = YunEdu.Common.StringHelper.ToHtml(model.Num);
					this.txtContents.Text = model.GongWenConent;
					string[] viewerInfoStrLast = this.bll_viewer.GetViewerInfoStrLast(model.Id, CommonEnum.ViewerType.hegaoren, true);
					this.hidChecker.Value = viewerInfoStrLast[1];
					string[] viewerInfoStrLast2 = this.bll_viewer.GetViewerInfoStrLast(model.Id, CommonEnum.ViewerType.zhusongren, true);
					this.hidMainReciver.Value = viewerInfoStrLast2[1];
					string[] viewerInfoStrLast3 = this.bll_viewer.GetViewerInfoStrLast(model.Id, CommonEnum.ViewerType.chaosongren, true);
					this.hidOtherReciver.Value = viewerInfoStrLast3[1];
					List<OA_UploadFile_Info> list = new List<OA_UploadFile_Info>();
					DataSet list2 = this.bll_gongwen_file.GetList("GongWenId='" + model.Id + "'");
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
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0001CF50 File Offset: 0x0001B150
		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.hidGongWenId.Value))
			{
				this.EditGongWen();
				return;
			}
			this.AddGongWen();
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0001CF98 File Offset: 0x0001B198
		private void AddGongWen()
		{
			OA.Model.OA_GongWen_New oa_GongWen_New = new OA.Model.OA_GongWen_New();
			this.SetData(oa_GongWen_New);
			if (!string.IsNullOrEmpty(oa_GongWen_New.GongWenNo) && this.bll_gongwen.Exists(Guid.Empty, oa_GongWen_New.GongWenNo, base.modelAreaUser.ColumnID))
			{
				YunEdu.Common.MessageBox.ResponseScript(this, "showMessage('btnSave','false','文件号已存在！',0)");
				return;
			}
			oa_GongWen_New.ColumnId = base.modelAreaUser.ColumnID;
			oa_GongWen_New.ColumnPath = base.modelAreaUser.ColumnPath;
			oa_GongWen_New.InsidenCode = 1.ToString();
			oa_GongWen_New.Creator = new Guid(base.UserId);
			oa_GongWen_New.CreateTime = DateTime.Now;
			oa_GongWen_New.LevelInside = 1;
			List<OA.Model.OA_GongWen_View_Record> viewers = this.GetViewers();
			List<OA.Model.OA_GongWen_Files_New> files = this.GetFiles();
			bool flag = this.bll_gongwen.Add(oa_GongWen_New, viewers, files);
			if (flag)
			{
				OA.Model.OA_GongWen_Operations oa_GongWen_Operations = new OA.Model.OA_GongWen_Operations();
				oa_GongWen_Operations.Id = Guid.NewGuid();
				oa_GongWen_Operations.ColumnId = base.modelAreaUser.ColumnID;
				oa_GongWen_Operations.ColumnPath = base.modelAreaUser.ColumnPath;
				oa_GongWen_Operations.GongWenId = oa_GongWen_New.Id;
				oa_GongWen_Operations.KeyId = oa_GongWen_New.Id.ToString();
				oa_GongWen_Operations.OperationCode = Convert.ToInt32(CommonEnum.OperationCode_inside.summit).ToString();
				oa_GongWen_Operations.Issued = false;
				oa_GongWen_Operations.CreateTime = DateTime.Now;
				oa_GongWen_Operations.Creator = new Guid(base.UserId);
				this.bll_operation.Add(oa_GongWen_Operations);
				OA.Model.OA_GongWen_View_Record oa_GongWen_View_Record = viewers.Find((OA.Model.OA_GongWen_View_Record n) => n.ViewerType == 1.ToString());
				YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
				string title = "公文审核";
				string description = aspnet_Users.GetCName(oa_GongWen_New.Creator) + "添加新的公文\"" + oa_GongWen_New.Title + "\"，待审核！";
				try
				{
					QySendMessageApi qySendMessageApi = new QySendMessageApi();
					aspnet_Modules_m aspnet_Modules_m = new aspnet_Modules_m();
					string text = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_check_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
					QyNewsMessage qyNewsMessage = new QyNewsMessage();
					QyArticlesNews qyArticlesNews = new QyArticlesNews();
					qyArticlesNews.title = title;
					qyArticlesNews.description = description;
					qyArticlesNews.picurl = "http://" + base.Request.Url.Authority + "/m/images/gongwen.jpg";
					qyArticlesNews.url = string.Concat(new object[]
					{
						"http://",
						base.Request.Url.Authority,
						"/m/oa/gongwen/gongwen_check_edit.html?category=yun&MenuId=",
						text,
						"&id=",
						oa_GongWen_New.Id
					});
					qyNewsMessage.news.articles.Add(qyArticlesNews);
					qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.公文流转, "");
					qyNewsMessage.touser = aspnet_Users.GetUserName(oa_GongWen_View_Record.Viewer);
					qyNewsMessage.toparty = null;
					qyNewsMessage.totag = null;
					qySendMessageApi.SendMessage(qyNewsMessage);
				}
				catch (Exception)
				{
				}
				YunEdu.Common.MessageBox.ResponseScript(this, "showMessage('btnSave','true','保存成功！',1)");
				return;
			}
			YunEdu.Common.MessageBox.ResponseScript(this, "showMessage('btnSave','false','保存失败！',2)");
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0001D304 File Offset: 0x0001B504
		private void EditGongWen()
		{
			bool flag = false;
			Guid id = new Guid(this.hidGongWenId.Value);
			OA.Model.OA_GongWen_New model = this.bll_gongwen.GetModel(id);
			if (model != null)
			{
				this.SetData(model);
				if (!string.IsNullOrEmpty(model.GongWenNo) && this.bll_gongwen.Exists(model.Id, model.GongWenNo, base.modelAreaUser.ColumnID))
				{
					YunEdu.Common.MessageBox.ResponseScript(this, "showMessage('btnSave','false','文件号已存在！',0)");
					return;
				}
				List<OA.Model.OA_GongWen_View_Record> viewers = this.GetViewers();
				List<OA.Model.OA_GongWen_Files_New> files = this.GetFiles();
				if (model.InsidenCode == 1.ToString())
				{
					flag = this.bll_gongwen.UpdateGongWen(model, viewers, files, false);
				}
				else if (model.InsidenCode == 2.ToString())
				{
					model.InsidenCode = 1.ToString();
					model.LevelInside++;
					flag = this.bll_gongwen.UpdateGongWen(model, viewers, files, true);
					if (flag)
					{
						OA.Model.OA_GongWen_Operations oa_GongWen_Operations = new OA.Model.OA_GongWen_Operations();
						oa_GongWen_Operations.Id = Guid.NewGuid();
						oa_GongWen_Operations.ColumnId = base.modelAreaUser.ColumnID;
						oa_GongWen_Operations.ColumnPath = base.modelAreaUser.ColumnPath;
						oa_GongWen_Operations.GongWenId = model.Id;
						oa_GongWen_Operations.KeyId = model.Id.ToString();
						oa_GongWen_Operations.OperationCode = Convert.ToInt32(CommonEnum.OperationCode_inside.summit).ToString();
						oa_GongWen_Operations.Issued = false;
						oa_GongWen_Operations.CreateTime = DateTime.Now;
						oa_GongWen_Operations.Creator = new Guid(base.UserId);
						this.bll_operation.Add(oa_GongWen_Operations);
						OA.Model.OA_GongWen_View_Record oa_GongWen_View_Record = viewers.Find((OA.Model.OA_GongWen_View_Record n) => n.ViewerType == 1.ToString());
						YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
						string title = "公文审核";
						string description = aspnet_Users.GetCName(model.Creator) + "修改了公文\"" + model.Title + "\"，待审核！";
						try
						{
							QySendMessageApi qySendMessageApi = new QySendMessageApi();
							aspnet_Modules_m aspnet_Modules_m = new aspnet_Modules_m();
							string text = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_check_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
							QyNewsMessage qyNewsMessage = new QyNewsMessage();
							QyArticlesNews qyArticlesNews = new QyArticlesNews();
							qyArticlesNews.title = title;
							qyArticlesNews.description = description;
							qyArticlesNews.picurl = "http://" + base.Request.Url.Authority + "/m/images/repair.png";
							qyArticlesNews.url = string.Concat(new object[]
							{
								"http://",
								base.Request.Url.Authority,
								"/m/oa/gongwen/gongwen_check_edit.html?category=yun&MenuId=",
								text,
								"&id=",
								model.Id
							});
							qyNewsMessage.news.articles.Add(qyArticlesNews);
							qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.公文流转, "");
							qyNewsMessage.touser = aspnet_Users.GetUserName(oa_GongWen_View_Record.Viewer);
							qyNewsMessage.toparty = null;
							qyNewsMessage.totag = null;
							qySendMessageApi.SendMessage(qyNewsMessage);
						}
						catch (Exception)
						{
						}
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

		// Token: 0x06000130 RID: 304 RVA: 0x0001D684 File Offset: 0x0001B884
		private void SetData(OA.Model.OA_GongWen_New model)
		{
			model.Title = YunEdu.Common.StringHelper.ToText(this.txtTitle.Text.Trim().Replace("\n", "").Replace("\r", ""));
			model.GongWenNo = YunEdu.Common.StringHelper.ToText(this.txtGongWenNo.Text.Trim().Replace("\n", "").Replace("\r", ""));
			model.ServiceUnit = YunEdu.Common.StringHelper.ToText(this.txtServiceUnit.Text.Trim().Replace("\n", "").Replace("\r", ""));
			model.Range = YunEdu.Common.StringHelper.ToText(this.txtRange.Text.Trim().Replace("\n", "").Replace("\r", ""));
			model.Proofing = YunEdu.Common.StringHelper.ToText(this.txtProofing.Text.Trim().Replace("\n", "").Replace("\r", ""));
			model.Num = YunEdu.Common.StringHelper.ToText(this.txtNum.Text.Trim().Replace("\n", "").Replace("\r", ""));
			model.GongWenConent = this.txtContents.Text;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0001D7F8 File Offset: 0x0001B9F8
		private List<OA.Model.OA_GongWen_View_Record> GetViewers()
		{
			string value = string.Empty;
			List<OA.Model.OA_GongWen_View_Record> list = new List<OA.Model.OA_GongWen_View_Record>();
			try
			{
				if (!string.IsNullOrEmpty(this.hidChecker.Value))
				{
					value = "[" + this.hidChecker.Value.TrimEnd(new char[]
					{
						','
					}) + "]";
					List<Reciver> list2 = JsonConvert.DeserializeObject<List<Reciver>>(value);
					list.Add(new OA.Model.OA_GongWen_View_Record
					{
						Viewer = new Guid(list2[0].UserId),
						ViewerType = 1.ToString(),
						IsRead = 0
					});
				}
				if (!string.IsNullOrEmpty(this.hidMainReciver.Value))
				{
					value = "[" + this.hidMainReciver.Value.TrimEnd(new char[]
					{
						','
					}) + "]";
					List<Reciver> list3 = JsonConvert.DeserializeObject<List<Reciver>>(value);
					list.Add(new OA.Model.OA_GongWen_View_Record
					{
						Viewer = new Guid(list3[0].UserId),
						ViewerType = 2.ToString(),
						IsRead = 0
					});
				}
				if (!string.IsNullOrEmpty(this.hidOtherReciver.Value))
				{
					value = "[" + this.hidOtherReciver.Value.TrimEnd(new char[]
					{
						','
					}) + "]";
					List<Reciver> list4 = JsonConvert.DeserializeObject<List<Reciver>>(value);
					foreach (Reciver reciver in list4)
					{
						list.Add(new OA.Model.OA_GongWen_View_Record
						{
							Viewer = new Guid(reciver.UserId),
							ViewerType = 3.ToString(),
							IsRead = 0
						});
					}
				}
			}
			catch (Exception)
			{
				list.Clear();
			}
			return list;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0001DA18 File Offset: 0x0001BC18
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
						TypeCode = 1.ToString()
					});
				}
			}
			return list;
		}

		// Token: 0x040001E3 RID: 483
		private OA.BLL.OA_GongWen_New bll_gongwen = new OA.BLL.OA_GongWen_New();

		// Token: 0x040001E4 RID: 484
		private OA.BLL.OA_GongWen_Files_New bll_gongwen_file = new OA.BLL.OA_GongWen_Files_New();

		// Token: 0x040001E5 RID: 485
		private OA.BLL.OA_GongWen_View_Record bll_viewer = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x040001E6 RID: 486
		private OA.BLL.OA_GongWen_Operations bll_operation = new OA.BLL.OA_GongWen_Operations();

		// Token: 0x040001E7 RID: 487
		protected HtmlForm form1;

		// Token: 0x040001E8 RID: 488
		protected TextBox txtTitle;

		// Token: 0x040001E9 RID: 489
		protected TextBox txtGongWenNo;

		// Token: 0x040001EA RID: 490
		protected TextBox txtServiceUnit;

		// Token: 0x040001EB RID: 491
		protected HiddenField hidChecker;

		// Token: 0x040001EC RID: 492
		protected HiddenField hidMainReciver;

		// Token: 0x040001ED RID: 493
		protected HiddenField hidOtherReciver;

		// Token: 0x040001EE RID: 494
		protected TextBox txtRange;

		// Token: 0x040001EF RID: 495
		protected TextBox txtProofing;

		// Token: 0x040001F0 RID: 496
		protected TextBox txtNum;

		// Token: 0x040001F1 RID: 497
		protected HiddenField hidUploadFile;

		// Token: 0x040001F2 RID: 498
		protected TextBox txtContents;

		// Token: 0x040001F3 RID: 499
		protected HiddenField hidGongWenId;

		// Token: 0x040001F4 RID: 500
		protected Button btnSave;
	}
}
