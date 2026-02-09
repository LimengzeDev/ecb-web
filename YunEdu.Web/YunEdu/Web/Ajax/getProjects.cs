using System;
using System.Web.UI.HtmlControls;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Ajax
{
	// Token: 0x020001E7 RID: 487
	public class getProjects : UserCommon
	{
		// Token: 0x06000E37 RID: 3639 RVA: 0x0012AF44 File Offset: 0x00129144
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["parentId"] != null)
			{
				this._parentId = base.Request.QueryString["parentId"].ToString();
			}
			if (base.User.IsInRole("Organizations"))
			{
				YunEdu.Model.Train_Organizations train_Organizations = new YunEdu.Model.Train_Organizations();
				YunEdu.BLL.Train_Organizations train_Organizations2 = new YunEdu.BLL.Train_Organizations();
				train_Organizations = train_Organizations2.GetModel(base.MyUser.UserName);
				if (train_Organizations != null)
				{
					this._orgId = train_Organizations.OrganizationID.ToString();
				}
				else
				{
					this._orgId = Guid.Empty.ToString();
				}
			}
			if (base.User.IsInRole("Teacher") && this._parentId.Equals("0"))
			{
				YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
				YunEdu.Model.UserInfos userInfos2 = new YunEdu.Model.UserInfos();
				string g = base.MyUser.ProviderUserKey.ToString();
				userInfos2 = userInfos.GetModelByUserId(new Guid(g));
				if (userInfos2 != null)
				{
					YunEdu.BLL.Train_NewUsers train_NewUsers = new YunEdu.BLL.Train_NewUsers();
					YunEdu.Model.Train_NewUsers train_NewUsers2 = new YunEdu.Model.Train_NewUsers();
					train_NewUsers2 = train_NewUsers.GetModelUserIdModelId(new Guid(g), 1);
					if (train_NewUsers2 != null)
					{
						if (train_NewUsers2.ProjectId.ToString().Equals(Guid.Empty.ToString()))
						{
							if (train_NewUsers2.TrainSubject.Equals("幼儿园"))
							{
								this._strWhere = this._strWhere + " and columnId in (select parentId from Train_Infos where isdoing=1 and IsPassed=1 and ispublished=1 and parentId<>0 and (XueKeID='" + train_NewUsers2.TrainSubject + "' or xuekeId='是'))";
							}
							else
							{
								this._strWhere = this._strWhere + " and columnId in (select parentId from Train_Infos where isdoing=1 and IsPassed=1 and ispublished=1 and parentId<>0 and XueKeID='" + train_NewUsers2.TrainSubject + "')";
							}
						}
						else
						{
							this._strWhere = this._strWhere + " and columnId in (select parentId from Train_Infos where projectId='" + train_NewUsers2.ProjectId.ToString() + "'  and IsPassed=1 and ispublished=1 )";
						}
					}
					else
					{
						this._strWhere += " and columnId in (select parentId from Train_Infos where isdoing=1 and parentId<>0  and IsPassed=1 and ispublished=1)";
					}
				}
				else
				{
					this._strWhere = this._strWhere + " and parentId=" + this._parentId;
				}
			}
			else if (base.User.IsInRole("Teacher") && !this._parentId.Equals("0"))
			{
				YunEdu.BLL.UserInfos userInfos3 = new YunEdu.BLL.UserInfos();
				YunEdu.Model.UserInfos userInfos4 = new YunEdu.Model.UserInfos();
				string g2 = base.MyUser.ProviderUserKey.ToString();
				userInfos4 = userInfos3.GetModelByUserId(new Guid(g2));
				if (userInfos4 != null)
				{
					YunEdu.BLL.Train_NewUsers train_NewUsers3 = new YunEdu.BLL.Train_NewUsers();
					YunEdu.Model.Train_NewUsers train_NewUsers4 = new YunEdu.Model.Train_NewUsers();
					train_NewUsers4 = train_NewUsers3.GetModelUserIdModelId(new Guid(g2), 1);
					if (train_NewUsers4 != null)
					{
						if (train_NewUsers4.ProjectId.ToString().Equals(Guid.Empty.ToString()))
						{
							if (train_NewUsers4.TrainSubject.Equals("幼儿园"))
							{
								string strWhere = this._strWhere;
								this._strWhere = string.Concat(new string[]
								{
									strWhere,
									" and parentId=",
									this._parentId,
									" and (XueKeID='",
									train_NewUsers4.TrainSubject,
									"' or xuekeId='是')"
								});
							}
							else
							{
								string strWhere2 = this._strWhere;
								this._strWhere = string.Concat(new string[]
								{
									strWhere2,
									" and parentId=",
									this._parentId,
									" and XueKeID='",
									train_NewUsers4.TrainSubject,
									"'"
								});
							}
						}
						else
						{
							object strWhere3 = this._strWhere;
							this._strWhere = string.Concat(new object[]
							{
								strWhere3,
								" and parentId=",
								this._parentId,
								" and projectId='",
								train_NewUsers4.ProjectId,
								"'"
							});
						}
					}
					else
					{
						this._strWhere = this._strWhere + " and parentId=" + this._parentId;
					}
				}
				else
				{
					this._strWhere = this._strWhere + " and parentId=" + this._parentId;
				}
			}
			else if (base.User.IsInRole("Organizations"))
			{
				string strWhere4 = this._strWhere;
				this._strWhere = string.Concat(new string[]
				{
					strWhere4,
					" and parentId=",
					this._parentId,
					" and projectId in (select projectId from  Train_OrgInfos where orgId='",
					this._orgId,
					"') and IsPassed=1 and ispublished=1"
				});
			}
			else
			{
				this._strWhere = this._strWhere + " and parentId=" + this._parentId;
			}
			string s = JsonConvert.SerializeObject(GetRecordByPageOrder.GetListByVW("Train_Infos", 0, "ColumnID,ProjectId,ProjectTitle,ProjectLink", this._strWhere, "newid() asc", null).Tables[0], new JsonConverter[]
			{
				new DataTableConverter()
			});
			base.Response.Clear();
			base.Response.Write(s);
			base.Response.End();
		}

		// Token: 0x04001E2B RID: 7723
		private string _strWhere = " IsDoing=1 and IsPassed=1 and ispublished=1";

		// Token: 0x04001E2C RID: 7724
		private string _parentId = "0";

		// Token: 0x04001E2D RID: 7725
		private string _orgId = Guid.Empty.ToString();

		// Token: 0x04001E2E RID: 7726
		protected HtmlForm form1;
	}
}
