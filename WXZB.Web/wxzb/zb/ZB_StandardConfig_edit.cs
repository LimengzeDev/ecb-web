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
	// Token: 0x0200007A RID: 122
	public class ZB_StandardConfig_edit : AdminCommonJC
	{
		// Token: 0x060002ED RID: 749 RVA: 0x00036FD8 File Offset: 0x000351D8
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.DefaultDataBound();
			}
		}

		// Token: 0x060002EE RID: 750 RVA: 0x00037004 File Offset: 0x00035204
		private void DefaultDataBound()
		{
			string text = "IsPublish=1 and ParentID=0 and ColumnID=" + base.modelAreaUser.ColumnID;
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

		// Token: 0x060002EF RID: 751 RVA: 0x000373FC File Offset: 0x000355FC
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

		// Token: 0x060002F0 RID: 752 RVA: 0x00037530 File Offset: 0x00035730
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

		// Token: 0x060002F1 RID: 753 RVA: 0x000375AC File Offset: 0x000357AC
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
					this.modeltype.IsPublish = true;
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

		// Token: 0x040006BA RID: 1722
		private WXZB.BLL.ZB_TypeInfo blltype = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x040006BB RID: 1723
		private WXZB.Model.ZB_TypeInfo modeltype = new WXZB.Model.ZB_TypeInfo();

		// Token: 0x040006BC RID: 1724
		protected HtmlForm form1;

		// Token: 0x040006BD RID: 1725
		protected DropDownList ddlParentType;

		// Token: 0x040006BE RID: 1726
		protected TextBox txtName;

		// Token: 0x040006BF RID: 1727
		protected HtmlTableRow trGroup;

		// Token: 0x040006C0 RID: 1728
		protected DropDownList ddlGroup;

		// Token: 0x040006C1 RID: 1729
		protected HtmlTableRow trUnits;

		// Token: 0x040006C2 RID: 1730
		protected TextBox txtUnits;

		// Token: 0x040006C3 RID: 1731
		protected TextBox txtPrice;

		// Token: 0x040006C4 RID: 1732
		protected HtmlTableRow trPrice;

		// Token: 0x040006C5 RID: 1733
		protected TextBox txtSize;

		// Token: 0x040006C6 RID: 1734
		protected TextBox txtDesc;

		// Token: 0x040006C7 RID: 1735
		protected Button btnSubmit;
	}
}
