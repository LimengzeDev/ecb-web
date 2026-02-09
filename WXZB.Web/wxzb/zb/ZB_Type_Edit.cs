using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x0200007D RID: 125
	public class ZB_Type_Edit : AdminCommonJC
	{
		// Token: 0x060002FE RID: 766 RVA: 0x000381A0 File Offset: 0x000363A0
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.DefaultDataBound();
			}
		}

		// Token: 0x060002FF RID: 767 RVA: 0x000381CC File Offset: 0x000363CC
		private void DefaultDataBound()
		{
			string text = "IsPublish=0 and ParentID=0 and ColumnID=" + base.modelAreaUser.ColumnID;
			if (!string.IsNullOrEmpty(base.Request.QueryString["stage"]))
			{
				text += string.Format(" and EduStageCode='{0}'", base.Request.QueryString["stage"]);
			}
			this.ddlParentType.DataSource = this.blltype.GetList(text);
			this.ddlParentType.DataTextField = "TypeName";
			this.ddlParentType.DataValueField = "Id";
			this.ddlParentType.DataBind();
			this.ddlParentType.Items.Insert(0, new ListItem("作为顶级类型", "0"));
			DataTable dt = new Site_Dictionary().GetList("[DictTypeId]=86").Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlGroup, dt, "", "dictText", "dictValue", "请选择分组", "");
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.modeltype = this.blltype.GetModel(int.Parse(base.Request.QueryString["id"]));
				if (this.modeltype.ParentID.Value != 0)
				{
					this.trUnits.Visible = true;
					this.trPrice.Visible = true;
					this.txtUnits.Text = this.modeltype.Units;
					this.txtPrice.Text = this.modeltype.Price.ToString();
				}
				else
				{
					this.trGroup.Visible = true;
				}
				this.ddlParentType.SelectedValue = this.modeltype.ParentID.ToString();
				this.ddlParentType.Attributes["disabled"] = "disabled";
				this.ddlGroup.SelectedValue = this.modeltype.GroupCode.ToString();
				if (this.modeltype.TypeDepth == 1 && this.blltype.GetRecordCount("ParentId=" + this.modeltype.Id) == 0)
				{
					this.ddlGroup.Attributes.Remove("disabled");
				}
				else
				{
					this.ddlGroup.Attributes["disabled"] = "disabled";
				}
				this.txtName.Text = this.modeltype.TypeName;
				this.txtDesc.Text = this.modeltype.TypeDesc;
				this.txtSize.Text = this.modeltype.ModelSize;
			}
			else
			{
				this.trGroup.Visible = true;
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["pid"]))
			{
				this.ddlParentType.SelectedValue = base.Request.QueryString["pid"];
				this.ddlParentType.Attributes["disabled"] = "disabled";
				this.ddlGroup.SelectedValue = this.blltype.GetModel(int.Parse(base.Request.QueryString["pid"])).GroupCode.ToString();
				this.ddlGroup.Attributes["disabled"] = "disabled";
				this.trUnits.Visible = true;
				this.trPrice.Visible = true;
			}
		}

		// Token: 0x06000300 RID: 768 RVA: 0x000385C4 File Offset: 0x000367C4
		private string GetCode(int ParentId)
		{
			int max = this.blltype.GetMax(string.Concat(new object[]
			{
				"ParentID=",
				ParentId,
				" and ColumnId=",
				base.modelAreaUser.ColumnID
			}));
			string result;
			if (this.ddlParentType.SelectedValue == "0")
			{
				if (max.ToString().Length < 2 && max != 9)
				{
					result = "0" + (max + 1);
				}
				else
				{
					result = (max + 1).ToString();
				}
			}
			else
			{
				this.modeltype = this.blltype.GetModel(ParentId);
				if (max.ToString().Length < 2 && max != 9)
				{
					result = this.modeltype.TypeCode + "0" + (max + 1);
				}
				else
				{
					result = this.modeltype.TypeCode + (max + 1);
				}
			}
			return result;
		}

		// Token: 0x06000301 RID: 769 RVA: 0x000386F8 File Offset: 0x000368F8
		protected void ddlParentType_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!this.ddlParentType.SelectedValue.Equals("0"))
			{
				this.trUnits.Visible = true;
				this.trPrice.Visible = true;
				this.trGroup.Visible = false;
			}
			else
			{
				this.trUnits.Visible = false;
				this.trPrice.Visible = false;
				this.trGroup.Visible = true;
			}
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00038774 File Offset: 0x00036974
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.modeltype = this.blltype.GetModel(int.Parse(base.Request.QueryString["id"]));
			}
			else
			{
				this.modeltype = new WXZB.Model.ZB_TypeInfo();
				this.modeltype.CreateTime = new DateTime?(DateTime.Now);
				this.modeltype.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.modeltype.ColumnPath = base.modelAreaUser.ColumnPath;
				this.modeltype.CreateUser = new Guid(base.UserId);
				this.modeltype.CreateTime = new DateTime?(DateTime.Now);
				string code = this.GetCode(int.Parse(this.ddlParentType.SelectedValue));
				this.modeltype.TypeCode = code;
				if (this.ddlParentType.SelectedValue.Equals("0"))
				{
					if (string.IsNullOrEmpty(base.Request.QueryString["stage"]))
					{
						MessageBox.Show(this, "保存失败,参数错误!");
						return;
					}
					this.modeltype.EduStageCode = base.Request.QueryString["stage"];
					this.modeltype.GroupCode = this.ddlGroup.SelectedValue;
					this.modeltype.Price = null;
					this.modeltype.Units = "";
					this.modeltype.IsPublish = false;
				}
				else
				{
					this.modeltype.Units = this.txtUnits.Text;
					decimal value = 0m;
					if (decimal.TryParse(this.txtPrice.Text, out value))
					{
						this.modeltype.Price = new decimal?(value);
					}
					else
					{
						this.modeltype.Price = null;
					}
					WXZB.Model.ZB_TypeInfo model = this.blltype.GetModel(this.modeltype.ParentID.Value);
					if (model != null)
					{
						this.modeltype.GroupCode = model.GroupCode;
						this.modeltype.EduStageCode = model.EduStageCode;
						this.modeltype.IsPublish = model.IsPublish;
					}
				}
			}
			this.modeltype.ParentID = new int?(int.Parse(this.ddlParentType.SelectedValue));
			this.modeltype.TypeName = this.txtName.Text;
			this.modeltype.TypeDesc = this.txtDesc.Text;
			this.modeltype.ModelSize = this.txtSize.Text;
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				if (!this.ddlParentType.SelectedValue.Equals("0"))
				{
					this.modeltype.Units = this.txtUnits.Text;
					decimal value = 0m;
					if (decimal.TryParse(this.txtPrice.Text, out value))
					{
						this.modeltype.Price = new decimal?(value);
					}
					else
					{
						this.modeltype.Price = null;
					}
				}
				else
				{
					this.modeltype.GroupCode = this.ddlGroup.SelectedValue;
				}
				this.blltype.Update(this.modeltype);
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存成功!'); ColseWindow();</script>");
			}
			else
			{
				this.blltype.Add(this.modeltype);
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存成功!'); ColseWindow();</script>");
			}
		}

		// Token: 0x040006D5 RID: 1749
		private WXZB.BLL.ZB_TypeInfo blltype = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x040006D6 RID: 1750
		private WXZB.Model.ZB_TypeInfo modeltype = new WXZB.Model.ZB_TypeInfo();

		// Token: 0x040006D7 RID: 1751
		protected HtmlForm form1;

		// Token: 0x040006D8 RID: 1752
		protected DropDownList ddlParentType;

		// Token: 0x040006D9 RID: 1753
		protected TextBox txtName;

		// Token: 0x040006DA RID: 1754
		protected HtmlTableRow trGroup;

		// Token: 0x040006DB RID: 1755
		protected DropDownList ddlGroup;

		// Token: 0x040006DC RID: 1756
		protected HtmlTableRow trUnits;

		// Token: 0x040006DD RID: 1757
		protected TextBox txtUnits;

		// Token: 0x040006DE RID: 1758
		protected TextBox txtPrice;

		// Token: 0x040006DF RID: 1759
		protected HtmlTableRow trPrice;

		// Token: 0x040006E0 RID: 1760
		protected TextBox txtSize;

		// Token: 0x040006E1 RID: 1761
		protected TextBox txtDesc;

		// Token: 0x040006E2 RID: 1762
		protected Button btnSubmit;

		// Token: 0x040006E3 RID: 1763
		protected Button btncancel;
	}
}
