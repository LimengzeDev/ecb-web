using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200018A RID: 394
	public class JC_StudentInfos_detail : AdminCommonJC
	{
		// Token: 0x06000B37 RID: 2871 RVA: 0x000F1B20 File Offset: 0x000EFD20
		protected void Page_Load(object sender, EventArgs e)
		{
			this._ctlId = base.Request.QueryString["ctlId"];
			this._strStudentId = base.Request.QueryString["id"];
			this._purl = base.Request.QueryString["purl"];
			this._preUrl = base.Request.QueryString["preUrl"];
			string text = base.Request.QueryString["MenuId"];
			if (!base.IsPostBack && !string.IsNullOrEmpty(this._strStudentId))
			{
				this._ViewScoreUrl = string.Concat(new string[]
				{
					"/admin/Analysis/A_student_score.aspx?t=",
					DESEncrypt.Decrypt(text),
					"&ctlId=btnViewScore&studentId=",
					this._strStudentId,
					"&MenuId=",
					text,
					"&preUrl=",
					DESEncrypt.Encrypt(base.Request.Url.AbsolutePath),
					"&TopPctlId=",
					this._ctlId
				});
				this._ViewDetailUrl = string.Concat(new string[]
				{
					"/admin/jc_infos/JC_StudentInfos_show.aspx?t=",
					DESEncrypt.Decrypt(text),
					"&ctlId=btnViewDetail&id=",
					this._strStudentId,
					"&MenuId=",
					text,
					"&preUrl=",
					DESEncrypt.Encrypt(base.Request.Url.AbsolutePath),
					"&pctlId=",
					this._ctlId
				});
				this._ViewCommentUrl = string.Concat(new string[]
				{
					"/admin/jc_infos/JC_StudentComment_list.aspx?t=",
					DESEncrypt.Decrypt(text),
					"&ctlId=btnViewComment&studentId=",
					this._strStudentId,
					"&MenuId=",
					text,
					"&preUrl=",
					DESEncrypt.Encrypt(base.Request.Url.AbsolutePath),
					"&pctlId=",
					this._ctlId
				});
				this._ViewEvaluateUrl = string.Concat(new string[]
				{
					"/admin/jc_infos/JC_StudentEvaluate_list.aspx?t=",
					DESEncrypt.Decrypt(text),
					"&ctlId=btnViewEvaluate&studentId=",
					this._strStudentId,
					"&MenuId=",
					text,
					"&preUrl=",
					DESEncrypt.Encrypt(base.Request.Url.AbsolutePath),
					"&pctlId=",
					this._ctlId
				});
				this._ViewGrowRecordUrl = string.Concat(new string[]
				{
					"/admin/jc_infos/JC_StudentGrowRecord_list.aspx?t=",
					DESEncrypt.Decrypt(text),
					"&ctlId=btnViewGrowRecord&studentId=",
					this._strStudentId,
					"&MenuId=",
					text,
					"&preUrl=",
					DESEncrypt.Encrypt(base.Request.Url.AbsolutePath),
					"&pctlId=",
					this._ctlId
				});
				this._ViewClassNotesUrl = string.Concat(new string[]
				{
					"/admin/jc_infos/JC_ClassLogs_list.aspx?t=",
					DESEncrypt.Decrypt(text),
					"&ctlId=btnViewClassNotes&studentId=",
					this._strStudentId,
					"&MenuId=",
					text,
					"&preUrl=",
					DESEncrypt.Encrypt(base.Request.Url.AbsolutePath),
					"&pctlId=",
					this._ctlId
				});
				this._ViewStuRegReCardUrl = "/admin/jc_infos/StuRegReCard.aspx?studentId=" + this._strStudentId;
				this.InitData(this._strStudentId);
			}
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x000F1EC8 File Offset: 0x000F00C8
		private void InitData(string studentId)
		{
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
			if (string.IsNullOrEmpty(studentId))
			{
				throw new Exception("没有找到相关信息！");
			}
			YunEdu.Model.JC_StudentInfos model = this.bllStudent.GetModel(new Guid(studentId));
			if (model == null)
			{
				throw new Exception("没有找到相关信息！");
			}
			if (!string.IsNullOrEmpty(model.Photo))
			{
				this.imgPhoto.ImageUrl = model.Photo;
			}
			else
			{
				this.imgPhoto.ImageUrl = "/Images/photo_default.gif";
			}
			this.lblName.Text = model.StudentName;
			this.lblSex.Text = ((model.Sex == "1") ? "男" : "女");
			YunEdu.Model.JC_ClassInfos model2 = jc_ClassInfos.GetModel(model.ClassID);
			if (model2 != null)
			{
				this.lblClass.Text = model2.ClassName;
			}
			this.lblInClassNo.Text = model.StuInClassNo;
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x000F1FAA File Offset: 0x000F01AA
		protected void btnViewScore_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x000F1FAC File Offset: 0x000F01AC
		protected void btnViewDetail_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x000F1FAE File Offset: 0x000F01AE
		protected void btnViewComment_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x000F1FB0 File Offset: 0x000F01B0
		protected void btnViewEvaluate_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x000F1FB2 File Offset: 0x000F01B2
		protected void btnViewGrowRecord_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x000F1FB4 File Offset: 0x000F01B4
		protected void btnViewClassNotes_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x000F1FB8 File Offset: 0x000F01B8
		protected void btnBack_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new string[]
			{
				"/admin/jc_infos/JC_StudentInfos_list_main.aspx?t=",
				DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
				"&MenuId=",
				base.Request.QueryString["MenuId"],
				"&purl=",
				DESEncrypt.Encrypt("/admin/jc_infos/JC_StudentInfos_list.aspx")
			}));
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x000F2037 File Offset: 0x000F0237
		protected void btnExport_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x04001730 RID: 5936
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04001731 RID: 5937
		private string _strStudentId = string.Empty;

		// Token: 0x04001732 RID: 5938
		private string _purl = string.Empty;

		// Token: 0x04001733 RID: 5939
		private string _preUrl = string.Empty;

		// Token: 0x04001734 RID: 5940
		private string _ctlId = string.Empty;

		// Token: 0x04001735 RID: 5941
		public string _ViewScoreUrl = string.Empty;

		// Token: 0x04001736 RID: 5942
		public string _ViewDetailUrl = string.Empty;

		// Token: 0x04001737 RID: 5943
		public string _ViewCommentUrl = string.Empty;

		// Token: 0x04001738 RID: 5944
		public string _ViewEvaluateUrl = string.Empty;

		// Token: 0x04001739 RID: 5945
		public string _ViewGrowRecordUrl = string.Empty;

		// Token: 0x0400173A RID: 5946
		public string _ViewClassNotesUrl = string.Empty;

		// Token: 0x0400173B RID: 5947
		public string _ViewStuRegReCardUrl = string.Empty;

		// Token: 0x0400173C RID: 5948
		protected HtmlForm form1;

		// Token: 0x0400173D RID: 5949
		protected Image imgPhoto;

		// Token: 0x0400173E RID: 5950
		protected Label lblName;

		// Token: 0x0400173F RID: 5951
		protected Label lblSex;

		// Token: 0x04001740 RID: 5952
		protected Label lblClass;

		// Token: 0x04001741 RID: 5953
		protected Label lblInClassNo;
	}
}
