using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using ZBPK.BLL;
using ZBPK.Model;

namespace ZBPK.Web.ZB
{
	// Token: 0x02000016 RID: 22
	public class pk_place_list : AdminCommonJC
	{
		// Token: 0x06000090 RID: 144 RVA: 0x00011B08 File Offset: 0x0000FD08
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindCode();
				this.Bind();
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00011B30 File Offset: 0x0000FD30
		public void BindCode()
		{
			DataTable dataSource = new ZBPK.BLL.pk_place_category().GetList("ColumnId='" + base.modelAreaUser.ColumnID + "'").Tables[0];
			this.ddlType.DataSource = dataSource;
			this.ddlType.DataValueField = "CategoryCode";
			this.ddlType.DataTextField = "CategoryName";
			this.ddlType.DataBind();
			this.ddlType.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00011BD0 File Offset: 0x0000FDD0
		public void Bind()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("pk_place");
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(" *");
			string where = this.GetWhere();
			string orderField = "No";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(stringBuilder.ToString(), where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(stringBuilder.ToString(), this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, stringBuilder2.ToString(), where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00011C6C File Offset: 0x0000FE6C
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("ColumnId='" + base.modelAreaUser.ColumnID + "'");
			if (this.ddlType.SelectedValue != "-1")
			{
				stringBuilder.Append(" and CategoryCode='" + this.ddlType.SelectedValue + "'");
			}
			if (!string.IsNullOrEmpty(this.txtSearch.Text.Trim()))
			{
				stringBuilder.AppendFormat(" AND (charindex('{0}',No)>0 or charindex('{0}',Name)>0 or charindex('{0}',ShortName)>0 or charindex('{0}',Location)>0)", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00011D24 File Offset: 0x0000FF24
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00011D30 File Offset: 0x0000FF30
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Del")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string g = this.gvInfo.DataKeys[index][0].ToString();
				if (this.bll_Place.Delete(new Guid(g)))
				{
					this.Bind();
					MessageBox.Show(this, "删除成功!");
				}
				else
				{
					MessageBox.Show(this, "删除出错!");
				}
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00011DC0 File Offset: 0x0000FFC0
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_Place = this.bll_Place.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_Place != null)
				{
					YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
					YunEdu.BLL.BM_Areas bm_Areas2 = new YunEdu.BLL.BM_Areas();
					bm_Areas = bm_Areas2.GetModel(this.model_Place.ColumnId);
					if (bm_Areas != null)
					{
						Label label = (Label)e.Row.FindControl("lblSchool");
						label.Text = bm_Areas.AreaName;
					}
					ZBPK.Model.pk_place_category model = new ZBPK.BLL.pk_place_category().GetModel(this.model_Place.CategoryCode, this.model_Place.ColumnId);
					if (model != null)
					{
						Label label2 = (Label)e.Row.FindControl("lblCategoryCode");
						label2.Text = model.CategoryName;
					}
				}
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lblDelete");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton.Attributes.Add("onclick", "return confirm('该操作不可恢复！是否删除?');");
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00011F21 File Offset: 0x00010121
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00011F2C File Offset: 0x0001012C
		protected void btnImport_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				if (this.fuProfessor.PostedFile != null && this.fuProfessor.PostedFile.FileName.Length > 0)
				{
					if (Path.GetExtension(this.fuProfessor.PostedFile.FileName) != ".xls")
					{
						MessageBox.Show(this, "请选择Execl文件！");
						return;
					}
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fuProfessor, base.modelAreaUser.ColumnPath, base.modelAreaUser.UserName, CodeTable.FileType.files);
					DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
					stringBuilder.Append(this.ImportData(excelData));
					this.Bind();
				}
				else
				{
					MessageBox.Show(this, "请选择Excel文件!");
				}
			}
			catch (Exception ex)
			{
				stringBuilder.Append("<li>文件内容格式不正确，请按照模板进行填写！" + ex.ToString() + ex.StackTrace + "</li>");
			}
			this.lblMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00012060 File Offset: 0x00010260
		protected string ImportData(DataTable dt)
		{
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dataTable = new ZBPK.BLL.pk_place_category().GetList("ColumnId='" + base.modelAreaUser.ColumnID + "'").Tables[0];
			try
			{
				for (int i = 0; i < dt.Rows.Count; i++)
				{
					int num2 = i + 2;
					string text = dt.Rows[i]["场地编号"].ToString();
					if (string.IsNullOrEmpty(text))
					{
						stringBuilder.Append("<li>excel:第" + num2 + "行,场地编号：不能为空！</li>");
					}
					else if (this.bll_Place.Exists(Guid.Empty, text, base.modelAreaUser.ColumnID))
					{
						stringBuilder.Append(string.Concat(new object[]
						{
							"<li>excel:第",
							num2,
							"行,该学校已经存在“",
							text,
							"”这编号！</li>"
						}));
					}
					else
					{
						string text2 = dt.Rows[i]["场地名次"].ToString();
						if (string.IsNullOrEmpty(text2))
						{
							stringBuilder.Append("<li>excel:第" + num2 + "行,场地名次：不能为空！</li>");
						}
						else
						{
							string text3 = dt.Rows[i]["场地简介"].ToString();
							if (string.IsNullOrEmpty(text3))
							{
								stringBuilder.Append("<li>excel:第" + num2 + "行,场地简介：不能为空！</li>");
							}
							else
							{
								string text4 = dt.Rows[i]["场地位置"].ToString();
								if (string.IsNullOrEmpty(text4))
								{
									stringBuilder.Append("<li>excel:第" + num2 + "行,场地位置：不能为空！</li>");
								}
								else
								{
									string text5 = dt.Rows[i]["场地类型"].ToString();
									string categoryCode = "";
									dataTable.DefaultView.RowFilter = "CategoryName='" + dt.Rows[i]["场地类型"] + "'";
									if (dataTable.DefaultView.Count == 0)
									{
										stringBuilder.Append(string.Concat(new object[]
										{
											"<li>第",
											num2,
											"行,设备：",
											text5,
											",设备状态：数据存在问题！</li>"
										}));
									}
									else
									{
										int num3 = 0;
										if (!int.TryParse(dt.Rows[i]["最大容量"].ToString(), out num3) || num3 <= 0)
										{
											stringBuilder.Append(string.Concat(new object[]
											{
												"<li>第",
												num2,
												"行,最大容量：",
												num3,
												",格式错误，请设为大于0的正整数！</li>"
											}));
										}
										else
										{
											ZBPK.Model.pk_place_category modelByName = new ZBPK.BLL.pk_place_category().GetModelByName(text5, base.modelAreaUser.ColumnID);
											if (modelByName != null)
											{
												categoryCode = modelByName.CategoryCode;
											}
											this.model_Place = new ZBPK.Model.pk_place();
											this.model_Place.CategoryCode = categoryCode;
											this.model_Place.No = text;
											this.model_Place.Name = text2;
											this.model_Place.ShortName = text3;
											this.model_Place.Location = text4;
											this.model_Place.MaxNum = num3;
											this.model_Place.ColumnId = base.modelAreaUser.ColumnID;
											this.model_Place.ColumnPath = base.modelAreaUser.ColumnPath;
											if (this.bll_Place.Add(this.model_Place))
											{
												num++;
											}
										}
									}
								}
							}
						}
					}
				}
			}
			catch
			{
				stringBuilder.Append("<li>导入模板格式错误，请使用最新下载的模板</li>");
			}
			stringBuilder.Append("<li>导入设备成功" + num + "条</li>");
			return stringBuilder.ToString();
		}

		// Token: 0x04000128 RID: 296
		private ZBPK.Model.pk_place model_Place = new ZBPK.Model.pk_place();

		// Token: 0x04000129 RID: 297
		private ZBPK.BLL.pk_place bll_Place = new ZBPK.BLL.pk_place();

		// Token: 0x0400012A RID: 298
		protected HtmlForm form1;

		// Token: 0x0400012B RID: 299
		protected Panel Panel1;

		// Token: 0x0400012C RID: 300
		protected Label lblType;

		// Token: 0x0400012D RID: 301
		protected DropDownList ddlType;

		// Token: 0x0400012E RID: 302
		protected TextBox txtSearch;

		// Token: 0x0400012F RID: 303
		protected Button btnSearch;

		// Token: 0x04000130 RID: 304
		protected HtmlInputButton btnAdd;

		// Token: 0x04000131 RID: 305
		protected FileUpload fuProfessor;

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
