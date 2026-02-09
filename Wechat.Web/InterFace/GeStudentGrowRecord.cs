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
	// Token: 0x0200002A RID: 42
	public class GeStudentGrowRecord : IHttpHandler
	{
		// Token: 0x060000DB RID: 219 RVA: 0x000136D8 File Offset: 0x000118D8
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (!string.IsNullOrEmpty(context.Request["type"]))
			{
				string text = context.Request["type"];
				switch (text)
				{
				case "getinfos":
					context.Response.Write(this.GetRecord(context));
					break;
				case "detailinfo":
					context.Response.Write(this.GetDetailInfo(context));
					break;
				case "getType":
					context.Response.Write(this.GetType(context));
					break;
				case "getContent":
					context.Response.Write(this.GetContent(context));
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

		// Token: 0x060000DC RID: 220 RVA: 0x00013840 File Offset: 0x00011A40
		private string SaveInfo(HttpContext context)
		{
			if (!string.IsNullOrEmpty(context.Request["ID"]))
			{
				this.modelGrowRecord = this.bllGrowRecord.GetModel(new Guid(context.Request["ID"]));
				if (this.modelGrowRecord.TeacherId != new Guid(DESEncrypt.Decrypt(context.Request["UserId"])))
				{
					return "{\"resault\":\"只可编辑自己发布的评价!\"}";
				}
				this.modelGrowRecord.ContentCode = context.Request["ContentCode"];
				this.modelGrowRecord.TypeCode = context.Request["TypeCode"];
				this.modelGrowRecord.Comments = context.Request["Contents"];
				this.modelGrowRecord.RecordTime = new DateTime?(DateTime.Now);
				if (this.bllGrowRecord.Update(this.modelGrowRecord))
				{
					return "{\"resault\":\"success\"}";
				}
			}
			return "{\"resault\":\"保存失败!\"}";
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00013964 File Offset: 0x00011B64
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
						this.modelGrowRecord.ID = Guid.NewGuid();
						this.modelGrowRecord.SchoolColumnID = this.modelStudent.ColumnId;
						this.modelGrowRecord.SchoolColumnPath = this.modelStudent.ColumnPath;
						this.modelGrowRecord.TermId = new Guid(dataTable.Rows[0]["ID"].ToString());
						this.modelGrowRecord.GradeId = this.modelStudent.GradeID;
						this.modelGrowRecord.ClassId = this.modelStudent.ClassID;
						this.modelGrowRecord.StudentId = new Guid(text);
						this.modelGrowRecord.TeacherId = teacherId;
						this.modelGrowRecord.RecordTime = new DateTime?(DateTime.Now);
						this.modelGrowRecord.TypeCode = context.Request["TypeCode"];
						this.modelGrowRecord.ContentCode = context.Request["ContentCode"];
						this.modelGrowRecord.Comments = context.Request["Contents"];
						this.modelGrowRecord.Attachment = "";
						if (this.bllGrowRecord.Add(this.modelGrowRecord))
						{
							num++;
						}
					}
				}
				if (num == array.Length)
				{
					StringBuilder stringBuilder = new StringBuilder();
					StringBuilder stringBuilder2 = new StringBuilder();
					string text2 = "";
					string tname = this.bllUserInfos.GetModelByUserId(this.modelGrowRecord.TeacherId).TName;
					string url = HttpContext.Current.Request.Url.Authority + "/m/yun/m_studentGrowRecord_detail.html?id=" + this.modelGrowRecord.ID;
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
							qyArticlesNews.title = "成长档案";
							qyArticlesNews.description = tname + "发布了成长档案。";
							qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/gorwRecord.jpg";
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

		// Token: 0x060000DE RID: 222 RVA: 0x00013F38 File Offset: 0x00012138
		private string GetType(HttpContext context)
		{
			YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
			DataTable value = site_Dictionary.GetList("DictTypeId=67 and DictParentValue IS NULL").Tables[0];
			return JsonConvert.SerializeObject(value);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00013F70 File Offset: 0x00012170
		private string GetContent(HttpContext context)
		{
			YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
			DataTable value = site_Dictionary.GetList(string.Format("DictTypeId=67 and DictParentValue='{0}'", context.Request["TypeCode"])).Tables[0];
			return JsonConvert.SerializeObject(value);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00013FBC File Offset: 0x000121BC
		private string GetRecord(HttpContext context)
		{
			YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
			int pageSize = 10;
			string where = this.GetWhere(context);
			GeStudentGrowRecord.ListInfos listInfos = new GeStudentGrowRecord.ListInfos();
			listInfos.totalCount = GetRecordByPageOrder.GetCount("JC_StudentGrowRecord a\r\n            left join JC_StudentInfos b on a.StudentId=b.ID\r\n            left join JC_ClassInfos d on a.ClassId=d.ID", where, null);
			listInfos.totalPages = (int)Math.Ceiling((double)listInfos.totalCount / 5.0);
			int pageIndex = 1;
			if (!string.IsNullOrEmpty(context.Request["page"]))
			{
				pageIndex = int.Parse(context.Request["page"]);
			}
			DataTable dataTable = GetRecordByPageOrder.GetList("JC_StudentGrowRecord a\r\n            left join JC_StudentInfos b on a.StudentId=b.ID\r\n            left join JC_ClassInfos d on a.ClassId=d.ID\r\n            left join Site_Dictionary e on a.TypeCode=e.DictValue and e.DictTypeId=67\r\n            left join Site_Dictionary f on a.ContentCode=f.DictValue and f.DictTypeId=67", pageSize, pageIndex, "a.*,b.StudentName,'' as Name,d.ClassName,e.DictText as TypeName,f.DictText as ContentName,case WHEN a.RecordTime is null then '' else Convert(varchar(30),a.RecordTime,20) END Time", where, "RecordTime desc", null).Tables[0];
			DataColumn dataColumn = new DataColumn();
			dataColumn.DataType = Type.GetType("System.String");
			dataColumn.ColumnName = "TName";
			dataTable.Columns.Add(dataColumn);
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
				dataRow["TName"] = aspnet_Users.GetCName((Guid)dataRow["TeacherId"]);
				if (source.Contains(7.ToString()))
				{
				}
			}
			listInfos.dt = dataTable;
			return JsonConvert.SerializeObject(listInfos);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000141AC File Offset: 0x000123AC
		private string GetDetailInfo(HttpContext context)
		{
			if (!string.IsNullOrEmpty(context.Request["id"]))
			{
				DataTable dataTable = GetRecordByPageOrder.GetListByVW("JC_StudentGrowRecord a left join JC_ClassInfos b on a.ClassId = b.ID left join\r\n                                                                 Site_Dictionary c on a.TypeCode=c.DictValue and c.DictTypeId=67 left join \r\n                                                                 Site_Dictionary d on a.ContentCode=d.DictValue and d.DictTypeId=67", 1, "a.*,case WHEN a.RecordTime is null then '' else Convert(varchar(30),a.RecordTime,20) END Time,b.ClassName,c.DictText Type,d.DictText Content", string.Format("a.ID='{0}'", context.Request["id"]), "", null).Tables[0];
				dataTable.Columns.Add(new DataColumn("Name", Type.GetType("System.String")));
				dataTable.Columns.Add(new DataColumn("TName", Type.GetType("System.String")));
				if (dataTable.Rows.Count > 0)
				{
					if (dataTable.Rows[0]["StudentId"] == DBNull.Value)
					{
						dataTable.Rows[0]["Name"] = "";
					}
					else
					{
						dataTable.Rows[0]["Name"] = this.bllUser.GetCName((Guid)dataTable.Rows[0]["StudentId"]);
					}
					if (dataTable.Rows[0]["TeacherId"] == DBNull.Value)
					{
						dataTable.Rows[0]["TName"] = "";
					}
					else
					{
						dataTable.Rows[0]["TName"] = this.bllUser.GetCName((Guid)dataTable.Rows[0]["TeacherId"]);
					}
					if (dataTable.Rows[0]["Attachment"] == DBNull.Value || dataTable.Rows[0]["Attachment"].ToString() == "")
					{
						dataTable.Rows[0]["Attachment"] = "";
					}
					return JsonConvert.SerializeObject(dataTable);
				}
			}
			return "{}";
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x000143F0 File Offset: 0x000125F0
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

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x0001468C File Offset: 0x0001288C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040000BD RID: 189
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x040000BE RID: 190
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x040000BF RID: 191
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040000C0 RID: 192
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x040000C1 RID: 193
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x040000C2 RID: 194
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x040000C3 RID: 195
		private YunEdu.BLL.JC_StudentGrowRecord bllGrowRecord = new YunEdu.BLL.JC_StudentGrowRecord();

		// Token: 0x040000C4 RID: 196
		private YunEdu.Model.JC_StudentGrowRecord modelGrowRecord = new YunEdu.Model.JC_StudentGrowRecord();

		// Token: 0x040000C5 RID: 197
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x040000C6 RID: 198
		private QySendMessageApi _messageApi = new QySendMessageApi();

		// Token: 0x040000C7 RID: 199
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x040000C8 RID: 200
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x0200002B RID: 43
		private class ListInfos
		{
			// Token: 0x040000C9 RID: 201
			public DataTable dt;

			// Token: 0x040000CA RID: 202
			public int totalPages;

			// Token: 0x040000CB RID: 203
			public int totalCount;
		}
	}
}
