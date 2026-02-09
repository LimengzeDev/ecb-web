using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using TCSBM.BLL;
using TCSBM.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace TCSBM.Web.tcsbm
{
	// Token: 0x0200000B RID: 11
	public class TCSBM_Matriculate : Page
	{
		// Token: 0x06000049 RID: 73 RVA: 0x0000A3C4 File Offset: 0x000085C4
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid.TryParse(base.Request.QueryString["stuid"], out this.stuid);
			if (!base.IsPostBack)
			{
				TCSBM.Model.TCSBM_StudentInfo model = new TCSBM.BLL.TCSBM_StudentInfo().GetModel(this.stuid);
				if (model != null)
				{
					if (model.IsMatriculate)
					{
						this.RadioButtonList1.SelectedValue = "1";
						this.txtClass.Text = model.ClassName;
						this.txtClassNo.Text = model.ClassNo;
						this.txtSchoolNo.Text = model.SchoolNo;
					}
					else if (model.MatriculateUserId != Guid.Empty && !model.IsMatriculate)
					{
						this.RadioButtonList1.SelectedValue = "0";
						this.Panel1.Style["display"] = (this.Panel2.Style["display"] = (this.Panel3.Style["display"] = "none"));
					}
					else if (model.MatriculateUserId == Guid.Empty)
					{
						this.Panel1.Style["display"] = (this.Panel2.Style["display"] = (this.Panel3.Style["display"] = "none"));
					}
				}
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x0000A564 File Offset: 0x00008764
		protected void btnNext_Click(object sender, EventArgs e)
		{
			TCSBM.Model.TCSBM_StudentInfo model = new TCSBM.BLL.TCSBM_StudentInfo().GetModel(this.stuid);
			if (model != null)
			{
				if (this.RadioButtonList1.SelectedValue == "1")
				{
					model.IsMatriculate = true;
					model.ClassName = this.txtClass.Text.Trim();
					model.SchoolNo = this.txtSchoolNo.Text.Trim();
					model.ClassNo = this.txtClassNo.Text.Trim();
					model.MatriculateUserId = new Guid(this._ac.UserId);
					model.MatriculateTime = new DateTime?(DateTime.Now);
				}
				else if (this.RadioButtonList1.SelectedValue == "0")
				{
					model.IsMatriculate = false;
					model.MatriculateTime = new DateTime?(DateTime.Now);
				}
				new TCSBM.BLL.TCSBM_StudentInfo().Update(model);
				MessageBox.ResponseScript(this, "layer.alert('保存成功!',function(){Close();});");
			}
		}

		// Token: 0x04000090 RID: 144
		private Guid stuid = Guid.Empty;

		// Token: 0x04000091 RID: 145
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000092 RID: 146
		protected HtmlForm form1;

		// Token: 0x04000093 RID: 147
		protected RadioButtonList RadioButtonList1;

		// Token: 0x04000094 RID: 148
		protected Panel Panel1;

		// Token: 0x04000095 RID: 149
		protected TextBox txtClass;

		// Token: 0x04000096 RID: 150
		protected Panel Panel2;

		// Token: 0x04000097 RID: 151
		protected TextBox txtSchoolNo;

		// Token: 0x04000098 RID: 152
		protected Panel Panel3;

		// Token: 0x04000099 RID: 153
		protected TextBox txtClassNo;

		// Token: 0x0400009A RID: 154
		protected Button btnNext;
	}
}
