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
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace OA.Web.oa.Admin.GongWen
{
	// Token: 0x0200002F RID: 47
	public class OA_GongWen_check_edit : AdminCommonJC
	{
		// Token: 0x06000112 RID: 274 RVA: 0x0001AAEC File Offset: 0x00018CEC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.Id);
			}
			if (!base.IsPostBack)
			{
				this.Show();
			}
		}

		// Token: 0x06000113 RID: 275 RVA: 0x0001AB44 File Offset: 0x00018D44
		private void Show()
		{
			if (this.Id != Guid.Empty)
			{
				this.model_gongwen = this.bll_gongwen.GetModel(this.Id);
				if (this.model_gongwen != null)
				{
					this.lbltitle.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen.Title);
					this.lblgongwenNo.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen.GongWenNo);
					this.lblServiceUnit.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen.ServiceUnit);
					string[] viewerInfoStrLast = this.bll_gongwen_record.GetViewerInfoStrLast(this.model_gongwen.Id, CommonEnum.ViewerType.zhusongren, true);
					this.hidtb_zhusong.Value = viewerInfoStrLast[1];
					string[] viewerInfoStrLast2 = this.bll_gongwen_record.GetViewerInfoStrLast(this.model_gongwen.Id, CommonEnum.ViewerType.chaosongren, true);
					this.hidtb_chaosong.Value = viewerInfoStrLast2[1];
					this.lblRange.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen.Range);
					this.lblProofing.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen.Proofing);
					this.lblNum.Text = YunEdu.Common.StringHelper.ToHtml(this.model_gongwen.Num);
					List<OA_UploadFile_Info> list = new List<OA_UploadFile_Info>();
					DataSet list2 = this.bll_gongwen_file.GetList("GongWenId='" + this.model_gongwen.Id + "'");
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
					this.lblcontent.Text = this.model_gongwen.GongWenConent;
				}
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0001ADAC File Offset: 0x00018FAC
		protected void btnreject_Click(object sender, EventArgs e)
		{
			if (this.Id != Guid.Empty)
			{
				string mark = YunEdu.Common.StringHelper.ToText(this.txtContents.Text.Trim());
				try
				{
					this.model_gongwen = this.bll_gongwen.GetModel(this.Id);
					if (this.model_gongwen != null)
					{
						OA.Model.OA_GongWen_View_Record model = new OA.BLL.OA_GongWen_View_Record().GetModel(this.Id, CommonEnum.ViewerType.hegaoren, this.model_gongwen.LevelInside, new Guid(base.UserId), "LevelInside");
						if (model != null && model != null)
						{
							model.Mark = mark;
							model.CheckResult = new int?(2);
							model.IsRead = 1;
							model.UpdateTime = new DateTime?(DateTime.Now);
							this.model_gongwen.InsidenCode = Convert.ToInt32(CommonEnum.Inside.Reject).ToString();
							this.model_gongwen.LevelInside = Convert.ToInt32(this.model_gongwen.LevelInside + 1);
							this.model_gongwen.Num = YunEdu.Common.StringHelper.ToText(this.lblNum.Text.Trim());
							this.model_gongwen.Proofing = YunEdu.Common.StringHelper.ToText(this.lblProofing.Text.Trim());
							this.model_gongwen.Range = YunEdu.Common.StringHelper.ToText(this.lblRange.Text.Trim());
							List<OA.Model.OA_GongWen_View_Record> viewers = new List<OA.Model.OA_GongWen_View_Record>();
							List<OA.Model.OA_GongWen_Files_New> files = this.GetFiles();
							this.bll_gongwen.UpdateIssideGongWen(this.model_gongwen, model, viewers, files, true);
							OA.Model.OA_GongWen_Operations oa_GongWen_Operations = new OA.Model.OA_GongWen_Operations();
							oa_GongWen_Operations.Id = Guid.NewGuid();
							oa_GongWen_Operations.ColumnId = base.modelAreaUser.ColumnID;
							oa_GongWen_Operations.ColumnPath = base.modelAreaUser.ColumnPath;
							oa_GongWen_Operations.GongWenId = this.Id;
							oa_GongWen_Operations.KeyId = model.Id.ToString();
							oa_GongWen_Operations.OperationCode = Convert.ToInt32(CommonEnum.OperationCode_inside.Reject).ToString();
							oa_GongWen_Operations.Issued = false;
							oa_GongWen_Operations.CreateTime = DateTime.Now;
							oa_GongWen_Operations.Creator = new Guid(base.UserId);
							new OA.BLL.OA_GongWen_Operations().Add(oa_GongWen_Operations);
							try
							{
								QySendMessageApi qySendMessageApi = new QySendMessageApi();
								YunEdu.BLL.aspnet_Modules_m aspnet_Modules_m = new YunEdu.BLL.aspnet_Modules_m();
								YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
								string text = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
								QyNewsMessage qyNewsMessage = new QyNewsMessage();
								QyArticlesNews qyArticlesNews = new QyArticlesNews();
								qyArticlesNews.title = "公文被驳回";
								qyArticlesNews.description = "核稿人" + aspnet_Users.GetCName(new Guid(base.UserId)) + "驳回了你的公文！";
								qyArticlesNews.picurl = "http://" + base.Request.Url.Authority + "/m/images/gongwen.jpg";
								qyArticlesNews.url = string.Concat(new object[]
								{
									"http://",
									base.Request.Url.Authority,
									"/m/oa/gongwen/gongwen_edit.html?category=yun&MenuId=",
									text,
									"&id=",
									this.model_gongwen.Id
								});
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.公文流转, "");
								qyNewsMessage.touser = aspnet_Users.GetUserName(this.model_gongwen.Creator);
								qyNewsMessage.toparty = null;
								qyNewsMessage.totag = null;
								qySendMessageApi.SendMessage(qyNewsMessage);
							}
							catch (Exception)
							{
							}
						}
						YunEdu.Common.MessageBox.ResponseScript(this.Page, " showMessage( 'true', '驳回完成！', 1);");
					}
				}
				catch (Exception)
				{
					YunEdu.Common.MessageBox.ResponseScript(this.Page, " showMessage( 'false', '驳回失败！', 2);");
				}
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0001B1E8 File Offset: 0x000193E8
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			if (this.Id != Guid.Empty)
			{
				string mark = YunEdu.Common.StringHelper.ToText(this.txtContents.Text.Trim());
				try
				{
					this.model_gongwen = this.bll_gongwen.GetModel(this.Id);
					if (this.model_gongwen != null)
					{
						OA.Model.OA_GongWen_View_Record model = new OA.BLL.OA_GongWen_View_Record().GetModel(this.Id, CommonEnum.ViewerType.hegaoren, this.model_gongwen.LevelInside, new Guid(base.UserId), "LevelInside");
						if (model != null)
						{
							model.Mark = mark;
							model.CheckResult = new int?(1);
							model.IsRead = 1;
							model.UpdateTime = new DateTime?(DateTime.Now);
							if (!string.IsNullOrEmpty(this.hidtb_hegaoren.Value))
							{
								this.model_gongwen.InsidenCode = Convert.ToInt32(CommonEnum.Inside.ToAudit).ToString();
							}
							else
							{
								this.model_gongwen.InsidenCode = Convert.ToInt32(CommonEnum.Inside.ToQianFa).ToString();
							}
							this.model_gongwen.LevelInside = Convert.ToInt32(this.model_gongwen.LevelInside + 1);
							this.model_gongwen.Num = YunEdu.Common.StringHelper.ToText(this.lblNum.Text.Trim());
							this.model_gongwen.Proofing = YunEdu.Common.StringHelper.ToText(this.lblProofing.Text.Trim());
							this.model_gongwen.Range = YunEdu.Common.StringHelper.ToText(this.lblRange.Text.Trim());
							List<OA.Model.OA_GongWen_View_Record> viewers = this.GetViewers();
							List<OA.Model.OA_GongWen_Files_New> files = this.GetFiles();
							bool flag = this.bll_gongwen.UpdateIssideGongWen(this.model_gongwen, model, viewers, files, true);
							if (flag)
							{
								OA.Model.OA_GongWen_Operations oa_GongWen_Operations = new OA.Model.OA_GongWen_Operations();
								oa_GongWen_Operations.Id = Guid.NewGuid();
								oa_GongWen_Operations.ColumnId = base.modelAreaUser.ColumnID;
								oa_GongWen_Operations.ColumnPath = base.modelAreaUser.ColumnPath;
								oa_GongWen_Operations.GongWenId = this.Id;
								oa_GongWen_Operations.KeyId = model.Id.ToString();
								oa_GongWen_Operations.OperationCode = Convert.ToInt32(CommonEnum.OperationCode_inside.auditpass).ToString();
								oa_GongWen_Operations.Issued = false;
								oa_GongWen_Operations.CreateTime = DateTime.Now;
								oa_GongWen_Operations.Creator = new Guid(base.UserId);
								new OA.BLL.OA_GongWen_Operations().Add(oa_GongWen_Operations);
								try
								{
									QySendMessageApi qySendMessageApi = new QySendMessageApi();
									YunEdu.BLL.aspnet_Modules_m aspnet_Modules_m = new YunEdu.BLL.aspnet_Modules_m();
									YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
									string text = string.Empty;
									string url = string.Empty;
									string description = string.Empty;
									string title = string.Empty;
									string empty = string.Empty;
									OA.Model.OA_GongWen_View_Record oa_GongWen_View_Record = new OA.Model.OA_GongWen_View_Record();
									if (this.model_gongwen.InsidenCode == Convert.ToInt32(CommonEnum.Inside.ToAudit).ToString())
									{
										text = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_check_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
										url = string.Concat(new object[]
										{
											"http://",
											base.Request.Url.Authority,
											"/m/oa/gongwen/gongwen_check_edit.html?category=yun&MenuId=",
											text,
											"&id=",
											this.model_gongwen.Id
										});
										oa_GongWen_View_Record = viewers.Find((OA.Model.OA_GongWen_View_Record n) => n.ViewerType == 1.ToString());
										title = "公文审核";
										description = "您有新的公文\"" + this.model_gongwen.Title + "\"需要审核！";
									}
									else
									{
										text = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_sign_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
										url = string.Concat(new object[]
										{
											"http://",
											base.Request.Url.Authority,
											"/m/oa/gongwen/gongwen_sign_edit.html?category=yun&MenuId=",
											text,
											"&id=",
											this.model_gongwen.Id
										});
										oa_GongWen_View_Record = viewers.Find((OA.Model.OA_GongWen_View_Record n) => n.ViewerType == 4.ToString());
										title = "公文签发";
										description = "您有新的公文\"" + this.model_gongwen.Title + "\"请签发！";
									}
									QyNewsMessage qyNewsMessage = new QyNewsMessage();
									QyArticlesNews qyArticlesNews = new QyArticlesNews();
									qyArticlesNews.title = title;
									qyArticlesNews.description = description;
									qyArticlesNews.picurl = "http://" + base.Request.Url.Authority + "/m/images/gongwen.jpg";
									qyArticlesNews.url = url;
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
						YunEdu.Common.MessageBox.ResponseScript(this.Page, " showMessage( 'true', '审核成功！', 1);");
					}
				}
				catch (Exception)
				{
					YunEdu.Common.MessageBox.ResponseScript(this.Page, " showMessage( 'false', '审核失败！', 2);");
				}
			}
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0001B76C File Offset: 0x0001996C
		private List<OA.Model.OA_GongWen_View_Record> GetViewers()
		{
			string value = string.Empty;
			List<OA.Model.OA_GongWen_View_Record> list = new List<OA.Model.OA_GongWen_View_Record>();
			if (!string.IsNullOrEmpty(this.hidtb_hegaoren.Value))
			{
				value = "[" + this.hidtb_hegaoren.Value.TrimEnd(new char[]
				{
					','
				}) + "]";
				List<Reciver> list2 = JsonConvert.DeserializeObject<List<Reciver>>(value);
				using (List<Reciver>.Enumerator enumerator = list2.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Reciver reciver = enumerator.Current;
						list.Add(new OA.Model.OA_GongWen_View_Record
						{
							Viewer = new Guid(reciver.UserId),
							ViewerType = 1.ToString(),
							IsRead = 0,
							Creator = new Guid(base.UserId),
							CreatTime = DateTime.Now
						});
					}
					goto IL_1B1;
				}
			}
			if (!string.IsNullOrEmpty(this.hidtb_qianfaren.Value))
			{
				value = "[" + this.hidtb_qianfaren.Value.TrimEnd(new char[]
				{
					','
				}) + "]";
				List<Reciver> list3 = JsonConvert.DeserializeObject<List<Reciver>>(value);
				foreach (Reciver reciver2 in list3)
				{
					list.Add(new OA.Model.OA_GongWen_View_Record
					{
						Viewer = new Guid(reciver2.UserId),
						ViewerType = 4.ToString(),
						IsRead = 0,
						Creator = new Guid(base.UserId),
						CreatTime = DateTime.Now
					});
				}
			}
			IL_1B1:
			if (!string.IsNullOrEmpty(this.hidtb_zhusong.Value))
			{
				value = "[" + this.hidtb_zhusong.Value.TrimEnd(new char[]
				{
					','
				}) + "]";
				List<Reciver> list4 = JsonConvert.DeserializeObject<List<Reciver>>(value);
				list.Add(new OA.Model.OA_GongWen_View_Record
				{
					Viewer = new Guid(list4[0].UserId),
					ViewerType = 2.ToString(),
					IsRead = 0,
					Creator = new Guid(base.UserId),
					CreatTime = DateTime.Now
				});
			}
			if (!string.IsNullOrEmpty(this.hidtb_chaosong.Value))
			{
				value = "[" + this.hidtb_chaosong.Value.TrimEnd(new char[]
				{
					','
				}) + "]";
				List<Reciver> list5 = JsonConvert.DeserializeObject<List<Reciver>>(value);
				foreach (Reciver reciver3 in list5)
				{
					list.Add(new OA.Model.OA_GongWen_View_Record
					{
						Viewer = new Guid(reciver3.UserId),
						ViewerType = 3.ToString(),
						IsRead = 0,
						Creator = new Guid(base.UserId),
						CreatTime = DateTime.Now
					});
				}
			}
			return list;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0001BAD4 File Offset: 0x00019CD4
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

		// Token: 0x04000198 RID: 408
		private OA.Model.OA_GongWen_New model_gongwen = new OA.Model.OA_GongWen_New();

		// Token: 0x04000199 RID: 409
		private OA.BLL.OA_GongWen_New bll_gongwen = new OA.BLL.OA_GongWen_New();

		// Token: 0x0400019A RID: 410
		private OA.Model.OA_GongWen_View_Record model_gongwen_record = new OA.Model.OA_GongWen_View_Record();

		// Token: 0x0400019B RID: 411
		private OA.BLL.OA_GongWen_View_Record bll_gongwen_record = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x0400019C RID: 412
		private OA.Model.OA_GongWen_Operations model_operations = new OA.Model.OA_GongWen_Operations();

		// Token: 0x0400019D RID: 413
		private OA.BLL.OA_GongWen_Operations bll_operations = new OA.BLL.OA_GongWen_Operations();

		// Token: 0x0400019E RID: 414
		private OA.Model.OA_GongWen_Files_New model_gongwen_file = new OA.Model.OA_GongWen_Files_New();

		// Token: 0x0400019F RID: 415
		private OA.BLL.OA_GongWen_Files_New bll_gongwen_file = new OA.BLL.OA_GongWen_Files_New();

		// Token: 0x040001A0 RID: 416
		private YunEdu.BLL.UserInfos bll_uifo = new YunEdu.BLL.UserInfos();

		// Token: 0x040001A1 RID: 417
		private YunEdu.Model.UserInfos model_uifo = new YunEdu.Model.UserInfos();

		// Token: 0x040001A2 RID: 418
		public Guid Id;

		// Token: 0x040001A3 RID: 419
		protected HtmlForm form1;

		// Token: 0x040001A4 RID: 420
		protected TextBox lbltitle;

		// Token: 0x040001A5 RID: 421
		protected TextBox lblgongwenNo;

		// Token: 0x040001A6 RID: 422
		protected TextBox lblServiceUnit;

		// Token: 0x040001A7 RID: 423
		protected HiddenField hidtb_hegaoren;

		// Token: 0x040001A8 RID: 424
		protected HtmlGenericControl tb_zhusong;

		// Token: 0x040001A9 RID: 425
		protected HiddenField hidtb_zhusong;

		// Token: 0x040001AA RID: 426
		protected HtmlGenericControl tb_chaosong;

		// Token: 0x040001AB RID: 427
		protected HiddenField hidtb_chaosong;

		// Token: 0x040001AC RID: 428
		protected TextBox lblRange;

		// Token: 0x040001AD RID: 429
		protected TextBox lblProofing;

		// Token: 0x040001AE RID: 430
		protected TextBox lblNum;

		// Token: 0x040001AF RID: 431
		protected HiddenField hidUploadFile;

		// Token: 0x040001B0 RID: 432
		protected Literal lblcontent;

		// Token: 0x040001B1 RID: 433
		protected TextBox txtContents;

		// Token: 0x040001B2 RID: 434
		protected HiddenField hidtb_qianfaren;

		// Token: 0x040001B3 RID: 435
		protected Button btnsubmit;

		// Token: 0x040001B4 RID: 436
		protected Button btnreject;

		// Token: 0x040001B5 RID: 437
		protected Button btncancel;
	}
}
