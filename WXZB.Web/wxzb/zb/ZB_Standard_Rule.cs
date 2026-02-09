using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x0200007C RID: 124
	public class ZB_Standard_Rule : AdminCommonJC
	{
		// Token: 0x060002F5 RID: 757 RVA: 0x000379EC File Offset: 0x00035BEC
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]) && int.TryParse(base.Request.QueryString["id"], out this.TypeId))
			{
				this.modeltype = this.blltype.GetModel(this.TypeId);
				if (this.modeltype != null && this.modeltype.TypeDepth == 1)
				{
					if (!base.IsPostBack)
					{
						this.InitData();
					}
				}
				else
				{
					MessageBox.Show(this, "二级类不可添加规则!");
				}
			}
			else
			{
				MessageBox.Show(this, "参数错误!");
			}
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00037AD0 File Offset: 0x00035CD0
		private void InitData()
		{
			this.gvInfo.DataSource = this.bllRule.GetList(0, "[TypeId]=" + this.TypeId.ToString(), "CreateDate");
			this.gvInfo.DataBind();
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x00037B1C File Offset: 0x00035D1C
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			if (this.txtRule.Text != "")
			{
				if (this.bllRule.GetRecordCount(string.Concat(new object[]
				{
					"TypeId=",
					this.TypeId,
					" AND ((UpperLimitNum>=",
					this.txtUpper.Text,
					" AND LowerLimitNum<=",
					this.txtUpper.Text,
					")or(UpperLimitNum>=",
					this.txtLower.Text,
					" AND LowerLimitNum<=",
					this.txtLower.Text,
					")or(",
					this.txtUpper.Text,
					">=UpperLimitNum AND ",
					this.txtLower.Text,
					"<=LowerLimitNum))"
				})) > 0)
				{
					MessageBox.Show(this, "添加的规则限数之间，已存在上限数或下限数");
				}
				else
				{
					this.modelRule.ColumnId = new int?(base.modelAreaUser.ColumnID);
					this.modelRule.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modelRule.CreateDate = new DateTime?(DateTime.Now);
					this.modelRule.OrderId = new int?(0);
					this.modelRule.RuleDesc = this.txtRule.Text;
					this.modelRule.TypeId = new int?(this.TypeId);
					this.modelRule.UserId = new Guid(base.UserId);
					this.modelRule.UpperLimitNum = int.Parse(this.txtUpper.Text);
					this.modelRule.LowerLimitNum = int.Parse(this.txtLower.Text);
					this.bllRule.Add(this.modelRule);
					this.InitData();
				}
			}
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x00037D1C File Offset: 0x00035F1C
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "btnDelete")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string id = this.gvInfo.DataKeys[index][0].ToString();
				if (this.bllRule.DeleteTran(id))
				{
					MessageBox.Show(this, "删除成功!");
					this.InitData();
				}
				else
				{
					MessageBox.Show(this, "删除失败!");
					this.InitData();
				}
			}
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x00037DAC File Offset: 0x00035FAC
		protected void gvInfo_RowCreated(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lbtnDelete");
				if (linkButton != null)
				{
					linkButton.Attributes.Add("onclick", "return confirm('该操作会删除相关标配数据！是否确定删除?');");
					linkButton.CommandArgument = e.Row.RowIndex.ToString();
				}
			}
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00037E21 File Offset: 0x00036021
		protected void gvInfo_RowEditing(object sender, GridViewEditEventArgs e)
		{
			this.gvInfo.EditIndex = e.NewEditIndex;
			this.InitData();
		}

		// Token: 0x060002FB RID: 763 RVA: 0x00037E3D File Offset: 0x0003603D
		protected void gvInfo_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
		{
			this.gvInfo.EditIndex = -1;
			this.InitData();
		}

		// Token: 0x060002FC RID: 764 RVA: 0x00037E54 File Offset: 0x00036054
		protected void gvInfo_RowUpdating(object sender, GridViewUpdateEventArgs e)
		{
			string input = this.gvInfo.DataKeys[e.RowIndex].Values[0].ToString();
			Guid id;
			if (Guid.TryParse(input, out id))
			{
				this.modelRule = this.bllRule.GetModel(id);
				if (this.modelRule != null)
				{
					if (string.IsNullOrEmpty(((TextBox)this.gvInfo.Rows[e.RowIndex].FindControl("txtLower")).Text))
					{
						MessageBox.Show(this, "请输入下限数!");
					}
					else if (string.IsNullOrEmpty(((TextBox)this.gvInfo.Rows[e.RowIndex].FindControl("txtUpper")).Text))
					{
						MessageBox.Show(this, "请输入上限数!");
					}
					else
					{
						this.modelRule.UpperLimitNum = int.Parse(((TextBox)this.gvInfo.Rows[e.RowIndex].FindControl("txtUpper")).Text);
						this.modelRule.LowerLimitNum = int.Parse(((TextBox)this.gvInfo.Rows[e.RowIndex].FindControl("txtLower")).Text);
						if (this.modelRule.UpperLimitNum < this.modelRule.LowerLimitNum)
						{
							MessageBox.Show(this, "下限数不能大于上限数!");
						}
						else if (this.bllRule.GetRecordCount(string.Concat(new object[]
						{
							"Id!='",
							this.modelRule.Id,
							"'AND TypeId=",
							this.TypeId,
							" AND((UpperLimitNum>=",
							this.modelRule.UpperLimitNum,
							" AND LowerLimitNum<=",
							this.modelRule.UpperLimitNum,
							")or(UpperLimitNum>=",
							this.modelRule.LowerLimitNum,
							" AND LowerLimitNum<=",
							this.modelRule.LowerLimitNum,
							")or(",
							this.modelRule.UpperLimitNum,
							">=UpperLimitNum AND ",
							this.modelRule.LowerLimitNum,
							"<=LowerLimitNum))"
						})) > 0)
						{
							MessageBox.Show(this, "添加的规则限数之间，已存在上限数或下限数");
						}
						else
						{
							this.modelRule.RuleDesc = ((TextBox)this.gvInfo.Rows[e.RowIndex].FindControl("txtRuleDesc")).Text;
							this.bllRule.Update(this.modelRule);
							this.gvInfo.EditIndex = -1;
							this.InitData();
						}
					}
				}
			}
		}

		// Token: 0x040006C9 RID: 1737
		private WXZB.BLL.ZB_TypeInfo blltype = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x040006CA RID: 1738
		private WXZB.Model.ZB_TypeInfo modeltype = new WXZB.Model.ZB_TypeInfo();

		// Token: 0x040006CB RID: 1739
		private WXZB.BLL.ZB_ReportRule bllRule = new WXZB.BLL.ZB_ReportRule();

		// Token: 0x040006CC RID: 1740
		private WXZB.Model.ZB_ReportRule modelRule = new WXZB.Model.ZB_ReportRule();

		// Token: 0x040006CD RID: 1741
		private int TypeId;

		// Token: 0x040006CE RID: 1742
		protected HtmlForm form1;

		// Token: 0x040006CF RID: 1743
		protected TextBox txtRule;

		// Token: 0x040006D0 RID: 1744
		protected TextBox txtLower;

		// Token: 0x040006D1 RID: 1745
		protected TextBox txtUpper;

		// Token: 0x040006D2 RID: 1746
		protected Button btnAdd;

		// Token: 0x040006D3 RID: 1747
		protected CustomValidator CustomValidator1;

		// Token: 0x040006D4 RID: 1748
		protected GridView gvInfo;
	}
}
