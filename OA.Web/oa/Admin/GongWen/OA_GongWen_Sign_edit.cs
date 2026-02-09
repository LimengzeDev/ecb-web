using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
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
	// Token: 0x0200004B RID: 75
	public class OA_GongWen_Sign_edit : AdminCommonJC
	{
		// Token: 0x060001E8 RID: 488 RVA: 0x00028D90 File Offset: 0x00026F90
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

		// Token: 0x060001E9 RID: 489 RVA: 0x00028E24 File Offset: 0x00027024
		public void Show()
		{
			this.modelGongWen = this.bllGongWen.GetModel(this.GongWenId);
			if (this.modelGongWen != null)
			{
				this.txtTitle.Text = YunEdu.Common.StringHelper.ToHtml(this.modelGongWen.Title);
				this.txtGongWenNo.Text = YunEdu.Common.StringHelper.ToHtml(this.modelGongWen.GongWenNo);
				this.txtServiceUnit.Text = YunEdu.Common.StringHelper.ToHtml(this.modelGongWen.ServiceUnit);
				this.txtRange.Text = YunEdu.Common.StringHelper.ToHtml(this.modelGongWen.Range);
				this.txtProofing.Text = YunEdu.Common.StringHelper.ToHtml(this.modelGongWen.Proofing);
				this.txtNum.Text = YunEdu.Common.StringHelper.ToHtml(this.modelGongWen.Num);
				this.lblGongWenConent.Text = this.modelGongWen.GongWenConent;
				string[] viewerInfoStrLast = this.bllGongWenView.GetViewerInfoStrLast(this.modelGongWen.Id, CommonEnum.ViewerType.zhusongren, true);
				this.hidzhusongren.Value = viewerInfoStrLast[1];
				string[] viewerInfoStrLast2 = this.bllGongWenView.GetViewerInfoStrLast(this.modelGongWen.Id, CommonEnum.ViewerType.chaosongren, true);
				this.hidchaosongren.Value = viewerInfoStrLast2[1];
				StringBuilder stringBuilder = new StringBuilder();
				DataSet list = new OA.BLL.OA_GongWen_Files_New().GetList("GongWenId='" + this.GongWenId + "'");
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("<dl>");
					stringBuilder.AppendFormat("<dt>{0} ", dataRow["FileName"].ToString() + "." + dataRow["FilePath"].ToString().Split(new char[]
					{
						'.'
					})[1]);
					stringBuilder.AppendFormat(" <a href=\"{0}\" target=_blank>下载</a></dt>", dataRow["FilePath"].ToString());
					stringBuilder.Append("</dl>");
				}
				if (stringBuilder.Length == 0)
				{
					stringBuilder.Append("<dd><dl class=\"dl0\"><dt>暂无文件</dt></dl></dd>");
				}
				this.Literalflie.Text = stringBuilder.ToString();
			}
		}

		// Token: 0x060001EA RID: 490 RVA: 0x000290B0 File Offset: 0x000272B0
		protected void btnSave_Click(object sender, EventArgs e)
		{
			this.btnSave.Enabled = false;
			if (!string.IsNullOrEmpty(this.txtContents.Text.Trim()) && !string.IsNullOrEmpty(this.hidjieshouren.Value))
			{
				string mark = YunEdu.Common.StringHelper.ToText(this.txtContents.Text.Trim());
				try
				{
					this.modelGongWen = this.bllGongWen.GetModel(this.GongWenId);
					if (this.modelGongWen != null)
					{
						this.modelGongWenView = this.bllGongWenView.GetModel(this.modelGongWen.Id, CommonEnum.ViewerType.qianfa, this.modelGongWen.LevelInside, new Guid(base.UserId), "LevelInside");
						if (this.modelGongWenView != null)
						{
							this.modelGongWenView.Mark = mark;
							this.modelGongWenView.CheckResult = new int?(1);
							this.modelGongWenView.IsRead = 1;
							this.modelGongWenView.UpdateTime = new DateTime?(DateTime.Now);
							this.modelGongWen.InsidenCode = Convert.ToInt32(CommonEnum.Inside.LiuZhuan).ToString();
							this.modelGongWen.LevelInside = Convert.ToInt32(this.modelGongWen.LevelInside + 1);
							this.modelGongWen.DeliveryTime = new DateTime?(DateTime.Now);
							List<OA.Model.OA_GongWen_View_Record> viewers = this.GetViewers();
							List<OA.Model.OA_GongWen_Files_New> files = new List<OA.Model.OA_GongWen_Files_New>();
							bool flag = this.bllGongWen.UpdateIssideGongWen(this.modelGongWen, this.modelGongWenView, viewers, files, false);
							if (flag)
							{
								OA.Model.OA_GongWen_Operations oa_GongWen_Operations = new OA.Model.OA_GongWen_Operations();
								oa_GongWen_Operations.Id = Guid.NewGuid();
								oa_GongWen_Operations.ColumnId = base.modelAreaUser.ColumnID;
								oa_GongWen_Operations.ColumnPath = base.modelAreaUser.ColumnPath;
								oa_GongWen_Operations.GongWenId = this.GongWenId;
								oa_GongWen_Operations.KeyId = this.modelGongWenView.Id.ToString();
								oa_GongWen_Operations.OperationCode = Convert.ToInt32(CommonEnum.OperationCode_inside.Toqianfa).ToString();
								oa_GongWen_Operations.Issued = false;
								oa_GongWen_Operations.CreateTime = DateTime.Now;
								oa_GongWen_Operations.Creator = new Guid(base.UserId);
								new OA.BLL.OA_GongWen_Operations().Add(oa_GongWen_Operations);
								try
								{
									QySendMessageApi qySendMessageApi = new QySendMessageApi();
									YunEdu.BLL.aspnet_Modules_m aspnet_Modules_m = new YunEdu.BLL.aspnet_Modules_m();
									YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
									string text = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_office_check_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
									List<string> list = new List<string>();
									IEnumerable<OA.Model.OA_GongWen_View_Record> enumerable = from n in viewers
									where n.ViewerType == 5.ToString()
									select n;
									string text2 = string.Empty;
									int num = 0;
									foreach (OA.Model.OA_GongWen_View_Record oa_GongWen_View_Record in enumerable)
									{
										num++;
										list.Add(oa_GongWen_View_Record.Viewer.ToString());
										text2 = text2 + aspnet_Users.GetUserName(oa_GongWen_View_Record.Viewer) + "|";
										if (num % 100 == 0 || num == enumerable.Count<OA.Model.OA_GongWen_View_Record>())
										{
											QyNewsMessage qyNewsMessage = new QyNewsMessage();
											QyArticlesNews qyArticlesNews = new QyArticlesNews();
											qyArticlesNews.title = "公文查阅";
											qyArticlesNews.description = "公文\"" + this.modelGongWen.Title + "\"已签发请查阅！";
											qyArticlesNews.picurl = "http://" + base.Request.Url.Authority + "/m/images/gongwen.jpg";
											qyArticlesNews.url = string.Concat(new object[]
											{
												"http://",
												base.Request.Url.Authority,
												"/m/oa/gongwen/gongwen_office_check_edit.html?category=yun&MenuId=",
												text,
												"&id=",
												this.modelGongWen.Id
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
						}
						YunEdu.Common.MessageBox.ResponseScript(this.Page, " showMessage('btnSave', 'true', '签发完成！', 1);");
					}
					return;
				}
				catch (Exception)
				{
					this.btnSave.Enabled = true;
					YunEdu.Common.MessageBox.ResponseScript(this.Page, " showMessage('btnSave', 'false', '签发失败！', 2);");
					return;
				}
			}
			this.btnSave.Enabled = true;
			YunEdu.Common.MessageBox.ResponseScript(this.Page, " showMessage('btnSave', 'false', '信息不全，请检查！', 2);");
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00029598 File Offset: 0x00027798
		protected void btnReject_Click(object sender, EventArgs e)
		{
			this.btnReject.Enabled = false;
			if (!string.IsNullOrEmpty(this.txtContents.Text.Trim()))
			{
				string mark = YunEdu.Common.StringHelper.ToText(this.txtContents.Text.Trim());
				OA.Model.OA_GongWen_Operations oa_GongWen_Operations = new OA.Model.OA_GongWen_Operations();
				try
				{
					this.modelGongWen = this.bllGongWen.GetModel(this.GongWenId);
					if (this.modelGongWen != null)
					{
						this.modelGongWenView = this.bllGongWenView.GetModel(this.modelGongWen.Id, CommonEnum.ViewerType.qianfa, this.modelGongWen.LevelInside, new Guid(base.UserId), "LevelInside");
						if (this.modelGongWenView != null && this.modelGongWenView != null)
						{
							this.modelGongWenView.Mark = mark;
							this.modelGongWenView.CheckResult = new int?(2);
							this.modelGongWenView.IsRead = 1;
							this.modelGongWenView.UpdateTime = new DateTime?(DateTime.Now);
							this.bllGongWenView.Update(this.modelGongWenView);
							oa_GongWen_Operations.Id = Guid.NewGuid();
							oa_GongWen_Operations.ColumnId = base.modelAreaUser.ColumnID;
							oa_GongWen_Operations.ColumnPath = base.modelAreaUser.ColumnPath;
							oa_GongWen_Operations.GongWenId = this.GongWenId;
							oa_GongWen_Operations.KeyId = this.modelGongWenView.Id.ToString();
							oa_GongWen_Operations.OperationCode = Convert.ToInt32(CommonEnum.OperationCode_inside.Reject).ToString();
							oa_GongWen_Operations.Issued = false;
							oa_GongWen_Operations.CreateTime = DateTime.Now;
							oa_GongWen_Operations.Creator = new Guid(base.UserId);
							new OA.BLL.OA_GongWen_Operations().Add(oa_GongWen_Operations);
						}
						this.modelGongWen.InsidenCode = Convert.ToInt32(CommonEnum.Inside.Reject).ToString();
						this.modelGongWen.LevelInside = Convert.ToInt32(this.modelGongWen.LevelInside + 1);
						this.bllGongWen.Update(this.modelGongWen);
						try
						{
							QySendMessageApi qySendMessageApi = new QySendMessageApi();
							YunEdu.BLL.aspnet_Modules_m aspnet_Modules_m = new YunEdu.BLL.aspnet_Modules_m();
							YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
							string text = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
							QyNewsMessage qyNewsMessage = new QyNewsMessage();
							QyArticlesNews qyArticlesNews = new QyArticlesNews();
							qyArticlesNews.title = "公文被驳回";
							qyArticlesNews.description = "签发人" + aspnet_Users.GetCName(new Guid(base.UserId)) + "驳回了你的公文！";
							qyArticlesNews.picurl = "http://" + base.Request.Url.Authority + "/m/images/gongwen.jpg";
							qyArticlesNews.url = string.Concat(new object[]
							{
								"http://",
								base.Request.Url.Authority,
								"/m/oa/gongwen/gongwen_edit.html?category=yun&MenuId=",
								text,
								"&id=",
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
						YunEdu.Common.MessageBox.ResponseScript(this.Page, " showMessage('btnSave', 'true', '驳回完成！', 1);");
					}
					return;
				}
				catch (Exception)
				{
					this.btnReject.Enabled = true;
					YunEdu.Common.MessageBox.ResponseScript(this.Page, " showMessage('btnSave', 'false', '驳回失败！', 2);");
					return;
				}
			}
			this.btnReject.Enabled = true;
			YunEdu.Common.MessageBox.ResponseScript(this.Page, " showMessage('btnSave', 'false', '请填写签发意见！', 2);");
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00029988 File Offset: 0x00027B88
		private List<OA.Model.OA_GongWen_View_Record> GetViewers()
		{
			string value = string.Empty;
			List<OA.Model.OA_GongWen_View_Record> list = new List<OA.Model.OA_GongWen_View_Record>();
			if (!string.IsNullOrEmpty(this.hidjieshouren.Value))
			{
				value = "[" + this.hidjieshouren.Value.TrimEnd(new char[]
				{
					','
				}) + "]";
				List<Reciver> list2 = JsonConvert.DeserializeObject<List<Reciver>>(value);
				foreach (Reciver reciver in list2)
				{
					list.Add(new OA.Model.OA_GongWen_View_Record
					{
						Viewer = new Guid(reciver.UserId),
						ViewerType = 5.ToString(),
						IsRead = 0,
						Creator = new Guid(base.UserId),
						CreatTime = DateTime.Now
					});
				}
			}
			if (!string.IsNullOrEmpty(this.hidzhusongren.Value))
			{
				value = "[" + this.hidzhusongren.Value.TrimEnd(new char[]
				{
					','
				}) + "]";
				List<Reciver> list3 = JsonConvert.DeserializeObject<List<Reciver>>(value);
				list.Add(new OA.Model.OA_GongWen_View_Record
				{
					Viewer = new Guid(list3[0].UserId),
					ViewerType = 2.ToString(),
					IsRead = 0,
					Creator = new Guid(base.UserId),
					CreatTime = DateTime.Now
				});
			}
			if (!string.IsNullOrEmpty(this.hidchaosongren.Value))
			{
				value = "[" + this.hidchaosongren.Value.TrimEnd(new char[]
				{
					','
				}) + "]";
				List<Reciver> list4 = JsonConvert.DeserializeObject<List<Reciver>>(value);
				foreach (Reciver reciver2 in list4)
				{
					list.Add(new OA.Model.OA_GongWen_View_Record
					{
						Viewer = new Guid(reciver2.UserId),
						ViewerType = 3.ToString(),
						IsRead = 0,
						Creator = new Guid(base.UserId),
						CreatTime = DateTime.Now
					});
				}
			}
			return list;
		}

		// Token: 0x04000368 RID: 872
		public Guid GongWenId = Guid.Empty;

		// Token: 0x04000369 RID: 873
		private OA.Model.OA_GongWen_New modelGongWen = new OA.Model.OA_GongWen_New();

		// Token: 0x0400036A RID: 874
		private OA.BLL.OA_GongWen_New bllGongWen = new OA.BLL.OA_GongWen_New();

		// Token: 0x0400036B RID: 875
		private OA.Model.OA_GongWen_View_Record modelGongWenView = new OA.Model.OA_GongWen_View_Record();

		// Token: 0x0400036C RID: 876
		private OA.BLL.OA_GongWen_View_Record bllGongWenView = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x0400036D RID: 877
		private YunEdu.Model.aspnet_Membership modelship = new YunEdu.Model.aspnet_Membership();

		// Token: 0x0400036E RID: 878
		private YunEdu.BLL.aspnet_Membership bllship = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x0400036F RID: 879
		protected HtmlForm form1;

		// Token: 0x04000370 RID: 880
		protected TextBox txtTitle;

		// Token: 0x04000371 RID: 881
		protected TextBox txtGongWenNo;

		// Token: 0x04000372 RID: 882
		protected TextBox txtServiceUnit;

		// Token: 0x04000373 RID: 883
		protected HiddenField hidjieshouren;

		// Token: 0x04000374 RID: 884
		protected HiddenField hidzhusongren;

		// Token: 0x04000375 RID: 885
		protected HiddenField hidchaosongren;

		// Token: 0x04000376 RID: 886
		protected TextBox txtRange;

		// Token: 0x04000377 RID: 887
		protected TextBox txtProofing;

		// Token: 0x04000378 RID: 888
		protected TextBox txtNum;

		// Token: 0x04000379 RID: 889
		protected Literal Literalflie;

		// Token: 0x0400037A RID: 890
		protected Literal lblGongWenConent;

		// Token: 0x0400037B RID: 891
		protected TextBox txtContents;

		// Token: 0x0400037C RID: 892
		protected Button btnSave;

		// Token: 0x0400037D RID: 893
		protected Button btnReject;
	}
}
