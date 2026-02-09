using System;
using System.Collections.Generic;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Model;
using OA.Modules.Page;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Office
{
	// Token: 0x02000085 RID: 133
	public class Office_GongWen_LiuCheng_cu : AdminCommonJC
	{
		// Token: 0x060002EE RID: 750 RVA: 0x0003A69F File Offset: 0x0003889F
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.DefaultDataBound();
			}
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0003A6B0 File Offset: 0x000388B0
		private void DefaultDataBound()
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.dropColumn.DataSource = this.bllliucheng.GetList("ParentID=0 and IsDelete=0 and CreateUser='" + base.UserId + "' and LiuChengID != " + base.Request.QueryString["id"]);
				this.dropColumn.DataTextField = "LiuChengName";
				this.dropColumn.DataValueField = "LiuChengID";
				this.dropColumn.DataBind();
			}
			else
			{
				this.dropColumn.DataSource = this.bllliucheng.GetList("ParentID=0 and IsDelete=0 and CreateUser='" + base.UserId + "'");
				this.dropColumn.DataTextField = "LiuChengName";
				this.dropColumn.DataValueField = "LiuChengID";
				this.dropColumn.DataBind();
			}
			this.dropColumn.Items.Insert(0, new ListItem("做为顶级", "0"));
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.modelliucheng = this.bllliucheng.GetModel(int.Parse(base.Request.QueryString["id"]));
				this.liuchengName.Value = this.modelliucheng.LiuChengName;
				this.dropColumn.SelectedValue = this.modelliucheng.ParentID.Value.ToString();
				this.txtPaiXu.Value = this.modelliucheng.SortID.Value.ToString();
				this.DropDownList1.SelectedValue = (this.modelliucheng.IsRequired ? "1" : "0");
				this.DropDownList2.SelectedValue = this.modelliucheng.LiuChengType.ToString();
				this.DropDownList3.SelectedValue = (this.modelliucheng.IsOverNode ? "1" : "0");
				this.txtReceiveName.Value = this.modelliucheng.UserNames;
				this.hfReceiveIDs.Value = StringPlus.changeToJson(this.modelliucheng.CheckUsers, "UserId");
			}
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0003A90C File Offset: 0x00038B0C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.modelliucheng = new OA.Model.OA_LiuCheng();
				this.modelliucheng.LiuChengName = this.liuchengName.Value;
				this.modelliucheng.ParentID = new int?(int.Parse(this.dropColumn.SelectedValue));
				this.modelliucheng.SortID = new int?(int.Parse(this.txtPaiXu.Value));
				this.modelliucheng.IsRequired = (this.DropDownList1.SelectedValue == "1");
				this.modelliucheng.LiuChengType = new int?(int.Parse(this.DropDownList2.SelectedValue));
				this.modelliucheng.IsOverNode = (this.DropDownList3.SelectedValue == "1");
				this.modelliucheng.IsDelete = false;
				this.modelliucheng.CreateUser = new Guid(base.UserId);
				this.modelliucheng.CreateTime = new DateTime?(DateTime.Now);
				this.modelliucheng.AreaId = new int?(base.modelAreaUser.ColumnID);
				this.modelliucheng.AreaPath = base.modelAreaUser.ColumnPath;
				string value = "[" + this.hfReceiveIDs.Value + "]";
				List<AdminHomePage.Receive> list = JsonConvert.DeserializeObject<List<AdminHomePage.Receive>>(value);
				foreach (AdminHomePage.Receive receive in list)
				{
					OA.Model.OA_LiuCheng oa_LiuCheng = this.modelliucheng;
					oa_LiuCheng.CheckUsers = oa_LiuCheng.CheckUsers + receive.UserId + ",";
				}
				this.modelliucheng.UserNames = this.txtReceiveName.Value;
				this.bllliucheng.Add(this.modelliucheng);
			}
			else
			{
				this.modelliucheng = this.bllliucheng.GetModel(int.Parse(base.Request.QueryString["id"]));
				this.modelliucheng.LiuChengName = this.liuchengName.Value;
				this.modelliucheng.ParentID = new int?(int.Parse(this.dropColumn.SelectedValue));
				this.modelliucheng.SortID = new int?(int.Parse(this.txtPaiXu.Value));
				this.modelliucheng.IsRequired = (this.DropDownList1.SelectedValue == "1");
				this.modelliucheng.LiuChengType = new int?(int.Parse(this.DropDownList2.SelectedValue));
				this.modelliucheng.IsOverNode = (this.DropDownList3.SelectedValue == "1");
				this.modelliucheng.UserNames = this.txtReceiveName.Value;
				this.modelliucheng.CheckUsers = "";
				string value2 = "[" + this.hfReceiveIDs.Value + "]";
				List<AdminHomePage.Receive> list2 = JsonConvert.DeserializeObject<List<AdminHomePage.Receive>>(value2);
				foreach (AdminHomePage.Receive receive2 in list2)
				{
					OA.Model.OA_LiuCheng oa_LiuCheng2 = this.modelliucheng;
					oa_LiuCheng2.CheckUsers = oa_LiuCheng2.CheckUsers + receive2.UserId + ",";
				}
				this.bllliucheng.Update(this.modelliucheng);
			}
			MessageBox.ShowAndRedirect(this, "操作成功", "Office_GongWen_LiuCheng.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x04000679 RID: 1657
		private OA.BLL.OA_LiuCheng bllliucheng = new OA.BLL.OA_LiuCheng();

		// Token: 0x0400067A RID: 1658
		private OA.Model.OA_LiuCheng modelliucheng = new OA.Model.OA_LiuCheng();

		// Token: 0x0400067B RID: 1659
		protected HtmlForm form1;

		// Token: 0x0400067C RID: 1660
		protected HtmlInputText liuchengName;

		// Token: 0x0400067D RID: 1661
		protected DropDownList dropColumn;

		// Token: 0x0400067E RID: 1662
		protected HtmlInputText txtPaiXu;

		// Token: 0x0400067F RID: 1663
		protected DropDownList DropDownList1;

		// Token: 0x04000680 RID: 1664
		protected DropDownList DropDownList2;

		// Token: 0x04000681 RID: 1665
		protected DropDownList DropDownList3;

		// Token: 0x04000682 RID: 1666
		protected HtmlTextArea txtReceiveName;

		// Token: 0x04000683 RID: 1667
		protected HiddenField hfReceiveIDs;

		// Token: 0x04000684 RID: 1668
		protected Button btnSubmit;
	}
}
