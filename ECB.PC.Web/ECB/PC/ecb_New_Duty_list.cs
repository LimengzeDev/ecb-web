using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200003D RID: 61
	public class ecb_New_Duty_list : AdminCommonJC
	{
		// Token: 0x0600016C RID: 364 RVA: 0x0001B56C File Offset: 0x0001976C
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class1.UserId = base.UserId;
				this.Area_Class1.RoleLevel = base.RoleLevel;
				this.Area_Class1.IsTermEnable = false;
				this.Bind();
				this.gvData.Columns[7].Visible = false;
			}
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0001B60C File Offset: 0x0001980C
		private void Bind()
		{
			string where = this.GetWhere();
			string tblName = " ecb_Duty a LEFT JOIN dbo.JC_GradeInfos b ON a.GradeId=b.ID LEFT JOIN dbo.JC_ClassInfos c ON a.ClassId=c.ID ";
			string showField = " DISTINCT a.GradeId,a.ClassId, DutyDate,LastEditor,LastEditTime,b.OrderId bOrderId,c.OrderId cOrderId";
			string orderField = " a.DutyDate, bOrderId,cOrderId ";
			this.AspNetPager1.RecordCount = this.bll_Duty.GetRecordCount(" a LEFT JOIN dbo.JC_GradeInfos b ON a.GradeId=b.ID ", where + " GROUP BY ClassId,DutyDate");
			this.gvData.DataSource = this.bll_Duty.GetList(tblName, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvData.DataBind();
			MessageBox.ResponseScript(this, "showStudentByClassId('" + this.Area_Class1.ClassId + "')");
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0001B6BC File Offset: 0x000198BC
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(" Status='1' ");
			stringBuilder.AppendFormat(" and  b.SchoolYear='{0}'", new YunEdu.BLL.JC_TermInfos().GetCurTerm(this.Area_Class1.CurrentColumnId.Value).SchoolYear);
			bool flag = !string.IsNullOrEmpty(this.Area_Class1.ClassId);
			if (flag)
			{
				stringBuilder.AppendFormat(" and a.ClassId='{0}'", this.Area_Class1.ClassId);
			}
			else
			{
				bool flag2 = !string.IsNullOrEmpty(this.Area_Class1.GradeId);
				if (flag2)
				{
					stringBuilder.AppendFormat(" and a.GradeId='{0}'", this.Area_Class1.GradeId);
				}
				else
				{
					bool flag3 = !string.IsNullOrEmpty(this.Area_Class1.CurrentColumnPath);
					if (flag3)
					{
						stringBuilder.AppendFormat(" and a.ColumnId={0}", this.Area_Class1.CurrentColumnId);
					}
					else
					{
						stringBuilder.AppendFormat(" and a.ColumnId={0}", base.modelAreaUser.ColumnID);
					}
				}
			}
			bool flag4 = !string.IsNullOrEmpty(this.txtDate.Text.Trim());
			if (flag4)
			{
				stringBuilder.AppendFormat(" AND a.DutyDate = '{0}'", DataSecurity.FilteSQLStrAll(this.txtDate.Text.Trim()));
			}
			bool flag5 = !string.IsNullOrEmpty(this.txtSearch.Text.Trim());
			if (flag5)
			{
				stringBuilder.AppendFormat(" AND a.StudentId IN (SELECT ID FROM dbo.JC_StudentInfos WHERE charindex('{0}',StudentName)>0 )", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0001B84F File Offset: 0x00019A4F
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0001B85C File Offset: 0x00019A5C
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_Duty = this.bll_Duty.GetModel(Convert.ToDateTime(dataRowView["DutyDate"].ToString()), new Guid(dataRowView["ClassId"].ToString()));
				bool flag2 = this.model_Duty != null;
				if (flag2)
				{
					YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(this.model_Duty.GradeId);
					bool flag3 = model != null;
					if (flag3)
					{
						Label label = (Label)e.Row.FindControl("lblGrade");
						label.Text = model.GradeName;
					}
					YunEdu.Model.JC_ClassInfos model2 = new YunEdu.BLL.JC_ClassInfos().GetModel(this.model_Duty.ClassId);
					bool flag4 = model2 != null;
					if (flag4)
					{
						Label label2 = (Label)e.Row.FindControl("lblClass");
						label2.Text = model2.ClassName;
					}
					bool flag5 = !string.IsNullOrEmpty(this.model_Duty.DutyDate.ToString());
					if (flag5)
					{
						Label label3 = (Label)e.Row.FindControl("lblDutyTime");
						label3.Text = this.model_Duty.DutyDate.ToString("yyyy-MM-dd");
					}
					YunEdu.Model.aspnet_Membership model3 = new YunEdu.BLL.aspnet_Membership().GetModel(this.model_Duty.LastEditor);
					bool flag6 = model3 != null;
					if (flag6)
					{
						Label label4 = (Label)e.Row.FindControl("lblArrange");
						label4.Text = model3.CName;
					}
					bool flag7 = !string.IsNullOrEmpty(this.model_Duty.LastEditTime.ToString());
					if (flag7)
					{
						Label label5 = (Label)e.Row.FindControl("lblArrangeTime");
						label5.Text = this.model_Duty.LastEditTime.Value.ToString("yyyy-MM-dd HH:mm");
					}
					string text = "";
					DataTable dataTable = this.bll_Duty.GetList(Convert.ToDateTime(dataRowView["DutyDate"].ToString()), new Guid(dataRowView["ClassId"].ToString())).Tables[0];
					bool flag8 = dataTable != null && dataTable.Rows.Count > 0;
					if (flag8)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							bool flag9 = !string.IsNullOrEmpty(dataRow["StudentName"].ToString());
							if (flag9)
							{
								text = text + dataRow["StudentName"].ToString() + "，";
							}
						}
						bool flag10 = text != "";
						if (flag10)
						{
							text = text.Substring(0, text.Length - 1);
							Label label6 = (Label)e.Row.FindControl("lblStudent");
							label6.Text = text;
						}
					}
				}
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lbDel");
				linkButton.Attributes.Add("onclick", "javascript:return confirm('该操作不可恢复!是否确定删除！');");
				LinkButton linkButton2 = (LinkButton)e.Row.FindControl("lbagain");
				linkButton2.Attributes.Add("onclick", "javascript:return confirm('该操作不可恢复!是否确定重新值日！');");
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnEdit");
				bool flag11 = Convert.ToDateTime(dataRowView["DutyDate"].ToString()).AddDays(1.0) < DateTime.Now;
				if (flag11)
				{
					linkButton.Visible = (hyperLink.Visible = false);
					linkButton2.Visible = true;
				}
			}
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0001B84F File Offset: 0x00019A4F
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0001BC90 File Offset: 0x00019E90
		protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			bool flag = e.CommandName == "Del";
			if (flag)
			{
				GridViewRow gridViewRow = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
				DateTime dutyDate = Convert.ToDateTime(this.gvData.DataKeys[gridViewRow.RowIndex].Value.ToString());
				Label label = (Label)gridViewRow.Cells[7].FindControl("lbl");
				Guid classId = new Guid(label.Text);
				bool flag2 = this.bll_Duty.Delete(dutyDate, classId);
				if (flag2)
				{
					this.Bind();
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','删除失败！',0)");
				}
			}
			bool flag3 = e.CommandName == "again";
			if (flag3)
			{
				GridViewRow gridViewRow2 = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
				DateTime dateTime = Convert.ToDateTime(this.gvData.DataKeys[gridViewRow2.RowIndex].Value.ToString());
				Label label2 = (Label)gridViewRow2.Cells[7].FindControl("lbl");
				Guid guid = new Guid(label2.Text);
				ECB.PC.BLL.ecb_Duty ecb_Duty = this.bll_Duty;
				int top = 1;
				string[] array = new string[5];
				array[0] = "DutyDate>'";
				array[1] = dateTime.ToString();
				array[2] = "' and ClassId='";
				int num = 3;
				Guid guid2 = guid;
				array[num] = guid2.ToString();
				array[4] = "'";
				DataTable dataTable = ecb_Duty.GetList(top, string.Concat(array), "DutyDate").Tables[0];
				bool flag4 = dataTable.Rows.Count > 0;
				if (flag4)
				{
					try
					{
						bool flag5 = dataTable.Rows[0]["DutyDate"].ToString() == "天";
						if (flag5)
						{
							this.bll_Duty.Delete(Convert.ToDateTime(dataTable.Rows[0]["DutyDate"]), guid);
							ECB.PC.BLL.ecb_Duty ecb_Duty2 = this.bll_Duty;
							string[] array2 = new string[5];
							array2[0] = "DutyDate='";
							array2[1] = dateTime.ToString();
							array2[2] = "' and ClassId='";
							int num2 = 3;
							guid2 = guid;
							array2[num2] = guid2.ToString();
							array2[4] = "' AND Status=1";
							DataTable dataTable2 = ecb_Duty2.GetList(string.Concat(array2)).Tables[0];
							DateTime now = DateTime.Now;
							foreach (object obj in dataTable2.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								this.model_Duty = new ECB.PC.Model.ecb_Duty();
								this.model_Duty.ColumnId = base.modelAreaUser.ColumnID;
								this.model_Duty.ColumnPath = base.modelAreaUser.ColumnPath;
								this.model_Duty.GradeId = new Guid(dataRow["GradeId"].ToString());
								this.model_Duty.ClassId = new Guid(dataRow["ClassId"].ToString());
								this.model_Duty.StudentId = new Guid(dataRow["StudentId"].ToString());
								this.model_Duty.DutyDate = Convert.ToDateTime(dataTable.Rows[0]["DutyDate"]);
								this.model_Duty.ItemId = new Guid(dataRow["ItemId"].ToString());
								this.model_Duty.Status = new int?(1);
								this.model_Duty.TermId = new Guid(dataRow["TermId"].ToString());
								this.model_Duty.LastEditor = new Guid(base.UserId);
								this.model_Duty.LastEditTime = new DateTime?(now);
								this.bll_Duty.Add(this.model_Duty);
							}
						}
						else
						{
							ECB.PC.BLL.ecb_Duty ecb_Duty3 = this.bll_Duty;
							int top2 = 0;
							string[] array3 = new string[5];
							array3[0] = "DutyDate>'";
							array3[1] = dateTime.AddDays(7.0).ToString();
							array3[2] = "' and ClassId='";
							int num3 = 3;
							guid2 = guid;
							array3[num3] = guid2.ToString();
							array3[4] = "'";
							dataTable = ecb_Duty3.GetList(top2, string.Concat(array3), "DutyDate").Tables[0];
							bool flag6 = dataTable.Rows.Count > 0;
							if (flag6)
							{
								DateTime dateTime2 = Convert.ToDateTime(dataTable.Rows[0]["DutyDate"]).AddDays((double)(1 - Convert.ToInt32(Convert.ToDateTime(dataTable.Rows[0]["DutyDate"]).DayOfWeek.ToString("d"))));
								DateTime t = dateTime2.AddDays(6.0);
								ECB.PC.BLL.ecb_Duty ecb_Duty4 = this.bll_Duty;
								string[] array4 = new string[5];
								array4[0] = "DutyDate='";
								array4[1] = dateTime.ToString();
								array4[2] = "' and ClassId='";
								int num4 = 3;
								guid2 = guid;
								array4[num4] = guid2.ToString();
								array4[4] = "' AND Status=1";
								DataTable dataTable3 = ecb_Duty4.GetList(string.Concat(array4)).Tables[0];
								DateTime now2 = DateTime.Now;
								DateTime dateTime3 = dateTime2;
								while (dateTime3 <= t)
								{
									bool flag7 = dataTable.Select("DutyDate='" + dateTime3.ToString() + "'").Length != 0;
									if (flag7)
									{
										this.bll_Duty.Delete(dateTime3, guid);
										foreach (object obj2 in dataTable3.Rows)
										{
											DataRow dataRow2 = (DataRow)obj2;
											this.model_Duty = new ECB.PC.Model.ecb_Duty();
											this.model_Duty.ColumnId = base.modelAreaUser.ColumnID;
											this.model_Duty.ColumnPath = base.modelAreaUser.ColumnPath;
											this.model_Duty.GradeId = new Guid(dataRow2["GradeId"].ToString());
											this.model_Duty.ClassId = new Guid(dataRow2["ClassId"].ToString());
											this.model_Duty.StudentId = new Guid(dataRow2["StudentId"].ToString());
											this.model_Duty.DutyDate = dateTime3;
											this.model_Duty.ItemId = new Guid(dataRow2["ItemId"].ToString());
											this.model_Duty.Status = new int?(1);
											this.model_Duty.TermId = new Guid(dataRow2["TermId"].ToString());
											this.model_Duty.LastEditor = new Guid(base.UserId);
											this.model_Duty.LastEditTime = new DateTime?(now2);
											this.bll_Duty.Add(this.model_Duty);
										}
									}
									dateTime3 = dateTime3.AddDays(1.0);
								}
							}
						}
						MessageBox.ResponseScript(this, "showMessage('false','操作成功！',1)");
						this.Bind();
					}
					catch (Exception)
					{
						MessageBox.ResponseScript(this, "showMessage('false','安排失败！',0)");
					}
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','安排失败！',0)");
				}
			}
		}

		// Token: 0x0400033F RID: 831
		private ECB.PC.Model.ecb_Duty model_Duty = new ECB.PC.Model.ecb_Duty();

		// Token: 0x04000340 RID: 832
		private ECB.PC.BLL.ecb_Duty bll_Duty = new ECB.PC.BLL.ecb_Duty();

		// Token: 0x04000341 RID: 833
		protected HtmlForm form1;

		// Token: 0x04000342 RID: 834
		protected Panel pnlAdminMB;

		// Token: 0x04000343 RID: 835
		protected Panel pnlMb;

		// Token: 0x04000344 RID: 836
		protected Area_Class Area_Class1;

		// Token: 0x04000345 RID: 837
		protected TextBox txtDate;

		// Token: 0x04000346 RID: 838
		protected TextBox txtSearch;

		// Token: 0x04000347 RID: 839
		protected Button btnSearch;

		// Token: 0x04000348 RID: 840
		protected HtmlInputButton btnStudent;

		// Token: 0x04000349 RID: 841
		protected HtmlInputButton btnAdmin;

		// Token: 0x0400034A RID: 842
		protected HtmlInputButton btnAdd;

		// Token: 0x0400034B RID: 843
		protected GridView gvData;

		// Token: 0x0400034C RID: 844
		protected Panel pnlPage;

		// Token: 0x0400034D RID: 845
		protected AspNetPager AspNetPager1;
	}
}
