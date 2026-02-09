using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace YunEdu.Web.InterFace
{
	// Token: 0x020001FA RID: 506
	public class GetStudentEvaluate : IHttpHandler
	{
		// Token: 0x06000EC8 RID: 3784 RVA: 0x00138460 File Offset: 0x00136660
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string a;
			if (!string.IsNullOrEmpty(context.Request["type"]) && (a = context.Request["type"]) != null)
			{
				if (a == "getinfos")
				{
					context.Response.Write(this.GetEvaluate(context));
					return;
				}
				if (a == "detailinfo")
				{
					context.Response.Write(this.GetDetailInfo(context));
					return;
				}
				if (a == "addinfo")
				{
					context.Response.Write(this.AddInfos(context));
					return;
				}
				if (!(a == "saveinfo"))
				{
					return;
				}
				context.Response.Write(this.SaveInfo(context));
			}
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x00138530 File Offset: 0x00136730
		private string SaveInfo(HttpContext context)
		{
			if (!string.IsNullOrEmpty(context.Request["ID"]))
			{
				this.modeStudentEvaluate = this.bllStudentEvaluate.GetModel(new Guid(context.Request["ID"]));
				if (this.modeStudentEvaluate.TeacherId != new Guid(DESEncrypt.Decrypt(context.Request["UserId"])))
				{
					return "{\"resault\":\"只可编辑自己发布的评价!\"}";
				}
				this.modeStudentEvaluate.Contents = context.Request["Contents"];
				this.modeStudentEvaluate.TypeCode = new int?(Convert.ToInt32(context.Request["TypeCode"]));
				this.modeStudentEvaluate.EvaluateTime = new DateTime?(DateTime.Now);
				if (this.bllStudentEvaluate.Update(this.modeStudentEvaluate))
				{
					return "{\"resault\":\"success\"}";
				}
			}
			return "{\"resault\":\"保存失败!\"}";
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x00138624 File Offset: 0x00136824
		private string AddInfos(HttpContext context)
		{
			Guid teacherId = new Guid(DESEncrypt.Decrypt(context.Request["UserId"]));
			string[] array = context.Request["StudentId"].Split(new char[]
			{
				','
			});
			if (array.Length > 0)
			{
				int num = 0;
				foreach (string text in array)
				{
					if (!(text == string.Empty))
					{
						this.modelStudent = this.bllStudent.GetModel(new Guid(text));
						DataTable dataTable = this.bllTerm.GetList("IsCurrentTerm=1 and SchoolColumnId=" + this.modelStudent.ColumnId).Tables[0];
						if (dataTable.Rows.Count == 0)
						{
							return "{\"resault\":\"所在学校没有当前学期！\"}";
						}
						this.modeStudentEvaluate.ID = Guid.NewGuid();
						this.modeStudentEvaluate.SchoolColumnID = this.modelStudent.ColumnId;
						this.modeStudentEvaluate.SchoolColumnPath = this.modelStudent.ColumnPath;
						this.modeStudentEvaluate.TermId = new Guid(dataTable.Rows[0]["ID"].ToString());
						this.modeStudentEvaluate.GradeId = this.modelStudent.GradeID;
						this.modeStudentEvaluate.ClassId = this.modelStudent.ClassID;
						this.modeStudentEvaluate.StudentId = new Guid(text);
						this.modeStudentEvaluate.TeacherId = teacherId;
						this.modeStudentEvaluate.EvaluateTime = new DateTime?(DateTime.Now);
						this.modeStudentEvaluate.TypeCode = new int?(int.Parse(context.Request["TypeCode"]));
						this.modeStudentEvaluate.Contents = context.Request["Contents"];
						if (this.bllStudentEvaluate.Add(this.modeStudentEvaluate))
						{
							num++;
							new YunEdu.BLL.JC_Message().AddMessage(this.modeStudentEvaluate.StudentId, CodeTable.MessageType.xuesheng_pingjia, this.modeStudentEvaluate.ID.ToString());
						}
					}
				}
				if (num == array.Length)
				{
					try
					{
						StringBuilder stringBuilder = new StringBuilder();
						StringBuilder stringBuilder2 = new StringBuilder();
						string text2 = "";
						string tname = this.bllUserInfos.GetModelByUserId(this.modeStudentEvaluate.TeacherId).TName;
						string url = HttpContext.Current.Request.Url.Authority + "/m/yun/m_StudentEvaluate_detail.html?id=" + this.modeStudentEvaluate.ID;
						foreach (string str in array)
						{
							text2 = text2 + "'" + str + "',";
						}
						text2 = text2.Substring(0, text2.Length - 1);
						int num2 = 0;
						List<YunEdu.Model.aspnet_Users> modelList = this.bllUser.GetModelList(string.Format("UserId in ({0})", text2));
						foreach (YunEdu.Model.aspnet_Users aspnet_Users in modelList)
						{
							num2++;
							stringBuilder.Append(aspnet_Users.UserName);
							stringBuilder.Append("|");
							DataSet list = new YunEdu.BLL.JC_FamilyInfos().GetList(" UserId IS NOT NULL AND UserName !='' AND StudentId='" + aspnet_Users.UserId + "'");
							for (int k = 0; k < list.Tables[0].Rows.Count; k++)
							{
								stringBuilder2.Append(list.Tables[0].Rows[k]["UserName"] + "|");
							}
							if (num2 % 100 == 0 || num2 == modelList.Count)
							{
								QyNewsMessage qyNewsMessage = new QyNewsMessage();
								QyArticlesNews qyArticlesNews = new QyArticlesNews();
								qyArticlesNews.title = "学生评价";
								qyArticlesNews.description = tname + "发布了学生评价。";
								qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
								qyArticlesNews.url = url;
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.孩子的档案, "");
								qyNewsMessage.touser = stringBuilder.ToString().Substring(0, stringBuilder.Length - 1);
								qyNewsMessage.toparty = null;
								qyNewsMessage.totag = null;
								this._messageApi.SendMessage(qyNewsMessage);
								stringBuilder.Clear();
								if (stringBuilder2.Length > 0)
								{
									qyArticlesNews.url = url;
									qyNewsMessage.news.articles.Add(qyArticlesNews);
									qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.孩子的教师, "");
									qyNewsMessage.touser = stringBuilder2.ToString().Substring(0, stringBuilder2.Length - 1);
									this._messageApi.SendMessage(qyNewsMessage);
									stringBuilder2.Clear();
								}
							}
						}
					}
					catch (Exception ex)
					{
						return JsonConvert.SerializeObject(ex.Message);
					}
					return "{\"resault\":\"success\"}";
				}
			}
			return "{\"resault\":\"添加失败!\"}";
		}

		// Token: 0x06000ECB RID: 3787 RVA: 0x00138BA4 File Offset: 0x00136DA4
		private string GetEvaluate(HttpContext context)
		{
			int pageSize = 5;
			string where = this.GetWhere(context);
			GetStudentEvaluate.ListInfos listInfos = new GetStudentEvaluate.ListInfos();
			listInfos.totalCount = GetRecordByPageOrder.GetCount("JC_StudentEvaluate a left join JC_StudentInfos b on a.StudentId=b.ID  left join\r\n                                                          JC_ClassInfos c on a.ClassId=c.ID", where, null);
			listInfos.totalPages = (int)Math.Ceiling((double)listInfos.totalCount / 5.0);
			int pageIndex = 1;
			if (!string.IsNullOrEmpty(context.Request["page"]))
			{
				pageIndex = int.Parse(context.Request["page"]);
			}
			DataTable dataTable = GetRecordByPageOrder.GetList("JC_StudentEvaluate a  left join JC_StudentInfos b on a.StudentId=b.ID  left join\r\n                                                          JC_ClassInfos c on a.ClassId=c.ID", pageSize, pageIndex, "a.*,b.StudentName,c.ClassName,c.OrderId,case WHEN a.EvaluateTime is null then '' else Convert(varchar(30),a.EvaluateTime,20) END Time", where, "EvaluateTime DESC,c.OrderId,c.ClassName,b.StudentName", null).Tables[0];
			dataTable.Columns.Add(new DataColumn("Name", Type.GetType("System.String")));
			string[] source = null;
			if (context.Request.Cookies["RoleLevel"] != null)
			{
				source = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
			}
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["Name"] = this.bllUser.GetCName((Guid)dataRow["TeacherId"]);
				if (source.Contains(7.ToString()))
				{
					new YunEdu.BLL.JC_MessageRead().ReadMessage(CodeTable.MessageType.xuesheng_pingjia, dataRow["ID"].ToString(), new Guid(DESEncrypt.Decrypt(context.Request["UserId"])));
				}
			}
			listInfos.dt = dataTable;
			return JsonConvert.SerializeObject(listInfos);
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x00138D8C File Offset: 0x00136F8C
		private string GetDetailInfo(HttpContext context)
		{
			string arg = context.Request["id"];
			DataTable dataTable = GetRecordByPageOrder.GetListByVW("JC_StudentEvaluate a  left join JC_StudentInfos b on a.StudentId=b.ID left join \r\n                                                              JC_ClassInfos c on a.ClassId=c.ID left join\r\n                                                              JC_TermInfos d on a.TermId=d.ID", 1, "a.*,case WHEN a.EvaluateTime is null then '' else Convert(varchar(30),a.EvaluateTime,20) END Time,b.StudentName,c.ClassName,d.TermName", string.Format("a.ID='{0}'", arg), "EvaluateTime DESC ", null).Tables[0];
			dataTable.Columns.Add(new DataColumn("Name", Type.GetType("System.String")));
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (dataRow["TeacherId"] != DBNull.Value)
				{
					dataRow["Name"] = this.bllUser.GetCName((Guid)dataRow["TeacherId"]);
				}
			}
			return JsonConvert.SerializeObject(dataTable);
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x00138E7C File Offset: 0x0013707C
		private string GetWhere(HttpContext context)
		{
			YunEdu.BLL.JC_Subjects jc_Subjects = new YunEdu.BLL.JC_Subjects();
			YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
			string text = "1=1 ";
			string text2 = DESEncrypt.Decrypt(context.Request["UserId"]);
			string[] source = null;
			if (context.Request.Cookies["RoleLevel"] != null)
			{
				source = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
			}
			if (source.Contains(7.ToString()))
			{
				text += string.Format("and a.StudentId='{0}'", text2.ToString());
			}
			else if (source.Contains(8.ToString()))
			{
				string text3 = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
				text3 = text3.Substring(0, text3.Length - 1);
				this.modelStudent = this.bllStudent.GetModelByUserName(text3);
				if (this.modelStudent != null)
				{
					text += string.Format("and a.StudentId='{0}'", this.modelStudent.ID);
				}
				else
				{
					text = "1=2";
				}
			}
			else if (source.Contains(6.ToString()))
			{
				DataTable dataTable = jc_Subjects.GetList(string.Format(" TeacherNo='{0}' ", userInfos.GetModelByUserId(new Guid(text2)).UserNo)).Tables[0];
				if (dataTable.Rows.Count == 0)
				{
					return "  1=2";
				}
				StringBuilder stringBuilder = new StringBuilder();
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("'");
					stringBuilder.Append(dataRow["ClassID"]);
					stringBuilder.Append("' ,");
				}
				string arg = stringBuilder.ToString().Substring(0, stringBuilder.Length - 1);
				text += string.Format(" and a.ClassID in ({0})", arg);
			}
			if (!string.IsNullOrEmpty(context.Request["keyword"]))
			{
				text += string.Format(" and (ClassName like '%{0}%' or StudentName like '%{0}%')", context.Request["keyword"].Trim());
			}
			return text;
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000ECE RID: 3790 RVA: 0x0013910C File Offset: 0x0013730C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001F25 RID: 7973
		private YunEdu.BLL.JC_SchoolLostFound bllLostFound = new YunEdu.BLL.JC_SchoolLostFound();

		// Token: 0x04001F26 RID: 7974
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04001F27 RID: 7975
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04001F28 RID: 7976
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04001F29 RID: 7977
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04001F2A RID: 7978
		private YunEdu.Model.JC_StudentEvaluate modeStudentEvaluate = new YunEdu.Model.JC_StudentEvaluate();

		// Token: 0x04001F2B RID: 7979
		private YunEdu.BLL.JC_StudentEvaluate bllStudentEvaluate = new YunEdu.BLL.JC_StudentEvaluate();

		// Token: 0x04001F2C RID: 7980
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04001F2D RID: 7981
		private QySendMessageApi _messageApi = new QySendMessageApi();

		// Token: 0x04001F2E RID: 7982
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x020001FB RID: 507
		private class ListInfos
		{
			// Token: 0x04001F2F RID: 7983
			public DataTable dt;

			// Token: 0x04001F30 RID: 7984
			public int totalPages;

			// Token: 0x04001F31 RID: 7985
			public int totalCount;
		}
	}
}
