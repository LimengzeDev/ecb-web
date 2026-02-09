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
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace YunEdu.Web.InterFace
{
	// Token: 0x020001FC RID: 508
	public class GeStudentGrowRecord : IHttpHandler
	{
		// Token: 0x06000ED1 RID: 3793 RVA: 0x0013919C File Offset: 0x0013739C
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string key;
			if (!string.IsNullOrEmpty(context.Request["type"]) && (key = context.Request["type"]) != null)
			{
				if (<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x6000ec5-1 == null)
				{
					<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x6000ec5-1 = new Dictionary<string, int>(6)
					{
						{
							"getinfos",
							0
						},
						{
							"detailinfo",
							1
						},
						{
							"getType",
							2
						},
						{
							"getContent",
							3
						},
						{
							"addinfo",
							4
						},
						{
							"saveinfo",
							5
						}
					};
				}
				int num;
				if (<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x6000ec5-1.TryGetValue(key, out num))
				{
					switch (num)
					{
					case 0:
						context.Response.Write(this.GetRecord(context));
						return;
					case 1:
						context.Response.Write(this.GetDetailInfo(context));
						return;
					case 2:
						context.Response.Write(this.GetType(context));
						return;
					case 3:
						context.Response.Write(this.GetContent(context));
						return;
					case 4:
						context.Response.Write(this.AddInfos(context));
						return;
					case 5:
						context.Response.Write(this.SaveInfo(context));
						break;
					default:
						return;
					}
				}
			}
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x001392EC File Offset: 0x001374EC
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

		// Token: 0x06000ED3 RID: 3795 RVA: 0x001393F0 File Offset: 0x001375F0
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
							new YunEdu.BLL.JC_Message().AddMessage(this.modelGrowRecord.StudentId, CodeTable.MessageType.xuesheng_chengzhang, this.modelGrowRecord.ID.ToString());
						}
					}
				}
				if (num == array.Length)
				{
					StringBuilder stringBuilder = new StringBuilder();
					StringBuilder stringBuilder2 = new StringBuilder();
					string text2 = "";
					string tname = this.bllUserInfos.GetModelByUserId(this.modelGrowRecord.TeacherId).TName;
					string url = HttpContext.Current.Request.Url.Host + "/m/yun/m_studentGrowRecord_detail.html?id=" + this.modelGrowRecord.ID;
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
							qyArticlesNews.title = "成长档案";
							qyArticlesNews.description = tname + "发布了成长档案。";
							qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/gorwRecord.jpg";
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

		// Token: 0x06000ED4 RID: 3796 RVA: 0x00139964 File Offset: 0x00137B64
		private string GetType(HttpContext context)
		{
			YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
			DataTable value = site_Dictionary.GetList("DictTypeId=67 and DictParentValue IS NULL").Tables[0];
			return JsonConvert.SerializeObject(value);
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x00139994 File Offset: 0x00137B94
		private string GetContent(HttpContext context)
		{
			YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
			DataTable value = site_Dictionary.GetList(string.Format("DictTypeId=67 and DictParentValue='{0}'", context.Request["TypeCode"])).Tables[0];
			return JsonConvert.SerializeObject(value);
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x001399DC File Offset: 0x00137BDC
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
					new YunEdu.BLL.JC_MessageRead().ReadMessage(CodeTable.MessageType.xuesheng_chengzhang, dataRow["ID"].ToString(), new Guid(DESEncrypt.Decrypt(context.Request["UserId"])));
				}
			}
			listInfos.dt = dataTable;
			return JsonConvert.SerializeObject(listInfos);
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x00139BD8 File Offset: 0x00137DD8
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

		// Token: 0x06000ED8 RID: 3800 RVA: 0x00139DE4 File Offset: 0x00137FE4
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

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000ED9 RID: 3801 RVA: 0x0013A074 File Offset: 0x00138274
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001F32 RID: 7986
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04001F33 RID: 7987
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04001F34 RID: 7988
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04001F35 RID: 7989
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04001F36 RID: 7990
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04001F37 RID: 7991
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04001F38 RID: 7992
		private YunEdu.BLL.JC_StudentGrowRecord bllGrowRecord = new YunEdu.BLL.JC_StudentGrowRecord();

		// Token: 0x04001F39 RID: 7993
		private YunEdu.Model.JC_StudentGrowRecord modelGrowRecord = new YunEdu.Model.JC_StudentGrowRecord();

		// Token: 0x04001F3A RID: 7994
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04001F3B RID: 7995
		private QySendMessageApi _messageApi = new QySendMessageApi();

		// Token: 0x04001F3C RID: 7996
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x04001F3D RID: 7997
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x020001FD RID: 509
		private class ListInfos
		{
			// Token: 0x04001F3E RID: 7998
			public DataTable dt;

			// Token: 0x04001F3F RID: 7999
			public int totalPages;

			// Token: 0x04001F40 RID: 8000
			public int totalCount;
		}
	}
}
