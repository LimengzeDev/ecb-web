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
	// Token: 0x020001F8 RID: 504
	public class GetStudentComment : IHttpHandler
	{
		// Token: 0x06000EBE RID: 3774 RVA: 0x001375C0 File Offset: 0x001357C0
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string text = context.Request["type"];
			string a;
			if (!string.IsNullOrEmpty(context.Request["type"]) && (a = context.Request["type"]) != null)
			{
				if (a == "getinfos")
				{
					context.Response.Write(this.GetComment(context));
					return;
				}
				if (a == "detailinfo")
				{
					context.Response.Write(this.GetDetailInfo(context));
					return;
				}
				if (a == "currentTerm")
				{
					context.Response.Write(this.GetTerm(context));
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

		// Token: 0x06000EBF RID: 3775 RVA: 0x001376C0 File Offset: 0x001358C0
		private string SaveInfo(HttpContext context)
		{
			if (!string.IsNullOrEmpty(context.Request["ID"]))
			{
				this.modelComment = this.bllComment.GetModel(new Guid(context.Request["ID"]));
				if (this.modelComment.TeacherId != new Guid(DESEncrypt.Decrypt(context.Request["UserId"])))
				{
					return "{\"resault\":\"只可编辑自己发布的评价!\"}";
				}
				this.modelComment.Contents = context.Request["Contents"];
				this.modelComment.CommentTime = new DateTime?(DateTime.Now);
				if (this.bllComment.Update(this.modelComment))
				{
					return "{\"resault\":\"success\"}";
				}
			}
			return "{\"resault\":\"保存失败!\"}";
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x00137790 File Offset: 0x00135990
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
						DataSet list = this.bllComment.GetList(string.Format("StudentId='{0}' and TermId='{1}'", text, dataTable.Rows[0]["ID"].ToString()));
						if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
						{
							this.bllComment.Delete(new Guid(list.Tables[0].Rows[0]["ID"].ToString()));
						}
						this.modelComment.ID = Guid.NewGuid();
						this.modelComment.SchoolColumnID = this.modelStudent.ColumnId;
						this.modelComment.SchoolColumnPath = this.modelStudent.ColumnPath;
						this.modelComment.TermId = new Guid(dataTable.Rows[0]["ID"].ToString());
						this.modelComment.GradeId = this.modelStudent.GradeID;
						this.modelComment.ClassId = this.modelStudent.ClassID;
						this.modelComment.StudentId = new Guid(text);
						this.modelComment.TeacherId = teacherId;
						this.modelComment.CommentTime = new DateTime?(DateTime.Now);
						this.modelComment.Contents = context.Request["Contents"];
						if (this.bllComment.Add(this.modelComment))
						{
							num++;
							new YunEdu.BLL.JC_Message().AddMessage(this.modelComment.StudentId, CodeTable.MessageType.xueqi_pingyu, this.modelComment.ID.ToString());
						}
					}
				}
				if (num == array.Length)
				{
					StringBuilder stringBuilder = new StringBuilder();
					StringBuilder stringBuilder2 = new StringBuilder();
					string text2 = "";
					string tname = this.bllUserInfos.GetModelByUserId(this.modelComment.TeacherId).TName;
					string url = HttpContext.Current.Request.Url.Authority + "/m/yun/m_StudentComment_detail.html?id=" + this.modelComment.ID;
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
						DataSet list2 = new YunEdu.BLL.JC_FamilyInfos().GetList(" UserId IS NOT NULL AND UserName !='' AND StudentId='" + aspnet_Users.UserId + "'");
						for (int k = 0; k < list2.Tables[0].Rows.Count; k++)
						{
							stringBuilder2.Append(list2.Tables[0].Rows[k]["UserName"] + "|");
						}
						if (num2 % 100 == 0 || num2 == modelList.Count)
						{
							QyNewsMessage qyNewsMessage = new QyNewsMessage();
							QyArticlesNews qyArticlesNews = new QyArticlesNews();
							qyArticlesNews.title = "学期评语";
							qyArticlesNews.description = tname + "发布了学期评语。";
							qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/comment.jpg";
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
					return "{\"resault\":\"success\"}";
				}
			}
			return "{\"resault\":\"添加失败!\"}";
		}

		// Token: 0x06000EC1 RID: 3777 RVA: 0x00137D58 File Offset: 0x00135F58
		private string GetTerm(HttpContext context)
		{
			string g = DESEncrypt.Decrypt(context.Request["UserId"]);
			DataTable dataTable = this.bllTerm.GetList("IsCurrentTerm=1 and SchoolColumnId=" + this.bllMembership.GetModel(new Guid(g)).ColumnID).Tables[0];
			if (dataTable.Rows.Count == 0)
			{
				return "{\"resault\":\"所在学校没有当前学期！\"}";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\"resault\":\"success\",");
			stringBuilder.Append("\"ID\":");
			stringBuilder.Append("\"" + dataTable.Rows[0]["ID"] + "\",");
			stringBuilder.Append("\"TermName\":");
			stringBuilder.Append("\"" + dataTable.Rows[0]["FullTermName"] + "\"}");
			return stringBuilder.ToString();
		}

		// Token: 0x06000EC2 RID: 3778 RVA: 0x00137E54 File Offset: 0x00136054
		private string GetComment(HttpContext context)
		{
			int pageSize = 10;
			string where = this.GetWhere(context);
			GetStudentComment.ListInfos listInfos = new GetStudentComment.ListInfos();
			listInfos.totalCount = GetRecordByPageOrder.GetCount("JC_StudentComment a left join JC_StudentInfos b on a.StudentId=b.ID  left join\r\n                                                          JC_ClassInfos c on a.ClassId=c.ID", where, null);
			listInfos.totalPages = (int)Math.Ceiling((double)listInfos.totalCount / 5.0);
			int pageIndex = 1;
			if (!string.IsNullOrEmpty(context.Request["page"]))
			{
				pageIndex = int.Parse(context.Request["page"]);
			}
			DataTable dataTable = GetRecordByPageOrder.GetList("JC_StudentComment a  left join JC_StudentInfos c on a.StudentId=c.ID left join JC_ClassInfos d on a.ClassId=d.id left join JC_TermInfos e on a.TermId=e.ID ", pageSize, pageIndex, "a.*,case WHEN a.CommentTime is null then '' else Convert(varchar(30),a.CommentTime,20) END Time,c.StudentName,d.ClassName,e.TermName", where, "CommentTime DESC", null).Tables[0];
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
				if (dataRow["TeacherId"] != DBNull.Value)
				{
					dataRow["Name"] = this.bllUser.GetCName((Guid)dataRow["TeacherId"]);
				}
				if (source.Contains(7.ToString()))
				{
					new YunEdu.BLL.JC_MessageRead().ReadMessage(CodeTable.MessageType.xueqi_pingyu, dataRow["ID"].ToString(), new Guid(DESEncrypt.Decrypt(context.Request["UserId"])));
				}
			}
			listInfos.dt = dataTable;
			return JsonConvert.SerializeObject(listInfos);
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x00138050 File Offset: 0x00136250
		private string GetDetailInfo(HttpContext context)
		{
			string arg = context.Request["id"];
			DataTable dataTable = GetRecordByPageOrder.GetListByVW("JC_StudentComment a  left join JC_StudentInfos b on a.StudentId=b.ID left join \r\n                                                              JC_ClassInfos c on a.ClassId=c.ID left join\r\n                                                              JC_TermInfos d on a.TermId=d.ID ", 1, "a.*,case WHEN a.CommentTime is null then '' else Convert(varchar(30),a.CommentTime,20) END Time,b.StudentName,c.ClassName,d.TermName", string.Format("a.ID='{0}'", arg), "CommentTime DESC ", null).Tables[0];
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

		// Token: 0x06000EC4 RID: 3780 RVA: 0x00138140 File Offset: 0x00136340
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

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000EC5 RID: 3781 RVA: 0x001383D0 File Offset: 0x001365D0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001F18 RID: 7960
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04001F19 RID: 7961
		private YunEdu.BLL.aspnet_Membership bllMembership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04001F1A RID: 7962
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04001F1B RID: 7963
		private YunEdu.BLL.JC_StudentComment bllComment = new YunEdu.BLL.JC_StudentComment();

		// Token: 0x04001F1C RID: 7964
		private YunEdu.Model.JC_StudentComment modelComment = new YunEdu.Model.JC_StudentComment();

		// Token: 0x04001F1D RID: 7965
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04001F1E RID: 7966
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04001F1F RID: 7967
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04001F20 RID: 7968
		private QySendMessageApi _messageApi = new QySendMessageApi();

		// Token: 0x04001F21 RID: 7969
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x020001F9 RID: 505
		private class ListInfos
		{
			// Token: 0x04001F22 RID: 7970
			public DataTable dt;

			// Token: 0x04001F23 RID: 7971
			public int totalPages;

			// Token: 0x04001F24 RID: 7972
			public int totalCount;
		}
	}
}
