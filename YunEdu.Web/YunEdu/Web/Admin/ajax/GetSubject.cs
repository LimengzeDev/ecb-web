using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x02000034 RID: 52
	public class GetSubject : IHttpHandler
	{
		// Token: 0x06000120 RID: 288 RVA: 0x00011B60 File Offset: 0x0000FD60
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			string a;
			if (!string.IsNullOrEmpty(text) && (a = text) != null)
			{
				if (a == "GetSubjects")
				{
					this.GetSubjects(context);
					return;
				}
				if (a == "addSubjectTeacher")
				{
					this.AddSubjectTeacher(context);
					return;
				}
				if (a == "delete")
				{
					this.DeleteSubjectTeacher(context);
					return;
				}
				if (!(a == "change"))
				{
					return;
				}
				this.ChangeSubjectTeacher(context);
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00011BE4 File Offset: 0x0000FDE4
		private void GetSubjects(HttpContext context)
		{
			string s = string.Empty;
			try
			{
				int columnId = int.Parse(context.Request.Form["columnId"]);
				Guid gradeId = Guid.Parse(context.Request.Form["gradeId"]);
				Guid classId = Guid.Parse(context.Request.Form["classId"]);
				DataSet subjects = this.bll_subject.GetSubjects(columnId, gradeId, classId);
				s = JsonConvert.SerializeObject(subjects);
			}
			catch (Exception)
			{
			}
			context.Response.Write(s);
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00011C84 File Offset: 0x0000FE84
		private void AddSubjectTeacher(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			try
			{
				int columnID = int.Parse(context.Request.Form["columnId"]);
				Guid gradeID = Guid.Parse(context.Request.Form["gradeId"]);
				Guid classID = Guid.Parse(context.Request.Form["classId"]);
				string subjectCode = context.Request.Form["subjectCode"];
				string teacherNo = context.Request.Form["teacherNo"];
				string tname = context.Request.Form["teacherName"];
				YunEdu.Model.JC_TermInfos jc_TermInfos = this._ac.ModelTermInfos(columnID.ToString());
				if (jc_TermInfos != null)
				{
					this.model_area = this.bll_area.GetModel(columnID);
					this.modelSubject.ColumnId = new int?(this.model_area.ColumnID);
					this.modelSubject.ColumnPath = this.model_area.ColumnPath;
					this.modelSubject.TermID = jc_TermInfos.ID;
					this.modelSubject.GradeID = gradeID;
					this.modelSubject.ClassID = classID;
					this.modelSubject.SubjectCode = subjectCode;
					this.modelSubject.LastEditBy = new Guid(this._ac.UserId);
					this.modelSubject.LastEditDate = new DateTime?(DateTime.Now);
					this.modelSubject.TeacherNo = teacherNo;
					this.modelSubject.TName = tname;
					this.modelSubject.StatusCode = "1";
					this.modelSubject.CreateDate = new DateTime?(DateTime.Now);
					this.modelSubject.SchoolYear = jc_TermInfos.SchoolYear;
					if (this.bll_subject.Add(this.modelSubject))
					{
						this.bll_subject.UpdateSubjectTeacher(this.modelSubject.ClassID, this.modelSubject.SubjectCode, this.bllUserinfo.GetModelByUserNo(this.modelSubject.TeacherNo).UserID);
						dictionary.Add("code", "success");
						dictionary.Add("model", this.modelSubject);
					}
					else
					{
						dictionary.Add("code", "fail");
					}
				}
			}
			catch (Exception)
			{
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00011EF8 File Offset: 0x000100F8
		private void ChangeSubjectTeacher(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			bool flag = false;
			try
			{
				Guid id = Guid.Parse(context.Request.Form["id"]);
				int columnID = int.Parse(context.Request.Form["columnId"]);
				Guid gradeID = Guid.Parse(context.Request.Form["gradeId"]);
				Guid classID = Guid.Parse(context.Request.Form["classId"]);
				string subjectCode = context.Request.Form["subjectCode"];
				string teacherNo = context.Request.Form["teacherNo"];
				string tname = context.Request.Form["teacherName"];
				YunEdu.Model.JC_TermInfos jc_TermInfos = this._ac.ModelTermInfos(columnID.ToString());
				if (jc_TermInfos != null)
				{
					this.model_area = this.bll_area.GetModel(columnID);
					this.modelSubject.ColumnId = new int?(this.model_area.ColumnID);
					this.modelSubject.ColumnPath = this.model_area.ColumnPath;
					this.modelSubject.TermID = jc_TermInfos.ID;
					this.modelSubject.GradeID = gradeID;
					this.modelSubject.ClassID = classID;
					this.modelSubject.SubjectCode = subjectCode;
					this.modelSubject.LastEditBy = new Guid(this._ac.UserId);
					this.modelSubject.LastEditDate = new DateTime?(DateTime.Now);
					this.modelSubject.TeacherNo = teacherNo;
					this.modelSubject.TName = tname;
					this.modelSubject.StatusCode = "1";
					this.modelSubject.CreateDate = new DateTime?(DateTime.Now);
					this.modelSubject.SchoolYear = jc_TermInfos.SchoolYear;
					YunEdu.Model.JC_Subjects model = this.bll_subject.GetModel(id);
					model.LastEditBy = new Guid(this._ac.UserId);
					model.LastEditDate = new DateTime?(DateTime.Now);
					model.StatusCode = "2";
					if (this.bll_subject.Update(model))
					{
						flag = this.bll_subject.Add(this.modelSubject);
						this.bll_subject.UpdateSubjectTeacher(this.modelSubject.ClassID, this.modelSubject.SubjectCode, this.bllUserinfo.GetModelByUserNo(this.modelSubject.TeacherNo).UserID);
					}
					else
					{
						flag = false;
					}
				}
			}
			catch (Exception)
			{
			}
			if (flag)
			{
				dictionary.Add("code", "success");
				dictionary.Add("model", this.modelSubject);
			}
			else
			{
				dictionary.Add("code", "fail");
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000121E4 File Offset: 0x000103E4
		private void DeleteSubjectTeacher(HttpContext context)
		{
			string s = string.Empty;
			Guid id = Guid.Parse(context.Request.Form["id"]);
			YunEdu.Model.JC_Subjects model = this.bll_subject.GetModel(id);
			if (this.bll_subject.Delete(id))
			{
				if (model != null)
				{
					this.bll_subject.UpdateSubjectTeacher(model.ClassID, model.SubjectCode, Guid.Empty);
				}
				s = "success";
			}
			else
			{
				s = "fail";
			}
			context.Response.Write(s);
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00012267 File Offset: 0x00010467
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400027F RID: 639
		private YunEdu.BLL.JC_Subjects bll_subject = new YunEdu.BLL.JC_Subjects();

		// Token: 0x04000280 RID: 640
		private YunEdu.Model.JC_Subjects modelSubject = new YunEdu.Model.JC_Subjects();

		// Token: 0x04000281 RID: 641
		private YunEdu.BLL.BM_Areas bll_area = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000282 RID: 642
		private YunEdu.Model.BM_Areas model_area = new YunEdu.Model.BM_Areas();

		// Token: 0x04000283 RID: 643
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000284 RID: 644
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000285 RID: 645
		private YunEdu.BLL.UserInfos bllUserinfo = new YunEdu.BLL.UserInfos();
	}
}
