using System;
using System.Data;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200013A RID: 314
	public class JC_ClassLogs : AdminCommonJC
	{
		// Token: 0x060008AD RID: 2221 RVA: 0x000BE7A4 File Offset: 0x000BC9A4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				this.ID = base.Request.QueryString["ID"].ToString();
				if (!base.IsPostBack)
				{
					DataSet dataSet = GetRecordByPageOrder.GetModel("JC_ClassLogs a left join  JC_StudentInfos b on a.StudentId=b.ID left join JC_ClassInfos c on a.ClassID=c.ID left join JC_TermInfos d on a.TermID=d.ID join Site_Dictionary on Site_Dictionary.DictTypeId=68 and DictValue = a.TypeCode", "a.*,b.StudentName,c.ClassName,'[' + d.SchoolYear + ']' + d.TermName TermName,DictText typename", string.Format("a.ID='{0}'", this.ID), null);
					if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
					{
						DataRow dataRow = dataSet.Tables[0].Rows[0];
						this.lblInfo.Text = string.Concat(new string[]
						{
							dataRow["typeName"].ToString(),
							"<br/>",
							dataRow["TermName"].ToString(),
							"&nbsp;&nbsp;",
							dataRow["ClassName"].ToString(),
							": ",
							dataRow["StudentName"].ToString()
						});
						this.txtComment.Value = dataRow["Contents"].ToString();
						string str = new YunEdu.BLL.aspnet_Users().GetCName((Guid)dataRow["TeacherId"]);
						MembershipUser user = Membership.GetUser((Guid)dataRow["TeacherId"]);
						if (user != null)
						{
							str += string.Format("【{0}】", new YunEdu.BLL.aspnet_Roles().GetRoleDesciption(AdminCommonJC.ApplicationId, (Guid)dataRow["TeacherId"]));
						}
						this.divPj.InnerHtml = str + "&nbsp;" + dataRow["logTime"].ToString();
						return;
					}
				}
			}
			else
			{
				this.btnSubmit.Visible = false;
			}
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x000BE9A4 File Offset: 0x000BCBA4
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.model = this.bll.GetModel(new Guid(this.ID));
			if (this.model != null)
			{
				this.model.TeacherId = new Guid(base.UserId);
				this.model.LogTime = new DateTime?(DateTime.Now);
				this.model.Contents = this.txtComment.Value;
				if (this.bll.Update(this.model))
				{
					MessageBox.Show(this, "修改成功");
					this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg1", "<script>CloseBox();</script>");
				}
			}
		}

		// Token: 0x0400104A RID: 4170
		private YunEdu.BLL.JC_ClassLogs bll = new YunEdu.BLL.JC_ClassLogs();

		// Token: 0x0400104B RID: 4171
		private YunEdu.Model.JC_ClassLogs model = new YunEdu.Model.JC_ClassLogs();

		// Token: 0x0400104C RID: 4172
		private new string ID = string.Empty;

		// Token: 0x0400104D RID: 4173
		protected HtmlForm form1;

		// Token: 0x0400104E RID: 4174
		protected Label lblInfo;

		// Token: 0x0400104F RID: 4175
		protected HtmlGenericControl divPj;

		// Token: 0x04001050 RID: 4176
		protected HtmlTextArea txtComment;

		// Token: 0x04001051 RID: 4177
		protected Button btnSubmit;
	}
}
