using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace Wechat.Web.InterFace
{
	// Token: 0x0200002E RID: 46
	public class GetSubjectTeacher : IHttpHandler
	{
		// Token: 0x060000F6 RID: 246 RVA: 0x00015D38 File Offset: 0x00013F38
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string text = context.Request.Form["type"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "GetListByClassId"))
				{
					if (text2 == "GetListByUserId")
					{
						this.GetListByUserId(context);
					}
				}
				else
				{
					this.GetListByClassId(context);
				}
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00015DA4 File Offset: 0x00013FA4
		private void GetListByClassId(HttpContext context)
		{
			string arg = context.Request.Form["classId"];
			DataSet model = GetRecordByPageOrder.GetModel("JC_Subjects a inner join site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue inner join UserInfos c on a.TeacherNo=c.UserNo", "b.DictText SubjectName,c.TName,c.UserPhoto,c.UserID", string.Format("a.ClassID='{0}' and StatusCode=1", arg), null);
			DataSet model2 = GetRecordByPageOrder.GetModel("JC_ClassInfos a INNER JOIN UserInfos b ON a.TeacherNo=b.UserNo", "'班主任' SubjectName,b.TName,b.UserPhoto,b.UserID", string.Format("a.ID='{0}'", arg), null);
			if (model2 != null && model2.Tables.Count > 0 && model.Tables[0].Rows.Count > 0)
			{
				DataRow dataRow = model.Tables[0].NewRow();
				dataRow.ItemArray = model2.Tables[0].Rows[0].ItemArray;
				model.Tables[0].Rows.InsertAt(dataRow, 0);
			}
			if (model != null && model.Tables.Count > 0 && model.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in model.Tables[0].Rows)
				{
					DataRow dataRow2 = (DataRow)obj;
					if (dataRow2["UserPhoto"] == null || string.IsNullOrEmpty(dataRow2["UserPhoto"].ToString()))
					{
						dataRow2["UserPhoto"] = "/Images/photo_default.gif";
					}
					else if (!File.Exists(context.Server.MapPath(dataRow2["UserPhoto"].ToString())))
					{
						dataRow2["UserPhoto"] = "/Images/photo_default.gif";
					}
				}
			}
			string s = JsonConvert.SerializeObject(model);
			context.Response.Write(s);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00015FCC File Offset: 0x000141CC
		private void GetListByUserId(HttpContext context)
		{
			DataSet dataSet = null;
			string g = context.Request.Form["UserId"];
			if (this.ac.RoleLevel.Contains(7.ToString()))
			{
				g = this.ac.UserId;
			}
			YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(g));
			string text = string.Empty;
			if (model != null)
			{
				YunEdu.Model.JC_ClassInfos model2 = new YunEdu.BLL.JC_ClassInfos().GetModel(model.ClassID);
				text = model2.ClassName;
				dataSet = GetRecordByPageOrder.GetModel("JC_Subjects a inner join site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue inner join UserInfos c on a.TeacherNo=c.UserNo", "a.SubjectCode,b.DictText SubjectName,c.TName,a.TeacherNo,c.UserPhoto,c.UserID", string.Format("a.ClassID='{0}' and StatusCode=1", model2.ID), null);
				DataSet model3 = GetRecordByPageOrder.GetModel("JC_ClassInfos a INNER JOIN UserInfos b ON a.TeacherNo=b.UserNo", "'' SubjectCode,'班主任' SubjectName,b.TName,a.TeacherNo,b.UserPhoto,b.UserID", string.Format("a.ID='{0}'", model2.ID), null);
				if (model3 != null && model3.Tables.Count > 0 && model3.Tables[0].Rows.Count > 0)
				{
					DataRow dataRow = dataSet.Tables[0].NewRow();
					dataRow.ItemArray = model3.Tables[0].Rows[0].ItemArray;
					dataSet.Tables[0].Rows.InsertAt(dataRow, 0);
				}
			}
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow dataRow2 = (DataRow)obj;
					if (dataRow2["UserPhoto"] == null || string.IsNullOrEmpty(dataRow2["UserPhoto"].ToString()))
					{
						dataRow2["UserPhoto"] = "/Images/photo_default.gif";
					}
					else if (!File.Exists(context.Server.MapPath(dataRow2["UserPhoto"].ToString())))
					{
						dataRow2["UserPhoto"] = "/Images/photo_default.gif";
					}
				}
			}
			string text2 = JsonConvert.SerializeObject(dataSet);
			text2 = text2.Substring(1, text2.LastIndexOf("}") - 1);
			text2 = string.Concat(new string[]
			{
				"{\"className\":\"",
				text,
				"\",",
				text2,
				"}"
			});
			context.Response.Write(text2);
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x000162D4 File Offset: 0x000144D4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040000D2 RID: 210
		private AdminCommonJC ac = new AdminCommonJC();
	}
}
