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
	// Token: 0x0200002F RID: 47
	public class config_score_edit : AdminCommonJC
	{
		// Token: 0x0600013B RID: 315 RVA: 0x00014490 File Offset: 0x00012690
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			if (!base.IsPostBack && !string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.Bind();
				this.hidID.Value = base.Request.QueryString["id"];
			}
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00014500 File Offset: 0x00012700
		private void Bind()
		{
			Guid id = new Guid(base.Request.QueryString["id"]);
			this._modelScore = this._bllScore.GetModel(id);
			this.txtUsualScorePercent.Text = this._modelScore.UsualScorePercent.ToString();
			this.txtMidtermScorePercent.Text = this._modelScore.MidtermScorePercent.ToString();
			this.txtFinalScorePercent.Text = this._modelScore.FinalScorePercent.ToString();
		}

		// Token: 0x0600013D RID: 317 RVA: 0x000145A8 File Offset: 0x000127A8
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this._bllScore.GetRecordCount("SchoolColumnId=" + this.Area_Basic1.CurrentColumnId) == 0)
			{
				if (this.CheckNum())
				{
					if (this.Area_Basic1.CurrentLevel > 3)
					{
						this.NewBind();
						bool flag = this._bllScore.Add(this._modelScore);
						if (flag)
						{
							base.ClientScript.RegisterClientScriptBlock(base.GetType(), "1", "<script>alert('保存成功！');CloseBox(1);</script>");
							return;
						}
						MessageBox.Show(this, "保存失败，请重试");
						return;
					}
					else
					{
						MessageBox.Show(this, "请选择学校");
					}
				}
				return;
			}
			if (!string.IsNullOrEmpty(this.hidID.Value.Trim()))
			{
				if (this.CheckNum())
				{
					this.NewBind();
					this._modelScore.ID = new Guid(this.hidID.Value.Trim());
					bool flag = this._bllScore.Update(this._modelScore);
					if (flag)
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "1", "<script>alert('保存成功！');CloseBox(1);</script>");
						return;
					}
					MessageBox.Show(this, "保存失败，请重试");
					return;
				}
			}
			else
			{
				MessageBox.Show(this, "同一学校只能设置一项成绩配置");
			}
		}

		// Token: 0x0600013E RID: 318 RVA: 0x000146E4 File Offset: 0x000128E4
		private bool CheckNum()
		{
			bool result = false;
			int num = Convert.ToInt32(this.txtUsualScorePercent.Text);
			int num2 = Convert.ToInt32(this.txtMidtermScorePercent.Text);
			int num3 = Convert.ToInt32(this.txtFinalScorePercent.Text);
			if (num < 0 || num2 < 0 || num3 < 0)
			{
				MessageBox.Show(this, "输入数字不能为负!");
			}
			else if (num + num2 + num3 != 100)
			{
				MessageBox.Show(this, "输入数字之和不为'100'！");
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00014758 File Offset: 0x00012958
		private void NewBind()
		{
			this._modelScore.SchoolColumnId = this.Area_Basic1.CurrentColumnId;
			this._modelScore.UsualScorePercent = new int?(Convert.ToInt32(this.txtUsualScorePercent.Text));
			this._modelScore.MidtermScorePercent = new int?(Convert.ToInt32(this.txtMidtermScorePercent.Text));
			this._modelScore.FinalScorePercent = new int?(Convert.ToInt32(this.txtFinalScorePercent.Text));
			this._modelScore.SchoolColumnPath = this.modelArea.ColumnPath;
		}

		// Token: 0x0400027A RID: 634
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400027B RID: 635
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400027C RID: 636
		private XSDA.BLL.DA_Config_Score _bllScore = new XSDA.BLL.DA_Config_Score();

		// Token: 0x0400027D RID: 637
		private XSDA.Model.DA_Config_Score _modelScore = new XSDA.Model.DA_Config_Score();

		// Token: 0x0400027E RID: 638
		protected HtmlForm form1;

		// Token: 0x0400027F RID: 639
		protected HtmlTableRow area;

		// Token: 0x04000280 RID: 640
		protected Area_Basic Area_Basic1;

		// Token: 0x04000281 RID: 641
		protected CustomValidator CustomValidator1;

		// Token: 0x04000282 RID: 642
		protected TextBox txtUsualScorePercent;

		// Token: 0x04000283 RID: 643
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000284 RID: 644
		protected TextBox txtMidtermScorePercent;

		// Token: 0x04000285 RID: 645
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000286 RID: 646
		protected TextBox txtFinalScorePercent;

		// Token: 0x04000287 RID: 647
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04000288 RID: 648
		protected Button btnSubmit;

		// Token: 0x04000289 RID: 649
		protected HiddenField hidID;
	}
}
