using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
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
	// Token: 0x02000005 RID: 5
	public class GetClassLog : IHttpHandler
	{
		// Token: 0x0600000B RID: 11 RVA: 0x00002634 File Offset: 0x00000834
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (!string.IsNullOrEmpty(context.Request["type"]))
			{
				string text = context.Request["type"];
				switch (text)
				{
				case "getinfos":
					context.Response.Write(this.GetLog(context));
					break;
				case "detailinfo":
					context.Response.Write(this.GetDetailInfo(context));
					break;
				case "GetClass":
					this.GetClassInfo(context);
					break;
				case "getlist":
					context.Response.Write(this.GetStudentList(context));
					break;
				case "GetGrade":
					this.GetGradeList(context);
					break;
				case "firstdata":
					context.Response.Write(this.InitData(context));
					break;
				case "addinfo":
					context.Response.Write(this.AddInfos(context));
					break;
				case "saveinfo":
					context.Response.Write(this.SaveInfo(context));
					break;
				}
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000027D4 File Offset: 0x000009D4
		private string SaveInfo(HttpContext context)
		{
			if (!string.IsNullOrEmpty(context.Request["ID"]))
			{
				this.modelClassLogs = this.bllClassLogs.GetModel(new Guid(context.Request["ID"]));
				if (this.modelClassLogs.TeacherId != new Guid(DESEncrypt.Decrypt(context.Request["UserId"])))
				{
					return "{\"resault\":\"只可编辑自己发布的评价!\"}";
				}
				this.modelClassLogs.Contents = context.Request["Contents"];
				this.modelClassLogs.TypeCode = context.Request["TypeCode"];
				this.modelClassLogs.LogTime = new DateTime?(DateTime.Now);
				if (this.bllClassLogs.Update(this.modelClassLogs))
				{
					return "{\"resault\":\"success\"}";
				}
			}
			return "{\"resault\":\"保存失败!\"}";
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000028D8 File Offset: 0x00000AD8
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
						this.modelClassLogs.ID = Guid.NewGuid();
						this.modelClassLogs.SchoolColumnID = this.modelStudent.ColumnId;
						this.modelClassLogs.SchoolColumnPath = this.modelStudent.ColumnPath;
						this.modelClassLogs.TermId = new Guid(dataTable.Rows[0]["ID"].ToString());
						this.modelClassLogs.GradeId = this.modelStudent.GradeID;
						this.modelClassLogs.ClassId = this.modelStudent.ClassID;
						this.modelClassLogs.StudentId = new Guid(text);
						this.modelClassLogs.TeacherId = teacherId;
						this.modelClassLogs.LogTime = new DateTime?(DateTime.Now);
						this.modelClassLogs.TypeCode = context.Request["TypeCode"];
						this.modelClassLogs.Contents = context.Request["Contents"];
						this.modelClassLogs.SchoolYear = this.ac.ModelTermInfos(this.modelStudent.ColumnId.ToString()).SchoolYear;
						if (this.bllClassLogs.Add(this.modelClassLogs))
						{
							num++;
						}
					}
				}
				if (num == array.Length)
				{
					QyNewsMessage qyNewsMessage = new QyNewsMessage();
					QyArticlesNews qyArticlesNews = new QyArticlesNews();
					StringBuilder stringBuilder = new StringBuilder();
					StringBuilder stringBuilder2 = new StringBuilder();
					string text2 = "";
					string tname = this.bllUserInfos.GetModelByUserId(this.modelClassLogs.TeacherId).TName;
					string url = HttpContext.Current.Request.Url.Authority + "/m/yun/m_classlog_list_detail.html?id=" + this.modelClassLogs.ID;
					List<string> list = new List<string>();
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
						DataSet list2 = new YunEdu.BLL.JC_FamilyInfos().GetList(" UserId IS NOT NULL AND UserName !='' AND StudentId='" + aspnet_Users.UserId + "'");
						for (int j = 0; j < list2.Tables[0].Rows.Count; j++)
						{
							stringBuilder2.Append(list2.Tables[0].Rows[j]["UserName"] + "|");
						}
						if (num2 % 100 == 0 || num2 == modelList.Count)
						{
							qyArticlesNews.title = "班务日志";
							qyArticlesNews.description = tname + "发布了班务日志。";
							qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/classlog.jpg";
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
					return "{\"resault\":\"success\"}";
				}
			}
			return "{\"resault\":\"添加失败!\"}";
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002EBC File Offset: 0x000010BC
		private string InitData(HttpContext context)
		{
			YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
			DataTable value = site_Dictionary.GetList("DictTypeId=68").Tables[0];
			return JsonConvert.SerializeObject(value);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002EF4 File Offset: 0x000010F4
		private string GetLog(HttpContext context)
		{
			int pageSize = 5;
			string where = this.GetWhere(context);
			GetClassLog.ListInfos listInfos = new GetClassLog.ListInfos();
			listInfos.totalCount = GetRecordByPageOrder.GetCount("JC_ClassLogs a left join JC_StudentInfos b on b.ID = a.StudentId left join JC_ClassInfos d on a.ClassId=d.ID", where, null);
			listInfos.totalPages = (int)Math.Ceiling((double)listInfos.totalCount / 5.0);
			int pageIndex = 1;
			if (!string.IsNullOrEmpty(context.Request["page"]))
			{
				pageIndex = int.Parse(context.Request["page"]);
			}
			DataTable dataTable = GetRecordByPageOrder.GetList("JC_ClassLogs a left join JC_StudentInfos b on b.ID = a.StudentId left join Site_Dictionary c on c.DictTypeId=68 and c.DictValue=a.TypeCode left join JC_ClassInfos d on a.ClassId=d.ID", pageSize, pageIndex, "a.ID,StudentName,DictText,Contents,case WHEN a.LogTime is null then '' else Convert(varchar(30),a.LogTime,20) END  Time,TeacherId,d.ClassName ", where, "LogTime DESC", null).Tables[0];
			DataColumn dataColumn = new DataColumn();
			dataColumn.DataType = Type.GetType("System.String");
			dataColumn.ColumnName = "TName";
			dataTable.Columns.Add(dataColumn);
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["TName"] = this.bllUser.GetCName((Guid)dataRow["TeacherId"]);
			}
			listInfos.dt = dataTable;
			return JsonConvert.SerializeObject(listInfos);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000306C File Offset: 0x0000126C
		private string GetDetailInfo(HttpContext context)
		{
			string[] array = null;
			if (context.Request.Cookies["RoleLevel"] != null)
			{
				array = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
			}
			if (array == null)
			{
				throw new Exception("登录超时，重新登录！");
			}
			string result;
			if (!string.IsNullOrEmpty(context.Request["id"]))
			{
				DataTable dataTable = GetRecordByPageOrder.GetListByVW("JC_ClassLogs a left join BM_Areas b on b.ColumnID = a.SchoolColumnID left join \r\n                JC_GradeInfos c on c.ID = a.GradeId left join \r\n                JC_ClassInfos d on d.ID = a.ClassId left join \r\n                JC_TermInfos e on e.ID = a.TermId left join \r\n                JC_StudentInfos f on f.ID = a.StudentId left join Site_Dictionary g on DictTypeId=68 and DictValue=a.TypeCode ", 1, "TeacherId,AreaName,GradeName,TermName,ClassName,DictText Type,StudentName,a.TypeCode,LogTime,Contents,case WHEN a.LogTime is null then '' else Convert(varchar(30),a.LogTime,20) END Time,Contents", string.Format("a.ID='{0}'", context.Request["id"]), "", null).Tables[0];
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = Type.GetType("System.String");
				dataColumn.ColumnName = "TName";
				dataTable.Columns.Add(dataColumn);
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["TName"] = this.bllUser.GetCName((Guid)dataRow["TeacherId"]);
				}
				result = JsonConvert.SerializeObject(dataTable);
			}
			else
			{
				result = "{}";
			}
			return result;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x0000320C File Offset: 0x0000140C
		private void GetGradeList(HttpContext context)
		{
			string text = context.Request["SchoolId"];
			string fldName = "ID,GradeName";
			string[] array = null;
			if (context.Request.Cookies["RoleLevel"] != null)
			{
				array = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
			}
			string teacherNo = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			YunEdu.BLL.JC_Subjects jc_Subjects = new YunEdu.BLL.JC_Subjects();
			DataSet value = null;
			try
			{
				if (array == null)
				{
					throw new Exception("登录超时，重新登录！");
				}
				if (array.Contains(6.ToString()))
				{
					if (array.Contains(4.ToString()))
					{
						value = jc_GradeInfos.GetGradeBySchoolId(text);
					}
					else
					{
						value = jc_Subjects.GetTeachGrade(int.Parse(text), teacherNo);
					}
				}
				else if (array.Contains(8.ToString()))
				{
					string text2 = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
					text2 = text2.Substring(0, text2.Length - 1);
					this.modelStudent = this.bllStudent.GetModelByUserName(text2);
					if (this.modelStudent != null)
					{
						value = GetRecordByPageOrder.GetListByVW("JC_GradeInfos", 0, fldName, "ID='" + this.modelStudent.GradeID + "'", "OrderId", null);
					}
				}
				else if (array.Contains(7.ToString()))
				{
					this.modelStudent = this.bllStudent.GetModel(new Guid(this.ac.UserId));
					if (this.modelStudent != null)
					{
						value = GetRecordByPageOrder.GetListByVW("JC_GradeInfos", 0, fldName, "ID='" + this.modelStudent.GradeID + "'", "OrderId", null);
					}
				}
				else
				{
					value = jc_GradeInfos.GetGradeBySchoolId(text);
				}
				string s = JsonConvert.SerializeObject(value);
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000034B8 File Offset: 0x000016B8
		private void GetClassInfo(HttpContext context)
		{
			string text = context.Request["GradeId"];
			DataSet dataSet = new DataSet();
			string[] array = null;
			if (context.Request.Cookies["RoleLevel"] != null)
			{
				array = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
			}
			try
			{
				if (array == null)
				{
					throw new Exception("登录超时，重新登录！");
				}
				if (array.Contains(6.ToString()))
				{
					string str = "";
					if (!string.IsNullOrEmpty(text))
					{
						str = string.Format("and a.GradeId='{0}'", text);
					}
					dataSet = GetRecordByPageOrder.GetListByVW(string.Format("JC_Subjects a join JC_ClassInfos b on a.ClassID=b.ID and a.TeacherNo='{0}'", this.ac.UserName) + str, 0, "DISTINCT b.ID,b.ClassName,b.OrderId", "", "b.OrderId ", null);
				}
				else if (array.Contains(8.ToString()))
				{
					string text2 = this.ac.UserName;
					text2 = text2.Substring(0, text2.Length - 1);
					this.modelStudent = this.bllStudent.GetModelByUserName(text2);
					if (this.modelStudent != null)
					{
						dataSet = GetRecordByPageOrder.GetListByVW("JC_ClassInfos", 0, "ID,ClassName", "ID='" + this.modelStudent.ClassID + "'", "OrderId", null);
					}
				}
				else if (array.Contains(7.ToString()))
				{
					this.modelStudent = this.bllStudent.GetModel(new Guid(this.ac.UserId));
					if (this.modelStudent != null)
					{
						dataSet = GetRecordByPageOrder.GetListByVW("JC_ClassInfos", 0, "ID,ClassName", "ID='" + this.modelStudent.ClassID + "'", "OrderId", null);
					}
				}
				else
				{
					dataSet = GetRecordByPageOrder.GetListByVW("JC_ClassInfos", 0, "ID,ClassName", "GradeId='" + text + "'", "OrderId", null);
				}
				string s = JsonConvert.SerializeObject(dataSet.Tables[0]);
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00003764 File Offset: 0x00001964
		private string GetStudentList(HttpContext context)
		{
			string result;
			if (!string.IsNullOrEmpty(context.Request["classid"]))
			{
				string arg = context.Request["classid"];
				DataTable value = GetRecordByPageOrder.GetListByVW("JC_StudentInfos", 0, "ID,StudentName,Photo", string.Format("ClassID='{0}'", arg), "StudentName", null).Tables[0];
				result = JsonConvert.SerializeObject(value);
			}
			else
			{
				result = "[]";
			}
			return result;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000037E0 File Offset: 0x000019E0
		private string TranslateCode(DataTable dict, string typeId, object code)
		{
			string result = string.Empty;
			if (code != null)
			{
				dict.DefaultView.RowFilter = string.Format("DictTypeId={0} and DictValue='{1}'", typeId, code.ToString());
				if (dict.DefaultView.Count > 0)
				{
					result = dict.DefaultView.ToTable().Rows[0]["DictText"].ToString();
				}
			}
			return result;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00003860 File Offset: 0x00001A60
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

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00003AFC File Offset: 0x00001CFC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000006 RID: 6
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000007 RID: 7
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000008 RID: 8
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000009 RID: 9
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x0400000A RID: 10
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x0400000B RID: 11
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x0400000C RID: 12
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x0400000D RID: 13
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x0400000E RID: 14
		private YunEdu.BLL.JC_ClassLogs bllClassLogs = new YunEdu.BLL.JC_ClassLogs();

		// Token: 0x0400000F RID: 15
		private YunEdu.Model.JC_ClassLogs modelClassLogs = new YunEdu.Model.JC_ClassLogs();

		// Token: 0x04000010 RID: 16
		private QySendMessageApi _messageApi = new QySendMessageApi();

		// Token: 0x04000011 RID: 17
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x02000006 RID: 6
		private class ListInfos
		{
			// Token: 0x04000012 RID: 18
			public DataTable dt;

			// Token: 0x04000013 RID: 19
			public int totalPages;

			// Token: 0x04000014 RID: 20
			public int totalCount;
		}
	}
}
