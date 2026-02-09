using System;
using System.Web.UI.HtmlControls;
using YunEdu.BLL;
using YunEdu.Model;
using YunEdu.Web.com.jxteacher.www;

namespace YunEdu.Web.Ajax
{
	// Token: 0x020001EB RID: 491
	public class train_newuser_cu : UserCommon
	{
		// Token: 0x06000E3F RID: 3647 RVA: 0x0012C370 File Offset: 0x0012A570
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["projectId"] != null)
			{
				this._modelId = base.Request.QueryString["modelId"].ToString();
			}
			if (base.Request.QueryString["projectId"] != null)
			{
				this._projectId = base.Request.QueryString["projectId"].ToString();
				YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
				YunEdu.Model.UserInfos userInfos2 = new YunEdu.Model.UserInfos();
				string g = base.MyUser.ProviderUserKey.ToString();
				userInfos2 = userInfos.GetModelByUserId(new Guid(g));
				if (userInfos2 != null)
				{
					YunEdu.BLL.Train_NewUsers train_NewUsers = new YunEdu.BLL.Train_NewUsers();
					YunEdu.Model.Train_NewUsers train_NewUsers2 = new YunEdu.Model.Train_NewUsers();
					if (this._modelId.Equals("1"))
					{
						train_NewUsers2 = train_NewUsers.GetModelUserIdModelId(new Guid(g), 1);
					}
					else
					{
						train_NewUsers2 = train_NewUsers.GetModelUserIdModelId(new Guid(g), 2);
					}
					if (train_NewUsers2 != null)
					{
						if (this._modelId.Equals("1"))
						{
							train_NewUsers2.ProjectId = new Guid(this._projectId);
						}
						else
						{
							train_NewUsers2.IsCheckedBy = new Guid(this._projectId);
						}
						train_NewUsers2.DenyReason = base.Request.UserHostAddress;
						train_NewUsers2.OperatTime = new DateTime?(DateTime.Now);
						train_NewUsers.Update(train_NewUsers2);
						if (this._modelId.Equals("2"))
						{
							Cms_Site_Users cms_Site_Users = new Cms_Site_Users();
							cms_Site_Users.CreateSiteUsers(userInfos2.UserNo, this._projectId);
						}
					}
					else
					{
						train_NewUsers2 = new YunEdu.Model.Train_NewUsers();
						train_NewUsers2.TrainUserID = Guid.NewGuid();
						train_NewUsers2.UserId = userInfos2.UserID;
						train_NewUsers2.ColumnId = new int?(userInfos2.ColumnId);
						train_NewUsers2.ColumnPath = userInfos2.ColumnPath;
						train_NewUsers2.CreateDate = new DateTime?(DateTime.Now);
						train_NewUsers2.OperatTime = new DateTime?(DateTime.Now);
						train_NewUsers2.IsDeny = false;
						train_NewUsers2.DenyReason = "";
						train_NewUsers2.PassTime = new DateTime?(DateTime.Now);
						train_NewUsers2.IsPassed = false;
						train_NewUsers2.PassedBy = new Guid(g);
						train_NewUsers2.Achievement = "";
						train_NewUsers2.IsOnline = true;
						train_NewUsers2.ProjectId = new Guid(this._projectId);
						train_NewUsers2.IsChecked = false;
						train_NewUsers2.IsCheckedBy = Guid.Empty;
						train_NewUsers2.IsCheckedTime = new DateTime?(DateTime.Now);
						train_NewUsers2.CertIdPreFix = "";
						train_NewUsers2.CertIdPreFixNo = new int?(0);
						train_NewUsers2.CertId = "";
						train_NewUsers2.IsCountyPassed = false;
						train_NewUsers2.IsCountyPassedTime = new DateTime?(DateTime.Now);
						train_NewUsers2.IsCityPassed = false;
						train_NewUsers2.IsCityPassedTime = new DateTime?(DateTime.Now);
						train_NewUsers2.IsOK = false;
						train_NewUsers2.IsOKTime = new DateTime?(DateTime.Now);
						train_NewUsers2.UserTypeId = new int?(0);
						train_NewUsers2.ModelId = new int?(int.Parse(this._modelId));
						train_NewUsers2.DenyReason = base.Request.UserHostAddress;
						train_NewUsers2.OperatTime = new DateTime?(DateTime.Now);
						YunEdu.Model.Train_Infos train_Infos = new YunEdu.Model.Train_Infos();
						YunEdu.BLL.Train_Infos train_Infos2 = new YunEdu.BLL.Train_Infos();
						train_Infos = train_Infos2.GetModelByProjectId(new Guid(this._projectId));
						if (train_Infos != null)
						{
							train_NewUsers2.XueDuan = train_Infos.XuDuanId;
							if (train_Infos.XueKeID.Equals("是"))
							{
								train_NewUsers2.TrainSubject = "幼儿园";
							}
							else
							{
								train_NewUsers2.TrainSubject = train_Infos.XueKeID;
							}
							if (this._modelId.Equals("1"))
							{
								train_NewUsers2.ModelId = new int?(1);
								train_NewUsers2.ProjectId = new Guid(this._projectId);
								train_NewUsers.Add(train_NewUsers2);
							}
							else
							{
								train_NewUsers2.ModelId = new int?(2);
								train_NewUsers2.IsCheckedBy = Guid.Empty;
								train_NewUsers2.TrainUserID = Guid.NewGuid();
								if (train_Infos.XuDuanId.Equals("幼儿园"))
								{
									train_NewUsers2.ProjectId = new Guid("c2b6b0fb-e8ea-4770-8f99-f274255d1ca9");
								}
								else
								{
									train_NewUsers2.ProjectId = new Guid("e0935776-a814-4994-b7d2-ab8e0dfb14a3");
								}
								train_NewUsers.Add(train_NewUsers2);
							}
						}
						else if (this._modelId.Equals("2"))
						{
							train_NewUsers2.ProjectId = new Guid("e0935776-a814-4994-b7d2-ab8e0dfb14a3");
							train_NewUsers.Add(train_NewUsers2);
						}
					}
				}
			}
			string s = "[{\"Result\":\"0\",\"Message\":\"选择成功！\",\"ErrCode\":\"0\"}]";
			base.Response.Clear();
			base.Response.Write(s);
			base.Response.End();
		}

		// Token: 0x04001E37 RID: 7735
		private string _strWhere = " ";

		// Token: 0x04001E38 RID: 7736
		private string _projectId = "0";

		// Token: 0x04001E39 RID: 7737
		private string _modelId = "1";

		// Token: 0x04001E3A RID: 7738
		protected HtmlForm form1;
	}
}
