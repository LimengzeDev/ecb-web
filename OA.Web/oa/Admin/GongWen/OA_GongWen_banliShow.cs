using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace OA.Web.oa.Admin.GongWen
{
	// Token: 0x0200002C RID: 44
	public class OA_GongWen_banliShow : AdminCommonJC
	{
		// Token: 0x06000101 RID: 257 RVA: 0x00019B7C File Offset: 0x00017D7C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.Id);
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["UserId"]))
			{
				Guid.TryParse(base.Request.QueryString["UserId"], out this._userId);
			}
			if (!base.IsPostBack)
			{
				this.show();
			}
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00019C14 File Offset: 0x00017E14
		private void show()
		{
			if (this.Id != Guid.Empty)
			{
				string text = string.Concat(new object[]
				{
					"GongWenId='",
					this.Id,
					"' AND Issued = 1  AND OperationCode='",
					Convert.ToInt32(CommonEnum.OperationCode_issued.banliqingkuang),
					"'"
				});
				object obj = text;
				text = string.Concat(new object[]
				{
					obj,
					" AND (KeyId IN  (SELECT Id FROM  dbo.OA_GongWen_View_Record WHERE  GongWenId ='",
					this.Id,
					"'  AND Creator='",
					this._userId,
					"'  AND ViewerType=",
					Convert.ToInt32(CommonEnum.ViewerType.banliren),
					") OR Creator='",
					this._userId,
					"') "
				});
				this.gvbanli.DataSource = this.bll_operations.GetList(0, text, "CreateTime");
				this.gvbanli.DataBind();
			}
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00019D28 File Offset: 0x00017F28
		protected void gvbanli_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = (Label)e.Row.FindControl("lblcaozuo");
				Label label2 = (Label)e.Row.FindControl("lbltime");
				Label label3 = (Label)e.Row.FindControl("lblsuggest");
				Label label4 = (Label)e.Row.FindControl("lblresvice");
				this.model_operations = this.bll_operations.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_operations != null)
				{
					this.model_mbp = this.bll_mbp.GetModel(new Guid(dataRowView["Creator"].ToString()));
					if (this.model_mbp != null)
					{
						label4.Text = this.model_mbp.CName;
					}
					label2.Text = string.Format("{0:yyyy-MM-dd HH:mm:ss}", this.model_operations.CreateTime);
					label.Text = CommonEnum.GetIssuedoper_Description(this.model_operations.OperationCode);
					this.model_gongwen_record = this.bll_gongwen_record.GetModel(new Guid(this.model_operations.KeyId));
					if (this.model_gongwen_record != null)
					{
						label3.Text = this.model_gongwen_record.Mark;
					}
				}
			}
		}

		// Token: 0x0400016E RID: 366
		private OA.BLL.OA_GongWen_View_Record bll_gongwen_record = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x0400016F RID: 367
		private OA.Model.OA_GongWen_View_Record model_gongwen_record = new OA.Model.OA_GongWen_View_Record();

		// Token: 0x04000170 RID: 368
		private OA.Model.OA_GongWen_Operations model_operations = new OA.Model.OA_GongWen_Operations();

		// Token: 0x04000171 RID: 369
		private OA.BLL.OA_GongWen_Operations bll_operations = new OA.BLL.OA_GongWen_Operations();

		// Token: 0x04000172 RID: 370
		private YunEdu.Model.aspnet_Membership model_mbp = new YunEdu.Model.aspnet_Membership();

		// Token: 0x04000173 RID: 371
		private YunEdu.BLL.aspnet_Membership bll_mbp = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000174 RID: 372
		public Guid Id;

		// Token: 0x04000175 RID: 373
		public Guid _userId;

		// Token: 0x04000176 RID: 374
		protected HtmlForm form1;

		// Token: 0x04000177 RID: 375
		protected GridView gvbanli;
	}
}
