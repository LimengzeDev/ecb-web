using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NXWRZ.BLL;
using NXWRZ.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace NXWRZ.Web.NXWRZ
{
	// Token: 0x0200000B RID: 11
	public class DutyWeekInfos_list : AdminCommonJC
	{
		// Token: 0x06000033 RID: 51 RVA: 0x00009710 File Offset: 0x00007910
		protected void Page_Load(object sender, EventArgs e)
		{
			this.lblmsg.Text = "";
			this.modelTerm = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (this.modelTerm != null)
			{
				if (!base.IsPostBack)
				{
					if (!base.RoleLevel.Contains(4.ToString()))
					{
						this.btnDel.Visible = false;
					}
					else
					{
						this.btnDel.Visible = true;
					}
					if (base.modelAreaUser.ColumnDepth > 3)
					{
						this.InitPage();
						this.InitData();
					}
				}
				if (!Guid.TryParse(this.ddlGrade.SelectedValue, out this.GradeId))
				{
					MessageBox.ResponseScript(this, "layer.msg('当前学校没有年级')");
				}
				return;
			}
			MessageBox.ResponseScript(this, "layer.msg('学校没有设置当前学期')");
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000097D8 File Offset: 0x000079D8
		private void InitPage()
		{
			DataTable dataTable = new YunEdu.BLL.JC_GradeInfos().GetList(0, string.Format("SchoolYear='{0}' and SchoolColumnId={1}", this.modelTerm.SchoolYear, base.modelAreaUser.ColumnID), "OrderId").Tables[0];
			if (dataTable.Rows.Count == 0)
			{
				this.ddlGrade.Items.Add(new ListItem("暂无年级", ""));
				return;
			}
			this.ddlGrade.DataTextField = "GradeName";
			this.ddlGrade.DataValueField = "ID";
			this.ddlGrade.DataSource = dataTable;
			this.ddlGrade.DataBind();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x0000988C File Offset: 0x00007A8C
		private void InitData()
		{
			if (!Guid.TryParse(this.ddlGrade.SelectedValue, out this.GradeId))
			{
				MessageBox.ResponseScript(this, "layer.msg('暂无年级')");
				return;
			}
			string text = string.Format("nxwrz_dutys.ColumnId={0} and TermId='{1}' ", base.modelAreaUser.ColumnID, this.modelTerm.ID.ToString());
			if (this.bllDutyWeek.GetRecordCount(text) > 0)
			{
				text += string.Format(" AND GradeId='{0}'", this.GradeId);
				if (this.txtName.Text != "")
				{
					text += string.Format(" and Id in(select dutyId from nxwrz_duty_users a left join aspnet_Membership b on a.UserId=B.UserId  where CName like '%{0}%')", DataSecurity.FilteSQLStrAll(this.txtName.Text));
				}
				this.pnlCreat.Visible = false;
				this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("nxwrz_dutys ", text, null);
				this.AspNetPager1.PageSize = 10;
				this.gvInfo.DataSource = GetRecordByPageOrder.GetList("nxwrz_dutys ", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", text, "WeekNum", null);
				this.gvInfo.DataBind();
				return;
			}
			this.AspNetPager1.RecordCount = 0;
			this.gvInfo.DataSource = null;
			this.gvInfo.DataBind();
			this.pnlCreat.Visible = true;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000099F9 File Offset: 0x00007BF9
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00009A01 File Offset: 0x00007C01
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00009A0C File Offset: 0x00007C0C
		protected void btnCreateList_Click(object sender, EventArgs e)
		{
			DataTable dtGrade = new YunEdu.BLL.JC_GradeInfos().GetList(string.Format("SchoolColumnId={0} and SchoolYear='{1}'", base.modelAreaUser.ColumnID, this.modelTerm.SchoolYear.ToString())).Tables[0];
			try
			{
				this.CreateWeek(dtGrade, this.modelTerm.BeginDate, this.modelTerm.EndDate);
			}
			catch (Exception)
			{
				this.bllDutyWeek.DeleteAll(this.modelTerm.ID, base.modelAreaUser.ColumnID);
				throw new Exception("值周列表创建失败！");
			}
			this.InitData();
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00009ABC File Offset: 0x00007CBC
		private void CreateWeek(DataTable dtGrade, DateTime beginDate, DateTime EndDate)
		{
			if (beginDate.Date > EndDate.Date)
			{
				return;
			}
			int num = (int)EndDate.Subtract(beginDate).TotalDays;
			if (num > 366)
			{
				MessageBox.ResponseScript(this, "layer.msg('当前学期跨度过大,请检查后重试!')");
				return;
			}
			int num2 = 0;
			if (!int.TryParse(this.ddlWeek.SelectedValue, out num2))
			{
				MessageBox.ResponseScript(this, "layer.msg('值周开始星期有误')");
				return;
			}
			this._nWeek++;
			int dayOfWeek = (int)beginDate.DayOfWeek;
			DateTime dateTime = beginDate.AddDays((double)(num2 - dayOfWeek - 1));
			DateTime value = dateTime.AddDays(-6.0);
			this.modelDutyWeek.ColumnId = new int?(base.modelAreaUser.ColumnID);
			this.modelDutyWeek.ColumnPath = base.modelAreaUser.ColumnPath;
			this.modelDutyWeek.TermId = this.modelTerm.ID;
			this.modelDutyWeek.WeekNum = new int?(this._nWeek);
			this.modelDutyWeek.StartTime = new DateTime?(value);
			this.modelDutyWeek.EndTime = new DateTime?(dateTime.Date.AddHours(23.0).AddMinutes(59.0).AddSeconds(59.0));
			foreach (object obj in dtGrade.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				this.modelDutyWeek.GradeId = new Guid(dataRow["ID"].ToString());
				this.bllDutyWeek.Add(this.modelDutyWeek);
			}
			this.GetWeek(dtGrade, dateTime.AddDays(1.0), EndDate);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00009CB4 File Offset: 0x00007EB4
		public void GetWeek(DataTable dtGrade, DateTime dteStart, DateTime EndDate)
		{
			this._nWeek++;
			this.modelDutyWeek.ColumnId = new int?(base.modelAreaUser.ColumnID);
			this.modelDutyWeek.ColumnPath = base.modelAreaUser.ColumnPath;
			this.modelDutyWeek.TermId = this.modelTerm.ID;
			this.modelDutyWeek.WeekNum = new int?(this._nWeek);
			this.modelDutyWeek.StartTime = new DateTime?(dteStart);
			this.modelDutyWeek.EndTime = new DateTime?(dteStart.AddDays(6.0).Date.AddHours(23.0).AddMinutes(59.0).AddSeconds(59.0));
			foreach (object obj in dtGrade.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				this.modelDutyWeek.GradeId = new Guid(dataRow["ID"].ToString());
				this.bllDutyWeek.Add(this.modelDutyWeek);
			}
			dteStart = dteStart.AddDays(6.0);
			if (dteStart > EndDate)
			{
				Console.Read();
				return;
			}
			this.GetWeek(dtGrade, dteStart.AddDays(1.0), EndDate);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00009E54 File Offset: 0x00008054
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00009E60 File Offset: 0x00008060
		protected void btnDel_Click(object sender, EventArgs e)
		{
			if (this.bllDutyWeek.DeleteAll(this.modelTerm.ID, base.modelAreaUser.ColumnID))
			{
				MessageBox.Show(this, "删除成功!");
				this.InitData();
				return;
			}
			MessageBox.Show(this, "删除失败!");
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00009EB0 File Offset: 0x000080B0
		protected void btnSave_Click(object sender, EventArgs e)
		{
			Guid id;
			if (Guid.TryParse(this.hidDutyId.Value, out id) && this.hidUserNo.Value.Split(new char[]
			{
				','
			}).Length > 0)
			{
				if (this.bllDutyMember.Save(id, this.hidUserNo.Value, new Guid(base.UserId)))
				{
					MessageBox.ResponseScript(this, "layer.msg('添加成功')");
				}
				else
				{
					MessageBox.ResponseScript(this, "layer.msg('添加失败')");
				}
				this.InitData();
				return;
			}
			MessageBox.ResponseScript(this, "layer.msg('数据错误,请重试')");
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00009F44 File Offset: 0x00008144
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				Label label = (Label)e.Row.FindControl("lblTNames");
				DataTable dataTable = this.bllDutyMember.GetList("dutyId='" + dataRowView["ID"] + "'").Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (!string.IsNullOrEmpty(dataRow["StudentCode"].ToString()))
					{
						Label label2 = label;
						label2.Text = label2.Text + dataRow["CName"].ToString() + "(学生),";
					}
					else
					{
						Label label3 = label;
						label3.Text = label3.Text + dataRow["CName"].ToString() + ",";
					}
				}
				if (label.Text.Length > 0)
				{
					label.Text = label.Text.Substring(0, label.Text.Length - 1);
				}
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000A098 File Offset: 0x00008298
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000040 RID: 64 RVA: 0x0000A0A0 File Offset: 0x000082A0
		protected void btnImport_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder("<ul>");
			if (this.fupScore.PostedFile.FileName.Length == 0 || this.fupScore.PostedFile.ContentLength == 0)
			{
				MessageBox.ResponseScript(this, "layer.alert(\"请选择Excel文件上传!\",{icon:5})");
				return;
			}
			if (!this.fupScore.PostedFile.ContentType.Contains("application/vnd.ms-excel"))
			{
				MessageBox.ResponseScript(this, "layer.alert(\"上传文件格式不正确!请使用正确的模板\",{icon:5})");
				return;
			}
			UpLoad upLoad = new UpLoad();
			UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fupScore, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
			DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
			DateTime now = DateTime.Now;
			int num = 0;
			int num2 = 0;
			foreach (object obj in excelData.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				num++;
				int num3 = -1;
				if (!string.IsNullOrEmpty(dataRow["周次"].ToString().Trim()))
				{
					int.TryParse(dataRow["周次"].ToString().Trim(), out num3);
				}
				if (this.bllDutyWeek.GetRecordCount(string.Concat(new object[]
				{
					"GradeId='",
					this.ddlGrade.SelectedValue,
					"' AND WeekNum='",
					num3,
					"'"
				})) <= 0)
				{
					stringBuilder.Append("<li>第" + num + "行:请勿修改模板数据</li>");
				}
				else
				{
					DateTime now2 = DateTime.Now;
					if (!string.IsNullOrEmpty(dataRow["周开始时间"].ToString().Trim()))
					{
						DateTime.TryParse(dataRow["周开始时间"].ToString().Trim(), out now2);
					}
					this.modelDutyWeek = this.bllDutyWeek.GetModel(new Guid(this.ddlGrade.SelectedValue), now2);
					if (this.modelDutyWeek == null)
					{
						stringBuilder.Append("<li>第" + num + "行:请勿修改模板数据</li>");
					}
					else
					{
						DateTime now3 = DateTime.Now;
						if (!string.IsNullOrEmpty(dataRow["周结束时间"].ToString().Trim()))
						{
							DateTime.TryParse(dataRow["周结束时间"].ToString().Trim(), out now3);
						}
						this.modelDutyWeek = this.bllDutyWeek.GetModel(new Guid(this.ddlGrade.SelectedValue), now3);
						if (this.modelDutyWeek == null)
						{
							stringBuilder.Append("<li>第" + num + "行:请勿修改模板数据</li>");
						}
						else
						{
							Guid empty = Guid.Empty;
							string text = dataRow["身份证号"].ToString().Trim();
							if (!string.IsNullOrEmpty(text))
							{
								DataTable dataTable = new YunEdu.BLL.aspnet_Membership().GetList("IDCardNo='" + text + "'").Tables[0];
								if (dataTable.Rows.Count > 0)
								{
									if (this.bllDutyMember.GetRecordCount(string.Concat(new object[]
									{
										"DutyId='",
										this.modelDutyWeek.Id,
										"' AND UserId='",
										dataTable.Rows[0]["UserId"],
										"'"
									})) > 0)
									{
										stringBuilder.Append(string.Concat(new object[]
										{
											"<li>第",
											num,
											"行身份证号:",
											text,
											"已经存在第",
											this.modelDutyWeek.WeekNum,
											"周值周</li>"
										}));
									}
									else
									{
										empty = new Guid(dataTable.Rows[0]["UserId"].ToString());
										NXWRZ.Model.nxwrz_duty_users nxwrz_duty_users = new NXWRZ.Model.nxwrz_duty_users();
										nxwrz_duty_users.DutyId = this.modelDutyWeek.Id;
										nxwrz_duty_users.UserId = empty;
										nxwrz_duty_users.CreateTime = new DateTime?(now);
										nxwrz_duty_users.CreateUserId = new Guid(base.UserId);
										if (this.bllDutyMember.Add(nxwrz_duty_users))
										{
											num2++;
										}
									}
								}
								else
								{
									stringBuilder.Append(string.Concat(new object[]
									{
										"<li>第",
										num,
										"行身份证号:",
										text,
										"不存在,请检查后重试</li>"
									}));
								}
							}
							else
							{
								stringBuilder.Append("<li>第" + num + "行身份证号为空,请检查后重试</li>");
							}
						}
					}
				}
			}
			stringBuilder.Append("<li>成功导入" + num2 + "条记录。</li>");
			stringBuilder.Append("</ul>");
			this.lblmsg.Text = stringBuilder.ToString();
			this.InitData();
		}

		// Token: 0x0400003C RID: 60
		private int _nWeek;

		// Token: 0x0400003D RID: 61
		private Guid GradeId;

		// Token: 0x0400003E RID: 62
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400003F RID: 63
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000040 RID: 64
		private YunEdu.Model.JC_TermInfos modelTerm = new YunEdu.Model.JC_TermInfos();

		// Token: 0x04000041 RID: 65
		private NXWRZ.BLL.nxwrz_dutys bllDutyWeek = new NXWRZ.BLL.nxwrz_dutys();

		// Token: 0x04000042 RID: 66
		private NXWRZ.Model.nxwrz_dutys modelDutyWeek = new NXWRZ.Model.nxwrz_dutys();

		// Token: 0x04000043 RID: 67
		private NXWRZ.BLL.nxwrz_duty_users bllDutyMember = new NXWRZ.BLL.nxwrz_duty_users();

		// Token: 0x04000044 RID: 68
		protected HtmlForm form1;

		// Token: 0x04000045 RID: 69
		protected DropDownList ddlGrade;

		// Token: 0x04000046 RID: 70
		protected TextBox txtName;

		// Token: 0x04000047 RID: 71
		protected Button btnSearch;

		// Token: 0x04000048 RID: 72
		protected HtmlGenericControl pnlCreat;

		// Token: 0x04000049 RID: 73
		protected DropDownList ddlWeek;

		// Token: 0x0400004A RID: 74
		protected Button btnCreateList;

		// Token: 0x0400004B RID: 75
		protected Button btnImport;

		// Token: 0x0400004C RID: 76
		protected HtmlInputButton btnFileImport;

		// Token: 0x0400004D RID: 77
		protected FileUpload fupScore;

		// Token: 0x0400004E RID: 78
		protected GridView gvInfo;

		// Token: 0x0400004F RID: 79
		protected Panel pnlPage;

		// Token: 0x04000050 RID: 80
		protected AspNetPager AspNetPager1;

		// Token: 0x04000051 RID: 81
		protected HiddenField hidDutyId;

		// Token: 0x04000052 RID: 82
		protected HiddenField hidUserNo;

		// Token: 0x04000053 RID: 83
		protected Button btnSave;

		// Token: 0x04000054 RID: 84
		protected Button btnDel;

		// Token: 0x04000055 RID: 85
		protected Label lblmsg;
	}
}
