using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WPSL.BLL;
using WPSL.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WPSL.Web.wpsl
{
	// Token: 0x02000024 RID: 36
	public class wpsl_goods_receive : AdminCommonJC
	{
		// Token: 0x06000114 RID: 276 RVA: 0x00019278 File Offset: 0x00017478
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ApplyNo"]))
			{
				this.ApplyNo = base.Request.QueryString["ApplyNo"].ToString();
			}
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x000192D8 File Offset: 0x000174D8
		private void Bind()
		{
			if (this.ApplyNo != "")
			{
				this.gvInfosend.DataSource = this.bll_applygoods.GetSendInfo(this.ApplyNo);
				this.gvInfosend.DataBind();
			}
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00019328 File Offset: 0x00017528
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			this.model_apply_record = new WPSL.Model.wpsl_apply_records();
			this.model_apply = this.bll_apply.GetModel(this.ApplyNo);
			if (this.model_apply != null)
			{
				if (this.model_apply.StatusCode != 5.ToString())
				{
					if (this.model_apply.Applier == new Guid(base.UserId))
					{
						this.model_apply_record.Id = Guid.NewGuid();
						this.model_apply_record.ApplyNo = this.ApplyNo;
						this.model_apply_record.ColumnId = base.modelAreaUser.ColumnID;
						this.model_apply_record.ColumnPath = base.modelAreaUser.ColumnPath;
						this.model_apply_record.StatusCode = 9.ToString();
						this.model_apply_record.Modifier = new Guid(base.UserId);
						this.model_apply_record.ModifTime = new DateTime?(DateTime.Now);
						if (this.bll_apply_record.Add(this.model_apply_record))
						{
							this.model_apply.StatusCode = 5.ToString();
							if (this.bll_apply.UpdateApply(this.model_apply))
							{
								MessageBox.ResponseScript(this, "showMessage('true','领取成功！',1)");
								this.Bind();
							}
						}
						else
						{
							MessageBox.ResponseScript(this, "showMessage('false','领取失败！',2)");
						}
					}
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','领取失败 请勿重复领取！',2)");
				}
			}
			else
			{
				MessageBox.ResponseScript(this, "showMessage('false','领取失败,他人不可领取！',0)");
			}
		}

		// Token: 0x06000117 RID: 279 RVA: 0x000194D8 File Offset: 0x000176D8
		protected void gvInfosend_ItemDataBound(object sender, RepeaterItemEventArgs e)
		{
			if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
			{
				WPSL.Model.wpsl_apply wpsl_apply = new WPSL.Model.wpsl_apply();
				wpsl_apply = this.bll_apply.GetModel(this.ApplyNo);
				YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(wpsl_apply.Applier);
				if (model != null)
				{
					((Label)this.gvInfosend.Controls[0].FindControl("lblApplier")).Text = model.CName;
				}
				else
				{
					((Label)this.gvInfosend.Controls[0].FindControl("lblApplier")).Text = "";
				}
				((Label)this.gvInfosend.Controls[0].FindControl("lblApplyNo")).Text = this.ApplyNo;
			}
		}

		// Token: 0x04000182 RID: 386
		private WPSL.Model.wpsl_apply_goods model_applygoods = new WPSL.Model.wpsl_apply_goods();

		// Token: 0x04000183 RID: 387
		private WPSL.BLL.wpsl_apply_goods bll_applygoods = new WPSL.BLL.wpsl_apply_goods();

		// Token: 0x04000184 RID: 388
		private WPSL.Model.wpsl_goods model_goods = new WPSL.Model.wpsl_goods();

		// Token: 0x04000185 RID: 389
		private WPSL.BLL.wpsl_goods bll_goods = new WPSL.BLL.wpsl_goods();

		// Token: 0x04000186 RID: 390
		private WPSL.Model.wpsl_apply model_apply = new WPSL.Model.wpsl_apply();

		// Token: 0x04000187 RID: 391
		private WPSL.BLL.wpsl_apply bll_apply = new WPSL.BLL.wpsl_apply();

		// Token: 0x04000188 RID: 392
		private WPSL.Model.wpsl_apply_records model_apply_record = new WPSL.Model.wpsl_apply_records();

		// Token: 0x04000189 RID: 393
		private WPSL.BLL.wpsl_apply_records bll_apply_record = new WPSL.BLL.wpsl_apply_records();

		// Token: 0x0400018A RID: 394
		public string ApplyNo = "";

		// Token: 0x0400018B RID: 395
		protected HtmlForm form1;

		// Token: 0x0400018C RID: 396
		protected Repeater gvInfosend;

		// Token: 0x0400018D RID: 397
		protected Panel PnlButtons;

		// Token: 0x0400018E RID: 398
		protected Button btnsubmit;

		// Token: 0x0400018F RID: 399
		protected Button btncancel;
	}
}
