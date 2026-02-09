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
	// Token: 0x0200002A RID: 42
	public class wpsl_goods_type_list : AdminCommonJC
	{
		// Token: 0x06000131 RID: 305 RVA: 0x0001A92C File Offset: 0x00018B2C
		protected void Page_Load(object sender, EventArgs e)
		{
			this.lblMessage.Text = "";
			if (!base.IsPostBack)
			{
				this.BindDropDownData();
				this.BindData();
			}
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0001A968 File Offset: 0x00018B68
		private void BindDropDownData()
		{
			DataTable dt = this.bll_goods_type.GetTypesByDepth(base.modelAreaUser.ColumnID, 1).Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlTypeFirstLevel, dt, "", "TypeName", "TypePath", "所有类型", "");
			foreach (object obj in this.ddlTypeFirstLevel.Items)
			{
				ListItem listItem = (ListItem)obj;
				string text = StringHelper.ToHtml(listItem.Text);
				if (text.Length > 15)
				{
					listItem.Text = text.Substring(0, 12) + "...";
				}
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0001AA58 File Offset: 0x00018C58
		private void BindData()
		{
			string text = "wpsl_goods_type a";
			string showField = "a.*";
			string orderField = "a.SortId";
			string where = this.GetWhere();
			this.AspNetPager1.PageSize = int.Parse(this.ddlPageSize.SelectedValue);
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0001AAE8 File Offset: 0x00018CE8
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("a.ColumnId={0}", base.modelAreaUser.ColumnID);
			if (!string.IsNullOrEmpty(this.ddlTypeFirstLevel.SelectedValue))
			{
				stringBuilder.AppendFormat(" and a.TypePath+'|' like '" + DataSecurity.FilteSQLStrAll(this.ddlTypeFirstLevel.SelectedValue) + "|%'", new object[0]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0001AB64 File Offset: 0x00018D64
		public string ChangClass(string typeName, int cateDepth)
		{
			string str = "&nbsp;";
			string result;
			if (cateDepth >= 2)
			{
				for (int i = 0; i < cateDepth - 1; i++)
				{
					str += "&nbsp;&nbsp;&nbsp;";
				}
				result = str + typeName;
			}
			else
			{
				result = str + typeName;
			}
			return result;
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0001ABB6 File Offset: 0x00018DB6
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0001ABC0 File Offset: 0x00018DC0
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindDropDownData();
			this.BindData();
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0001ABD4 File Offset: 0x00018DD4
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			int index = Convert.ToInt32(e.CommandArgument);
			int id = int.Parse(this.gvInfo.DataKeys[index][0].ToString());
			if (e.CommandName == "MoveUp")
			{
				this.bll_goods_type.MoveUp(id);
				this.BindData();
			}
			else if (e.CommandName == "MoveDown")
			{
				this.bll_goods_type.Movedown(id);
				this.BindData();
			}
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0001AC6C File Offset: 0x00018E6C
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lbtnMoveUp");
				LinkButton linkButton2 = (LinkButton)e.Row.FindControl("lbtnMoveDown");
				HyperLink hyperLink = e.Row.FindControl("hlDelete") as HyperLink;
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton2.CommandArgument = e.Row.RowIndex.ToString();
				if (this.bll_goods_type.GetRecordCount(" ParentID=" + dataRowView["Id"]) > 0)
				{
					hyperLink.Visible = false;
				}
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0001AD55 File Offset: 0x00018F55
		protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0001AD5F File Offset: 0x00018F5F
		protected void ddlTypeFirstLevel_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0001AD6C File Offset: 0x00018F6C
		protected void btnTemplate_Click(object sender, EventArgs e)
		{
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("物品类型模板.xls", Encoding.UTF8));
			string filename = base.Server.MapPath("/wpsl/template/物品类型模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0001ADE0 File Offset: 0x00018FE0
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
							if (dataRow["物品类型名称"].ToString().Trim().Length == 0)
							{
								Label label = this.lblMessage;
								text = label.Text;
								label.Text = string.Concat(new object[]
								{
									text,
									"第",
									i + 2,
									"行 物品类型名称 为空<br/>"
								});
								num2++;
								goto IL_49D;
							}
							if (this.bll_goods_type.Exists(base.modelAreaUser.ColumnID, dataRow["物品类型名称"].ToString()))
							{
								Label label2 = this.lblMessage;
								text = label2.Text;
								label2.Text = string.Concat(new object[]
								{
									text,
									"第",
									i + 2,
									"行 物品类型名称: ",
									dataRow["物品类型名称"].ToString().Trim(),
									" 已存在<br/>"
								});
								num2++;
								goto IL_49D;
							}
							if (dataRow["父级类型名称"].ToString() != "" && !this.bll_goods_type.Exists(base.modelAreaUser.ColumnID, dataRow["父级类型名称"].ToString()))
							{
								Label label3 = this.lblMessage;
								text = label3.Text;
								label3.Text = string.Concat(new object[]
								{
									text,
									"第",
									i + 2,
									"行 父级类型名称:\u3000",
									dataRow["父级类型名称"].ToString(),
									" 不存在<br/>"
								});
								num2++;
								goto IL_49D;
							}
						}
						catch (Exception)
						{
							throw;
						}
						goto IL_2F8;
						IL_49D:
						i++;
						continue;
						IL_2F8:
						if (dataRow["父级类型名称"].ToString() == "")
						{
							this.model_goods_type = new WPSL.Model.wpsl_goods_type();
							this.model_goods_type.TypeName = dataRow["物品类型名称"].ToString();
							this.model_goods_type.ParentId = new int?(0);
							this.model_goods_type.ColumnId = new int?(base.modelAreaUser.ColumnID);
							this.model_goods_type.ColumnPath = base.modelAreaUser.ColumnPath;
							if (this.bll_goods_type.Add(this.model_goods_type) > 0)
							{
								num++;
							}
						}
						else
						{
							DataTable dataTable = this.bll_goods_type.GetList("TypeName='" + dataRow["父级类型名称"] + "'").Tables[0];
							this.model_goods_type = new WPSL.Model.wpsl_goods_type();
							this.model_goods_type.TypeName = dataRow["物品类型名称"].ToString();
							this.model_goods_type.ParentId = new int?(int.Parse(dataTable.Rows[0]["id"].ToString()));
							this.model_goods_type.ColumnId = new int?(base.modelAreaUser.ColumnID);
							this.model_goods_type.ColumnPath = base.modelAreaUser.ColumnPath;
							if (this.bll_goods_type.Add(this.model_goods_type) > 0)
							{
								num++;
							}
						}
						goto IL_49D;
					}
					this.BindData();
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

		// Token: 0x040001B4 RID: 436
		private WPSL.Model.wpsl_goods_type model_goods_type = new WPSL.Model.wpsl_goods_type();

		// Token: 0x040001B5 RID: 437
		private WPSL.BLL.wpsl_goods_type bll_goods_type = new WPSL.BLL.wpsl_goods_type();

		// Token: 0x040001B6 RID: 438
		protected HtmlForm form1;

		// Token: 0x040001B7 RID: 439
		protected DropDownList ddlPageSize;

		// Token: 0x040001B8 RID: 440
		protected DropDownList ddlTypeFirstLevel;

		// Token: 0x040001B9 RID: 441
		protected Button btnTemplate;

		// Token: 0x040001BA RID: 442
		protected Panel File;

		// Token: 0x040001BB RID: 443
		protected FileUpload fpFile;

		// Token: 0x040001BC RID: 444
		protected Button btnImport;

		// Token: 0x040001BD RID: 445
		protected Button btnAdd;

		// Token: 0x040001BE RID: 446
		protected Button btnSearch;

		// Token: 0x040001BF RID: 447
		protected GridView gvInfo;

		// Token: 0x040001C0 RID: 448
		protected AspNetPager AspNetPager1;

		// Token: 0x040001C1 RID: 449
		protected Label lblMessage;
	}
}
