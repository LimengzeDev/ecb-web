using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using System.Web.Security;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Common.DEncrypt;
using ECB.API.Model;
using Newtonsoft.Json;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x0200007C RID: 124
	public class UserInfo
	{
		// Token: 0x060004EA RID: 1258 RVA: 0x00077168 File Offset: 0x00075368
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getUserByICCard"))
				{
					if (!(text2 == "getMatchingUser"))
					{
						if (text2 == "ICCardBind")
						{
							this.ICCardBind(context);
						}
					}
					else
					{
						this.getMatchingUser(context);
					}
				}
				else
				{
					this.getUserByICCard(context);
				}
			}
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x000771D8 File Offset: 0x000753D8
		private void getUserByICCard(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			UserInfo.IcCard icCard = new UserInfo.IcCard();
			icCard.IsAdmin = false;
			string text = context.Request.QueryString["no"];
			string s = context.Request.QueryString["columnId"];
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(s, out num))
			{
				DataTable dataTable = new ECB.API.BLL.ecb_iccard_bind().GetList("CardNo='" + text + "'").Tables[0];
				Guid guid;
				if (dataTable.Rows.Count > 0)
				{
					this.modelStudent = this.bllStudent.GetModel(new Guid(dataTable.Rows[0]["UserId"].ToString()));
					this.model_Membership = this.bll_Membership.GetModel(new Guid(dataTable.Rows[0]["UserId"].ToString()));
				}
				else if (Guid.TryParse(text, out guid))
				{
					this.modelStudent = this.bllStudent.GetModel(guid);
					this.model_Membership = this.bll_Membership.GetModel(guid);
				}
				else if (text.Split(new char[]
				{
					'|'
				}).Length == 2)
				{
					string text2 = text.Split(new char[]
					{
						'|'
					})[0];
					string password = text.Split(new char[]
					{
						'|'
					})[1];
					MembershipUser user = Membership.GetUser(text2);
					if (user == null)
					{
						ECB.API.BLL.aspnet_Users aspnet_Users = new ECB.API.BLL.aspnet_Users();
						string text3 = aspnet_Users.GetUserNameByAliasAccount(text2);
						if (!string.IsNullOrEmpty(text3))
						{
							text2 = text3;
							user = Membership.GetUser(text2);
						}
					}
					if (user == null)
					{
						ECB.API.BLL.aspnet_Users aspnet_Users = new ECB.API.BLL.aspnet_Users();
						string text3 = aspnet_Users.GetUserNameByMobilePhone(DESEncrypt.Encrypt(text2));
						if (!string.IsNullOrEmpty(text3))
						{
							text2 = text3;
							user = Membership.GetUser(text2);
						}
					}
					if (user == null)
					{
						ECB.API.BLL.aspnet_Users aspnet_Users = new ECB.API.BLL.aspnet_Users();
						string text3 = aspnet_Users.GetUserNameByIdCardNo(text2);
						if (!string.IsNullOrEmpty(text3))
						{
							text2 = text3;
							user = Membership.GetUser(text2);
						}
					}
					if (Membership.ValidateUser(text2, password))
					{
						this.modelStudent = this.bllStudent.GetModel(new Guid(user.ProviderUserKey.ToString()));
						this.model_Membership = this.bll_Membership.GetModel(new Guid(user.ProviderUserKey.ToString()));
					}
					else
					{
						actionResult.msg = "用户名密码错误！";
					}
				}
				else
				{
					actionResult.msg = "该卡号没有绑定用户！";
				}
				if (this.modelStudent != null)
				{
					if (this.modelStudent.ColumnId != num)
					{
						actionResult.code = false;
						actionResult.msg = "本地区下没有该用户";
					}
					else
					{
						icCard.UserId = this.modelStudent.ID;
						icCard.Type = "stu";
						icCard.ClassId = this.modelStudent.ClassID;
						actionResult.code = true;
					}
				}
				else if (this.model_Membership != null)
				{
					if (new ECB.API.BLL.BM_Areas().GetModel(this.model_Membership.ColumnID).ColumnDepth < new ECB.API.BLL.BM_Areas().GetModel(num).ColumnDepth)
					{
						icCard.CountyAdmin = true;
						icCard.IsAdmin = true;
						actionResult.code = true;
					}
					else if (this.model_Membership.ColumnID == num)
					{
						icCard.UserId = this.model_Membership.UserId;
						DataTable dataTable2 = new ECB.API.BLL.aspnet_UsersInRoles().GetList(string.Concat(new object[]
						{
							"ColumnID='",
							this.model_Membership.ColumnID,
							"' AND  UserId='",
							this.model_Membership.UserId,
							"' and ColumnDepth<4"
						})).Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							icCard.CountyAdmin = true;
						}
						dataTable2 = new ECB.API.BLL.aspnet_UsersInRoles().GetList(string.Concat(new object[]
						{
							"ColumnID='",
							this.model_Membership.ColumnID,
							"' AND  UserId='",
							this.model_Membership.UserId,
							"' and ColumnDepth<5"
						})).Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							icCard.IsAdmin = true;
						}
						dataTable2 = new ECB.API.BLL.aspnet_UsersInRoles().GetList(string.Concat(new object[]
						{
							"ColumnID='",
							this.model_Membership.ColumnID,
							"' AND  UserId='",
							this.model_Membership.UserId,
							"' and ColumnDepth=6"
						})).Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							icCard.Type = "tea";
						}
						actionResult.code = true;
					}
					else if (this.model_Membership.ColumnID != num)
					{
						actionResult.code = false;
						actionResult.msg = "本地区下没有该用户";
					}
				}
				else
				{
					actionResult.msg = "用户名或密码有误！";
				}
				actionResult.data = icCard;
			}
			else
			{
				actionResult.msg = "卡号有误！";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00077814 File Offset: 0x00075A14
		private void getMatchingUser(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			List<UserInfo.MatchingUser> list = new List<UserInfo.MatchingUser>();
			string text = context.Request.QueryString["search"];
			string text2 = context.Request.QueryString["id"];
			string text3 = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3))
			{
				string text4 = "";
				string text5 = "";
				string order = "";
				StringBuilder stringBuilder = new StringBuilder();
				if (text3 == "sta")
				{
					text4 = "a.ID UserId, StudentName CName,IdCardNo IDCardNo,UserName UserName,CardNo";
					text5 = "dbo.JC_StudentInfos a LEFT JOIN dbo.ecb_iccard_bind  b ON a.ID=b.UserId";
					stringBuilder.AppendFormat("a.ColumnId='" + text2 + "' AND (StudentName LIKE '{0}%' OR IdCardNo LIKE '{0}%' OR UserName LIKE '{0}%')", DataSecurity.FilteSQLStrAll(StringHelper.ToText(text.Trim())));
					order = "StudentName";
				}
				else if (text3 == "tea")
				{
					text4 = "a.UserID UserId,TName CName,IdCard IDCardNo,UserNo UserName,CardNo";
					text5 = "dbo.UserInfos a LEFT JOIN dbo.ecb_iccard_bind  b ON a.UserID=b.UserId";
					stringBuilder.AppendFormat("a.ColumnId='" + text2 + "'AND (TName LIKE '{0}%' OR IdCard LIKE '{0}%' OR UserNo LIKE '{0}%')", DataSecurity.FilteSQLStrAll(StringHelper.ToText(text.Trim())));
					order = "TName";
				}
				if (text4 != "" && text5 != "")
				{
					DataTable dataTable = this.bllInterface.GetList(0, text4, text5, stringBuilder.ToString(), order).Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						UserInfo.MatchingUser matchingUser = new UserInfo.MatchingUser();
						if (!string.IsNullOrEmpty(dataRow["UserId"].ToString()))
						{
							matchingUser.UserId = new Guid(dataRow["UserId"].ToString());
						}
						if (!string.IsNullOrEmpty(dataRow["CName"].ToString()))
						{
							matchingUser.CName = dataRow["CName"].ToString();
						}
						if (!string.IsNullOrEmpty(dataRow["IDCardNo"].ToString()))
						{
							matchingUser.IDCardNo = dataRow["IDCardNo"].ToString();
						}
						if (!string.IsNullOrEmpty(dataRow["UserName"].ToString()))
						{
							matchingUser.UserName = dataRow["UserName"].ToString();
						}
						if (!string.IsNullOrEmpty(dataRow["CardNo"].ToString()))
						{
							matchingUser.CardNo = dataRow["CardNo"].ToString();
						}
						list.Add(matchingUser);
					}
				}
				actionResult.data = list;
				if (list.Count > 0)
				{
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00077B84 File Offset: 0x00075D84
		private void ICCardBind(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			List<UserInfo.MatchingUser> list = new List<UserInfo.MatchingUser>();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["no"];
			Guid userId;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out userId) && !string.IsNullOrEmpty(text2))
			{
				this.model_Membership = this.bll_Membership.GetModel(userId);
				if (this.model_Membership != null)
				{
					try
					{
						DataTable dataTable = new ECB.API.BLL.ecb_iccard_bind().GetList(string.Concat(new object[]
						{
							"CardNo='",
							text2,
							"' OR UserId ='",
							this.model_Membership.UserId,
							"'"
						})).Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								new ECB.API.BLL.ecb_iccard_bind().Delete(dataRow["CardNo"].ToString());
							}
						}
						ECB.API.Model.ecb_iccard_bind ecb_iccard_bind = new ECB.API.Model.ecb_iccard_bind();
						ecb_iccard_bind.Id = Guid.NewGuid();
						ecb_iccard_bind.ColumnId = this.model_Membership.ColumnID;
						ecb_iccard_bind.ColumnPath = this.model_Membership.ColumnPath;
						ecb_iccard_bind.UserId = this.model_Membership.UserId;
						ecb_iccard_bind.CardNo = text2;
						ecb_iccard_bind.UpdateTime = new DateTime?(DateTime.Now);
						ecb_iccard_bind.UpdateUser = this.model_Membership.UserId;
						if (new ECB.API.BLL.ecb_iccard_bind().Add(ecb_iccard_bind))
						{
							actionResult.msg = "绑定成功！";
							actionResult.code = true;
						}
						else
						{
							actionResult.msg = "绑定失败！";
						}
					}
					catch (Exception)
					{
						actionResult.msg = "绑定失败！";
					}
				}
				else
				{
					actionResult.msg = "该用户不存在！";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x04000274 RID: 628
		private Interface bllInterface = new Interface();

		// Token: 0x04000275 RID: 629
		private ECB.API.BLL.JC_ClassInfos bll_ClassInfos = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x04000276 RID: 630
		private ECB.API.Model.JC_ClassInfos model_ClassInfos = new ECB.API.Model.JC_ClassInfos();

		// Token: 0x04000277 RID: 631
		private ECB.API.BLL.JC_GradeInfos bll_GradeInfos = new ECB.API.BLL.JC_GradeInfos();

		// Token: 0x04000278 RID: 632
		private ECB.API.Model.JC_GradeInfos model_GradeInfos = new ECB.API.Model.JC_GradeInfos();

		// Token: 0x04000279 RID: 633
		private ECB.API.BLL.JC_StudentInfos bllStudent = new ECB.API.BLL.JC_StudentInfos();

		// Token: 0x0400027A RID: 634
		private ECB.API.Model.JC_StudentInfos modelStudent;

		// Token: 0x0400027B RID: 635
		private ECB.API.BLL.UserInfos bll_User = new ECB.API.BLL.UserInfos();

		// Token: 0x0400027C RID: 636
		private ECB.API.Model.UserInfos model_User = new ECB.API.Model.UserInfos();

		// Token: 0x0400027D RID: 637
		private ECB.API.BLL.aspnet_Membership bll_Membership = new ECB.API.BLL.aspnet_Membership();

		// Token: 0x0400027E RID: 638
		private ECB.API.Model.aspnet_Membership model_Membership;

		// Token: 0x0200007D RID: 125
		public class IcCard
		{
			// Token: 0x0400027F RID: 639
			public Guid UserId;

			// Token: 0x04000280 RID: 640
			public string Type;

			// Token: 0x04000281 RID: 641
			public bool IsAdmin;

			// Token: 0x04000282 RID: 642
			public bool CountyAdmin;

			// Token: 0x04000283 RID: 643
			public Guid ClassId;
		}

		// Token: 0x0200007E RID: 126
		public class MatchingUser
		{
			// Token: 0x04000284 RID: 644
			public Guid UserId;

			// Token: 0x04000285 RID: 645
			public string CName;

			// Token: 0x04000286 RID: 646
			public string IDCardNo;

			// Token: 0x04000287 RID: 647
			public string UserName;

			// Token: 0x04000288 RID: 648
			public string CardNo;
		}
	}
}
