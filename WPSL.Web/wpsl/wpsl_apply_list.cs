using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WPSL.BLL;
using WPSL.Common;
using WPSL.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace WPSL.Web.wpsl
{
	// Token: 0x02000017 RID: 23
	public class wpsl_apply_list : AdminCommonJC
	{
		// Token: 0x060000AD RID: 173 RVA: 0x00010B58 File Offset: 0x0000ED58
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00010B7C File Offset: 0x0000ED7C
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "wpsl_apply a LEFT JOIN dbo.aspnet_Membership b ON a.Applier=b.UserId  LEFT JOIN dbo.wpsl_flow_detail c ON a.FlowId=c.FlowId AND a.FlowCode=c.FlowCode";
			string showField = "a.*,b.CName CreatorName,c.FlowName";
			string orderField = " ApplyTime desc";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00010BF0 File Offset: 0x0000EDF0
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("a.Applier='" + base.UserId + "'");
			if (this.txtName.Text.Trim() != "")
			{
				if (this.ddlSelect.SelectedValue == "1")
				{
					stringBuilder.AppendFormat(" and charindex('{0}',b.CName)>0 ", DataSecurity.FilteSQLStrAll(this.txtName.Text.Trim()));
				}
				if (this.ddlSelect.SelectedValue == "2")
				{
					stringBuilder.AppendFormat(" and charindex('{0}',a.ApplyNo)>0 ", DataSecurity.FilteSQLStrAll(this.txtName.Text.Trim()));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00010CC7 File Offset: 0x0000EEC7
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00010CD4 File Offset: 0x0000EED4
		protected void btnDel_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			WPSL.BLL.wpsl_flow_detail wpsl_flow_detail = new WPSL.BLL.wpsl_flow_detail();
			WPSL.Model.wpsl_flow_detail flow = wpsl_flow_detail.GetFlow(base.modelAreaUser.ColumnID, 1.ToString());
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					string applyNo = this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString();
					WPSL.Model.wpsl_apply model = this.bllApply.GetModel(applyNo);
					if (model != null)
					{
						if (model.StatusCode == 1.ToString())
						{
							if (!this.bll_check_records.ExitsRecord(model.ColumnId.Value, model.ApplyNo) || model.FlowCode == flow.FlowCode)
							{
								this.bllApply.Delete(model.ApplyNo);
								stringBuilder.AppendFormat("<li>单号：{0}，删除成功！</li>", model.ApplyNo);
								num2++;
							}
							else
							{
								stringBuilder.AppendFormat("<li>单号：{0}，未能删除，申领单处于审核过程中！</li>", model.ApplyNo);
								num3++;
							}
						}
						else if (model.StatusCode == 2.ToString() || model.StatusCode == 9.ToString() || model.StatusCode == 6.ToString())
						{
							this.bllApply.Delete(model.ApplyNo);
							stringBuilder.AppendFormat("<li>单号：{0}，删除成功！</li>", model.ApplyNo);
							num2++;
						}
						else if (model.StatusCode == 4.ToString())
						{
							stringBuilder.AppendFormat("<li>单号：{0}，未能删除，申领单处于待领取！</li>", model.ApplyNo);
							num3++;
						}
						else if (model.StatusCode == 3.ToString())
						{
							stringBuilder.AppendFormat("<li>单号：{0}，未能删除，物品处于待发放中！</li>", model.ApplyNo);
							num3++;
						}
						else if (model.StatusCode == 5.ToString())
						{
							stringBuilder.AppendFormat("<li>单号：{0}，未能删除，申领单处于已领取！</li>", model.ApplyNo);
							num3++;
						}
					}
				}
			}
			if (num == 0)
			{
				MessageBox.ResponseScript(this, this.UpdatePanel1, "showMessage('false','请选择要删除的申领单！',0)");
			}
			else if (num2 > 0 && num3 == 0)
			{
				MessageBox.ResponseScript(this, this.UpdatePanel1, "showMessage('true','删除成功！',1)");
			}
			else if (num3 > 0)
			{
				MessageBox.ResponseScript(this, this.UpdatePanel1, "showMessage('true','" + stringBuilder.ToString() + "',0)");
			}
			this.Bind();
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00011070 File Offset: 0x0000F270
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0001107C File Offset: 0x0000F27C
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				this.modelApply = this.bllApply.GetModel(dataRowView["ApplyNo"].ToString());
				if (this.modelApply != null)
				{
					string a = dataRowView["StatusCode"].ToString();
					Label label = (Label)e.Row.FindControl("lblStatusCode");
					Label label2 = (Label)e.Row.FindControl("lblFlowCode");
					HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnGet");
					HyperLink hyperLink2 = (HyperLink)e.Row.FindControl("btnEdit");
					Label label3 = (Label)e.Row.FindControl("lblFlowChecker");
					label.Text = CommonEnum.GetStatusCode(this.modelApply.StatusCode);
					if (a != 1.ToString())
					{
						label2.Text = "";
						label3.Text = "";
					}
					if (a == 4.ToString())
					{
						hyperLink.Visible = true;
					}
					else
					{
						hyperLink.Visible = false;
					}
					if (a == 6.ToString() || a == 2.ToString())
					{
						hyperLink2.Visible = true;
					}
					else if (a == 1.ToString())
					{
						if (!this.bll_check_records.ExitsRecord(base.modelAreaUser.ColumnID, dataRowView["ApplyNo"].ToString()))
						{
							hyperLink2.Visible = true;
						}
						else
						{
							hyperLink2.Visible = false;
						}
					}
					else
					{
						hyperLink2.Visible = false;
					}
					if (a == 4.ToString() || a == 9.ToString() || a == 5.ToString() || a == 2.ToString() || a == 3.ToString())
					{
						DataSet list = this.bll_check_records.GetList(1, string.Concat(new object[]
						{
							"ColumnId=",
							dataRowView["ColumnId"],
							" AND MapNo ='",
							dataRowView["ApplyNo"],
							"' AND FlowId='",
							dataRowView["FlowId"],
							"' AND FlowCode='",
							dataRowView["FlowCode"],
							"'"
						}), "CheckTime desc");
						if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
						{
							string cname = this.bll_users.GetCName(new Guid(list.Tables[0].Rows[0]["Checker"].ToString()));
							label3.Attributes["title"] = cname;
							label3.Text = cname;
						}
					}
					Label label4 = (Label)e.Row.FindControl("lblApplyTime");
					label4.Text = this.modelApply.ApplyTime.Value.ToString("yyyy-MM-dd hh:mm");
				}
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0001145D File Offset: 0x0000F65D
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00011460 File Offset: 0x0000F660
		protected void btnCancel_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			WPSL.BLL.wpsl_flow_detail wpsl_flow_detail = new WPSL.BLL.wpsl_flow_detail();
			WPSL.BLL.wpsl_apply_records wpsl_apply_records = new WPSL.BLL.wpsl_apply_records();
			WPSL.Model.wpsl_flow_detail flow = wpsl_flow_detail.GetFlow(base.modelAreaUser.ColumnID, 1.ToString());
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null)
				{
					if (checkBox.Checked)
					{
						num++;
						string applyNo = this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString();
						WPSL.Model.wpsl_apply model = this.bllApply.GetModel(applyNo);
						if (model != null)
						{
							WPSL.Model.wpsl_apply_records wpsl_apply_records2 = new WPSL.Model.wpsl_apply_records();
							wpsl_apply_records2.ColumnId = model.ColumnId.Value;
							wpsl_apply_records2.ColumnPath = model.ColumnPath;
							wpsl_apply_records2.ApplyNo = model.ApplyNo;
							wpsl_apply_records2.Modifier = new Guid(base.UserId);
							wpsl_apply_records2.ModifTime = new DateTime?(DateTime.Now);
							wpsl_apply_records2.FlowCode = "";
							wpsl_apply_records2.FlowId = Guid.Empty;
							wpsl_apply_records2.StatusCode = 10.ToString();
							if (model.StatusCode == 1.ToString() || model.StatusCode == 2.ToString() || model.StatusCode == 3.ToString())
							{
								model.StatusCode = 6.ToString();
								this.bllApply.UpdateApply(model);
								this.bll_apply_record.Add(wpsl_apply_records2);
								num2++;
							}
							else if (model.StatusCode == 9.ToString())
							{
								stringBuilder.AppendFormat("<li>单号：{0}，未能撤回，申领单已废弃！</li>", model.ApplyNo);
								num3++;
							}
							else if (model.StatusCode == 4.ToString())
							{
								stringBuilder.AppendFormat("<li>单号：{0}，未能撤回，申领单处于待领取中！</li>", model.ApplyNo);
								num3++;
							}
							else if (model.StatusCode == 5.ToString())
							{
								stringBuilder.AppendFormat("<li>单号：{0}，未能撤回，申领物品已领取！</li>", model.ApplyNo);
								num3++;
							}
							else if (model.StatusCode == 6.ToString())
							{
								stringBuilder.AppendFormat("<li>单号：{0}，申领单已是撤回状态！</li>", model.ApplyNo);
								num3++;
							}
						}
					}
				}
			}
			if (num == 0)
			{
				MessageBox.ResponseScript(this, this.UpdatePanel1, "showMessage('请选择要撤回的申领单！',0)");
			}
			else if (num2 > 0 && num3 == 0)
			{
				MessageBox.ResponseScript(this, this.UpdatePanel1, "showMessage('true','撤回成功！',1)");
			}
			else if (num3 > 0)
			{
				MessageBox.ResponseScript(this, this.UpdatePanel1, "showMessage('true','" + stringBuilder.ToString() + "',0)");
			}
			this.Bind();
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00011828 File Offset: 0x0000FA28
		protected void btnPrint_Click(object sender, EventArgs e)
		{
			List<WPSL.Model.wpsl_apply> list = new List<WPSL.Model.wpsl_apply>();
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null)
				{
					if (checkBox.Checked)
					{
						string applyNo = this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString();
						WPSL.Model.wpsl_apply wpsl_apply = this.bllApply.GetModel(applyNo);
						if (wpsl_apply != null)
						{
							list.Add(wpsl_apply);
						}
					}
				}
			}
			if (list.Count == 0)
			{
				MessageBox.ResponseScript(this, this.UpdatePanel1, "showMessage('false','请选择要打印的申领单！',0);");
			}
			else
			{
				string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
				text += "/wpsl/apply/";
				string text2 = text + "/single/";
				string path = base.Server.MapPath(text);
				string text3 = base.Server.MapPath(text2);
				if (!Directory.Exists(text3))
				{
					Directory.CreateDirectory(text3);
				}
				else
				{
					Directory.GetFiles(path).ToList<string>().ForEach(new Action<string>(File.Delete));
					Directory.GetFiles(text3).ToList<string>().ForEach(new Action<string>(File.Delete));
				}
				bool flag = list.Count == 1;
				foreach (WPSL.Model.wpsl_apply wpsl_apply in list)
				{
					this.ExprotApply(text2, wpsl_apply, flag);
				}
				if (!flag)
				{
					string text4 = text + "/申领单.zip";
					ZipHelper.PackFiles(base.Server.MapPath(text4), text3);
					MessageBox.ResponseScript(this, this.UpdatePanel1, string.Concat(new string[]
					{
						"window.location.href='/admin/download.aspx?path=",
						DESEncrypt.Encrypt(text4),
						"&name=",
						DESEncrypt.Encrypt("申领单.zip"),
						"'"
					}));
				}
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00011AC4 File Offset: 0x0000FCC4
		private void ExprotApply(string filePath, WPSL.Model.wpsl_apply model, bool download = false)
		{
			string xmlPath = base.Server.MapPath("/wpsl/template/Apply.xml");
			WPSL.Common.WordMLHelper wordMLHelper = new WPSL.Common.WordMLHelper();
			wordMLHelper.CreateXmlDom(xmlPath);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string cname = this.bll_users.GetCName(model.Applier);
			dictionary.Add("ApplyName", cname + "的申领单");
			dictionary.Add("CName", cname);
			dictionary.Add("ApplyNo", model.ApplyNo);
			dictionary.Add("Reason", model.Reason);
			wordMLHelper.ReplaceNodeText(dictionary);
			DataTable dataTable = this.bll_apply_goods.GetPurchaseDetail(model.ApplyNo).Tables[0];
			if (dataTable.Rows.Count == 0)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow.ItemArray = new string[]
				{
					"",
					"",
					"",
					"",
					""
				};
				dataTable.Rows.Add(dataRow);
			}
			List<string> list = new List<string>();
			foreach (object obj in dataTable.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj;
				list.Add(dataColumn.ColumnName);
			}
			wordMLHelper.CreateRow(7, dataTable, list);
			DataTable dataTable2 = this.bllApply.GetList("c.FlowCode FlowCode,a.FlowId, StatusCode,  '1' as FlowName, case StatusCode when 1 then  '提交' when 2 then '待审核' when 3 then '审核通过' when 4 then '驳回' when 5 then '废弃' when 6 then '待发放' when 7 then '已发放' when 8 then '待领取' when 9 then '领取' when 10 then '撤回' end as status ,b.CName Caozuo,CONVERT(Nvarchar(50), ModifTime,120) ModifTime ,isnull(d.Reason,'') FlowRea", "wpsl_apply_records a  left join aspnet_Membership b on a.Modifier=b.UserId  left join wpsl_flow_detail c on a.FlowId=c.FlowId and a.FlowCode=c.FlowCode    left join wpsl_check_records d on a.CheckId=d.Id", "a.ApplyNo='" + model.ApplyNo + "' order by ModifTime").Tables[0];
			DataTable dataTable3 = dataTable2.Copy();
			dataTable3.Clear();
			for (int i = 0; i < dataTable2.Rows.Count; i++)
			{
				if (dataTable2.Rows[i]["StatusCode"].ToString() == "1")
				{
					if (i == 1)
					{
						dataTable2.Rows[i]["FlowName"] = "开始";
					}
					else
					{
						dataTable2.Rows[i]["FlowName"] = "提交人";
					}
				}
				else if (dataTable2.Rows[i]["StatusCode"].ToString() == Convert.ToString(9))
				{
					dataTable2.Rows[i]["FlowName"] = "结束";
				}
				else if (dataTable2.Rows[i]["StatusCode"].ToString() == Convert.ToString(3))
				{
					this.model_flow_detail = this.bll_flow_detail.GetModelByflowIdCode(new Guid(dataTable2.Rows[i]["FlowId"].ToString()), dataTable2.Rows[i]["FlowCode"].ToString());
					if (this.model_flow_detail != null)
					{
						if (dataTable2.Rows[i]["FlowCode"].ToString() == "201")
						{
							dataTable2.Rows[i]["FlowName"] = this.model_flow_detail.FlowName;
						}
						else if (dataTable2.Rows[i]["FlowCode"].ToString() == "202")
						{
							dataTable2.Rows[i]["FlowName"] = this.model_flow_detail.FlowName;
						}
					}
				}
				else
				{
					dataTable2.Rows[i]["FlowName"] = "仓库";
				}
				dataTable3.Rows.Add(dataTable2.Rows[i].ItemArray);
			}
			dataTable3.Columns.Remove("StatusCode");
			if (dataTable3.Rows.Count == 0)
			{
				DataRow dataRow = dataTable3.NewRow();
				dataRow.ItemArray = new string[]
				{
					"",
					"",
					"",
					"",
					""
				};
				dataTable3.Rows.Add(dataRow);
			}
			List<string> list2 = new List<string>();
			foreach (object obj2 in dataTable3.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj2;
				list2.Add(dataColumn.ColumnName);
			}
			wordMLHelper.CreateRow(10, dataTable3, list2);
			string text = cname + "的申领单" + model.ApplyNo + ".doc";
			filePath = filePath + "/" + text;
			wordMLHelper.Save(base.Server.MapPath(filePath));
			if (!model.IsPrint)
			{
				model.IsPrint = true;
				this.bllApply.UpdateApply(model);
			}
			if (download)
			{
				MessageBox.ResponseScript(this, this.UpdatePanel1, string.Concat(new string[]
				{
					"window.location.href='/admin/download.aspx?path=",
					DESEncrypt.Encrypt(filePath),
					"&name=",
					DESEncrypt.Encrypt(text),
					"'"
				}));
			}
		}

		// Token: 0x040000A8 RID: 168
		private WPSL.Model.wpsl_apply modelApply = new WPSL.Model.wpsl_apply();

		// Token: 0x040000A9 RID: 169
		private WPSL.BLL.wpsl_apply bllApply = new WPSL.BLL.wpsl_apply();

		// Token: 0x040000AA RID: 170
		private WPSL.Model.wpsl_apply_goods model_apply_goods = new WPSL.Model.wpsl_apply_goods();

		// Token: 0x040000AB RID: 171
		private WPSL.BLL.wpsl_apply_goods bll_apply_goods = new WPSL.BLL.wpsl_apply_goods();

		// Token: 0x040000AC RID: 172
		private WPSL.Model.wpsl_flows modelFlows = new WPSL.Model.wpsl_flows();

		// Token: 0x040000AD RID: 173
		private WPSL.BLL.wpsl_flows bllFlows = new WPSL.BLL.wpsl_flows();

		// Token: 0x040000AE RID: 174
		private aspnet_Users bll_users = new aspnet_Users();

		// Token: 0x040000AF RID: 175
		private WPSL.Model.wpsl_apply_records model_apply_record = new WPSL.Model.wpsl_apply_records();

		// Token: 0x040000B0 RID: 176
		private WPSL.BLL.wpsl_apply_records bll_apply_record = new WPSL.BLL.wpsl_apply_records();

		// Token: 0x040000B1 RID: 177
		private WPSL.Model.wpsl_flow_detail model_flow_detail = new WPSL.Model.wpsl_flow_detail();

		// Token: 0x040000B2 RID: 178
		private WPSL.BLL.wpsl_flow_detail bll_flow_detail = new WPSL.BLL.wpsl_flow_detail();

		// Token: 0x040000B3 RID: 179
		private WPSL.BLL.wpsl_check_records bll_check_records = new WPSL.BLL.wpsl_check_records();

		// Token: 0x040000B4 RID: 180
		private WPSL.BLL.wpsl_goods_stock bll_goods_stock = new WPSL.BLL.wpsl_goods_stock();

		// Token: 0x040000B5 RID: 181
		private WPSL.BLL.wpsl_flow_checker bll_flow_checker = new WPSL.BLL.wpsl_flow_checker();

		// Token: 0x040000B6 RID: 182
		protected HtmlForm form1;

		// Token: 0x040000B7 RID: 183
		protected Panel pnlPage;

		// Token: 0x040000B8 RID: 184
		protected Panel Panel1;

		// Token: 0x040000B9 RID: 185
		protected DropDownList ddlSelect;

		// Token: 0x040000BA RID: 186
		protected TextBox txtName;

		// Token: 0x040000BB RID: 187
		protected Button btnSearch;

		// Token: 0x040000BC RID: 188
		protected HtmlInputButton btnAdd;

		// Token: 0x040000BD RID: 189
		protected Button btnPrint;

		// Token: 0x040000BE RID: 190
		protected Button btnCancel;

		// Token: 0x040000BF RID: 191
		protected Button btnDel;

		// Token: 0x040000C0 RID: 192
		protected ScriptManager ScriptManager1;

		// Token: 0x040000C1 RID: 193
		protected UpdatePanel UpdatePanel1;

		// Token: 0x040000C2 RID: 194
		protected GridView gvInfo;

		// Token: 0x040000C3 RID: 195
		protected AspNetPager AspNetPager1;
	}
}
