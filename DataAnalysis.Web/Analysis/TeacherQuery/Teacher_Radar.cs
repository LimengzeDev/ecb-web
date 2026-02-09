using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.TeacherQuery
{
	// Token: 0x0200003B RID: 59
	public class Teacher_Radar : AdminCommonJC
	{
		// Token: 0x06000129 RID: 297 RVA: 0x000163B0 File Offset: 0x000145B0
		protected void Page_Load(object sender, EventArgs e)
		{
			this._teacherId = base.Request.QueryString["id"];
			this._purl = base.Request.QueryString["purl"];
			this._menuId = base.Request.QueryString["MenuId"];
			if (!base.IsPostBack)
			{
				if (string.IsNullOrEmpty(this._teacherId))
				{
					throw new Exception("非法的参数！");
				}
				this.GetRedirectUrls();
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00016444 File Offset: 0x00014644
		private void GetRedirectUrls()
		{
			YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
			YunEdu.Model.UserInfos modelByUserId = userInfos.GetModelByUserId(new Guid(this._teacherId));
			if (modelByUserId != null)
			{
				YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
				YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(modelByUserId.UserID);
				if (!string.IsNullOrEmpty(model.Photo))
				{
					this.imgPhoto.ImageUrl = model.Photo;
				}
				else
				{
					this.imgPhoto.ImageUrl = "/admin/images/photo_default.png";
				}
				this._teacherName = modelByUserId.TName;
				this.lblTitle.Text = this._teacherName + "个人信息";
				this._personalInfo = string.Concat(new string[]
				{
					"/Analysis/TeacherQuery/Teacher_Info.aspx?id=",
					this._teacherId,
					"&purl=",
					this._purl,
					"&MenuId=",
					this._menuId
				});
				this._studentTimeTable = string.Concat(new string[]
				{
					"/Analysis/TeacherQuery/Teacher_Class.aspx?id=",
					this._teacherId,
					"&purl=",
					this._purl,
					"&MenuId=",
					this._menuId
				});
				this._testScore = string.Concat(new string[]
				{
					"/Analysis/TeacherQuery/Teacher_ScoreView.aspx?id=",
					this._teacherId,
					"&purl=",
					this._purl,
					"&MenuId=",
					this._menuId
				});
				this._myResearch = string.Concat(new string[]
				{
					"/Analysis/TeacherQuery/Teacher_Research.aspx?id=",
					this._teacherId,
					"&purl=",
					this._purl,
					"&MenuId=",
					this._menuId
				});
				this._myHonor = string.Concat(new string[]
				{
					"/Analysis/TeacherQuery/Teacher_Honor.aspx?id=",
					this._teacherId,
					"&purl=",
					this._purl,
					"&MenuId=",
					this._menuId
				});
				this._myTimeTable = string.Concat(new string[]
				{
					"/Analysis/TeacherQuery/Teacher_TimeTable.aspx?id=",
					this._teacherId,
					"&purl=",
					this._purl,
					"&MenuId=",
					this._menuId
				});
			}
		}

		// Token: 0x040002BA RID: 698
		public string _personalInfo = string.Empty;

		// Token: 0x040002BB RID: 699
		public string _studentTimeTable = string.Empty;

		// Token: 0x040002BC RID: 700
		public string _testScore = string.Empty;

		// Token: 0x040002BD RID: 701
		public string _myResearch = string.Empty;

		// Token: 0x040002BE RID: 702
		public string _myHonor = string.Empty;

		// Token: 0x040002BF RID: 703
		public string _myTimeTable = string.Empty;

		// Token: 0x040002C0 RID: 704
		private string _purl = string.Empty;

		// Token: 0x040002C1 RID: 705
		private string _menuId = string.Empty;

		// Token: 0x040002C2 RID: 706
		public string _teacherId = string.Empty;

		// Token: 0x040002C3 RID: 707
		public string _teacherName = string.Empty;

		// Token: 0x040002C4 RID: 708
		protected HtmlForm form1;

		// Token: 0x040002C5 RID: 709
		protected Label lblTitle;

		// Token: 0x040002C6 RID: 710
		protected Image imgPhoto;
	}
}
