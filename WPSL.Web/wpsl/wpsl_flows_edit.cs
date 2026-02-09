using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WPSL.BLL;
using WPSL.Common;
using WPSL.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WPSL.Web.wpsl
{
	// Token: 0x0200001B RID: 27
	public class wpsl_flows_edit : AdminCommonJC
	{
		// Token: 0x060000CF RID: 207 RVA: 0x00013C14 File Offset: 0x00011E14
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid.TryParse(base.Request.QueryString["flowId"], out this.FlowId);
			this.FlowlistId = base.Request.QueryString["flowcode"];
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00013C74 File Offset: 0x00011E74
		private void Bind()
		{
			CommonEnum.DropDownList(this.ddlType, typeof(CommonEnum.TypeCode));
			WPSL.Model.wpsl_flows model = this.bllFlow.GetModel(this.FlowId);
			if (model != null)
			{
				this.txtName.Text = model.Name;
				this.ddlType.SelectedValue = model.TypeCode.ToString();
			}
			if (this.FlowlistId == "0")
			{
				this.txtName.Enabled = true;
				if (model == null)
				{
					this.ddlType.Enabled = true;
				}
			}
			else if (this.FlowlistId != "")
			{
				this.trFlow.Visible = (this.trApproved.Visible = true);
				Guid empty = Guid.Empty;
				Guid.TryParse(this.FlowlistId, out empty);
				WPSL.Model.wpsl_flow_detail model2 = this.bllFlow_detail.GetModel(empty);
				if (model2 != null)
				{
					this.txtPrice.Text = ((model2.PriceLine != null) ? model2.PriceLine.Value.ToString("G0") : "");
					this.txtFlowName.Text = model2.FlowName;
					StringBuilder stringBuilder = new StringBuilder();
					DataTable dataTable = this.bllFlow_checker.GetList(string.Concat(new object[]
					{
						"FlowId='",
						model2.FlowId,
						"'AND FlowCode='",
						model2.FlowCode,
						"'"
					})).Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						YunEdu.Model.UserInfos modelByUserId = this.bllUserInfos.GetModelByUserId(new Guid(dataRow["CheckUserId"].ToString()));
						if (modelByUserId != null)
						{
							stringBuilder.Append(string.Concat(new string[]
							{
								"{\"name\":\"",
								modelByUserId.TName,
								"\",\"userno\":\"",
								modelByUserId.UserNo,
								"\"},"
							}));
						}
					}
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Remove(stringBuilder.Length - 1, 1);
					}
					MessageBox.ResponseScript(this, "check_user=[" + stringBuilder.ToString() + "];");
				}
				if (model.TypeCode == 2 || model.TypeCode == 3)
				{
					this.trPrice.Visible = true;
					int num = (model2 == null) ? (this.bllFlow_detail.GetMaxFlowCode(model.Id) + 1) : int.Parse(model2.FlowCode);
					if (num > 201)
					{
						DataTable dataTable2 = this.bllFlow_detail.GetList(string.Concat(new object[]
						{
							"FlowId='",
							model.Id,
							"'AND FlowCode='",
							num - 1,
							"'"
						})).Tables[0];
						if (dataTable2.Rows.Count > 0 && dataTable2.Rows[0]["PriceLine"] != null)
						{
							this.up_Priceline = new decimal?(decimal.Parse(dataTable2.Rows[0]["PriceLine"].ToString()));
						}
					}
				}
			}
			else
			{
				this.btnSubmit.Visible = false;
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000140D8 File Offset: 0x000122D8
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			WPSL.Model.wpsl_flows wpsl_flows = this.bllFlow.GetModel(this.FlowId);
			if (this.FlowlistId == "0")
			{
				if (wpsl_flows != null)
				{
					if (this.bllFlow.GetRecordCount(string.Concat(new object[]
					{
						"Id!='",
						wpsl_flows.Id,
						"'AND Name='",
						this.txtName.Text.Trim(),
						"'AND TypeCode=",
						this.ddlType.SelectedValue,
						" AND ColumnId=",
						base.modelAreaUser.ColumnID
					})) > 0)
					{
						MessageBox.ResponseScript(this, "layer.alert('保存失败：流程名称不能重复！');");
						return;
					}
					wpsl_flows.Name = this.txtName.Text.Trim();
					wpsl_flows.LastEditor = new Guid(base.UserId);
					this.bllFlow.Update(wpsl_flows);
				}
				else
				{
					if (this.bllFlow.GetRecordCount(string.Concat(new object[]
					{
						"Name='",
						this.txtName.Text.Trim(),
						"'AND TypeCode=",
						this.ddlType.SelectedValue,
						" AND ColumnId=",
						base.modelAreaUser.ColumnID
					})) > 0)
					{
						MessageBox.ResponseScript(this, "layer.alert('保存失败：流程名称不能重复！');");
						return;
					}
					wpsl_flows = new WPSL.Model.wpsl_flows();
					wpsl_flows.ColumnId = base.modelAreaUser.ColumnID;
					wpsl_flows.ColumnPath = base.modelAreaUser.ColumnPath;
					wpsl_flows.Name = StringHelper.ToText(this.txtName.Text.Trim());
					wpsl_flows.TypeCode = new int?(int.Parse(this.ddlType.SelectedValue));
					wpsl_flows.CreateTime = new DateTime?(DateTime.Now);
					wpsl_flows.LastEditor = new Guid(base.UserId);
					wpsl_flows.Id = Guid.NewGuid();
					this.bllFlow.Add(wpsl_flows);
				}
			}
			else
			{
				string text = StringHelper.ToText(this.txtFlowName.Text.Trim());
				if (string.IsNullOrEmpty(text))
				{
					MessageBox.ResponseScript(this, "layer.alert('保存失败：审批名称不能为空！');");
					return;
				}
				if (this.hidUserno.Value == "")
				{
					MessageBox.ResponseScript(this, "layer.alert('保存失败：请选择审核人');");
					return;
				}
				if (this.FlowlistId == "2")
				{
					this.FlowlistId = (this.bllFlow_detail.GetMaxFlowCode(wpsl_flows.Id) + 1).ToString();
					WPSL.Model.wpsl_flow_detail wpsl_flow_detail = new WPSL.Model.wpsl_flow_detail();
					wpsl_flow_detail.ColumnId = wpsl_flows.ColumnId;
					wpsl_flow_detail.ColumnPath = wpsl_flows.ColumnPath;
					wpsl_flow_detail.FlowId = wpsl_flows.Id;
					wpsl_flow_detail.FlowName = text;
					wpsl_flow_detail.FlowCode = this.FlowlistId;
					wpsl_flow_detail.LastEditor = new Guid(base.UserId);
					wpsl_flow_detail.LastEditTime = new DateTime?(DateTime.Now);
					if (wpsl_flows.TypeCode.Value == 3 || wpsl_flows.TypeCode.Value == 2)
					{
						decimal value = 0m;
						if (decimal.TryParse(this.txtPrice.Text, out value))
						{
							wpsl_flow_detail.PriceLine = new decimal?(value);
						}
						else
						{
							wpsl_flow_detail.PriceLine = null;
						}
					}
					wpsl_flow_detail.Id = Guid.NewGuid();
					this.bllFlow_detail.Add(wpsl_flow_detail);
					this.FlowlistId = wpsl_flow_detail.Id.ToString();
				}
				if (!string.IsNullOrEmpty(this.FlowlistId))
				{
					WPSL.Model.wpsl_flow_detail wpsl_flow_detail = this.bllFlow_detail.GetModel(new Guid(this.FlowlistId));
					if (wpsl_flow_detail != null)
					{
						if (wpsl_flow_detail.FlowName != text || wpsl_flow_detail.PriceLine.ToString() != this.txtPrice.Text.Trim())
						{
							wpsl_flow_detail.FlowName = text;
							if (wpsl_flows.TypeCode.Value == 3 || wpsl_flows.TypeCode.Value == 2)
							{
								decimal value = 0m;
								if (decimal.TryParse(this.txtPrice.Text, out value))
								{
									wpsl_flow_detail.PriceLine = new decimal?(value);
								}
								else
								{
									wpsl_flow_detail.PriceLine = null;
								}
							}
							this.bllFlow_detail.Update(wpsl_flow_detail);
						}
						this.bllFlow_checker.Delete(wpsl_flow_detail.FlowId, wpsl_flow_detail.FlowCode);
						WPSL.Model.wpsl_flow_checker wpsl_flow_checker = new WPSL.Model.wpsl_flow_checker();
						wpsl_flow_checker.ColumnId = wpsl_flows.ColumnId;
						wpsl_flow_checker.ColumnPath = wpsl_flows.ColumnPath;
						wpsl_flow_checker.FlowId = wpsl_flows.Id;
						wpsl_flow_checker.FlowCode = wpsl_flow_detail.FlowCode;
						wpsl_flow_checker.LastEditor = new Guid(base.UserId);
						wpsl_flow_checker.LastEditTime = new DateTime?(DateTime.Now);
						foreach (string userNo in this.hidUserno.Value.Split(new char[]
						{
							'|'
						}))
						{
							YunEdu.Model.UserInfos modelByUserNo = this.bllUserInfos.GetModelByUserNo(userNo);
							if (modelByUserNo != null)
							{
								wpsl_flow_checker.CheckUserId = modelByUserNo.UserID;
								this.bllFlow_checker.Add(wpsl_flow_checker);
							}
						}
					}
				}
			}
			MessageBox.ResponseScript(this, "layer.alert('保存成功!',{time:1200,end:function(index){Close(1);}});");
		}

		// Token: 0x040000F8 RID: 248
		private string FlowlistId = "";

		// Token: 0x040000F9 RID: 249
		private Guid FlowId = Guid.Empty;

		// Token: 0x040000FA RID: 250
		private WPSL.BLL.wpsl_flows bllFlow = new WPSL.BLL.wpsl_flows();

		// Token: 0x040000FB RID: 251
		private WPSL.BLL.wpsl_flow_checker bllFlow_checker = new WPSL.BLL.wpsl_flow_checker();

		// Token: 0x040000FC RID: 252
		private WPSL.BLL.wpsl_flow_detail bllFlow_detail = new WPSL.BLL.wpsl_flow_detail();

		// Token: 0x040000FD RID: 253
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x040000FE RID: 254
		private YunEdu.BLL.JC_Department bllDept = new YunEdu.BLL.JC_Department();

		// Token: 0x040000FF RID: 255
		public decimal? up_Priceline = null;

		// Token: 0x04000100 RID: 256
		protected HtmlForm form1;

		// Token: 0x04000101 RID: 257
		protected DropDownList ddlType;

		// Token: 0x04000102 RID: 258
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x04000103 RID: 259
		protected TextBox txtName;

		// Token: 0x04000104 RID: 260
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000105 RID: 261
		protected HtmlTableRow trFlow;

		// Token: 0x04000106 RID: 262
		protected TextBox txtFlowName;

		// Token: 0x04000107 RID: 263
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000108 RID: 264
		protected HtmlTableRow trApproved;

		// Token: 0x04000109 RID: 265
		protected CustomValidator CustomValidator2;

		// Token: 0x0400010A RID: 266
		protected HiddenField hidUserno;

		// Token: 0x0400010B RID: 267
		protected HtmlTableRow trPrice;

		// Token: 0x0400010C RID: 268
		protected TextBox txtPrice;

		// Token: 0x0400010D RID: 269
		protected CustomValidator CustomValidator1;

		// Token: 0x0400010E RID: 270
		protected Button btnSubmit;
	}
}
