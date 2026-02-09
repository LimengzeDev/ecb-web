using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.StudentQuery
{
	// Token: 0x0200001A RID: 26
	public class Student_Radar : AdminCommonJC
	{
		// Token: 0x0600009E RID: 158 RVA: 0x0000E300 File Offset: 0x0000C500
		protected void Page_Load(object sender, EventArgs e)
		{
			this._studentId = base.Request.QueryString["id"];
			this._purl = base.Request.QueryString["purl"];
			this._menuId = base.Request.QueryString["MenuId"];
			if (!base.IsPostBack)
			{
				if (string.IsNullOrEmpty(this._studentId))
				{
					throw new Exception("非法的参数！");
				}
				this.GetRedirectUrls();
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000E394 File Offset: 0x0000C594
		private void GetRedirectUrls()
		{
			YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
			YunEdu.Model.JC_StudentInfos model = jc_StudentInfos.GetModel(new Guid(this._studentId));
			if (model != null)
			{
				YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
				YunEdu.Model.aspnet_Membership model2 = aspnet_Membership.GetModel(model.ID);
				if (!string.IsNullOrEmpty(model2.Photo))
				{
					this.imgPhoto.ImageUrl = model2.Photo;
				}
				else
				{
					this.imgPhoto.ImageUrl = "/admin/images/photo_default.png";
				}
				this._studentName = model.StudentName;
				this.lblTitle.Text = this._studentName + "个人信息";
				this._personalInfo = string.Concat(new string[]
				{
					"/Analysis/StudentQuery/Student_Info.aspx?id=",
					this._studentId,
					"&purl=",
					this._purl,
					"&MenuId=",
					this._menuId
				});
				this._myTeacher = string.Concat(new string[]
				{
					"/Analysis/StudentQuery/Student_TeacherList.aspx?id=",
					this._studentId,
					"&purl=",
					this._purl,
					"&MenuId=",
					this._menuId
				});
				this._myClassMate = string.Concat(new string[]
				{
					"/Analysis/StudentQuery/Student_Classmate.aspx?id=",
					this._studentId,
					"&purl=",
					this._purl,
					"&MenuId=",
					this._menuId
				});
				this._myScore = string.Concat(new string[]
				{
					"/Analysis/StudentQuery/Student_Score.aspx?id=",
					this._studentId,
					"&purl=",
					this._purl,
					"&MenuId=",
					this._menuId
				});
				this._myHonor = string.Concat(new string[]
				{
					"/Analysis/StudentQuery/Student_Honor.aspx?id=",
					this._studentId,
					"&purl=",
					this._purl,
					"&MenuId=",
					this._menuId
				});
				this._myTimeTable = string.Concat(new string[]
				{
					"/Analysis/StudentQuery/Student_TimeTable.aspx?id=",
					this._studentId,
					"&purl=",
					this._purl,
					"&MenuId=",
					this._menuId
				});
			}
		}

		// Token: 0x0400013C RID: 316
		public string _personalInfo = string.Empty;

		// Token: 0x0400013D RID: 317
		public string _myTeacher = string.Empty;

		// Token: 0x0400013E RID: 318
		public string _myClassMate = string.Empty;

		// Token: 0x0400013F RID: 319
		public string _myScore = string.Empty;

		// Token: 0x04000140 RID: 320
		public string _myHonor = string.Empty;

		// Token: 0x04000141 RID: 321
		public string _myTimeTable = string.Empty;

		// Token: 0x04000142 RID: 322
		private string _purl = string.Empty;

		// Token: 0x04000143 RID: 323
		private string _menuId = string.Empty;

		// Token: 0x04000144 RID: 324
		public string _studentId = string.Empty;

		// Token: 0x04000145 RID: 325
		public string _studentName = string.Empty;

		// Token: 0x04000146 RID: 326
		protected HtmlForm form1;

		// Token: 0x04000147 RID: 327
		protected Label lblTitle;

		// Token: 0x04000148 RID: 328
		protected Image imgPhoto;
	}
}
