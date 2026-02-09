using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000182 RID: 386
	public class JC_StudentEvaluate : AdminCommonJC
	{
		// Token: 0x06000AEB RID: 2795 RVA: 0x000EB304 File Offset: 0x000E9504
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				this.ID = base.Request.QueryString["ID"].ToString();
				if (!base.IsPostBack)
				{
					DataSet model = GetRecordByPageOrder.GetModel("JC_StudentEvaluate a left join  JC_StudentInfos b on a.StudentId=b.ID left join JC_ClassInfos c on a.ClassID=c.ID", "a.*,b.StudentName,c.ClassName", string.Format("a.ID='{0}'", this.ID), null);
					if (model != null && model.Tables.Count > 0 && model.Tables[0].Rows.Count > 0)
					{
						DataRow dataRow = model.Tables[0].Rows[0];
						this.lblInfo.Text = dataRow["ClassName"].ToString() + ": " + dataRow["StudentName"].ToString();
						this.ddlType.SelectedValue = ((dataRow["TypeCode"].ToString() == "") ? "1" : dataRow["TypeCode"].ToString());
						this.txtComment.Value = dataRow["Contents"].ToString();
						return;
					}
				}
			}
			else
			{
				this.btnSubmit.Visible = false;
			}
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x000EB464 File Offset: 0x000E9664
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.modeEvaluate = this.bllEvaluate.GetModel(new Guid(this.ID));
			if (this.modeEvaluate != null)
			{
				this.modeEvaluate.TypeCode = new int?(Convert.ToInt32(this.ddlType.SelectedValue));
				this.modeEvaluate.Contents = this.txtComment.Value;
				if (this.bllEvaluate.Update(this.modeEvaluate))
				{
					MessageBox.Show(this, "修改成功");
					this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg1", "<script>CloseBox();</script>");
				}
			}
		}

		// Token: 0x04001671 RID: 5745
		private YunEdu.BLL.JC_StudentEvaluate bllEvaluate = new YunEdu.BLL.JC_StudentEvaluate();

		// Token: 0x04001672 RID: 5746
		private YunEdu.Model.JC_StudentEvaluate modeEvaluate = new YunEdu.Model.JC_StudentEvaluate();

		// Token: 0x04001673 RID: 5747
		private new string ID = string.Empty;

		// Token: 0x04001674 RID: 5748
		protected HtmlForm form1;

		// Token: 0x04001675 RID: 5749
		protected Label lblInfo;

		// Token: 0x04001676 RID: 5750
		protected DropDownList ddlType;

		// Token: 0x04001677 RID: 5751
		protected Panel PalComment;

		// Token: 0x04001678 RID: 5752
		protected HtmlTextArea txtComment;

		// Token: 0x04001679 RID: 5753
		protected Button btnSubmit;
	}
}
