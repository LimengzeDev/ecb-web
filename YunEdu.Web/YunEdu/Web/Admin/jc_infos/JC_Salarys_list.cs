using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Web.Admin.sms;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000136 RID: 310
	public class JC_Salarys_list : AdminCommonJC
	{
		// Token: 0x06000876 RID: 2166 RVA: 0x000B9778 File Offset: 0x000B7978
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindData();
			}
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x000B9788 File Offset: 0x000B7988
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x000B9794 File Offset: 0x000B7994
		private string GetWhere()
		{
			base.CheckIsHistory(false);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" SchoolColumnID='" + base.modelAreaUser.ColumnID + "'");
			if (!string.IsNullOrEmpty(this.txtYear.Text.Trim()))
			{
				stringBuilder.Append(" and SalaryYear=" + this.txtYear.Text.Trim());
			}
			if (!string.IsNullOrEmpty(this.txtMonth.Text.Trim()))
			{
				stringBuilder.Append(" and SalaryMonth=" + this.txtMonth.Text.Trim());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x000B984C File Offset: 0x000B7A4C
		private void BindData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_Salarys a LEFT JOIN JC_Department b ON a.DeptId=b.ID AND a.SchoolColumnID=b.ColumnId left join BM_Areas c on a.SchoolColumnID=c.ColumnID", where, null);
			DataSet list = GetRecordByPageOrder.GetList("JC_Salarys a LEFT JOIN JC_Department b ON a.DeptId=b.ID AND a.SchoolColumnID=b.ColumnId left join BM_Areas c on a.SchoolColumnID=c.ColumnID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,ISNULL(b.DeptName,c.AreaName) DeptName", where, "LastEditDate desc", null);
			this.gvSalarys.DataSource = list;
			this.gvSalarys.DataBind();
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x000B98BC File Offset: 0x000B7ABC
		private string ImportSalarys(DataTable data, Guid SalaryId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			new YunEdu.BLL.UserInfos();
			YunEdu.Model.JC_Salarys model = this.bllSalarys.GetModel(SalaryId);
			if (data != null && data.Rows.Count > 0)
			{
				data.Columns.Add("UserId");
				data.Columns.Add("RepeatUserNo");
				string empty = string.Empty;
				if (!this.CheckImportData(data, model, out empty))
				{
					stringBuilder.Append(empty);
				}
				else
				{
					stringBuilder.Append(empty);
					DataTable dataTable = data.Clone();
					dataTable.Columns.Add("SalarysId");
					dataTable.Columns.Add("TName");
					dataTable.Columns.Add("TeacherNo");
					DataRow[] array = data.Select("RepeatUserNo is not null");
					if (array.Length > 0)
					{
						foreach (DataRow dataRow in array)
						{
							DataRow dataRow2 = dataTable.NewRow();
							foreach (object obj in data.Columns)
							{
								DataColumn dataColumn = (DataColumn)obj;
								dataRow2[dataColumn.ColumnName] = dataRow[dataColumn.ColumnName];
							}
							dataRow2["SalarysId"] = model.Id;
							dataRow2["TName"] = dataRow["姓名"];
							dataRow2["TeacherNo"] = dataRow["RepeatUserNo"];
							dataTable.Rows.Add(dataRow2);
							data.Rows.Remove(dataRow);
						}
					}
					data.Columns.Remove("RepeatUserNo");
					model.SalaryContent = JsonConvert.SerializeObject(data);
					model.LastEditByUserId = new Guid(base.UserId);
					model.LastEditDate = new DateTime?(DateTime.Now);
					if (this.bllSalarys.Update(model))
					{
						stringBuilder.Append("<li>成功导入" + data.Rows.Count + "条记录！</li>");
						YunEdu.Model.JC_Message model2 = new YunEdu.BLL.JC_Message().GetModel(CodeTable.MessageType.gong_zi, model.Id.ToString());
						if (model2 != null)
						{
							using (List<string>.Enumerator enumerator2 = this.userList.GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									string g = enumerator2.Current;
									new YunEdu.BLL.JC_MessageRead().Add(model2.Id, new Guid(g));
								}
								goto IL_2BD;
							}
						}
						new YunEdu.BLL.JC_Message().AddMessage(this.userList, CodeTable.MessageType.gong_zi, model.Id.ToString());
					}
					IL_2BD:
					this.BindRepeat(dataTable);
				}
			}
			else
			{
				stringBuilder.Append("<li>没有工资信息，请确认是否表格是否有数据！</li>");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x000B9BC0 File Offset: 0x000B7DC0
		private void BindRepeat(DataTable repeat)
		{
			if (repeat != null && repeat.Rows.Count > 0)
			{
				this.ViewState["repeat"] = repeat;
				this.gvRepeat.DataSource = repeat;
				this.gvRepeat.DataBind();
				this.salarys.Visible = false;
				this.tname_repeat.Visible = true;
			}
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x000B9C20 File Offset: 0x000B7E20
		private bool CheckImportData(DataTable data, YunEdu.Model.JC_Salarys modelSalarys, out string message)
		{
			StringBuilder stringBuilder = new StringBuilder();
			new YunEdu.BLL.UserInfos();
			bool flag = true;
			if (data.Columns.IndexOf("姓名") == -1)
			{
				stringBuilder.Append("<li>列：【姓名】不存在！</li>");
				flag = false;
			}
			if (data.Columns.IndexOf("月份") == -1)
			{
				stringBuilder.Append("<li>列：【月份】不存在！</li>");
				flag = false;
			}
			if (!flag)
			{
				message = stringBuilder.ToString();
				return flag;
			}
			int num = 2;
			for (int i = data.Rows.Count; i > 0; i--)
			{
				DataRow dataRow = data.Rows[i - 1];
				if (dataRow["月份"] == null)
				{
					flag = false;
					stringBuilder.Append("<li>第" + num.ToString() + "行,列：【月份】数据不能为空！</li>");
				}
				else
				{
					int num2;
					int.TryParse(dataRow["月份"].ToString(), out num2);
					if (num2 == 0 || num2 > 12)
					{
						flag = false;
						stringBuilder.Append("<li>第" + num.ToString() + "行,列：【月份】数据不正确！</li>");
					}
					else
					{
						int num3 = int.Parse(modelSalarys.SalaryMonth);
						if (num3 != num2)
						{
							flag = false;
							stringBuilder.Append("<li>第" + num.ToString() + "行,列：【月份】数据与所选记录的月份不符！</li>");
						}
					}
				}
				if (dataRow["姓名"] == null || string.IsNullOrEmpty(dataRow["姓名"].ToString()))
				{
					stringBuilder.Append("<li>第" + num.ToString() + "行,列：【姓名】数据不能为空！</li>");
					data.Rows.Remove(dataRow);
				}
				else
				{
					DataSet model;
					if (modelSalarys.DeptId != null)
					{
						model = GetRecordByPageOrder.GetModel("UserInfos a INNER JOIN JC_TeacherDept b ON a.UserNo=b.TeacherNo", "*", string.Format("a.TName='{0}' and a.ColumnId={1} and b.DeptId={2}", dataRow["姓名"], modelSalarys.SchoolColumnID, modelSalarys.DeptId), null);
					}
					else
					{
						model = GetRecordByPageOrder.GetModel("UserInfos a", "*", string.Format("a.TName='{0}' and a.ColumnId={1}", dataRow["姓名"], modelSalarys.SchoolColumnID), null);
					}
					if (model != null && model.Tables.Count > 0 && model.Tables[0].Rows.Count > 0)
					{
						if (model.Tables[0].Rows.Count == 1)
						{
							dataRow["UserId"] = model.Tables[0].Rows[0]["UserId"];
							if (new YunEdu.BLL.JC_Message().GetModel(CodeTable.MessageType.gong_zi, modelSalarys.Id.ToString(), new Guid(dataRow["UserId"].ToString()), false) == null)
							{
								this.userList.Add(dataRow["UserId"].ToString());
							}
						}
						else
						{
							string text = "";
							foreach (object obj in model.Tables[0].Rows)
							{
								DataRow dataRow2 = (DataRow)obj;
								string str = string.Empty;
								if (dataRow2["IdCard"] != null && !string.IsNullOrEmpty(dataRow2["IdCard"].ToString()))
								{
									str = DESEncrypt.Decrypt(dataRow2["IdCard"].ToString());
								}
								text = text + str + ",";
							}
							text = text.Substring(0, text.LastIndexOf(","));
							dataRow["RepeatUserNo"] = text;
						}
					}
					else
					{
						stringBuilder.Append(string.Concat(new string[]
						{
							"<li>第",
							num.ToString(),
							"行,教师：",
							dataRow["姓名"].ToString(),
							"不存在！</li>"
						}));
						data.Rows.Remove(dataRow);
					}
				}
				num++;
			}
			message = stringBuilder.ToString();
			return flag;
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x000BA060 File Offset: 0x000B8260
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x000BA068 File Offset: 0x000B8268
		protected void btnDelete_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			foreach (object obj in this.gvSalarys.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num2++;
					if (!this.bllSalarys.Delete(new Guid(this.gvSalarys.DataKeys[gridViewRow.RowIndex][0].ToString())))
					{
						num++;
					}
					else
					{
						new YunEdu.BLL.JC_Message().DeleteMessage(CodeTable.MessageType.gong_zi, this.gvSalarys.DataKeys[gridViewRow.RowIndex][0].ToString());
					}
				}
			}
			if (num2 == 0)
			{
				MessageBox.Show(this, "请选择要删除的记录！");
				return;
			}
			if (num == 0)
			{
				MessageBox.Show(this, "删除成功！");
			}
			else
			{
				MessageBox.Show(this, "删除失败！");
			}
			this.BindData();
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x000BA188 File Offset: 0x000B8388
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x000BA190 File Offset: 0x000B8390
		protected void gvSalarys_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = e.Row.FindControl("lblCreator") as Label;
				if (dataRowView != null && dataRowView["CreatByUserId"] != null)
				{
					label.Text = this.bllUser.GetCName(new Guid(dataRowView["CreatByUserId"].ToString()));
				}
			}
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x000BA208 File Offset: 0x000B8408
		protected void btnImportSalarys_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				if (this.fuStudent.PostedFile != null && this.fuStudent.PostedFile.FileName.Length > 0)
				{
					Guid guid = Guid.Empty;
					int salaryMonth = 0;
					foreach (object obj in this.gvSalarys.Rows)
					{
						GridViewRow gridViewRow = (GridViewRow)obj;
						CheckBox checkBox = gridViewRow.FindControl("chkItem1") as CheckBox;
						if (checkBox.Checked)
						{
							guid = new Guid(this.gvSalarys.DataKeys[gridViewRow.RowIndex][0].ToString());
							salaryMonth = int.Parse(this.gvSalarys.DataKeys[gridViewRow.RowIndex]["SalaryMonth"].ToString());
							break;
						}
					}
					if (guid == Guid.Empty)
					{
						MessageBox.Show(this, "请选择一项工资记录，导入工资信息");
						return;
					}
					if (Path.GetExtension(this.fuStudent.PostedFile.FileName) != ".xls" && Path.GetExtension(this.fuStudent.PostedFile.FileName) != ".xlsx")
					{
						MessageBox.Show(this, "请选择Excel文件!");
						return;
					}
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fuStudent, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
					int num;
					DataTable excelData = DataToExcel.getExcelData(uploadFileInfo.AbsolutePath, out num);
					if (num == 0)
					{
						if (base.modelAreaUser.ColumnDepth > 3)
						{
							stringBuilder.Append(this.ImportSalarys(excelData, guid));
						}
						else if (base.modelAreaUser.ColumnDepth == 3)
						{
							stringBuilder.Append(this.CountyImportSalarys(excelData, guid, salaryMonth));
						}
					}
					else if (num == 11)
					{
						stringBuilder.Append("<li>所选文件没有数据！</li>");
					}
					else
					{
						stringBuilder.Append("<li>文件内容格式不正确，请按照模板进行填写！</li>");
					}
				}
				else
				{
					MessageBox.Show(this, "请选择Excel文件!");
				}
			}
			catch (Exception)
			{
				stringBuilder.Append("<li>文件内容格式不正确，请按照模板进行填写！</li>");
			}
			this.lblMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x000BA470 File Offset: 0x000B8670
		protected void gvRepeat_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DropDownList dropDownList = e.Row.FindControl("ddlRepeatTeacher") as DropDownList;
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				string[] array = dataRowView["TeacherNo"].ToString().Split(new char[]
				{
					','
				});
				for (int i = 0; i < array.Length; i++)
				{
					dropDownList.Items.Add(new ListItem(array[i], array[i]));
				}
			}
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x000BA4FC File Offset: 0x000B86FC
		protected void btnConfirm_Click(object sender, EventArgs e)
		{
			YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
			DataTable dataTable = this.ViewState["repeat"] as DataTable;
			string text = string.Empty;
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				text = dataTable.Rows[0]["SalarysId"].ToString();
			}
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			YunEdu.Model.JC_Salarys model = this.bllSalarys.GetModel(new Guid(text));
			DataTable dataTable2 = JsonConvert.DeserializeObject<DataTable>(model.SalaryContent);
			if (dataTable2.Columns.Count == 0)
			{
				dataTable2 = dataTable.Clone();
				dataTable2.Columns.Remove("SalarysId");
				dataTable2.Columns.Remove("TName");
				dataTable2.Columns.Remove("TeacherNo");
				dataTable2.Columns.Remove("RepeatUserNo");
			}
			new StringBuilder();
			try
			{
				this.userList.Clear();
				foreach (object obj in this.gvRepeat.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					DropDownList dropDownList = gridViewRow.FindControl("ddlRepeatTeacher") as DropDownList;
					if (!string.IsNullOrEmpty(dropDownList.SelectedValue))
					{
						DataRow dataRow = dataTable.Rows[gridViewRow.RowIndex];
						DataRow dataRow2 = dataTable2.NewRow();
						foreach (object obj2 in dataTable2.Columns)
						{
							DataColumn dataColumn = (DataColumn)obj2;
							dataRow2[dataColumn.ColumnName] = dataRow[dataColumn.ColumnName];
						}
						string idCard = DESEncrypt.Encrypt(dropDownList.SelectedValue);
						YunEdu.Model.UserInfos modelByIdCard = userInfos.GetModelByIdCard(idCard);
						if (this.userList.Contains(modelByIdCard.UserID.ToString()))
						{
							if (dropDownList.SelectedIndex == 0)
							{
								idCard = DESEncrypt.Encrypt(dropDownList.Items[1].Value);
							}
							else if (dropDownList.SelectedIndex == 1)
							{
								idCard = DESEncrypt.Encrypt(dropDownList.Items[0].Value);
							}
							modelByIdCard = userInfos.GetModelByIdCard(idCard);
						}
						dataRow2["UserId"] = modelByIdCard.UserID;
						dataTable2.Rows.Add(dataRow2);
						if (new YunEdu.BLL.JC_Message().GetModel(CodeTable.MessageType.gong_zi, model.Id.ToString(), modelByIdCard.UserID, false) == null)
						{
							this.userList.Add(modelByIdCard.UserID.ToString());
						}
					}
				}
				model.LastEditByUserId = new Guid(base.UserId);
				model.LastEditDate = new DateTime?(DateTime.Now);
				model.SalaryContent = JsonConvert.SerializeObject(dataTable2);
				if (this.bllSalarys.Update(model))
				{
					this.salarys.Visible = true;
					this.tname_repeat.Visible = false;
					this.lblMessage.Text = "<li>成功导入" + dataTable.Rows.Count + "条记录！</li>";
					this.ViewState["repeat"] = null;
					YunEdu.Model.JC_Message model2 = new YunEdu.BLL.JC_Message().GetModel(CodeTable.MessageType.gong_zi, model.Id.ToString());
					if (model2 != null)
					{
						foreach (string g in this.userList)
						{
							new YunEdu.BLL.JC_MessageRead().Add(model2.Id, new Guid(g));
						}
					}
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x000BA938 File Offset: 0x000B8B38
		protected void btnWxPushSalary_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvSalarys.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					YunEdu.Model.JC_Salarys model = this.bllSalarys.GetModel(new Guid(this.gvSalarys.DataKeys[gridViewRow.RowIndex][0].ToString()));
					try
					{
						QySendMessageApi qySendMessageApi = new QySendMessageApi();
						string format = HttpContext.Current.Request.Url.Authority + "/m/yun/m_MySalary_detail.html?id={0}";
						DataTable dataTable = JsonConvert.DeserializeObject<DataTable>(model.SalaryContent);
						if (dataTable != null && dataTable.Rows.Count > 0)
						{
							int num = 0;
							StringBuilder stringBuilder = new StringBuilder();
							foreach (object obj2 in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj2;
								num++;
								YunEdu.Model.aspnet_Users model2 = this.bllUser.GetModel(new Guid(dataRow["UserId"].ToString()));
								stringBuilder.Append(model2.UserName + "|");
								if (num % 800 == 0 || num == dataTable.Rows.Count)
								{
									QyNewsMessage qyNewsMessage = new QyNewsMessage();
									QyArticlesNews qyArticlesNews = new QyArticlesNews();
									string touser = stringBuilder.Remove(stringBuilder.Length - 1, 1).ToString();
									qyArticlesNews.title = model.SalaryTitle;
									qyArticlesNews.description = "个人工资，点击查看详情";
									qyArticlesNews.picurl = HttpContext.Current.Request.Url.Scheme + "://" + HttpContext.Current.Request.Url.Authority + "/m/images/salary.png";
									qyArticlesNews.url = string.Format(format, model.Id.ToString());
									qyNewsMessage.news.articles.Add(qyArticlesNews);
									qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.微信工资单, "");
									qyNewsMessage.touser = touser;
									qySendMessageApi.SendMessage(qyNewsMessage);
									stringBuilder.Clear();
								}
							}
						}
					}
					catch
					{
					}
				}
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", "<script>$('#divLoading').hide();</script>");
			MessageBox.Show(this, "推送成功！");
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x000BAC30 File Offset: 0x000B8E30
		protected void btnDxPushSalary_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvSalarys.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					try
					{
						YunEdu.Model.JC_Salarys model = this.bllSalarys.GetModel(new Guid(this.gvSalarys.DataKeys[gridViewRow.RowIndex][0].ToString()));
						DataTable dataTable = JsonConvert.DeserializeObject<DataTable>(model.SalaryContent);
						if (dataTable != null && dataTable.Rows.Count > 0)
						{
							DataTable dataTable2 = new DataTable();
							dataTable2.Columns.Add("Name", typeof(string));
							dataTable2.Columns.Add("UserId", typeof(string));
							dataTable2.Columns.Add("Phone", typeof(string));
							dataTable2.Columns.Add("Content", typeof(string));
							foreach (object obj2 in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj2;
								DataRow dataRow2 = dataTable2.NewRow();
								StringBuilder stringBuilder = new StringBuilder();
								DataTable dataTable3 = dataTable.Clone();
								dataTable3.ImportRow(dataRow);
								dataTable3.Columns.Remove("姓名");
								dataTable3.Columns.Remove("UserId");
								stringBuilder.Append(model.SalaryTitle + "。");
								foreach (object obj3 in dataTable3.Columns)
								{
									stringBuilder.Append(string.Concat(new object[]
									{
										obj3,
										"：",
										dataTable3.Rows[0][obj3.ToString()],
										"，"
									}));
								}
								stringBuilder.Replace("，", "。", stringBuilder.Length - 1, 1);
								YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(dataRow["UserId"].ToString()));
								string value = string.Concat(new string[]
								{
									modelByUserId.TName,
									"的",
									model.SalaryMonth,
									"月工资为：",
									stringBuilder.ToString()
								});
								dataRow2["UserId"] = modelByUserId.UserID;
								dataRow2["Name"] = modelByUserId.TName;
								dataRow2["Phone"] = modelByUserId.MobilePhone;
								dataRow2["Content"] = value;
								dataTable2.Rows.Add(dataRow2);
							}
							string text = sms_send.PrepareSend(CodeTable.PaymentModule.Salary, "工资推送 ", base.modelAreaUser, base.UserId, dataTable2, true, false);
							base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", string.Concat(new string[]
							{
								"<script>viewSmsSend('",
								base.Request.QueryString["MenuId"],
								"','",
								text,
								"');</script>"
							}));
						}
						else
						{
							this.lblMessage.Text = "推送失败！提示：没有教师工资数据~";
						}
					}
					catch
					{
					}
				}
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", "<script>$('#divLoading').hide();</script>");
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x000BB084 File Offset: 0x000B9284
		private string CountyImportSalarys(DataTable dt, Guid SalaryId, int SalaryMonth)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!dt.Columns.Contains("姓名"))
			{
				stringBuilder.Append("<li>列：【姓名】不存在！</li>");
			}
			if (!dt.Columns.Contains("月份"))
			{
				stringBuilder.Append("<li>列：【月份】不存在！</li>");
			}
			if (dt.Rows.Count == 0)
			{
				stringBuilder.Append("<li>没有工资信息，请确认Excel表格是否有数据！</li>");
			}
			else
			{
				dt.Columns.Add("UserId", typeof(Guid));
				DataTable dataTable = dt.Clone();
				DataTable dataTable2 = dt.Clone();
				int num = 1;
				foreach (object obj in dt.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					int num2 = 0;
					int.TryParse(dataRow["月份"].ToString(), out num2);
					if (num2 <= 0 || num2 > 12)
					{
						stringBuilder.Append("<li>Excel第" + (num + 1) + "行,列：【月份】数据不正确！</li>");
					}
					else if (num2 != SalaryMonth)
					{
						stringBuilder.Append("<li>Excel第" + (num + 1) + "行,列：【月份】数据与所选记录的月份不符合！</li>");
					}
					else if (string.IsNullOrEmpty(dataRow["姓名"].ToString()))
					{
						stringBuilder.Append("<li>Excel第" + (num + 1) + "行,列：【姓名】不能为空！</li>");
					}
					else
					{
						DataTable dataTable3 = new YunEdu.BLL.UserInfos().GetList(string.Concat(new object[]
						{
							"ColumnID=",
							base.modelAreaUser.ColumnID,
							" AND TName='",
							dataRow["姓名"],
							"'AND IsOrg=1"
						})).Tables[0];
						if (dataTable3.Rows.Count == 0)
						{
							stringBuilder.Append(string.Concat(new object[]
							{
								"<li>Excel第",
								num + 1,
								"行，【姓名】：“",
								dataRow["姓名"],
								"”不存在</li>"
							}));
						}
						else if (dataTable3.Rows.Count > 1)
						{
							dataTable.Rows.Add(dataRow.ItemArray);
						}
						else if (dataTable3.Rows.Count == 1)
						{
							dataRow["UserId"] = dataTable3.Rows[0]["UserId"];
							dataTable2.Rows.Add(dataRow.ItemArray);
						}
					}
					num++;
				}
				YunEdu.Model.JC_Salarys model = new YunEdu.BLL.JC_Salarys().GetModel(SalaryId);
				model.SalaryContent = JsonConvert.SerializeObject(dataTable2);
				if (this.bllSalarys.Update(model) && dataTable.Rows.Count > 0)
				{
					foreach (object obj2 in dataTable.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj2;
						if (dataColumn.ColumnName != "UserId")
						{
							BoundField boundField = new BoundField();
							boundField.HeaderText = dataColumn.ColumnName;
							boundField.DataField = dataColumn.ColumnName;
							this.gvCounty.Columns.Insert(this.gvCounty.Columns.Count - 1, boundField);
						}
					}
					this.gvCounty.DataSource = dataTable;
					this.gvCounty.DataBind();
					this.ViewState["dtSame"] = dataTable;
					this.salarys.Visible = false;
					this.divCounty.Visible = true;
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x000BB48C File Offset: 0x000B968C
		protected void gvCounty_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				RadioButtonList radioButtonList = e.Row.FindControl("_rbtnlistUser") as RadioButtonList;
				DataTable dataSource = GetRecordByPageOrder.GetModel("UserInfos a INNER JOIN JC_TeacherDept b ON  a.UserNo = b.TeacherNo LEFT JOIN JC_Department c ON  b.DeptId = c.ID", "a.UserId,a.TName + '|' + a.UserName + '|' + c.DeptName AS name", string.Concat(new object[]
				{
					"a.ColumnID=",
					base.modelAreaUser.ColumnID,
					" AND a.TName='",
					DataBinder.Eval(e.Row.DataItem, "姓名"),
					"'AND a.IsOrg=1"
				}), null).Tables[0];
				radioButtonList.DataSource = dataSource;
				radioButtonList.DataTextField = "name";
				radioButtonList.DataValueField = "UserId";
				radioButtonList.DataBind();
				RequiredFieldValidator requiredFieldValidator = e.Row.FindControl("RequiredFieldValidator1") as RequiredFieldValidator;
				requiredFieldValidator.ControlToValidate = radioButtonList.ID;
			}
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x000BB574 File Offset: 0x000B9774
		protected void btnSubimtCounty_Click(object sender, EventArgs e)
		{
			DataTable dataTable = this.ViewState["dtSame"] as DataTable;
			this.ViewState.Clear();
			Guid id = Guid.Empty;
			foreach (object obj in this.gvSalarys.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = gridViewRow.FindControl("chkItem1") as CheckBox;
				if (checkBox.Checked)
				{
					id = new Guid(this.gvSalarys.DataKeys[gridViewRow.RowIndex][0].ToString());
					break;
				}
			}
			YunEdu.Model.JC_Salarys model = this.bllSalarys.GetModel(id);
			if (model != null)
			{
				DataTable dataTable2 = JsonConvert.DeserializeObject<DataTable>(model.SalaryContent);
				Dictionary<string, string> dictionary = new JavaScriptSerializer().Deserialize<Dictionary<string, string>>(this.hidCountySelectUserId.Value);
				if (dictionary.Keys.Count == this.gvCounty.Rows.Count)
				{
					foreach (object obj2 in this.gvCounty.Rows)
					{
						GridViewRow gridViewRow2 = (GridViewRow)obj2;
						dataTable.Rows[gridViewRow2.RowIndex]["UserId"] = dictionary[gridViewRow2.ClientID.Replace('_', '$') + "$_rbtnlistUser"];
						dataTable2.Rows.Add(dataTable.Rows[gridViewRow2.RowIndex].ItemArray);
					}
					model.SalaryContent = JsonConvert.SerializeObject(dataTable2);
					this.bllSalarys.Update(model);
				}
			}
			Label label = this.lblMessage;
			label.Text += "<li>成功导入数据！</li>";
			this.salarys.Visible = true;
			this.divCounty.Visible = false;
		}

		// Token: 0x04000FF3 RID: 4083
		private YunEdu.BLL.JC_Salarys bllSalarys = new YunEdu.BLL.JC_Salarys();

		// Token: 0x04000FF4 RID: 4084
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000FF5 RID: 4085
		private YunEdu.BLL.BM_Areas bllBM_Areas = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000FF6 RID: 4086
		private List<string> userList = new List<string>();

		// Token: 0x04000FF7 RID: 4087
		protected HtmlForm form1;

		// Token: 0x04000FF8 RID: 4088
		protected HtmlGenericControl salarys;

		// Token: 0x04000FF9 RID: 4089
		protected Panel pnlButtons;

		// Token: 0x04000FFA RID: 4090
		protected TextBox txtYear;

		// Token: 0x04000FFB RID: 4091
		protected TextBox txtMonth;

		// Token: 0x04000FFC RID: 4092
		protected Button btnSearch;

		// Token: 0x04000FFD RID: 4093
		protected Button btnAdd;

		// Token: 0x04000FFE RID: 4094
		protected Button btnDelete;

		// Token: 0x04000FFF RID: 4095
		protected Panel pnlImport;

		// Token: 0x04001000 RID: 4096
		protected FileUpload fuStudent;

		// Token: 0x04001001 RID: 4097
		protected Button btnImportSalarys;

		// Token: 0x04001002 RID: 4098
		protected Button btnWxPushSalary;

		// Token: 0x04001003 RID: 4099
		protected Button btnDxPushSalary;

		// Token: 0x04001004 RID: 4100
		protected GridView gvSalarys;

		// Token: 0x04001005 RID: 4101
		protected AspNetPager AspNetPager1;

		// Token: 0x04001006 RID: 4102
		protected Label lblMessage;

		// Token: 0x04001007 RID: 4103
		protected HtmlGenericControl tname_repeat;

		// Token: 0x04001008 RID: 4104
		protected GridView gvRepeat;

		// Token: 0x04001009 RID: 4105
		protected Button btnConfirm;

		// Token: 0x0400100A RID: 4106
		protected HtmlGenericControl divCounty;

		// Token: 0x0400100B RID: 4107
		protected GridView gvCounty;

		// Token: 0x0400100C RID: 4108
		protected HiddenField hidCountySelectUserId;

		// Token: 0x0400100D RID: 4109
		protected Button btnSubimtCounty;
	}
}
