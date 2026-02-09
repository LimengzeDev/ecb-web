using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WPSL.BLL;
using WPSL.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace WPSL.Web.wpsl
{
	// Token: 0x0200001E RID: 30
	public class wpsl_goods_brand_list : AdminCommonJC
	{
		// Token: 0x060000E1 RID: 225 RVA: 0x000156E4 File Offset: 0x000138E4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindShowCount();
				this.BindLevel();
				this.Bind();
			}
			this.lblMessage.Text = "";
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00015724 File Offset: 0x00013924
		public void Bind()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlShowCount.SelectedValue);
			string text = "wpsl_goods_brand ";
			string showField = " *";
			string orderField = "SortId";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, this.strWhere(), null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, this.strWhere(), orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x000157B8 File Offset: 0x000139B8
		private string strWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			stringBuilder.Append(" and ColumnId='" + base.modelAreaUser.ColumnID + "'");
			if (!string.IsNullOrEmpty(this.ddlLevel.SelectedValue))
			{
				stringBuilder.Append(" and BrandPath+'|' like '" + DataSecurity.FilteSQLStrAll(this.ddlLevel.SelectedValue) + "|%'");
			}
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				DataTable dataTable = this.bll_BrandInfo.GetList("(charindex('" + DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()) + "',BrandName)>0)").Tables[0];
				stringBuilder.Append(" and ((charindex('" + DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()) + "',BrandName)>0)");
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append(string.Concat(new object[]
					{
						" or (charindex(BrandPath,'",
						dataRow["BrandPath"],
						"')>0)  or BrandPath like '",
						dataRow["BrandPath"],
						"|%'"
					}));
				}
				stringBuilder.AppendFormat(" or Id in(select b.ParentID from wpsl_goods_brand b where (charindex('{0}',BrandName)>0)))", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00015994 File Offset: 0x00013B94
		private void BindShowCount()
		{
			this.ddlShowCount.Items.Add(new ListItem("10", "10"));
			this.ddlShowCount.Items.Add(new ListItem("25", "25"));
			this.ddlShowCount.Items.Add(new ListItem("50", "50"));
			this.ddlShowCount.Items.Add(new ListItem("100", "100"));
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00015A24 File Offset: 0x00013C24
		private void BindLevel()
		{
			DataTable dt = this.bll_BrandInfo.GetTypesByDepth(base.modelAreaUser.ColumnID, 1).Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlLevel, dt, "", "BrandName", "BrandPath", "所有类型", "");
			foreach (object obj in this.ddlLevel.Items)
			{
				ListItem listItem = (ListItem)obj;
				string text = StringHelper.ToHtml(listItem.Text);
				if (text.Length > 15)
				{
					listItem.Text = text.Substring(0, 12) + "...";
				}
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00015B14 File Offset: 0x00013D14
		public string BrandInfoName(string BrandName, int BrandDepth)
		{
			string text = null;
			if (BrandDepth == 1)
			{
				text = BrandName;
			}
			else if (BrandDepth >= 2)
			{
				string str = null;
				for (int i = 0; i < BrandDepth - 1; i++)
				{
					str += "&nbsp;&nbsp;&nbsp;";
				}
				text = str + BrandName;
			}
			if (text.Length > 50)
			{
				text.Substring(0, 50);
			}
			return text;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00015B94 File Offset: 0x00013D94
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			int index = Convert.ToInt32(e.CommandArgument);
			int num = int.Parse(this.gvInfo.DataKeys[index][0].ToString());
			if (e.CommandName == "Up")
			{
				this.bll_BrandInfo.MoveUp(num);
				this.Bind();
			}
			else if (e.CommandName == "Down")
			{
				this.bll_BrandInfo.MoveDown(num);
				this.Bind();
			}
			if (e.CommandName == "Del")
			{
				if (this.bll_BrandInfo.GetRecordCount(string.Format("ParentID={0}", num)) > 0)
				{
					MessageBox.ResponseScript(this, "showMessage('false','存在子节点，请先清空子节点！',0)");
				}
				else if (this.bll_goods.GetList(string.Concat(new object[]
				{
					"BrandId = '",
					num,
					"' AND  ColumnId = '",
					base.modelAreaUser.ColumnID.ToString(),
					"'"
				})).Tables[0].Rows.Count > 0)
				{
					MessageBox.ResponseScript(this, "showMessage('false','存在物品使用该品牌，请删除物品列表中的数据后再删除品牌！',0)");
				}
				else if (this.bll_BrandInfo.Delete(num))
				{
					MessageBox.ResponseScript(this, "showMessage('true','删除成功！',1)");
					this.Bind();
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','删除失败！',2)");
				}
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00015D35 File Offset: 0x00013F35
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00015D3F File Offset: 0x00013F3F
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00015D49 File Offset: 0x00013F49
		protected void ddlShowCount_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00015D54 File Offset: 0x00013F54
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lbnUp");
				LinkButton linkButton2 = (LinkButton)e.Row.FindControl("lbnDown");
				LinkButton linkButton3 = e.Row.FindControl("lbDel") as LinkButton;
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton2.CommandArgument = e.Row.RowIndex.ToString();
				linkButton3.CommandArgument = e.Row.RowIndex.ToString();
				linkButton3.Attributes.Add("onclick", "javascript:return confirm('该操作不可恢复!是否真的要删除该类型！');");
				this.model_BrandInfo = this.bll_BrandInfo.GetModel(int.Parse(dataRowView["Id"].ToString()));
				if (this.bll_BrandInfo.GetRecordCount(" ParentID=" + dataRowView["Id"]) > 0)
				{
					linkButton3.Visible = false;
				}
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00015E94 File Offset: 0x00014094
		protected void ddlLevel_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00015EA0 File Offset: 0x000140A0
		protected void btnTemplate_Click(object sender, EventArgs e)
		{
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("物品品牌模板.xls", Encoding.UTF8));
			string filename = base.Server.MapPath("/wpsl/template/物品品牌模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00015F14 File Offset: 0x00014114
		protected void btnImport_Click(object sender, EventArgs e)
		{
			if (this.fpFile.PostedFile.FileName.Length == 0 || this.fpFile.PostedFile.ContentLength == 0)
			{
				MessageBox.ResponseScript(this, "layer.alert(\"请选择Excel文件上传!\",{icon:5})");
			}
			else if (Path.GetExtension(this.fpFile.PostedFile.FileName) != ".xls" && Path.GetExtension(this.fpFile.PostedFile.FileName) != ".xlsx")
			{
				MessageBox.ResponseScript(this, "layer.alert(\"请选择Excel文件上传!\",{icon:5})");
			}
			else
			{
				UpLoad upLoad = new UpLoad();
				UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fpFile, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
				int num = 0;
				int num2 = 0;
				DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
				if (excelData.Rows.Count > 0)
				{
					int i = 1;
					object text;
					while (i < excelData.Rows.Count)
					{
						DataRow dataRow = excelData.Rows[i];
						try
						{
							if (dataRow["物品品牌"].ToString().Trim().Length == 0)
							{
								Label label = this.lblMessage;
								text = label.Text;
								label.Text = string.Concat(new object[]
								{
									text,
									"第",
									i + 2,
									"行 物品品牌 为空<br/>"
								});
								num2++;
								goto IL_492;
							}
							if (this.bll_BrandInfo.Exists(base.modelAreaUser.ColumnID, dataRow["物品品牌"].ToString()))
							{
								Label label2 = this.lblMessage;
								text = label2.Text;
								label2.Text = string.Concat(new object[]
								{
									text,
									"第",
									i + 2,
									"行 物品品牌: ",
									dataRow["物品品牌"].ToString(),
									" 已存在<br/>"
								});
								num2++;
								goto IL_492;
							}
							if (dataRow["父级品牌"].ToString() != "" && !this.bll_BrandInfo.Exists(base.modelAreaUser.ColumnID, dataRow["父级品牌"].ToString()))
							{
								Label label3 = this.lblMessage;
								text = label3.Text;
								label3.Text = string.Concat(new object[]
								{
									text,
									"第",
									i + 2,
									"行 父级品牌: ",
									dataRow["物品品牌"].ToString(),
									" 不存在<br/>"
								});
								num2++;
								goto IL_492;
							}
						}
						catch (Exception)
						{
							throw;
						}
						goto IL_2F3;
						IL_492:
						i++;
						continue;
						IL_2F3:
						if (dataRow["父级品牌"].ToString() == "")
						{
							this.model_BrandInfo = new WPSL.Model.wpsl_goods_brand();
							this.model_BrandInfo.BrandName = dataRow["物品品牌"].ToString();
							this.model_BrandInfo.ParentId = new int?(0);
							this.model_BrandInfo.ColumnId = new int?(base.modelAreaUser.ColumnID);
							this.model_BrandInfo.ColumnPath = base.modelAreaUser.ColumnPath;
							if (this.bll_BrandInfo.Add(this.model_BrandInfo))
							{
								num++;
							}
						}
						else
						{
							DataTable dataTable = this.bll_BrandInfo.GetList("BrandName='" + dataRow["父级品牌"] + "'").Tables[0];
							this.model_BrandInfo = new WPSL.Model.wpsl_goods_brand();
							this.model_BrandInfo.BrandName = dataRow["物品品牌"].ToString();
							this.model_BrandInfo.ParentId = new int?(int.Parse(dataTable.Rows[0]["id"].ToString()));
							this.model_BrandInfo.ColumnId = new int?(base.modelAreaUser.ColumnID);
							this.model_BrandInfo.ColumnPath = base.modelAreaUser.ColumnPath;
							if (this.bll_BrandInfo.Add(this.model_BrandInfo))
							{
								num++;
							}
						}
						goto IL_492;
					}
					this.Bind();
					Label label4 = this.lblMessage;
					text = label4.Text;
					label4.Text = string.Concat(new object[]
					{
						text,
						"全部数据：",
						excelData.Rows.Count - 1,
						"条  导入成功：",
						num,
						"条 导入失败：",
						num2
					});
				}
				else
				{
					MessageBox.ResponseScript(this, "layer.alert(\"无数据导入\",{icon:5})");
				}
			}
		}

		// Token: 0x04000126 RID: 294
		private WPSL.Model.wpsl_goods_brand model_BrandInfo = new WPSL.Model.wpsl_goods_brand();

		// Token: 0x04000127 RID: 295
		private WPSL.BLL.wpsl_goods_brand bll_BrandInfo = new WPSL.BLL.wpsl_goods_brand();

		// Token: 0x04000128 RID: 296
		private WPSL.BLL.wpsl_goods bll_goods = new WPSL.BLL.wpsl_goods();

		// Token: 0x04000129 RID: 297
		protected HtmlForm form1;

		// Token: 0x0400012A RID: 298
		protected Panel PnlJSearch;

		// Token: 0x0400012B RID: 299
		protected DropDownList ddlShowCount;

		// Token: 0x0400012C RID: 300
		protected DropDownList ddlLevel;

		// Token: 0x0400012D RID: 301
		protected TextBox txtKeywords;

		// Token: 0x0400012E RID: 302
		protected Button btnSearch;

		// Token: 0x0400012F RID: 303
		protected Button btnTemplate;

		// Token: 0x04000130 RID: 304
		protected Panel File;

		// Token: 0x04000131 RID: 305
		protected FileUpload fpFile;

		// Token: 0x04000132 RID: 306
		protected Button btnImport;

		// Token: 0x04000133 RID: 307
		protected GridView gvInfo;

		// Token: 0x04000134 RID: 308
		protected AspNetPager AspNetPager1;

		// Token: 0x04000135 RID: 309
		protected Label lblMessage;
	}
}
