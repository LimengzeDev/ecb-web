using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200019C RID: 412
	public class JC_TeacherInfo_detail : AdminCommonJC
	{
		// Token: 0x06000BD4 RID: 3028 RVA: 0x0010251C File Offset: 0x0010071C
		protected void Page_Load(object sender, EventArgs e)
		{
			string userId = base.Request.QueryString["id"];
			if (!base.IsPostBack)
			{
				this.ShowTeacherInfo(userId);
			}
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x00102550 File Offset: 0x00100750
		private void ShowTeacherInfo(string userId)
		{
			if (!string.IsNullOrEmpty(userId))
			{
				YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
				YunEdu.Model.UserInfos modelByUserId = userInfos.GetModelByUserId(new Guid(userId));
				if (modelByUserId != null)
				{
					this.lblName.Text = modelByUserId.TName;
					this.lblSex.Text = modelByUserId.Sex;
					this.lblUserNo.Text = modelByUserId.UserNo;
					YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
					YunEdu.Model.BM_Areas model = bm_Areas.GetModel(modelByUserId.ColumnId);
					if (!string.IsNullOrEmpty(modelByUserId.UserPhoto))
					{
						this.imgPhoto.ImageUrl = modelByUserId.UserPhoto;
					}
					if (model != null)
					{
						this.lblSchoolName.Text = model.AreaName;
					}
					string text = base.Request.QueryString["MenuId"];
					this._ViewTeacherHonorUrl = "/admin/jc_infos/JC_TeacherHonors_list.aspx?ctlId=hlHonor&MenuId=" + text + "&userNo=" + modelByUserId.UserNo;
					this._ViewTeacherInfosUrl = string.Concat(new object[]
					{
						"/admin/teacher_infos/admin_userinfo_show.aspx?ctlId=hlUserInfo&MenuId=",
						text,
						"&id=",
						modelByUserId.UserID
					});
					this._ViewTeacherResearchsUrl = "/admin/jc_infos/JC_TeacherResearchs_list.aspx?ctlId=hlResearch&MenuId=" + text + "&userNo=" + modelByUserId.UserNo;
					this._ViewTeacherKaoheUrl = "/jump.aspx?app=/&u=/Admin/admin_teachers_kaohe.aspx?TNo=" + modelByUserId.UserNo;
					this._TeacherNianzZhongUrl = "/jump.aspx?app=/&u=/Admin/admin_teachers_nianzhong.aspx?TNo=" + modelByUserId.UserNo;
					this._ViewTeacherTrainUrl = "/jump.aspx?app=/&u=/Admin/train_publish_infomation_my.aspx?TNo=" + modelByUserId.UserNo;
				}
			}
		}

		// Token: 0x04001905 RID: 6405
		public string _ViewTeacherHonorUrl = string.Empty;

		// Token: 0x04001906 RID: 6406
		public string _ViewTeacherResearchsUrl = string.Empty;

		// Token: 0x04001907 RID: 6407
		public string _ViewTeacherInfosUrl = string.Empty;

		// Token: 0x04001908 RID: 6408
		public string _ViewTeacherKaoheUrl = string.Empty;

		// Token: 0x04001909 RID: 6409
		public string _TeacherNianzZhongUrl = string.Empty;

		// Token: 0x0400190A RID: 6410
		public string _ViewTeacherTrainUrl = string.Empty;

		// Token: 0x0400190B RID: 6411
		protected HtmlForm form1;

		// Token: 0x0400190C RID: 6412
		protected Image imgPhoto;

		// Token: 0x0400190D RID: 6413
		protected Label lblName;

		// Token: 0x0400190E RID: 6414
		protected Label lblSex;

		// Token: 0x0400190F RID: 6415
		protected Label lblSchoolName;

		// Token: 0x04001910 RID: 6416
		protected Label lblUserNo;
	}
}
