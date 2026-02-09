using System;
using System.Data;
using System.IO;
using System.Web;
using System.Web.Security;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.InterFace
{
	// Token: 0x02000203 RID: 515
	public class GetSubjectTeacher : IHttpHandler
	{
		// Token: 0x06000F03 RID: 3843 RVA: 0x0013CEAC File Offset: 0x0013B0AC
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string text = context.Request.Form["type"];
			string a;
			if ((a = text) != null)
			{
				if (a == "GetListByClassId")
				{
					this.GetListByClassId(context);
					return;
				}
				if (!(a == "GetListByUserId"))
				{
					return;
				}
				this.GetListByUserId(context);
			}
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x0013CF10 File Offset: 0x0013B110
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

		// Token: 0x06000F05 RID: 3845 RVA: 0x0013D0F4 File Offset: 0x0013B2F4
		private void GetListByUserId(HttpContext context)
		{
			string text = context.Request.Form["UserId"];
			Membership.GetUser(text);
			DataSet dataSet = null;
			YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
			YunEdu.Model.JC_StudentInfos model = jc_StudentInfos.GetModel(new Guid(text));
			string text2 = string.Empty;
			if (model != null)
			{
				YunEdu.Model.JC_ClassInfos model2 = jc_ClassInfos.GetModel(model.ClassID);
				text2 = model2.ClassName;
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
			string text3 = JsonConvert.SerializeObject(dataSet);
			text3 = text3.Substring(1, text3.LastIndexOf("}") - 1);
			text3 = string.Concat(new string[]
			{
				"{\"className\":\"",
				text2,
				"\",",
				text3,
				"}"
			});
			context.Response.Write(text3);
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000F06 RID: 3846 RVA: 0x0013D38C File Offset: 0x0013B58C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
