using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using TCSBM.BLL;
using TCSBM.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace TCSBM.Web.tcsbm
{
	// Token: 0x02000009 RID: 9
	public class TCSBM_Enroll_edit : AdminCommonJC
	{
		// Token: 0x0600003A RID: 58 RVA: 0x00009174 File Offset: 0x00007374
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.id);
			}
			if (!base.IsPostBack)
			{
				if (base.Request.QueryString["ctlId"] == "btnEdit")
				{
					this.Show();
				}
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000091FC File Offset: 0x000073FC
		private void Show()
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["step"]) && base.Request.QueryString["step"] == "2")
			{
				this.pnlOne.Visible = false;
				this.pnlTwo.Visible = true;
				MessageBox.ResponseScript(this, "parent.$(parent._layer_title).children().eq(1).addClass(\"layui-layer-tabnow\").siblings().removeClass(\"layui-layer-tabnow\");");
			}
			TCSBM.Model.TCSBM_Records model = new TCSBM.BLL.TCSBM_Records().GetModel(this.id);
			if (model != null)
			{
				this.txtName.Text = model.Name;
				this.startTime = (this.txtStart.Text = model.StartTime.Value.ToString("yyyy-MM-dd hh:mm:ss"));
				this.txtEnd.Text = model.EndTime.Value.ToString("yyyy-MM-dd hh:mm:ss");
				this.txtEnrollStart.Text = model.EnrollStartTime.Value.ToString("yyyy-MM-dd hh:mm:ss");
				this.txtEnrollEnd.Text = model.EnrollEndTime.Value.ToString("yyyy-MM-dd hh:mm:ss");
				this.txtQueryCheck.Text = model.QueryCheckTime.Value.ToString("yyyy-MM-dd");
				this.txtQueryResult.Text = model.QueryResultTime.Value.ToString("yyyy-MM-dd");
				this.txtTestDate.Text = model.TestDate.Value.ToString("yyyy-MM-dd hh:mm:ss");
				this.txtTestAddress.Text = model.TestPlace;
				this.txtDesc.Text = model.Description;
				this.txtPermitDesc.Text = model.PermitDesc;
			}
			else
			{
				MessageBox.ResponseScript(this, "layer.msg('报名活动不存在',{icon:5,shift:6,time:0,shade:0.1});");
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x0000940C File Offset: 0x0000760C
		protected void btnNext_Click(object sender, EventArgs e)
		{
			if (this.pnlOne.Visible)
			{
				TCSBM.Model.TCSBM_Records tcsbm_Records = new TCSBM.BLL.TCSBM_Records().GetModel(this.id);
				if (tcsbm_Records == null)
				{
					tcsbm_Records = new TCSBM.Model.TCSBM_Records();
				}
				tcsbm_Records.Name = this.txtName.Text;
				tcsbm_Records.StartTime = new DateTime?(DateTime.Parse(this.txtStart.Text));
				tcsbm_Records.EndTime = new DateTime?(DateTime.Parse(this.txtEnd.Text));
				tcsbm_Records.EnrollStartTime = new DateTime?(DateTime.Parse(this.txtEnrollStart.Text));
				tcsbm_Records.EnrollEndTime = new DateTime?(DateTime.Parse(this.txtEnrollEnd.Text));
				tcsbm_Records.QueryCheckTime = new DateTime?(DateTime.Parse(this.txtQueryCheck.Text));
				tcsbm_Records.QueryResultTime = new DateTime?(DateTime.Parse(this.txtQueryResult.Text));
				tcsbm_Records.TestDate = new DateTime?(DateTime.Parse(this.txtTestDate.Text));
				tcsbm_Records.TestPlace = this.txtTestAddress.Text;
				tcsbm_Records.ColumnId = new int?(base.modelAreaUser.ColumnID);
				tcsbm_Records.ColumnPath = base.modelAreaUser.ColumnPath;
				tcsbm_Records.Creator = new Guid(base.UserId);
				tcsbm_Records.CreateTime = new DateTime?(DateTime.Now);
				if (this.id == Guid.Empty)
				{
					tcsbm_Records.Id = Guid.NewGuid();
					new TCSBM.BLL.TCSBM_Records().Add(tcsbm_Records);
					base.Response.Redirect(base.Request.Url.ToString().Replace("btnAdd", "btnEdit") + "&step=2&id=" + tcsbm_Records.Id);
				}
				else
				{
					tcsbm_Records.Id = this.id;
					new TCSBM.BLL.TCSBM_Records().Update(tcsbm_Records);
				}
				this.pnlOne.Visible = false;
				this.pnlTwo.Visible = true;
				MessageBox.ResponseScript(this, "parent.$(parent._layer_title).children().eq(1).addClass(\"layui-layer-tabnow\").siblings().removeClass(\"layui-layer-tabnow\");");
			}
			else if (this.pnlTwo.Visible)
			{
				TCSBM.Model.TCSBM_Records tcsbm_Records = new TCSBM.BLL.TCSBM_Records().GetModel(this.id);
				tcsbm_Records.Description = this.txtDesc.Text;
				new TCSBM.BLL.TCSBM_Records().Update(tcsbm_Records);
				this.pnlThree.Visible = true;
				this.pnlTwo.Visible = (this.pnlTwo.Visible = false);
				this.btnNext.Text = "保存";
				MessageBox.ResponseScript(this, "parent.$(parent._layer_title).children().eq(2).addClass(\"layui-layer-tabnow\").siblings().removeClass(\"layui-layer-tabnow\");");
			}
			else if (this.pnlThree.Visible)
			{
				TCSBM.Model.TCSBM_Records tcsbm_Records = new TCSBM.BLL.TCSBM_Records().GetModel(this.id);
				tcsbm_Records.PermitDesc = this.txtPermitDesc.Text;
				new TCSBM.BLL.TCSBM_Records().Update(tcsbm_Records);
				MessageBox.ResponseScript(this, "layer.alert('保存成功!',function(){Close();});");
			}
		}

		// Token: 0x04000073 RID: 115
		private Guid id = Guid.Empty;

		// Token: 0x04000074 RID: 116
		public string startTime = DateTime.Now.ToString("yyyy-MM-dd") + " 00:00:00";

		// Token: 0x04000075 RID: 117
		protected HtmlForm form1;

		// Token: 0x04000076 RID: 118
		protected Panel pnlOne;

		// Token: 0x04000077 RID: 119
		protected TextBox txtName;

		// Token: 0x04000078 RID: 120
		protected TextBox txtStart;

		// Token: 0x04000079 RID: 121
		protected TextBox txtEnd;

		// Token: 0x0400007A RID: 122
		protected TextBox txtEnrollStart;

		// Token: 0x0400007B RID: 123
		protected TextBox txtEnrollEnd;

		// Token: 0x0400007C RID: 124
		protected TextBox txtQueryCheck;

		// Token: 0x0400007D RID: 125
		protected TextBox txtQueryResult;

		// Token: 0x0400007E RID: 126
		protected TextBox txtTestDate;

		// Token: 0x0400007F RID: 127
		protected TextBox txtTestAddress;

		// Token: 0x04000080 RID: 128
		protected Panel pnlTwo;

		// Token: 0x04000081 RID: 129
		protected TextBox txtDesc;

		// Token: 0x04000082 RID: 130
		protected Panel pnlThree;

		// Token: 0x04000083 RID: 131
		protected TextBox txtPermitDesc;

		// Token: 0x04000084 RID: 132
		protected Button btnNext;
	}
}
