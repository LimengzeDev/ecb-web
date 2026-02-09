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
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace Wechat.Web.InterFace
{
	// Token: 0x02000028 RID: 40
	public class GetStudentEvaluate : IHttpHandler
	{
		// Token: 0x060000D2 RID: 210 RVA: 0x000128DC File Offset: 0x00010ADC
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (!string.IsNullOrEmpty(context.Request["type"]))
			{
				string text = context.Request["type"];
				if (text != null)
				{
					if (!(text == "getinfos"))
					{
						if (!(text == "detailinfo"))
						{
							if (!(text == "addinfo"))
							{
								if (text == "saveinfo")
								{
									context.Response.Write(this.SaveInfo(context));
								}
							}
							else
							{
								context.Response.Write(this.AddInfos(context));
							}
						}
						else
						{
							context.Response.Write(this.GetDetailInfo(context));
						}
					}
					else
					{
						context.Response.Write(this.GetEvaluate(context));
					}
				}
			}
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x000129BC File Offset: 0x00010BBC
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

		// Token: 0x060000D4 RID: 212 RVA: 0x00012AD0 File Offset: 0x00010CD0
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
						foreach (string text in array)
						{
							text2 = text2 + "'" + text + "',";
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
							for (int j = 0; j < list.Tables[0].Rows.Count; j++)
							{
								stringBuilder2.Append(list.Tables[0].Rows[j]["UserName"] + "|");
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
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.我的档案, "");
								qyNewsMessage.touser = stringBuilder.ToString().Substring(0, stringBuilder.Length - 1);
								qyNewsMessage.toparty = null;
								qyNewsMessage.totag = null;
								QySendMessageResult qySendMessageResult = this._messageApi.SendMessage(qyNewsMessage);
								stringBuilder.Clear();
								if (stringBuilder2.Length > 1)
								{
									qyArticlesNews.url = url;
									qyNewsMessage.news.articles.Add(qyArticlesNews);
									qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.孩子的档案, "");
									qyNewsMessage.touser = stringBuilder2.ToString().Substring(0, stringBuilder2.Length - 1);
									qySendMessageResult = this._messageApi.SendMessage(qyNewsMessage);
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

		// Token: 0x060000D5 RID: 213 RVA: 0x000130B0 File Offset: 0x000112B0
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
				}
			}
			listInfos.dt = dataTable;
			return JsonConvert.SerializeObject(listInfos);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00013288 File Offset: 0x00011488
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

		// Token: 0x060000D7 RID: 215 RVA: 0x0001339C File Offset: 0x0001159C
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
				Guid empty = Guid.Empty;
				Guid.TryParse(context.Request.Form["childid"], out empty);
				text += string.Format("and a.StudentId='{0}'", empty);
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

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00013638 File Offset: 0x00011838
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040000B0 RID: 176
		private YunEdu.BLL.JC_SchoolLostFound bllLostFound = new YunEdu.BLL.JC_SchoolLostFound();

		// Token: 0x040000B1 RID: 177
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040000B2 RID: 178
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x040000B3 RID: 179
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x040000B4 RID: 180
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x040000B5 RID: 181
		private YunEdu.Model.JC_StudentEvaluate modeStudentEvaluate = new YunEdu.Model.JC_StudentEvaluate();

		// Token: 0x040000B6 RID: 182
		private YunEdu.BLL.JC_StudentEvaluate bllStudentEvaluate = new YunEdu.BLL.JC_StudentEvaluate();

		// Token: 0x040000B7 RID: 183
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x040000B8 RID: 184
		private QySendMessageApi _messageApi = new QySendMessageApi();

		// Token: 0x040000B9 RID: 185
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x02000029 RID: 41
		private class ListInfos
		{
			// Token: 0x040000BA RID: 186
			public DataTable dt;

			// Token: 0x040000BB RID: 187
			public int totalPages;

			// Token: 0x040000BC RID: 188
			public int totalCount;
		}
	}
}
