using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSDA.BLL;
using XSDA.Model;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSDA.Web.xsda.eval
{
	// Token: 0x0200002A RID: 42
	public class ZD_Eval_edit : AdminCommonJC
	{
		// Token: 0x0600011E RID: 286 RVA: 0x000129FC File Offset: 0x00010BFC
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this._id = new Guid(base.Request.QueryString["id"]);
			}
			if (!base.IsPostBack)
			{
				if (this._id != Guid.Empty)
				{
					this.ShowInfo(this._id);
					return;
				}
				this.txtOrder.Text = (this.bll_zd_eval.GetRecordCount("SchoolColumnId=" + this.Area_Basic1.CurrentColumnId) + 1).ToString();
			}
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00012ABC File Offset: 0x00010CBC
		private void ShowInfo(Guid id)
		{
			this.model_zd_eval = this.bll_zd_eval.GetModel(id);
			if (this.model_zd_eval != null)
			{
				this.txtName.Text = this.model_zd_eval.Name;
				this.txtOrder.Text = this.model_zd_eval.OrderId.ToString();
				this.Area_Basic1.CurrentColumnPath = new YunEdu.BLL.BM_Areas().GetModel(this.model_zd_eval.SchoolColumnId).ColumnPath;
			}
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00012B44 File Offset: 0x00010D44
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (!(this.Area_Basic1.CurrentLevel > 3))
			{
				MessageBox.Show(this, "请选择学校！");
				return;
			}
			if (this._id != Guid.Empty)
			{
				this.model_zd_eval = this.bll_zd_eval.GetModel(this._id);
				int recordCount = this.bll_zd_eval.GetRecordCount(string.Concat(new object[]
				{
					"SchoolColumnId=",
					this.Area_Basic1.CurrentColumnId,
					" and Name='",
					DataSecurity.FilteSQLStrAll(this.txtName.Text.Trim()),
					"' and Name!='",
					this.model_zd_eval.Name,
					"'"
				}));
				if (recordCount > 0)
				{
					MessageBox.Show(this, "已存在相同的评价项目，请重新填写！");
					return;
				}
			}
			this.model_zd_eval.SchoolColumnId = this.Area_Basic1.CurrentColumnId.Value;
			this.model_zd_eval.Name = DataSecurity.FilteSQLStrAll(this.txtName.Text.Trim());
			this.model_zd_eval.OrderId = new int?(int.Parse(this.txtOrder.Text.Trim()));
			this.model_zd_eval.ModifyUserId = new Guid(base.UserId);
			this.model_zd_eval.ModifyTime = new DateTime?(DateTime.Now);
			if (this._id != Guid.Empty)
			{
				this.bll_zd_eval.Update(this.model_zd_eval);
			}
			else
			{
				int recordCount2 = this.bll_zd_eval.GetRecordCount(string.Concat(new object[]
				{
					"SchoolColumnId=",
					this.Area_Basic1.CurrentColumnId,
					" and Name='",
					DataSecurity.FilteSQLStrAll(this.txtName.Text.Trim()),
					"'"
				}));
				if (recordCount2 > 0)
				{
					MessageBox.Show(this, "已存在相同的评价项目，请重新填写！");
					return;
				}
				this.model_zd_eval.CreatorUserId = new Guid(base.UserId);
				this.model_zd_eval.CreateTime = new DateTime?(DateTime.Now);
				this.bll_zd_eval.Add(this.model_zd_eval);
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存成功！');CloseBox(1);</script>");
		}

		// Token: 0x0400021F RID: 543
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000220 RID: 544
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000221 RID: 545
		private XSDA.BLL.DA_ZD_Eval bll_zd_eval = new XSDA.BLL.DA_ZD_Eval();

		// Token: 0x04000222 RID: 546
		private XSDA.Model.DA_ZD_Eval model_zd_eval = new XSDA.Model.DA_ZD_Eval();

		// Token: 0x04000223 RID: 547
		private Guid _id;

		// Token: 0x04000224 RID: 548
		protected HtmlForm form1;

		// Token: 0x04000225 RID: 549
		protected HtmlTableRow area;

		// Token: 0x04000226 RID: 550
		protected Area_Basic Area_Basic1;

		// Token: 0x04000227 RID: 551
		protected CustomValidator CustomValidator1;

		// Token: 0x04000228 RID: 552
		protected TextBox txtName;

		// Token: 0x04000229 RID: 553
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x0400022A RID: 554
		protected TextBox txtOrder;

		// Token: 0x0400022B RID: 555
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x0400022C RID: 556
		protected Button btnSubmit;
	}
}
