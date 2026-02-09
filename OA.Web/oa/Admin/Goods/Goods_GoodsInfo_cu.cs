using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using OA.Modules;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Goods
{
	// Token: 0x02000058 RID: 88
	public class Goods_GoodsInfo_cu : AdminCommonJC
	{
		// Token: 0x06000224 RID: 548 RVA: 0x0002C0D0 File Offset: 0x0002A2D0
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack)
			{
				this.InitControls();
				if (text != null && text != "")
				{
					int goodsID = Convert.ToInt32(base.Request.QueryString["id"]);
					this.ShowInfo(goodsID);
				}
			}
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0002C134 File Offset: 0x0002A334
		private void InitControls()
		{
			DataTable dataTable = this.blldept.GetDeptList(0, string.Concat(new string[]
			{
				"ColumnID=",
				base.modelAreaUser.ColumnID.ToString(),
				" and ColumnPath='",
				base.modelAreaUser.ColumnPath,
				"'"
			}), "OrderId Asc").Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.ddlDept.Items.Add(new ListItem(dataRow["DeptName"].ToString(), dataRow["ID"].ToString()));
				}
			}
			this.ddlDept.Items.Insert(0, new ListItem("=选择部门=", ""));
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0002C258 File Offset: 0x0002A458
		private void ShowInfo(int GoodsID)
		{
			this.modelGoodsInfo = this.bllGoodsInfo.GetModel(GoodsID);
			this.txtNo.Value = this.modelGoodsInfo.GoodsNo;
			this.txtGoodsName.Value = this.modelGoodsInfo.GoodsName;
			this.txtSpecification.Value = this.modelGoodsInfo.Specification;
			this.txtGoodsCount.Value = this.modelGoodsInfo.GoodsCount.ToString();
			this.txtGoodPrice.Value = this.modelGoodsInfo.GoodPrice.ToString();
			this.State.Value = this.modelGoodsInfo.State.ToString();
			this.txtBeizhu.Value = this.modelGoodsInfo.Summary;
			this.txtJiLiang.Value = this.modelGoodsInfo.Unit;
			this.ddlDept.SelectedValue = this.modelGoodsInfo.DeptID.ToString();
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0002C378 File Offset: 0x0002A578
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string value = this.txtGoodsName.Value;
			string value2 = this.txtSpecification.Value;
			if (int.Parse(this.ddlDept.SelectedValue) == 0)
			{
				MessageBox.Show(this, "请选择所属部门！");
				return;
			}
			string text = base.Request.QueryString["id"];
			if (text != null && text != "")
			{
				this.modelGoodsInfo = this.bllGoodsInfo.GetModel(int.Parse(text));
				decimal value3 = this.modelGoodsInfo.GoodPrice.Value;
				this.modelGoodsInfo.GoodsName = value;
				this.modelGoodsInfo.Specification = value2;
				this.modelGoodsInfo.GoodsCount = new int?(int.Parse(this.txtGoodsCount.Value));
				this.modelGoodsInfo.GoodPrice = new decimal?(decimal.Parse(this.txtGoodPrice.Value));
				this.modelGoodsInfo.State = new int?(int.Parse(this.State.Value));
				this.modelGoodsInfo.UpdateTime = new DateTime?(DateTime.Now);
				this.modelGoodsInfo.UpdateUser = new Guid(base.UserId);
				this.modelGoodsInfo.Unit = this.txtJiLiang.Value;
				this.modelGoodsInfo.DeptID = new int?(int.Parse(this.ddlDept.SelectedValue));
				this.bllGoodsInfo.Update(this.modelGoodsInfo);
				LogApp.addLogs(base.UserId, LogApp.LogType.Goods, "修改物品：" + value, value3.ToString(), this.modelGoodsInfo.GoodPrice.Value.ToString());
				MessageBox.ShowAndRedirect(this, "修改成功", "Goods_GoodsInfo.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				return;
			}
			this.modelGoodsInfo = new OA.Model.OA_Goods_GoodsInfo();
			this.modelGoodsInfo.GoodsNo = this.txtNo.Value;
			this.modelGoodsInfo.GoodsName = value;
			this.modelGoodsInfo.Specification = value2;
			this.modelGoodsInfo.GoodsCount = new int?(int.Parse(this.txtGoodsCount.Value));
			this.modelGoodsInfo.GoodPrice = new decimal?(decimal.Parse(this.txtGoodPrice.Value));
			this.modelGoodsInfo.CreateTime = new DateTime?(DateTime.Now);
			this.modelGoodsInfo.CreateUser = new Guid(base.UserId);
			this.modelGoodsInfo.State = new int?(int.Parse(this.State.Value));
			this.modelGoodsInfo.Summary = this.txtBeizhu.Value;
			this.modelGoodsInfo.Unit = this.txtJiLiang.Value;
			this.modelGoodsInfo.DeptID = new int?(int.Parse(this.ddlDept.SelectedValue));
			this.modelGoodsInfo.AreaID = new int?(base.modelAreaUser.ColumnID);
			this.modelGoodsInfo.AreaPath = base.modelAreaUser.ColumnPath;
			this.bllGoodsInfo.Add(this.modelGoodsInfo);
			LogApp.addLogs(base.UserId, LogApp.LogType.Goods, "新增物品：" + value, "", "");
			MessageBox.ShowAndRedirect(this, "添加成功", "Goods_GoodsInfo.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x04000418 RID: 1048
		private OA.BLL.OA_Goods_GoodsInfo bllGoodsInfo = new OA.BLL.OA_Goods_GoodsInfo();

		// Token: 0x04000419 RID: 1049
		private OA.Model.OA_Goods_GoodsInfo modelGoodsInfo = new OA.Model.OA_Goods_GoodsInfo();

		// Token: 0x0400041A RID: 1050
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x0400041B RID: 1051
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x0400041C RID: 1052
		private OA.BLL.JC_Department blldept = new OA.BLL.JC_Department();

		// Token: 0x0400041D RID: 1053
		private OA.Model.JC_Department modeldept = new OA.Model.JC_Department();

		// Token: 0x0400041E RID: 1054
		protected HtmlForm form1;

		// Token: 0x0400041F RID: 1055
		protected HtmlInputText txtNo;

		// Token: 0x04000420 RID: 1056
		protected HtmlInputText txtGoodsName;

		// Token: 0x04000421 RID: 1057
		protected HtmlInputText txtSpecification;

		// Token: 0x04000422 RID: 1058
		protected HtmlInputText txtJiLiang;

		// Token: 0x04000423 RID: 1059
		protected HtmlInputText txtGoodsCount;

		// Token: 0x04000424 RID: 1060
		protected HtmlInputText txtGoodPrice;

		// Token: 0x04000425 RID: 1061
		protected DropDownList ddlDept;

		// Token: 0x04000426 RID: 1062
		protected HtmlSelect State;

		// Token: 0x04000427 RID: 1063
		protected HtmlTextArea txtBeizhu;

		// Token: 0x04000428 RID: 1064
		protected Button btnSubmit;
	}
}
