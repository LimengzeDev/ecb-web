using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.payment
{
	// Token: 0x0200007A RID: 122
	public class payment_pay_records : AdminCommonJC
	{
		// Token: 0x060002F4 RID: 756 RVA: 0x000361F8 File Offset: 0x000343F8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				throw new Exception("您没有权限！");
			}
			this.GetArea();
			if (!base.IsPostBack)
			{
				CodeTable.BindDropDownList(this.ddlPayType, typeof(CodeTable.PayType));
				this.ddlPayType.Items.Insert(0, new ListItem("==请选择==", ""));
				this.BindGvData();
				return;
			}
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00036270 File Offset: 0x00034470
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string s = string.IsNullOrEmpty(this.hidChildSchool.Value) ? this.hidSchoolId.Value : this.hidChildSchool.Value;
			stringBuilder.AppendFormat("a.ColumnPath like '{0}%'", this.bllArea.GetModel(int.Parse(s)).ColumnPath);
			if (!string.IsNullOrEmpty(this.ddlPayType.SelectedValue))
			{
				stringBuilder.AppendFormat(" and a.PayType='{0}'", this.ddlPayType.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.txtAccount.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and a.PayAccount='{0}'", DataSecurity.FilteSQLStrAll(this.txtAccount.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.txtStart.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and a.PayTime>=Convert(datetime,'{0}',120)", DataSecurity.FilteSQLStrAll(this.txtStart.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.txtEnd.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and a.PayTime<=Convert(datetime,'{0}',120)", DataSecurity.FilteSQLStrAll(this.txtEnd.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.txtUserCName.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and a.UserName='{0}'", DataSecurity.FilteSQLStrAll(this.txtUserCName.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.txtOrderNo.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and a.OrderNo='{0}'", DataSecurity.FilteSQLStrAll(this.txtOrderNo.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00036418 File Offset: 0x00034618
		private void BindGvData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("Payment_Records a left join BM_Areas b on a.ColumnId=b.ColumnID", where, null);
			DataSet list = GetRecordByPageOrder.GetList("Payment_Records a left join BM_Areas b on a.ColumnId=b.ColumnID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "b.AreaName,a.*", where, "PayTime desc", null);
			this.gvPayRecords.DataSource = list;
			this.gvPayRecords.DataBind();
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x00036488 File Offset: 0x00034688
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else if (string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
				if (this.modelArea == null)
				{
					return;
				}
				columnPath = this.modelArea.ColumnPath;
			}
			if (string.IsNullOrEmpty(columnPath))
			{
				return;
			}
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			this.bllArea.BindAreaDropDown(this.S1, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S2, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S3, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.ddlChildSchool, "", base.IsPostBack, "", "请选择市", "", false);
			switch (array.Length)
			{
			case 1:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", false);
				return;
			case 2:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", false);
				return;
			case 3:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, "", "请选择学校", "", false);
				return;
			case 4:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				if (!base.IsPostBack)
				{
					this.pnlSchool.Visible = false;
				}
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", false);
				if (this.ddlChildSchool.Items.Count > 1)
				{
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
					if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
					{
						this.ddlChildSchool.SelectedValue = this.hidChildSchool.Value;
						return;
					}
				}
				break;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.pnlSchool.Visible = false;
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				if (!base.IsPostBack)
				{
					this.pnlSchool.Visible = false;
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x0003693C File Offset: 0x00034B3C
		protected void gvPayRecords_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Label label = e.Row.FindControl("lblPayType") as Label;
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				if (label != null)
				{
					label.Text = EnumDescription.GetFieldText(Enum.Parse(typeof(CodeTable.PayType), dataRowView["PayType"].ToString()));
				}
			}
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x000369AB File Offset: 0x00034BAB
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindGvData();
		}

		// Token: 0x060002FA RID: 762 RVA: 0x000369B3 File Offset: 0x00034BB3
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGvData();
		}

		// Token: 0x040005C5 RID: 1477
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040005C6 RID: 1478
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040005C7 RID: 1479
		protected HtmlForm form1;

		// Token: 0x040005C8 RID: 1480
		protected Panel pnlArea;

		// Token: 0x040005C9 RID: 1481
		protected Panel pnlSchool;

		// Token: 0x040005CA RID: 1482
		protected DropDownList S1;

		// Token: 0x040005CB RID: 1483
		protected DropDownList S2;

		// Token: 0x040005CC RID: 1484
		protected DropDownList S3;

		// Token: 0x040005CD RID: 1485
		protected DropDownList ddlChildSchool;

		// Token: 0x040005CE RID: 1486
		protected DropDownList ddlPayType;

		// Token: 0x040005CF RID: 1487
		protected TextBox txtAccount;

		// Token: 0x040005D0 RID: 1488
		protected TextBox txtStart;

		// Token: 0x040005D1 RID: 1489
		protected TextBox txtEnd;

		// Token: 0x040005D2 RID: 1490
		protected TextBox txtUserCName;

		// Token: 0x040005D3 RID: 1491
		protected TextBox txtOrderNo;

		// Token: 0x040005D4 RID: 1492
		protected Button btnSearch;

		// Token: 0x040005D5 RID: 1493
		protected GridView gvPayRecords;

		// Token: 0x040005D6 RID: 1494
		protected AspNetPager AspNetPager1;

		// Token: 0x040005D7 RID: 1495
		protected HiddenField hidSchoolId;

		// Token: 0x040005D8 RID: 1496
		protected HiddenField hidChildSchool;
	}
}
