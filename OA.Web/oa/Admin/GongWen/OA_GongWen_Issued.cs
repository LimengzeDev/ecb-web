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
	// Token: 0x02000035 RID: 53
	public class OA_GongWen_Issued : AdminCommonJC
	{
		// Token: 0x06000147 RID: 327 RVA: 0x0001EE98 File Offset: 0x0001D098
		protected void Page_Load(object sender, EventArgs e)
		{
			string id = base.Request.QueryString["id"];
			if (!base.IsPostBack)
			{
				this.ShowInfo(id);
			}
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0001EECC File Offset: 0x0001D0CC
		private void ShowInfo(string id)
		{
			Guid id2;
			if (Guid.TryParse(id, out id2))
			{
				OA.Model.OA_GongWen_New model = this.bll_gongwen.GetModel(id2);
				if (model != null)
				{
					this.txtTitle.Text = YunEdu.Common.StringHelper.ToHtml(model.Title);
					this.txtGongWenNo.Text = YunEdu.Common.StringHelper.ToHtml(model.GongWenNo);
					this.txtServiceUnit.Text = YunEdu.Common.StringHelper.ToHtml(model.ServiceUnit);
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
					this.hidGongWenId.Value = model.Id.ToString();
				}
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0001F074 File Offset: 0x0001D274
		private List<OA.Model.OA_GongWen_View_Record> GetViewers()
		{
			List<OA.Model.OA_GongWen_View_Record> list = new List<OA.Model.OA_GongWen_View_Record>();
			list.Add(new OA.Model.OA_GongWen_View_Record
			{
				Viewer = new Guid(base.UserId),
				ViewerType = 6.ToString(),
				IsRead = 1,
				Mark = YunEdu.Common.StringHelper.ToText(this.txtContents.Text),
				UpdateTime = new DateTime?(DateTime.Now),
				LevelIssued = 1,
				CreatTime = DateTime.Now,
				Creator = new Guid(base.UserId),
				ColumnId = base.modelAreaUser.ColumnID,
				ColumnPath = base.modelAreaUser.ColumnPath
			});
			if (!string.IsNullOrEmpty(this.hidReciver.Value))
			{
				string value = "[" + this.hidReciver.Value.TrimEnd(new char[]
				{
					','
				}) + "]";
				List<Reciver> list2 = JsonConvert.DeserializeObject<List<Reciver>>(value);
				YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
				foreach (Reciver reciver in list2)
				{
					YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(reciver.UserId));
					list.Add(new OA.Model.OA_GongWen_View_Record
					{
						Viewer = model.UserId,
						ViewerType = 7.ToString(),
						ColumnId = model.ColumnID,
						ColumnPath = model.ColumnPath,
						IsRead = 0,
						LevelIssued = 2,
						CreatTime = DateTime.Now,
						Creator = new Guid(base.UserId)
					});
				}
			}
			return list;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0001F254 File Offset: 0x0001D454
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
						CreateTime = DateTime.Now,
						CreateUser = new Guid(base.UserId),
						TypeCode = 2.ToString(),
						ColumnId = base.modelAreaUser.ColumnID,
						ColumnPath = base.modelAreaUser.ColumnPath
					});
				}
			}
			return list;
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0001F364 File Offset: 0x0001D564
		private void AddGongWen()
		{
			OA.Model.OA_GongWen_New oa_GongWen_New = new OA.Model.OA_GongWen_New();
			this.SetData(oa_GongWen_New);
			oa_GongWen_New.ColumnId = base.modelAreaUser.ColumnID;
			oa_GongWen_New.ColumnPath = base.modelAreaUser.ColumnPath;
			oa_GongWen_New.IssuedCode = 2.ToString();
			oa_GongWen_New.Creator = new Guid(base.UserId);
			oa_GongWen_New.CreateTime = DateTime.Now;
			oa_GongWen_New.LevelInside = 2;
			List<OA.Model.OA_GongWen_View_Record> viewers = this.GetViewers();
			List<OA.Model.OA_GongWen_Files_New> files = this.GetFiles();
			bool flag = this.bll_gongwen.AddIssued(oa_GongWen_New, viewers, files);
			if (flag)
			{
				OA.Model.OA_GongWen_Operations oa_GongWen_Operations = new OA.Model.OA_GongWen_Operations();
				oa_GongWen_Operations.Id = Guid.NewGuid();
				oa_GongWen_Operations.ColumnId = base.modelAreaUser.ColumnID;
				oa_GongWen_Operations.ColumnPath = base.modelAreaUser.ColumnPath;
				oa_GongWen_Operations.GongWenId = oa_GongWen_New.Id;
				oa_GongWen_Operations.KeyId = viewers.Find((OA.Model.OA_GongWen_View_Record r) => r.ViewerType == 6.ToString()).Id.ToString();
				oa_GongWen_Operations.OperationCode = Convert.ToInt32(CommonEnum.OperationCode_issued.issued).ToString();
				oa_GongWen_Operations.Issued = true;
				oa_GongWen_Operations.CreateTime = DateTime.Now;
				oa_GongWen_Operations.Creator = new Guid(base.UserId);
				this.bll_operation.Add(oa_GongWen_Operations);
			}
			if (flag)
			{
				YunEdu.Common.MessageBox.ResponseScript(this, "showMessage('btnSave','true','下发成功！',1)");
				return;
			}
			YunEdu.Common.MessageBox.ResponseScript(this, "showMessage('btnSave','false','下发失败！',2)");
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0001F52C File Offset: 0x0001D72C
		private void EditGongWen()
		{
			bool flag = false;
			Guid id = new Guid(this.hidGongWenId.Value);
			OA.Model.OA_GongWen_New model = this.bll_gongwen.GetModel(id);
			if (model != null)
			{
				this.SetData(model);
				List<OA.Model.OA_GongWen_View_Record> viewers = this.GetViewers();
				List<OA.Model.OA_GongWen_Files_New> files = this.GetFiles();
				model.IssuedCode = 2.ToString();
				model.LevelIssued = 2;
				flag = this.bll_gongwen.IssuedGongWen(model, viewers, files);
				if (flag)
				{
					OA.Model.OA_GongWen_Operations oa_GongWen_Operations = new OA.Model.OA_GongWen_Operations();
					oa_GongWen_Operations.Id = Guid.NewGuid();
					oa_GongWen_Operations.ColumnId = base.modelAreaUser.ColumnID;
					oa_GongWen_Operations.ColumnPath = base.modelAreaUser.ColumnPath;
					oa_GongWen_Operations.GongWenId = model.Id;
					oa_GongWen_Operations.KeyId = viewers.Find((OA.Model.OA_GongWen_View_Record r) => r.ViewerType == 6.ToString()).Id.ToString();
					oa_GongWen_Operations.OperationCode = Convert.ToInt32(CommonEnum.OperationCode_issued.issued).ToString();
					oa_GongWen_Operations.Issued = true;
					oa_GongWen_Operations.CreateTime = DateTime.Now;
					oa_GongWen_Operations.Creator = new Guid(base.UserId);
					this.bll_operation.Add(oa_GongWen_Operations);
					try
					{
						QySendMessageApi qySendMessageApi = new QySendMessageApi();
						YunEdu.BLL.aspnet_Modules_m aspnet_Modules_m = new YunEdu.BLL.aspnet_Modules_m();
						YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
						string text = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_handle_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
						List<string> list = new List<string>();
						IEnumerable<OA.Model.OA_GongWen_View_Record> enumerable = from n in viewers
						where n.ViewerType == 7.ToString()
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
								qyArticlesNews.title = "公文下发";
								qyArticlesNews.description = "公文\"" + model.Title + "\"已下发请签收！";
								qyArticlesNews.picurl = "http://" + base.Request.Url.Authority + "/m/images/gongwen.jpg";
								qyArticlesNews.url = string.Concat(new object[]
								{
									"http://",
									base.Request.Url.Authority,
									"/m/oa/gongwen/gongwen_handle_edit.html?category=yun&MenuId=",
									text,
									"&id=",
									model.Id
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
			if (flag)
			{
				YunEdu.Common.MessageBox.ResponseScript(this, "showMessage('btnSave','true','下发成功！',1)");
				return;
			}
			YunEdu.Common.MessageBox.ResponseScript(this, "showMessage('btnSave','false','下发失败！',2)");
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0001F8D4 File Offset: 0x0001DAD4
		private void SetData(OA.Model.OA_GongWen_New model)
		{
			model.ReciveTitle = YunEdu.Common.StringHelper.ToText(this.txtTitle.Text.Trim().Replace("\n", "").Replace("\r", ""));
			model.ReciveNo = YunEdu.Common.StringHelper.ToText(this.txtGongWenNo.Text.Trim().Replace("\n", "").Replace("\r", ""));
			model.ReciveUnit = YunEdu.Common.StringHelper.ToText(this.txtServiceUnit.Text.Trim().Replace("\n", "").Replace("\r", ""));
			model.DeliveryTime = new DateTime?(DateTime.Now);
			model.Issued = true;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0001F9A3 File Offset: 0x0001DBA3
		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.hidGongWenId.Value))
			{
				this.EditGongWen();
				return;
			}
			this.AddGongWen();
		}

		// Token: 0x0400021D RID: 541
		private OA.BLL.OA_GongWen_New bll_gongwen = new OA.BLL.OA_GongWen_New();

		// Token: 0x0400021E RID: 542
		private OA.BLL.OA_GongWen_Files_New bll_gongwen_file = new OA.BLL.OA_GongWen_Files_New();

		// Token: 0x0400021F RID: 543
		private OA.BLL.OA_GongWen_Operations bll_operation = new OA.BLL.OA_GongWen_Operations();

		// Token: 0x04000220 RID: 544
		protected HtmlForm form1;

		// Token: 0x04000221 RID: 545
		protected TextBox txtTitle;

		// Token: 0x04000222 RID: 546
		protected TextBox txtGongWenNo;

		// Token: 0x04000223 RID: 547
		protected TextBox txtServiceUnit;

		// Token: 0x04000224 RID: 548
		protected HiddenField hidReciver;

		// Token: 0x04000225 RID: 549
		protected HiddenField hidUploadFile;

		// Token: 0x04000226 RID: 550
		protected TextBox txtContents;

		// Token: 0x04000227 RID: 551
		protected HiddenField hidGongWenId;

		// Token: 0x04000228 RID: 552
		protected Button btnSave;
	}
}
