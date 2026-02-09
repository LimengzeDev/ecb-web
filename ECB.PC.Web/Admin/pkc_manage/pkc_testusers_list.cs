using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ICSharpCode.SharpZipLib.Zip;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.Admin.pkc_manage
{
	// Token: 0x020000C1 RID: 193
	public class pkc_testusers_list : AdminCommonJC
	{
		// Token: 0x06000581 RID: 1409 RVA: 0x00088074 File Offset: 0x00086274
		protected void Page_Load(object sender, EventArgs e)
		{
			this.GetArea();
			bool flag = base.Request.QueryString["id"] != null;
			if (flag)
			{
				this.id = base.Request.QueryString["id"].ToString();
				this.tp = base.Request.QueryString["tp"].ToString();
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				this.InitControls();
				this.BindData();
				int count = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and SeatNumber is null and PropertyCode=" + 1.ToString(), null);
				int count2 = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and SeatNumber is null and PropertyCode=" + 2.ToString(), null);
			}
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x0008815C File Offset: 0x0008635C
		protected void btnBack_Click(object sender, EventArgs e)
		{
			string text = this.tp;
			string a = text;
			if (!(a == "users"))
			{
				if (!(a == "pkc"))
				{
					if (a == "headmaster")
					{
						base.Response.Redirect("pkc_headmaster_search.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
					}
				}
				else
				{
					base.Response.Redirect("pkc_tests_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				}
			}
			else
			{
				base.Response.Redirect("pkc_tests_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
			}
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00088228 File Offset: 0x00086428
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = string.Empty;
			string text2 = string.Empty;
			bool flag = base.Request.QueryString["id"] != null;
			if (flag)
			{
				stringBuilder.Append("TestId='" + base.Request.QueryString["id"].ToString() + "'");
				bool flag2 = !string.IsNullOrEmpty(this.hidChildSchool.Value);
				if (flag2)
				{
					this.modelArea = this.bllArea.GetModel(int.Parse(this.hidChildSchool.Value));
				}
				else
				{
					bool flag3 = !string.IsNullOrEmpty(this.hidSchoolId.Value);
					if (flag3)
					{
						this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
					}
				}
				bool flag4 = this.modelArea != null && this.modelArea.ColumnID != 0;
				if (flag4)
				{
					text = this.modelArea.ColumnID.ToString();
					text2 = this.modelArea.ColumnPath;
					stringBuilder.Append(string.Concat(new string[]
					{
						" and (b.ColumnId=",
						text,
						" or b.ColumnPath like '",
						text2,
						"|%')"
					}));
				}
				bool flag5 = !string.IsNullOrEmpty(this.hidGradeId.Value);
				if (flag5)
				{
					bool flag6 = stringBuilder.Length > 0;
					if (flag6)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.Append(" b.GradeId='" + this.hidGradeId.Value + "'");
				}
				bool flag7 = this.tp == "headmaster";
				if (flag7)
				{
					string modelField = GetRecordByPageOrder.GetModelField("JC_ClassInfos", "ID", string.Concat(new string[]
					{
						"SchoolId='",
						base.modelAreaUser.ColumnID.ToString(),
						"'and TeacherNo='",
						base.UserName,
						"'"
					}));
					bool flag8 = stringBuilder.Length > 0;
					if (flag8)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.Append(" b.ClassId='" + modelField + "'");
				}
				bool flag9 = !string.IsNullOrEmpty(this.hidClassId.Value);
				if (flag9)
				{
					bool flag10 = stringBuilder.Length > 0;
					if (flag10)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.Append(" b.ClassId='" + this.hidClassId.Value + "'");
				}
				bool flag11 = !string.IsNullOrEmpty(this.ddlRoom.SelectedValue) && !this.ddlRoom.SelectedValue.ToString().Equals("0");
				if (flag11)
				{
					bool flag12 = stringBuilder.Length > 0;
					if (flag12)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.Append(" a.RoomId='" + this.ddlRoom.SelectedValue.ToString() + "'");
				}
				bool flag13 = !string.IsNullOrEmpty(this.dorpShowSize.SelectedValue) && !this.dorpShowSize.SelectedValue.ToString().Equals("0");
				if (flag13)
				{
					this.AspNetPager1.PageSize = int.Parse(this.dorpShowSize.SelectedValue);
				}
				bool flag14 = !string.IsNullOrEmpty(this.ddlPropertyCode.SelectedValue) && !this.ddlPropertyCode.SelectedValue.ToString().Equals("0");
				if (flag14)
				{
					bool flag15 = stringBuilder.Length > 0;
					if (flag15)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.Append(" a.PropertyCode='" + this.ddlPropertyCode.SelectedValue.ToString() + "'");
				}
				bool flag16 = !string.IsNullOrEmpty(this.dropType.SelectedValue) && !this.dropType.SelectedValue.ToString().Equals("0");
				if (flag16)
				{
					bool flag17 = stringBuilder.Length > 0;
					if (flag17)
					{
						stringBuilder.Append(" and ");
					}
					string text3 = StringPlus.Filter(this.inputName.Text, "html");
					string selectedValue = this.dropType.SelectedValue;
					string a = selectedValue;
					if (!(a == "1"))
					{
						if (a == "2")
						{
							stringBuilder.Append(" b.StudentCode like '%" + this.inputName.Text + "%'");
						}
					}
					else
					{
						stringBuilder.Append(" b.StudentName like '%" + this.inputName.Text + "%'");
					}
				}
			}
			else
			{
				stringBuilder.Append("1<>1");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x00088734 File Offset: 0x00086934
		private void BindData()
		{
			this.strWhere = this.GetWhere();
			DataTable dataTable = new DataTable();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("PKC_TestUsers a left join JC_StudentInfos b on a.UserId=b.ID", this.strWhere, null);
			this.modeltests = this.blltests.GetModel(new Guid(this.id));
			dataTable.Columns.Add("TestUserId");
			dataTable.Columns.Add("StudentName");
			dataTable.Columns.Add("StudentCode");
			dataTable.Columns.Add("PropertyName");
			dataTable.Columns.Add("ClassName");
			dataTable.Columns.Add("TestTitle");
			dataTable.Columns.Add("TicketNumber");
			dataTable.Columns.Add("RoomNum");
			dataTable.Columns.Add("SeatNumber");
			dataTable.Columns.Add("RoomLocation");
			dataTable.Columns.Add("AbilityValue");
			foreach (object obj in GetRecordByPageOrder.GetList("PKC_TestUsers a left join JC_StudentInfos b on a.UserId=b.ID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.ColumnId,b.ColumnPath,b.GradeID,b.ClassID", this.strWhere, " TicketNumber asc,AbilityValue desc ", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2["TestTitle"] = this.modeltests.TestTitle;
				dataRow2["TicketNumber"] = dataRow["TicketNumber"].ToString();
				dataRow2["TestUserId"] = dataRow["TestUserId"].ToString();
				dataRow2["SeatNumber"] = dataRow["SeatNumber"].ToString();
				dataRow2["AbilityValue"] = dataRow["AbilityValue"].ToString();
				bool flag = !string.IsNullOrEmpty(dataRow["PropertyCode"].ToString());
				if (flag)
				{
					dataRow2["PropertyName"] = GetRecordByPageOrder.GetModelField("Site_Dictionary", "DictText", "DictTypeId=48 and DictValue=" + dataRow["PropertyCode"].ToString());
				}
				this.modelrooms = this.bllrooms.GetModel(new Guid(dataRow["RoomId"].ToString()));
				bool flag2 = this.modelrooms != null;
				if (flag2)
				{
					dataRow2["RoomNum"] = this.modelrooms.RoomNum;
					dataRow2["RoomLocation"] = this.modelrooms.RoomLocation;
				}
				this.modelstudentinfos = this.bllstudentinfos.GetModel(new Guid(dataRow["UserId"].ToString()));
				dataRow2["StudentName"] = this.modelstudentinfos.StudentName;
				dataRow2["StudentCode"] = this.modelstudentinfos.StudentCode;
				this.modelJC_GradeInfos = this.bllJC_GradeInfos.GetModel(this.modelstudentinfos.GradeID);
				this.modelJC_ClassInfos = this.bllJC_ClassInfos.GetModel(this.modelstudentinfos.ClassID);
				dataRow2["ClassName"] = this.modelJC_ClassInfos.ClassName;
				dataTable.Rows.Add(dataRow2);
			}
			string text = this.tp;
			string a = text;
			if (!(a == "users"))
			{
				if (!(a == "pkc"))
				{
					if (a == "headmaster")
					{
						this.pnlclass.Visible = false;
						this.pnlButtons.Visible = false;
						this.pnlHeadmaster.Visible = true;
						this.gvTestUsersList.Columns[10].Visible = false;
					}
				}
				else
				{
					this.spnMessage.Visible = true;
					this.btnImport.Visible = false;
					this.btnDel.Visible = false;
					this.gvTestUsersList.Columns[10].Visible = false;
				}
			}
			else
			{
				this.pnlroom.Visible = false;
				this.pnlAbility.Visible = false;
				this.btnPKC.Visible = false;
				this.pnlExpor.Visible = false;
				this.gvTestUsersList.Columns[9].Visible = false;
				this.gvTestUsersList.Columns[5].Visible = false;
				this.gvTestUsersList.Columns[6].Visible = false;
				this.gvTestUsersList.Columns[7].Visible = false;
				this.gvTestUsersList.Columns[8].Visible = false;
			}
			this.gvTestUsersList.DataSource = dataTable;
			this.gvTestUsersList.DataBind();
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x00088C70 File Offset: 0x00086E70
		private void BindGradeInfos(string schoolid, string selectedValue = "")
		{
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			DataSet dataSet = new DataSet();
			bool flag = base.RoleLevel.Contains(4.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(1.ToString());
			if (flag)
			{
				dataSet = new YunEdu.BLL.JC_GradeInfos().GetGradeBySchoolYear(schoolid, base.ModelTermInfos(schoolid).SchoolYear);
			}
			else
			{
				bool flag2 = base.RoleLevel.Contains(6.ToString());
				if (flag2)
				{
					dataSet = new YunEdu.BLL.JC_Subjects().GetTeachGrade(int.Parse(schoolid), base.UserName);
				}
				else
				{
					bool flag3 = base.RoleLevel.Contains(8.ToString());
					if (flag3)
					{
						string text = base.UserName;
						text = text.Substring(0, text.Length - 1);
						YunEdu.Model.JC_StudentInfos modelByUserName = new YunEdu.BLL.JC_StudentInfos().GetModelByUserName(text);
						bool flag4 = modelByUserName != null;
						if (flag4)
						{
							selectedValue = modelByUserName.GradeID.ToString();
							dataSet = jc_GradeInfos.GetList("ID='" + modelByUserName.GradeID.ToString() + "'");
						}
					}
					else
					{
						bool flag5 = base.RoleLevel.Contains(7.ToString());
						if (flag5)
						{
							YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(base.UserId));
							bool flag6 = model != null;
							if (flag6)
							{
								selectedValue = model.GradeID.ToString();
								dataSet = jc_GradeInfos.GetList("ID='" + model.GradeID.ToString() + "'");
							}
						}
						else
						{
							dataSet = new YunEdu.BLL.JC_GradeInfos().GetGradeBySchoolYear(schoolid, base.ModelTermInfos(schoolid).SchoolYear);
						}
					}
				}
			}
			bool flag7 = dataSet != null && dataSet.Tables.Count > 0;
			if (flag7)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dataSet.Tables[0], "", "GradeName", "ID", "请选择", "");
				bool flag8 = !string.IsNullOrEmpty(selectedValue);
				if (flag8)
				{
					this.ddlGrade.SelectedValue = selectedValue;
					this.hidGradeId.Value = selectedValue;
					this.BindClassInfos(new Guid(selectedValue), this.hidClassId.Value);
				}
			}
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x00088F0C File Offset: 0x0008710C
		private void BindClassInfos(Guid gradeId, string selectedValue = "")
		{
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
			DataSet dataSet = new DataSet();
			bool flag = base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(4.ToString());
			if (flag)
			{
				dataSet = jc_ClassInfos.GetList(0, string.Format("GradeId='{0}'", gradeId.ToString()), "OrderId");
			}
			else
			{
				bool flag2 = base.RoleLevel.Contains(6.ToString());
				if (flag2)
				{
					dataSet = new YunEdu.BLL.JC_Subjects().GetTeachClass(base.modelAreaUser.ColumnID, base.UserName, gradeId.ToString());
				}
				else
				{
					bool flag3 = base.RoleLevel.Contains(8.ToString());
					if (flag3)
					{
						string text = base.UserName;
						text = text.Substring(0, text.Length - 1);
						YunEdu.Model.JC_StudentInfos modelByUserName = new YunEdu.BLL.JC_StudentInfos().GetModelByUserName(text);
						bool flag4 = modelByUserName != null;
						if (flag4)
						{
							selectedValue = modelByUserName.ClassID.ToString();
							dataSet = jc_ClassInfos.GetList("ID='" + modelByUserName.ClassID.ToString() + "'", "*", "OrderId");
						}
					}
					else
					{
						bool flag5 = base.RoleLevel.Contains(7.ToString());
						if (flag5)
						{
							YunEdu.Model.JC_StudentInfos modelByUserName2 = new YunEdu.BLL.JC_StudentInfos().GetModelByUserName(base.UserName);
							bool flag6 = modelByUserName2 != null;
							if (flag6)
							{
								selectedValue = modelByUserName2.ClassID.ToString();
								dataSet = jc_ClassInfos.GetList("ID='" + modelByUserName2.ClassID.ToString() + "'", "*", "OrderId");
							}
						}
						else
						{
							dataSet = jc_ClassInfos.GetList(0, string.Format("GradeId='{0}'", gradeId.ToString()), "OrderId");
						}
					}
				}
			}
			bool flag7 = dataSet != null && dataSet.Tables.Count > 0;
			if (flag7)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlClass, dataSet.Tables[0], "", "ClassName", "ID", "请选择", "");
				bool flag8 = !string.IsNullOrEmpty(selectedValue);
				if (flag8)
				{
					this.hidClassId.Value = selectedValue;
					this.ddlClass.SelectedValue = selectedValue;
				}
			}
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x000891CC File Offset: 0x000873CC
		private void GetArea()
		{
			bool flag = !base.IsPostBack;
			string columnPath;
			if (flag)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else
			{
				bool flag2 = string.IsNullOrEmpty(this.hidSchoolId.Value);
				if (flag2)
				{
					columnPath = base.modelAreaUser.ColumnPath;
					this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
				}
				else
				{
					this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
					bool flag3 = this.modelArea == null;
					if (flag3)
					{
						return;
					}
					columnPath = this.modelArea.ColumnPath;
				}
			}
			bool flag4 = string.IsNullOrEmpty(columnPath);
			if (!flag4)
			{
				string[] array = columnPath.Split(new char[]
				{
					'|'
				});
				this.bllArea.BindAreaDropDown(this.S1, "", base.IsPostBack, "", "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, "", base.IsPostBack, "", "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S3, "", base.IsPostBack, "", "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, "", base.IsPostBack, "", "请选择市", "", false);
				GetRecordByPageOrder.BindDropDownList(this.ddlGrade, null, "", "GradeName", "ID", "请选择年级", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlClass, null, "", "ClassName", "ID", "请选择班级", "");
				switch (array.Length)
				{
				case 1:
					this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", false);
					break;
				case 2:
					this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
					this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", false);
					break;
				case 3:
					this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
					this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
					this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, "", "请选择学校", "", false);
					break;
				case 4:
				{
					this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
					this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
					this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
					bool flag5 = !base.IsPostBack;
					if (flag5)
					{
						this.pnlSchool.Visible = false;
					}
					this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", false);
					bool flag6 = this.ddlChildSchool.Items.Count > 1;
					if (flag6)
					{
						this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
						bool flag7 = !string.IsNullOrEmpty(this.hidChildSchool.Value);
						if (flag7)
						{
							this.ddlChildSchool.SelectedValue = this.hidChildSchool.Value;
						}
					}
					this.BindGradeInfos(array[3], this.hidGradeId.Value);
					break;
				}
				case 5:
				{
					this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
					this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
					this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
					this.pnlSchool.Visible = false;
					this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
					this.BindGradeInfos(array[4], this.hidGradeId.Value);
					bool flag8 = !base.IsPostBack;
					if (flag8)
					{
						this.pnlSchool.Visible = false;
					}
					break;
				}
				}
			}
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x00089770 File Offset: 0x00087970
		private void InitControls()
		{
			GetRecordByPageOrder.BindColumnList("PKC_Rooms", "RoomId,RoomNum", "RoomNum", "RoomId", "TestId='" + this.id + "'", "RoomNum asc", this.ddlRoom, "0", true, "请选择");
			this.modeltests = this.blltests.GetModel(new Guid(this.id));
			GetRecordByPageOrder.BindColumnList("JC_Tests", "DISTINCT TOP 10  ID,TestName,CreateDate", "TestName", "ID", "GradeID='" + this.modeltests.GradeId.ToString() + "'", "CreateDate desc", this.ddlTests, "0", true, "选择考试");
			DataTable dt = this.bllDictionary.GetList("DictTypeId=48").Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlPropertyCode, dt, 48, "请选择", "");
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0008986E File Offset: 0x00087A6E
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x0008986E File Offset: 0x00087A6E
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00089878 File Offset: 0x00087A78
		protected void btnDelete_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			foreach (object obj in this.gvTestUsersList.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				bool flag = checkBox != null;
				if (flag)
				{
					bool @checked = checkBox.Checked;
					if (@checked)
					{
						num2++;
						bool flag2 = !this.blltestusers.Delete(new Guid(this.gvTestUsersList.DataKeys[gridViewRow.RowIndex][0].ToString()));
						if (flag2)
						{
							num++;
						}
					}
				}
			}
			bool flag3 = num2 == 0;
			if (flag3)
			{
				MessageBox.Show(this, "请选择要删除的记录！");
			}
			else
			{
				bool flag4 = num == 0;
				if (flag4)
				{
					MessageBox.Show(this, "删除成功！");
				}
				else
				{
					MessageBox.Show(this, "删除失败！");
				}
				this.BindData();
			}
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x0008999C File Offset: 0x00087B9C
		protected void btnDelAll_Click(object sender, EventArgs e)
		{
			bool flag = this.blltestusers.DeleteByTestId(new Guid(this.id));
			if (flag)
			{
				MessageBox.Show(this, "删除成功！");
			}
			else
			{
				MessageBox.Show(this, "删除失败！");
			}
			this.BindData();
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x000899EC File Offset: 0x00087BEC
		private string GetWhereStudent()
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.modeltests = this.blltests.GetModel(new Guid(this.id));
			string text = this.modeltests.ColumnId.ToString();
			string columnPath = this.modeltests.ColumnPath;
			string text2 = this.modeltests.TermId.ToString();
			string text3 = this.modeltests.GradeId.ToString();
			string text4 = this.modeltests.ClassId.ToString();
			string text5 = this.modeltests.PropertyCode.ToString();
			bool flag = !text3.Equals("00000000-0000-0000-0000-000000000000");
			if (flag)
			{
				bool flag2 = stringBuilder.Length > 0;
				if (flag2)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append("GradeId='" + text3 + "'");
			}
			bool flag3 = text5 == "1" || text5 == "2";
			if (flag3)
			{
				bool flag4 = stringBuilder.Length > 0;
				if (flag4)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append("ClassPropertyCode='" + text5 + "'");
			}
			bool flag5 = string.IsNullOrEmpty(stringBuilder.ToString());
			if (flag5)
			{
				stringBuilder.Append("1<>1");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x00089B7C File Offset: 0x00087D7C
		protected void btnImport_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			string whereStudent = this.GetWhereStudent();
			foreach (object obj in GetRecordByPageOrder.GetListByVW("JC_ClassInfos", 0, "*", whereStudent, "ClassPropertyCode asc", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					foreach (object obj2 in GetRecordByPageOrder.GetListByVW("JC_StudentInfos", 0, "*", "ClassID='" + dataRow["ID"].ToString() + "'", "CreateDate desc", null).Tables[0].Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						this.modelstudentinfos = this.bllstudentinfos.GetModel(new Guid(dataRow2["ID"].ToString()));
						bool flag = this.modelstudentinfos != null;
						if (flag)
						{
							int count = GetRecordByPageOrder.GetCount("PKC_TestUsers", string.Concat(new string[]
							{
								"TestId='",
								this.id,
								"' and UserId='",
								dataRow2["ID"].ToString(),
								"'"
							}), null);
							bool flag2 = count == 0;
							if (flag2)
							{
								this.modeltestusers = new YunEdu.Model.PKC_TestUsers();
								this.modeltestusers.TestId = this.modeltests.TestId;
								this.modeltestusers.UserId = this.modelstudentinfos.ID;
								this.modeltestusers.MyClassId = this.modelstudentinfos.ClassID;
								this.modeltestusers.PropertyCode = dataRow["ClassPropertyCode"].ToString();
								int value = 0;
								this.modeltestusers.AbilityValue = new decimal?(value);
								bool flag3 = !this.blltestusers.Add(this.modeltestusers);
								if (flag3)
								{
									num++;
								}
								else
								{
									num2++;
								}
							}
						}
					}
				}
				catch (Exception)
				{
				}
			}
			bool flag4 = num2 == 0 && GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' ", null) == 0;
			if (flag4)
			{
				MessageBox.Show(this, "未导入考生，请前往学生管理查看当前考试的年级是否存在学生！");
			}
			else
			{
				bool flag5 = num2 == 0 && GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' ", null) > 0;
				if (flag5)
				{
					MessageBox.Show(this, "已经存在考生！请进入第4步：考场管理");
				}
				else
				{
					bool flag6 = num == 0;
					if (flag6)
					{
						this.BindData();
						MessageBox.Show(this, "导入成功！请进入第4步：考场管理");
					}
					else
					{
						MessageBox.Show(this, "导入失败！");
					}
				}
			}
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x00089EC8 File Offset: 0x000880C8
		protected void btnPKC_Click(object sender, EventArgs e)
		{
			int count = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "'", null);
			int num = 0;
			foreach (object obj in GetRecordByPageOrder.GetListByVW("PKC_Rooms", 0, "RoomLayout", "TestId='" + this.id + "'and IsEnabled = 1", "RoomNum asc", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					string text = dataRow["RoomLayout"].ToString();
					string[] array = text.Split(new char[]
					{
						'|'
					});
					int[] array2 = new int[array.Length];
					for (int i = 0; i < array.Length; i++)
					{
						array2[i] = Convert.ToInt32(array[i]);
					}
					for (int j = 0; j < array2.Length; j++)
					{
						num += array2[j];
					}
				}
				catch (Exception)
				{
				}
			}
			bool flag = count <= num;
			if (flag)
			{
				bool flag2 = this.id != null;
				if (flag2)
				{
					this.PaiKaoChang(this.id);
					this.BindData();
				}
			}
			else
			{
				MessageBox.Show(this, "考场座位总数小于考试人数，缺少" + (count - num).ToString() + "个座位！");
			}
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x0008A06C File Offset: 0x0008826C
		private void PaiKaoChang(string _id)
		{
			this.modeltests = this.blltests.GetModel(new Guid(_id));
			string testTitle = this.modeltests.TestTitle;
			Guid guid = this.modeltests.GradeId;
			string text = guid.ToString();
			DateTime now = DateTime.Now;
			bool flag = false;
			DataSet listByVW = GetRecordByPageOrder.GetListByVW("PKC_Rooms", 0, "RoomId,RoomType,RoomLayout", "TestId='" + _id + "' and IsEnabled = 1", " RoomNum", null);
			foreach (object obj in listByVW.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				bool flag2 = flag;
				if (flag2)
				{
					break;
				}
				string text2 = dataRow["RoomLayout"].ToString();
				string a = "s";
				bool flag3 = (int)dataRow["RoomType"] == 1;
				if (flag3)
				{
					a = "s";
				}
				bool flag4 = (int)dataRow["RoomType"] == 2;
				if (flag4)
				{
					a = "c";
				}
				string[] array = text2.Split(new char[]
				{
					'|'
				});
				int[] array2 = new int[array.Length];
				int num = 0;
				for (int i = 0; i < array.Length; i++)
				{
					array2[i] = Convert.ToInt32(array[i]);
				}
				for (int j = 0; j < array.Length; j++)
				{
					bool flag5 = num < array2[j];
					if (flag5)
					{
						num = array2[j];
					}
				}
				string text3 = dataRow["RoomId"].ToString();
				string str = "'";
				guid = default(Guid);
				string text4 = str + guid.ToString() + "'";
				this.modelrooms = this.bllrooms.GetModel(new Guid(text3));
				this.modelrooms.IsUsing = true;
				this.bllrooms.Update(this.modelrooms);
				DataSet model = GetRecordByPageOrder.GetModel("PKC_TestUsers", "UserId", "TestId='" + _id + "'and isnull(TicketNumber,'')<>''", null);
				bool flag6 = a == "s";
				if (flag6)
				{
					flag = this.PaiKaoChangS(array.Length, num, text3, now, flag);
				}
				else
				{
					flag = this.PaiKaoChangC(array.Length, num, array2, text3, now, flag);
				}
			}
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x0008A314 File Offset: 0x00088514
		public bool PaiKaoChangC(int MaxColum, int MaxRow, int[] a, string roomid, DateTime createTime, bool IsOver)
		{
			int num = 1;
			bool flag = false;
			string text = string.Empty;
			string[,] array = new string[MaxRow * MaxColum, 3];
			for (int i = 0; i < MaxColum; i++)
			{
				bool flag2 = flag;
				if (flag2)
				{
					break;
				}
				bool flag3 = i == 0;
				if (flag3)
				{
					DataSet listByVW = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
					{
						"TestId='",
						this.id,
						"' and UserId not in(",
						text,
						") and isnull(TicketNumber,'')=''"
					}), "AbilityValue desc", null);
					bool flag4 = listByVW != null && listByVW.Tables.Count != 0 && listByVW.Tables[0].Rows.Count != 0;
					if (!flag4)
					{
						bool result;
						IsOver = (result = true);
						return result;
					}
					array[0, 0] = listByVW.Tables[0].Rows[0]["MyClassId"].ToString();
					array[0, 1] = listByVW.Tables[0].Rows[0]["UserId"].ToString();
					array[0, 2] = num.ToString();
					num++;
					text = text + ",'" + array[0, 1] + "'";
					for (int j = 1; j < MaxRow; j++)
					{
						bool flag5 = j < a[i];
						if (flag5)
						{
							DataSet listByVW2 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
							{
								"TestId='",
								this.id,
								"' and MyClassId<>'",
								array[j - 1, 0],
								"' and UserId not in(",
								text,
								") and isnull(TicketNumber,'')=''"
							}), "AbilityValue desc", null);
							bool flag6 = listByVW2 != null && listByVW2.Tables.Count != 0 && listByVW2.Tables[0].Rows.Count != 0;
							if (flag6)
							{
								array[j, 0] = listByVW2.Tables[0].Rows[0]["MyClassId"].ToString();
								array[j, 1] = listByVW2.Tables[0].Rows[0]["UserId"].ToString();
								array[j, 2] = num.ToString();
								text = text + ",'" + array[j, 1] + "'";
								num++;
							}
							else
							{
								DataSet listByVW3 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
								{
									"TestId='",
									this.id,
									"' and UserId not in(",
									text,
									") and isnull(TicketNumber,'')=''"
								}), "AbilityValue desc", null);
								bool flag7 = listByVW3 != null && listByVW3.Tables.Count != 0 && listByVW3.Tables[0].Rows.Count != 0;
								if (!flag7)
								{
									flag = true;
									IsOver = true;
									break;
								}
								array[j, 0] = listByVW3.Tables[0].Rows[0]["MyyClassId"].ToString();
								array[j, 1] = listByVW3.Tables[0].Rows[0]["UserId"].ToString();
								array[j, 2] = num.ToString();
								text = text + ",'" + array[j, 1] + "'";
								num++;
							}
						}
						else
						{
							array[j, 0] = (0.ToString() ?? "");
							array[j, 1] = (0.ToString() ?? "");
							array[j, 2] = (0.ToString() ?? "");
						}
					}
				}
				else
				{
					bool flag8 = i % 2 != 0;
					if (flag8)
					{
						int k = i * MaxRow;
						int num2 = 1;
						while (k < (i + 1) * MaxRow)
						{
							bool flag9 = k - i * MaxRow >= MaxRow - a[i];
							if (flag9)
							{
								bool flag10 = array[k - 1, 0] == "0" && array[k - num2, 0] == "0";
								DataSet listByVW4;
								if (flag10)
								{
									listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
									{
										"TestId='",
										this.id,
										"' and UserId not in(",
										text,
										") and isnull(TicketNumber,'')=''"
									}), "AbilityValue desc", null);
								}
								else
								{
									bool flag11 = array[k - 1, 0] == "0";
									if (flag11)
									{
										listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
										{
											"TestId='",
											this.id,
											"' and MyClassId <>'",
											array[k - num2, 0],
											"' and UserId not in(",
											text,
											") and isnull(TicketNumber,'')=''"
										}), "AbilityValue desc", null);
									}
									else
									{
										bool flag12 = array[k - num2, 0] == "0";
										if (flag12)
										{
											listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
											{
												"TestId='",
												this.id,
												"' and MyClassId <>'",
												array[k - 1, 0],
												"' and UserId not in(",
												text,
												") and isnull(TicketNumber,'')=''"
											}), "AbilityValue desc", null);
										}
										else
										{
											listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
											{
												"TestId='",
												this.id,
												"' and MyClassId not in('",
												array[k - 1, 0],
												"','",
												array[k - num2, 0],
												"') and UserId not in(",
												text,
												") and isnull(TicketNumber,'')=''"
											}), "AbilityValue desc", null);
										}
									}
								}
								bool flag13 = listByVW4 != null && listByVW4.Tables.Count != 0 && listByVW4.Tables[0].Rows.Count != 0;
								if (flag13)
								{
									array[k, 0] = listByVW4.Tables[0].Rows[0]["MyClassId"].ToString();
									array[k, 1] = listByVW4.Tables[0].Rows[0]["UserId"].ToString();
									array[k, 2] = num.ToString();
									num++;
									text = text + ",'" + array[k, 1] + "'";
								}
								else
								{
									DataSet listByVW5 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
									{
										"TestId='",
										this.id,
										"' and UserId not in(",
										text,
										") and isnull(TicketNumber,'')=''"
									}), "AbilityValue desc", null);
									bool flag14 = listByVW5 != null && listByVW5.Tables.Count != 0 && listByVW5.Tables[0].Rows.Count != 0;
									if (!flag14)
									{
										flag = true;
										IsOver = true;
										break;
									}
									array[k, 0] = listByVW5.Tables[0].Rows[0]["MyClassId"].ToString();
									array[k, 1] = listByVW5.Tables[0].Rows[0]["UserId"].ToString();
									array[k, 2] = num.ToString();
									text = text + ",'" + array[k, 1] + "'";
									num++;
								}
							}
							else
							{
								array[k, 0] = (0.ToString() ?? "");
								array[k, 1] = (0.ToString() ?? "");
								array[k, 2] = (0.ToString() ?? "");
							}
							k++;
							num2 += 2;
						}
					}
					else
					{
						int l = i * MaxRow;
						int num3 = 1;
						while (l < (i + 1) * MaxRow)
						{
							bool flag15 = l - i * MaxRow < a[i];
							if (flag15)
							{
								bool flag16 = array[l - 1, 0] == "0" && array[l - num3, 0] == "0";
								DataSet listByVW6;
								if (flag16)
								{
									listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
									{
										"TestId='",
										this.id,
										"' and UserId not in(",
										text,
										") and isnull(TicketNumber,'')=''"
									}), "AbilityValue desc", null);
								}
								else
								{
									bool flag17 = array[l - 1, 0] == "0";
									if (flag17)
									{
										listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
										{
											"TestId='",
											this.id,
											"' and MyClassId <>'",
											array[l - num3, 0],
											"' and UserId not in(",
											text,
											") and isnull(TicketNumber,'')=''"
										}), "AbilityValue desc", null);
									}
									else
									{
										bool flag18 = array[l - num3, 0] == "0";
										if (flag18)
										{
											listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
											{
												"TestId='",
												this.id,
												"' and MyClassId <>'",
												array[l - 1, 0],
												"' and UserId not in(",
												text,
												") and isnull(TicketNumber,'')=''"
											}), "AbilityValue desc", null);
										}
										else
										{
											listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
											{
												"TestId='",
												this.id,
												"' and MyClassId not in('",
												array[l - 1, 0],
												"','",
												array[l - num3, 0],
												"') and UserId not in(",
												text,
												") and isnull(TicketNumber,'')=''"
											}), "AbilityValue desc", null);
										}
									}
								}
								bool flag19 = listByVW6.Tables[0].Rows.Count != 0;
								if (flag19)
								{
									array[l, 0] = listByVW6.Tables[0].Rows[0]["MyClassId"].ToString();
									array[l, 1] = listByVW6.Tables[0].Rows[0]["UserId"].ToString();
									array[l, 2] = num.ToString();
									text = text + ",'" + array[l, 1] + "'";
									num++;
								}
								else
								{
									DataSet listByVW7 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
									{
										"TestId='",
										this.id,
										"' and UserId not in(",
										text,
										") and isnull(TicketNumber,'')=''"
									}), "AbilityValue desc", null);
									bool flag20 = listByVW7.Tables[0].Rows.Count != 0;
									if (!flag20)
									{
										flag = true;
										IsOver = true;
										break;
									}
									array[l, 0] = listByVW7.Tables[0].Rows[0]["MyClassId"].ToString();
									array[l, 1] = listByVW7.Tables[0].Rows[0]["UserId"].ToString();
									array[l, 2] = num.ToString();
									text = text + ",'" + array[l, 1] + "'";
									num++;
								}
							}
							else
							{
								array[l, 0] = (0.ToString() ?? "");
								array[l, 1] = (0.ToString() ?? "");
								array[l, 2] = (0.ToString() ?? "");
							}
							l++;
							num3 += 2;
						}
					}
				}
			}
			for (int m = 0; m < MaxColum * MaxRow; m++)
			{
				bool flag21 = array[m, 0] != null;
				if (!flag21)
				{
					bool result;
					IsOver = (result = true);
					return result;
				}
				bool flag22 = array[m, 1].ToString() != "0";
				if (flag22)
				{
					string g = GetRecordByPageOrder.GetModelField("PKC_TestUsers", "TestUserId", string.Concat(new string[]
					{
						"TestId='",
						this.id,
						"'and UserId='",
						array[m, 1],
						"'"
					})).ToString();
					bool flag23 = this.ticketNum > 10000;
					string str;
					if (flag23)
					{
						str = this.ticketNum.ToString();
					}
					else
					{
						str = this.ticketNum.ToString().PadLeft(5, '0');
					}
					this.modeltestusers = this.blltestusers.GetModel(new Guid(g));
					this.modeltestusers.SeatNumber = new int?(int.Parse(array[m, 2]));
					this.modeltestusers.RoomId = new Guid(roomid);
					this.modeltestusers.CreateTime = new DateTime?(createTime);
					this.modeltestusers.TicketNumber = DateTime.Parse(this.modeltests.TestStartDate.ToString()).ToString("yyyyMMdd") + str;
					this.ticketNum++;
					this.blltestusers.Update(this.modeltestusers);
				}
			}
			return IsOver;
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x0008B204 File Offset: 0x00089404
		public bool PaiKaoChangS(int MaxColum, int MaxRow, string roomid, DateTime createTime, bool IsOver)
		{
			int num = 1;
			bool flag = false;
			string text = string.Empty;
			string[,] array = new string[MaxRow * MaxColum, 3];
			for (int i = 0; i < MaxRow; i++)
			{
				bool flag2 = flag;
				if (flag2)
				{
					break;
				}
				bool flag3 = i == 0;
				if (flag3)
				{
					DataSet listByVW = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
					{
						"TestId='",
						this.id,
						"' and UserId not in(",
						text,
						") and isnull(TicketNumber,'')=''"
					}), "AbilityValue desc", null);
					bool flag4 = listByVW != null && listByVW.Tables.Count != 0 && listByVW.Tables[0].Rows.Count != 0;
					if (!flag4)
					{
						bool result;
						IsOver = (result = true);
						return result;
					}
					array[0, 0] = listByVW.Tables[0].Rows[0]["MyClassId"].ToString();
					array[0, 1] = listByVW.Tables[0].Rows[0]["UserId"].ToString();
					array[0, 2] = (num.ToString() ?? "");
					text = text + ",'" + array[0, 1] + "'";
					num++;
					for (int j = 1; j < MaxColum; j++)
					{
						DataSet listByVW2 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
						{
							"TestId='",
							this.id,
							"' and MyClassId<>'",
							array[j - 1, 0],
							"' and UserId not in(",
							text,
							")  and isnull(TicketNumber,'')=''"
						}), "AbilityValue desc", null);
						bool flag5 = listByVW2 != null && listByVW2.Tables.Count != 0 && listByVW2.Tables[0].Rows.Count != 0;
						if (flag5)
						{
							array[j, 0] = listByVW2.Tables[0].Rows[0]["MyClassId"].ToString();
							array[j, 1] = listByVW2.Tables[0].Rows[0]["UserId"].ToString();
							array[j, 2] = (num.ToString() ?? "");
							text = text + ",'" + array[j, 1] + "'";
							num++;
						}
						else
						{
							DataSet listByVW3 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
							{
								"TestId='",
								this.id,
								"' and UserId not in(",
								text,
								") and isnull(TicketNumber,'')=''"
							}), "AbilityValue desc", null);
							bool flag6 = listByVW3 != null && listByVW3.Tables.Count != 0 && listByVW3.Tables[0].Rows.Count != 0;
							if (!flag6)
							{
								flag = true;
								IsOver = true;
								break;
							}
							array[j, 0] = listByVW3.Tables[0].Rows[0]["MyClassId"].ToString();
							array[j, 1] = listByVW3.Tables[0].Rows[0]["UserId"].ToString();
							array[j, 2] = num.ToString();
							text = text + ",'" + array[j, 1] + "'";
							num++;
						}
					}
				}
				else
				{
					bool flag7 = i % 2 != 0;
					if (flag7)
					{
						int k = i * MaxColum;
						int num2 = 1;
						while (k < (i + 1) * MaxColum)
						{
							DataSet listByVW4 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
							{
								"TestId='",
								this.id,
								"' and MyClassId not in('",
								array[k - 1, 0],
								"','",
								array[k - num2, 0],
								"') and UserId not in(",
								text,
								") and isnull(TicketNumber,'')=''"
							}), "AbilityValue desc", null);
							bool flag8 = listByVW4 != null && listByVW4.Tables.Count != 0 && listByVW4.Tables[0].Rows.Count != 0;
							if (flag8)
							{
								array[k, 0] = listByVW4.Tables[0].Rows[0]["MyClassId"].ToString();
								array[k, 1] = listByVW4.Tables[0].Rows[0]["UserId"].ToString();
								array[k, 2] = (num.ToString() ?? "");
								text = text + ",'" + array[k, 1] + "'";
								num++;
							}
							else
							{
								DataSet listByVW5 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
								{
									"TestId='",
									this.id,
									"' and UserId not in(",
									text,
									") and isnull(TicketNumber,'')=''"
								}), "AbilityValue desc", null);
								bool flag9 = listByVW5 != null && listByVW5.Tables.Count != 0 && listByVW5.Tables[0].Rows.Count != 0;
								if (!flag9)
								{
									flag = true;
									IsOver = true;
									break;
								}
								array[k, 0] = listByVW5.Tables[0].Rows[0]["MyClassId"].ToString();
								array[k, 1] = listByVW5.Tables[0].Rows[0]["UserId"].ToString();
								array[k, 2] = num.ToString();
								text = text + ",'" + array[k, 1] + "'";
								num++;
							}
							num2 += 2;
							k++;
						}
					}
					else
					{
						int l = i * MaxColum;
						int num3 = 1;
						while (l < (i + 1) * MaxColum)
						{
							DataSet listByVW6 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
							{
								"TestId='",
								this.id,
								"' and MyClassId not in('",
								array[l - 1, 0],
								"','",
								array[l - num3, 0],
								"') and UserId not in(",
								text,
								") and isnull(TicketNumber,'')=''"
							}), "AbilityValue desc", null);
							bool flag10 = listByVW6.Tables[0].Rows.Count != 0;
							if (flag10)
							{
								array[l, 0] = listByVW6.Tables[0].Rows[0]["MyClassId"].ToString();
								array[l, 1] = listByVW6.Tables[0].Rows[0]["UserId"].ToString();
								array[l, 2] = (num.ToString() ?? "");
								text = text + ",'" + array[l, 1] + "'";
								num++;
							}
							else
							{
								DataSet listByVW7 = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 1, "MyClassId,UserId", string.Concat(new string[]
								{
									"TestId='",
									this.id,
									"' and UserId not in(",
									text,
									") and isnull(TicketNumber,'')=''"
								}), "AbilityValue desc", null);
								bool flag11 = listByVW7.Tables[0].Rows.Count != 0;
								if (!flag11)
								{
									flag = true;
									IsOver = true;
									break;
								}
								array[l, 0] = listByVW7.Tables[0].Rows[0]["MyClassId"].ToString();
								array[l, 1] = listByVW7.Tables[0].Rows[0]["UserId"].ToString();
								array[l, 2] = num.ToString();
								text = text + ",'" + array[l, 1] + "'";
								num++;
							}
							num3 += 2;
							l++;
						}
					}
				}
			}
			for (int m = 0; m < MaxColum * MaxRow; m++)
			{
				bool flag12 = array[m, 0] != null;
				if (!flag12)
				{
					bool result;
					IsOver = (result = true);
					return result;
				}
				bool flag13 = array[m, 1].ToString() != "0";
				if (flag13)
				{
					string g = GetRecordByPageOrder.GetModelField("PKC_TestUsers", "TestUserId", string.Concat(new string[]
					{
						"TestId='",
						this.id,
						"'and UserId='",
						array[m, 1],
						"'"
					})).ToString();
					bool flag14 = this.ticketNum > 10000;
					string str;
					if (flag14)
					{
						str = this.ticketNum.ToString();
					}
					else
					{
						str = this.ticketNum.ToString().PadLeft(5, '0');
					}
					this.modeltestusers = this.blltestusers.GetModel(new Guid(g));
					this.modeltestusers.SeatNumber = new int?(int.Parse(array[m, 2]));
					this.modeltestusers.RoomId = new Guid(roomid);
					this.modeltestusers.CreateTime = new DateTime?(createTime);
					this.modeltestusers.TicketNumber = DateTime.Parse(this.modeltests.TestStartDate.ToString()).ToString("yyyyMMdd") + str;
					this.ticketNum++;
					this.blltestusers.Update(this.modeltestusers);
				}
			}
			return IsOver;
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x0008BCC0 File Offset: 0x00089EC0
		private void DownLoadFile(string customerFileName, string filePath, string fileType)
		{
			FileInfo fileInfo = new FileInfo(filePath);
			base.Response.Clear();
			base.Response.ClearContent();
			base.Response.ClearHeaders();
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + customerFileName);
			base.Response.AddHeader("Content-Length", fileInfo.Length.ToString());
			base.Response.AddHeader("Content-Transfer-Encoding", "binary");
			base.Response.ContentType = "application/octet-stream";
			base.Response.ContentEncoding = Encoding.GetEncoding("gb2312");
			base.Response.WriteFile(fileInfo.FullName);
			base.Response.Flush();
			base.Response.End();
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x0008BD9C File Offset: 0x00089F9C
		private void ExportToWordByXml(DataTable dt, DataRow dw, string strFileName, string testtitle)
		{
			string xmlPath = base.Server.MapPath("~/Admin/pkc_manage/userfiles/roominfos.xml");
			WordMLHelper wordMLHelper = new WordMLHelper();
			wordMLHelper.CreateXmlDom(xmlPath);
			ArrayList arrayList = new ArrayList();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("座位号", "SeatNumber");
			dictionary.Add("姓名", "UserName");
			dictionary.Add("准考证号", "TicketNumber");
			dictionary.Add("班级", "ClassName");
			dictionary.Add("备注", "BeiZhu");
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			WordMLHelper wordMLHelper2 = new WordMLHelper();
			wordMLHelper2.CreateXmlDom(xmlPath);
			dictionary2.Clear();
			dictionary2.Add("TestTitle", testtitle);
			dictionary2.Add("RoomNum", dw["RoomNum"].ToString());
			dictionary2.Add("StuCount", dw["UserId"].ToString());
			dictionary2.Add("RoomLayout", dw["RoomLayout"].ToString());
			dictionary2.Add("RoomName", dw["RoomTitle"].ToString());
			dictionary2.Add("RoomLocation", dw["RoomLocation"].ToString());
			wordMLHelper2.ReplaceNodeText(dictionary2);
			DataColumn dataColumn = new DataColumn();
			dataColumn.DataType = Type.GetType("System.String");
			dataColumn.ColumnName = "ClassName";
			dt.Columns.Add(dataColumn);
			DataColumn dataColumn2 = new DataColumn();
			dataColumn2.DataType = Type.GetType("System.String");
			dataColumn2.ColumnName = "BeiZhu";
			dt.Columns.Add(dataColumn2);
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
			YunEdu.Model.JC_ClassInfos jc_ClassInfos2 = new YunEdu.Model.JC_ClassInfos();
			foreach (object obj in dt.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				this.modelstudentinfos = this.bllstudentinfos.GetModel(new Guid(dataRow["UserId"].ToString()));
				jc_ClassInfos2 = jc_ClassInfos.GetModel(this.modelstudentinfos.ClassID);
				dataRow["ClassName"] = jc_ClassInfos2.ClassName.ToString();
				dataRow["BeiZhu"] = "";
			}
			wordMLHelper2.ReplaceNodeTable(dt, dictionary);
			arrayList.Add(wordMLHelper2.GetDocSection());
			wordMLHelper.MerginDoc(arrayList);
			wordMLHelper.Save(strFileName);
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0008C048 File Offset: 0x0008A248
		private void ExportLayoutToWordByXmls(string strFileName)
		{
			string xmlPath = base.Server.MapPath("~/Admin/pkc_manage/userfiles/layouts.xml");
			WordMLHelper wordMLHelper = new WordMLHelper();
			WordMLHelper wordMLHelper2 = new WordMLHelper();
			wordMLHelper.CreateXmlDom(xmlPath);
			ArrayList arrayList = new ArrayList();
			int count = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and SeatNumber is not null and PropertyCode=" + 1.ToString(), null);
			int count2 = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and SeatNumber is not null and PropertyCode=" + 2.ToString(), null);
			this.modeltests = this.blltests.GetModel(new Guid(this.id));
			bool flag = count != 0 && count2 != 0;
			if (flag)
			{
				for (int i = 1; i <= 2; i++)
				{
					foreach (object obj in GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 0, "distinct RoomId", "TestId='" + this.id + "' and PropertyCode=" + i.ToString(), "", null).Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						wordMLHelper2.CreateXmlDom(xmlPath);
						this.modelrooms = this.bllrooms.GetModel(new Guid(dataRow["RoomId"].ToString()));
						bool flag2 = i == 1;
						string value;
						if (flag2)
						{
							value = "第" + this.modelrooms.RoomNum.ToString() + "考场(文科)";
						}
						else
						{
							value = "第" + this.modelrooms.RoomNum.ToString() + "考场(理科)";
						}
						DataTable value2 = this.ShowRoomLayout(this.modelrooms);
						Dictionary<string, string> dictionary = new Dictionary<string, string>();
						dictionary.Clear();
						dictionary.Add("TestTitle", this.modeltests.TestTitle);
						dictionary.Add("RoomName", value);
						dictionary.Add("RoomLocation", this.modelrooms.RoomLocation);
						wordMLHelper2.ReplaceNodeText(dictionary);
						Dictionary<string, DataTable> dictionary2 = new Dictionary<string, DataTable>();
						dictionary2.Clear();
						dictionary2.Add("pkc_layout", value2);
						wordMLHelper2.SetNodeTable(dictionary2);
						arrayList.Add(wordMLHelper2.GetDocSection());
					}
				}
			}
			else
			{
				foreach (object obj2 in GetRecordByPageOrder.GetListByVW("PKC_Rooms", 0, "*", "TestId='" + this.id + "' and IsUsing=1", "RoomNum", null).Tables[0].Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					wordMLHelper2.CreateXmlDom(xmlPath);
					this.modelrooms = this.bllrooms.GetModel(new Guid(dataRow2["RoomId"].ToString()));
					string value = "第" + this.modelrooms.RoomNum.ToString() + "考场";
					DataTable value3 = this.ShowRoomLayout(this.modelrooms);
					Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
					dictionary3.Clear();
					dictionary3.Add("TestTitle", this.modeltests.TestTitle);
					dictionary3.Add("RoomName", value);
					dictionary3.Add("RoomLocation", this.modelrooms.RoomLocation);
					wordMLHelper2.ReplaceNodeText(dictionary3);
					Dictionary<string, DataTable> dictionary4 = new Dictionary<string, DataTable>();
					dictionary4.Clear();
					dictionary4.Add("pkc_layout", value3);
					wordMLHelper2.SetNodeTable(dictionary4);
					arrayList.Add(wordMLHelper2.GetDocSection());
				}
			}
			wordMLHelper.MerginDoc(arrayList);
			wordMLHelper.Save(strFileName);
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x0008C49C File Offset: 0x0008A69C
		private void ExportStuAssginToWordByXml(string docPath, YunEdu.Model.JC_ClassInfos modelclass)
		{
			string xmlPath = base.Server.MapPath("~/Admin/pkc_manage/userfiles/classtestinfos.xml");
			WordMLHelper wordMLHelper = new WordMLHelper();
			wordMLHelper.CreateXmlDom(xmlPath);
			ArrayList arrayList = new ArrayList();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Dictionary<string, DataTable> dictionary2 = new Dictionary<string, DataTable>();
			WordMLHelper wordMLHelper2 = new WordMLHelper();
			wordMLHelper2.CreateXmlDom(xmlPath);
			DataSet model = GetRecordByPageOrder.GetModel("JC_StudentInfos", "ID", "ClassID='" + modelclass.ID.ToString() + "'", null);
			this.modeltests = this.blltests.GetModel(new Guid(this.id));
			dictionary.Clear();
			dictionary.Add("ClassName", modelclass.ClassName);
			dictionary.Add("TestTitle", this.modeltests.TestTitle);
			dictionary.Add("StuCount", model.Tables[0].Rows.Count.ToString());
			dictionary.Add("StartDate", this.modeltests.TestStartDate.ToString());
			dictionary.Add("EndDate", this.modeltests.TestEndDate.ToString());
			wordMLHelper2.ReplaceNodeText(dictionary);
			DataTable dataTable = this.MakeNamesTable(model);
			DataView defaultView = dataTable.DefaultView;
			defaultView.Sort = "准考证号 asc";
			dataTable = defaultView.ToTable();
			Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
			foreach (object obj in dataTable.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj;
				dictionary3.Add(dataColumn.ColumnName, dataColumn.ColumnName);
			}
			wordMLHelper2.ReplaceNodeTable(dataTable, dictionary3);
			DataTable value = GetRecordByPageOrder.GetListByVW("PKC_Subjects", 0, "OrderNum 场次序号,SubjectName 考试科目,StartTime 开始时间,EndTime 结束时间", string.Concat(new string[]
			{
				"TestId='",
				this.id,
				"' and (PropertyCode=3 or PropertyCode=",
				modelclass.ClassPropertyCode,
				")"
			}), "OrderNum", null).Tables[0];
			dictionary2.Clear();
			dictionary2.Clear();
			dictionary2.Add("subjects", value);
			wordMLHelper2.SetNodeTable(dictionary2);
			arrayList.Add(wordMLHelper2.GetDocSection());
			wordMLHelper.MerginDoc(arrayList);
			wordMLHelper.Save(docPath);
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x0008C734 File Offset: 0x0008A934
		private void ExportRoomAssginToWordByXmls(DataTable dtuser, string docPath, string testid, YunEdu.Model.PKC_Rooms modelrooms, int count)
		{
			string xmlPath = base.Server.MapPath("~/Admin/pkc_manage/userfiles/roominfos.xml");
			WordMLHelper wordMLHelper = new WordMLHelper();
			wordMLHelper.CreateXmlDom(xmlPath);
			ArrayList arrayList = new ArrayList();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Dictionary<string, WordMLHelper.WordTable> dictionary2 = new Dictionary<string, WordMLHelper.WordTable>();
			WordMLHelper wordMLHelper2 = new WordMLHelper();
			wordMLHelper2.CreateXmlDom(xmlPath);
			this.modeltests = this.blltests.GetModel(new Guid(testid));
			dictionary.Clear();
			dictionary.Add("TestTitle", this.modeltests.TestTitle);
			dictionary.Add("RoomNum", modelrooms.RoomNum.ToString());
			dictionary.Add("StuCount", count.ToString());
			dictionary.Add("StartDate", this.modeltests.TestStartDate.ToString());
			dictionary.Add("EndDate", this.modeltests.TestEndDate.ToString());
			dictionary.Add("RoomLayout", modelrooms.RoomLayout.ToString());
			dictionary.Add("RoomName", modelrooms.RoomTitle.ToString());
			dictionary.Add("RoomLocation", modelrooms.RoomLocation.ToString());
			dictionary.Add("RoomStruction", modelrooms.RoomInstruction.ToString());
			wordMLHelper2.ReplaceNodeText(dictionary);
			dictionary2.Clear();
			DataTable dataTable = new DataTable("tbStudents");
			DataColumn dataColumn = new DataColumn();
			dataColumn.DataType = Type.GetType("System.Int32");
			dataColumn.ColumnName = "座位号";
			dataTable.Columns.Add(dataColumn);
			DataColumn dataColumn2 = new DataColumn();
			dataColumn2.DataType = Type.GetType("System.String");
			dataColumn2.ColumnName = "姓名";
			dataTable.Columns.Add(dataColumn2);
			DataColumn dataColumn3 = new DataColumn();
			dataColumn3.DataType = Type.GetType("System.String");
			dataColumn3.ColumnName = "学号";
			dataTable.Columns.Add(dataColumn3);
			DataColumn dataColumn4 = new DataColumn();
			dataColumn4.DataType = Type.GetType("System.String");
			dataColumn4.ColumnName = "准考证号";
			dataTable.Columns.Add(dataColumn4);
			DataColumn dataColumn5 = new DataColumn();
			dataColumn5.DataType = Type.GetType("System.String");
			dataColumn5.ColumnName = "班级";
			dataTable.Columns.Add(dataColumn5);
			DataColumn dataColumn6 = new DataColumn();
			dataColumn6.DataType = Type.GetType("System.String");
			dataColumn6.ColumnName = "备注";
			dataTable.Columns.Add(dataColumn6);
			foreach (object obj in dtuser.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				this.modelstudentinfos = this.bllstudentinfos.GetModel(new Guid(dataRow["UserId"].ToString()));
				this.modelJC_ClassInfos = this.bllJC_ClassInfos.GetModel(this.modelstudentinfos.ClassID);
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2[0] = dataRow["SeatNumber"];
				dataRow2[1] = this.modelstudentinfos.StudentName;
				bool flag = this.dropShowDao.Value == "2";
				if (flag)
				{
					dataRow2[2] = this.modelstudentinfos.StuInClassNo;
				}
				else
				{
					dataRow2[2] = this.modelstudentinfos.StudentCode;
				}
				dataRow2[3] = dataRow["TicketNumber"];
				dataRow2[4] = this.modelJC_ClassInfos.ClassName;
				dataRow2[5] = "";
				dataTable.Rows.Add(dataRow2);
			}
			Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
			foreach (object obj2 in dataTable.Columns)
			{
				DataColumn dataColumn7 = (DataColumn)obj2;
				dictionary3.Add(dataColumn7.ColumnName, dataColumn7.ColumnName);
			}
			wordMLHelper2.ReplaceNodeTable(dataTable, dictionary3);
			arrayList.Add(wordMLHelper2.GetDocSection());
			wordMLHelper.MerginDoc(arrayList);
			wordMLHelper.Save(docPath);
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0008CC00 File Offset: 0x0008AE00
		private void ExportAllStudentsToWordByXmls(string docPath)
		{
			string xmlPath = base.Server.MapPath("~/Admin/pkc_manage/userfiles/allkaochang.xml");
			ArrayList arrayList = new ArrayList();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Dictionary<string, WordMLHelper.WordTable> dictionary2 = new Dictionary<string, WordMLHelper.WordTable>();
			WordMLHelper wordMLHelper = new WordMLHelper();
			wordMLHelper.CreateXmlDom(xmlPath);
			dictionary.Clear();
			this.modeltests = this.blltests.GetModel(new Guid(this.id));
			int count = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "'", null);
			dictionary.Add("TestTitle", this.modeltests.TestTitle);
			dictionary.Add("StuCount", count.ToString());
			dictionary.Add("StartDate", this.modeltests.TestStartDate.ToString());
			dictionary.Add("EndDate", this.modeltests.TestEndDate.ToString());
			wordMLHelper.ReplaceNodeText(dictionary);
			dictionary2.Clear();
			DataTable dataTable = new DataTable("tbStudents");
			DataColumn dataColumn = new DataColumn();
			dataColumn.DataType = Type.GetType("System.String");
			dataColumn.ColumnName = "准考证号";
			dataTable.Columns.Add(dataColumn);
			DataColumn dataColumn2 = new DataColumn();
			dataColumn2.DataType = Type.GetType("System.String");
			dataColumn2.ColumnName = "姓名";
			dataTable.Columns.Add(dataColumn2);
			DataColumn dataColumn3 = new DataColumn();
			dataColumn3.DataType = Type.GetType("System.String");
			dataColumn3.ColumnName = "考场";
			dataTable.Columns.Add(dataColumn3);
			DataColumn dataColumn4 = new DataColumn();
			dataColumn4.DataType = Type.GetType("System.Int32");
			dataColumn4.ColumnName = "座位号";
			dataTable.Columns.Add(dataColumn4);
			DataColumn dataColumn5 = new DataColumn();
			dataColumn5.DataType = Type.GetType("System.String");
			dataColumn5.ColumnName = "班级";
			dataTable.Columns.Add(dataColumn5);
			foreach (object obj in GetRecordByPageOrder.GetListByVW("JC_ClassInfos", 0, "ID", "GradeId='" + this.modeltests.GradeId.ToString() + "'", "ClassName", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string vwName = "PKC_TestUsers";
				int top = 0;
				string fldName = "UserId,TicketNumber,SeatNumber,RoomId";
				string[] array = new string[5];
				array[0] = "TestId='";
				array[1] = this.id;
				array[2] = "' and MyClassId='";
				int num = 3;
				object obj2 = dataRow["ID"];
				array[num] = ((obj2 != null) ? obj2.ToString() : null);
				array[4] = "'";
				foreach (object obj3 in GetRecordByPageOrder.GetListByVW(vwName, top, fldName, string.Concat(array), "TicketNumber", null).Tables[0].Rows)
				{
					DataRow dataRow2 = (DataRow)obj3;
					this.modelstudentinfos = this.bllstudentinfos.GetModel(new Guid(dataRow2["UserId"].ToString()));
					this.modelJC_ClassInfos = this.bllJC_ClassInfos.GetModel(this.modelstudentinfos.ClassID);
					YunEdu.BLL.PKC_TestUsers pkc_TestUsers = this.blltestusers;
					string[] array2 = new string[5];
					array2[0] = "TestId='";
					array2[1] = this.modeltests.TestId.ToString();
					array2[2] = "' and UserId='";
					int num2 = 3;
					object obj4 = dataRow2["UserId"];
					array2[num2] = ((obj4 != null) ? obj4.ToString() : null);
					array2[4] = "'";
					DataSet list = pkc_TestUsers.GetList(string.Concat(array2));
					this.modelrooms = this.bllrooms.GetModel(new Guid(list.Tables[0].Rows[0]["RoomId"].ToString()));
					DataRow dataRow3 = dataTable.NewRow();
					dataRow3[0] = dataRow2["TicketNumber"];
					dataRow3[1] = this.modelstudentinfos.StudentName;
					dataRow3[2] = "第" + this.modelrooms.RoomNum.ToString() + "考场";
					dataRow3[3] = dataRow2["SeatNumber"];
					dataRow3[4] = this.modelJC_ClassInfos.ClassName;
					dataTable.Rows.Add(dataRow3);
				}
			}
			Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
			foreach (object obj5 in dataTable.Columns)
			{
				DataColumn dataColumn6 = (DataColumn)obj5;
				dictionary3.Add(dataColumn6.ColumnName, dataColumn6.ColumnName);
			}
			wordMLHelper.ReplaceNodeTable(dataTable, dictionary3);
			wordMLHelper.Save(docPath);
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0008D1A4 File Offset: 0x0008B3A4
		private List<WordMLHelper.PKC_UserPicInfos> GetUserPicList(string strWhere)
		{
			DataTable dataTable = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 0, "TestId,UserId,RoomId,TicketNumber,SeatNumber", strWhere, "SeatNumber asc", null).Tables[0];
			List<WordMLHelper.PKC_UserPicInfos> list = new List<WordMLHelper.PKC_UserPicInfos>();
			int count = dataTable.Rows.Count;
			bool flag = count > 0;
			if (flag)
			{
				for (int i = 0; i < count; i++)
				{
					this.modelstudentinfos = this.bllstudentinfos.GetModel(new Guid(dataTable.Rows[i]["UserId"].ToString()));
					this.modelrooms = this.bllrooms.GetModel(new Guid(dataTable.Rows[i]["RoomId"].ToString()));
					this.modeltests = this.blltests.GetModel(new Guid(dataTable.Rows[i]["TestId"].ToString()));
					list.Add(new WordMLHelper.PKC_UserPicInfos
					{
						StudentName = this.modelstudentinfos.StudentName,
						TicketNumber = dataTable.Rows[i]["TicketNumber"].ToString(),
						SeatNumber = int.Parse(dataTable.Rows[i]["SeatNumber"].ToString())
					});
				}
			}
			return list;
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x0008D320 File Offset: 0x0008B520
		private void ExportStudentPicInfoToWordByXml(string docPath, YunEdu.Model.PKC_Rooms modelrooms, List<WordMLHelper.PKC_UserPicInfos> userpicinfoList, int count)
		{
			WordMLHelper wordMLHelper = new WordMLHelper();
			WordMLHelper wordMLHelper2 = new WordMLHelper();
			string xmlPath = base.Server.MapPath("~/Admin/pkc_manage/userfiles/studentpicinfotemplate.xml");
			string xmlPath2 = base.Server.MapPath("~/Admin/pkc_manage/userfiles/studentpicinfo.xml");
			wordMLHelper.CreateXmlDom(xmlPath2);
			wordMLHelper2.CreateXmlDom(xmlPath);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Dictionary<string, WordMLHelper.WordTable> dictionary2 = new Dictionary<string, WordMLHelper.WordTable>();
			this.modeltests = this.blltests.GetModel(new Guid(this.id));
			dictionary.Clear();
			dictionary.Add("TestNum", this.modeltests.TestTitle);
			dictionary.Add("RoomNum", count.ToString());
			dictionary.Add("RoomName", modelrooms.RoomTitle);
			dictionary.Add("RoomLocation", modelrooms.RoomLocation);
			wordMLHelper.ReplaceNodeText(dictionary);
			wordMLHelper.AddCell(count, 2);
			try
			{
				wordMLHelper.InsertStudentInfos(userpicinfoList, wordMLHelper2.GetDocSection());
			}
			catch (Exception)
			{
			}
			wordMLHelper.Save(docPath);
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0008D434 File Offset: 0x0008B634
		private DataTable MakeNamesTable(DataSet ds)
		{
			DataTable dataTable = new DataTable("tbStudents");
			DataColumn dataColumn = new DataColumn();
			dataColumn.DataType = Type.GetType("System.String");
			dataColumn.ColumnName = "准考证号";
			dataTable.Columns.Add(dataColumn);
			DataColumn dataColumn2 = new DataColumn();
			dataColumn2.DataType = Type.GetType("System.String");
			dataColumn2.ColumnName = "姓名";
			dataTable.Columns.Add(dataColumn2);
			DataColumn dataColumn3 = new DataColumn();
			dataColumn3.DataType = Type.GetType("System.String");
			dataColumn3.ColumnName = "学号";
			dataTable.Columns.Add(dataColumn3);
			DataColumn dataColumn4 = new DataColumn();
			dataColumn4.DataType = Type.GetType("System.String");
			dataColumn4.ColumnName = "考场号";
			dataTable.Columns.Add(dataColumn4);
			DataColumn dataColumn5 = new DataColumn();
			dataColumn5.DataType = Type.GetType("System.Int32");
			dataColumn5.ColumnName = "座位号";
			dataTable.Columns.Add(dataColumn5);
			DataColumn dataColumn6 = new DataColumn();
			dataColumn6.DataType = Type.GetType("System.String");
			dataColumn6.ColumnName = "考场所在位置";
			dataTable.Columns.Add(dataColumn6);
			foreach (object obj in ds.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string tbName = "PKC_TestUsers";
				string fldName = "TestUserId";
				string[] array = new string[5];
				array[0] = "TestId='";
				array[1] = this.id;
				array[2] = "' and UserId='";
				int num = 3;
				object obj2 = dataRow["ID"];
				array[num] = ((obj2 != null) ? obj2.ToString() : null);
				array[4] = "' and isnull(TicketNumber,'')<>''";
				DataTable dataTable2 = GetRecordByPageOrder.GetModel(tbName, fldName, string.Concat(array), null).Tables[0];
				this.modelstudentinfos = this.bllstudentinfos.GetModel(new Guid(dataRow["ID"].ToString()));
				bool flag = dataTable2 != null && dataTable2.Rows.Count != 0;
				if (flag)
				{
					string g = dataTable2.Rows[0]["TestUserId"].ToString();
					this.modeltestusers = this.blltestusers.GetModel(new Guid(g));
					this.modelrooms = this.bllrooms.GetModel(this.modeltestusers.RoomId);
					DataRow dataRow2 = dataTable.NewRow();
					dataRow2[0] = this.modeltestusers.TicketNumber;
					dataRow2[1] = this.modelstudentinfos.StudentName;
					bool flag2 = this.dropShowDao.Value == "2";
					if (flag2)
					{
						dataRow2[2] = this.modelstudentinfos.StuInClassNo;
					}
					else
					{
						dataRow2[2] = this.modelstudentinfos.StudentCode;
					}
					dataRow2[3] = this.modelrooms.RoomNum;
					dataRow2[4] = this.modeltestusers.SeatNumber;
					dataRow2[5] = this.modelrooms.RoomLocation;
					dataTable.Rows.Add(dataRow2);
				}
				else
				{
					DataRow dataRow3 = dataTable.NewRow();
					dataRow3[0] = 0;
					dataRow3[1] = this.modelstudentinfos.StudentName;
					bool flag3 = this.dropShowDao.Value == "2";
					if (flag3)
					{
						dataRow3[2] = this.modelstudentinfos.StuInClassNo;
					}
					else
					{
						dataRow3[2] = this.modelstudentinfos.StudentCode;
					}
					dataRow3[3] = "";
					dataRow3[4] = 0;
					dataRow3[5] = "";
					dataTable.Rows.Add(dataRow3);
				}
			}
			return dataTable;
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0008D870 File Offset: 0x0008BA70
		public void PackFiles(string filename, string directory)
		{
			try
			{
				new FastZip
				{
					CreateEmptyDirectories = true
				}.CreateZip(filename, directory, true, "");
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0008D8B8 File Offset: 0x0008BAB8
		private DataTable ShowRoomLayout(YunEdu.Model.PKC_Rooms modelroom)
		{
			this.modeltests = this.blltests.GetModel(new Guid(this.id));
			int value = modelroom.RoomType.Value;
			string roomLayout = modelroom.RoomLayout;
			string[] array = roomLayout.Split(new char[]
			{
				'|'
			});
			int[] array2 = new int[array.Length];
			int num = 0;
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = int.Parse(array[i]);
			}
			for (int j = 0; j < array.Length; j++)
			{
				bool flag = num < array2[j];
				if (flag)
				{
					num = array2[j];
				}
			}
			DataSet listByVW = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 0, "TestUserId", string.Concat(new string[]
			{
				"TestId='",
				this.id,
				"' and RoomId='",
				modelroom.RoomId.ToString(),
				"'"
			}), "SeatNumber", null);
			DataTable dataTable = new DataTable();
			bool flag2 = listByVW != null && listByVW.Tables.Count != 0 && listByVW.Tables[0].Rows.Count != 0;
			if (flag2)
			{
				string testTitle = this.modeltests.TestTitle;
				for (int k = 1; k < array.Length + 1; k++)
				{
					dataTable.Columns.Add("第" + k.ToString() + "列");
				}
				bool flag3 = value == 1;
				if (flag3)
				{
					for (int l = 0; l < num; l++)
					{
						int num2 = l * array.Length;
						int num3 = (l + 1) * array.Length - 1;
						DataRow dataRow = dataTable.NewRow();
						for (int m = 0; m < array.Length; m++)
						{
							bool flag4 = l % 2 == 0;
							if (flag4)
							{
								bool flag5 = num2 < listByVW.Tables[0].Rows.Count;
								if (flag5)
								{
									this.modeltestusers = this.blltestusers.GetModel(new Guid(listByVW.Tables[0].Rows[num2]["TestUserId"].ToString()));
									this.modelstudentinfos = this.bllstudentinfos.GetModel(this.modeltestusers.UserId);
									this.modelJC_ClassInfos = this.bllJC_ClassInfos.GetModel(this.modelstudentinfos.ClassID);
									bool flag6 = this.dropShowDao.Value == "2";
									if (flag6)
									{
										dataRow[m] = string.Concat(new string[]
										{
											this.modeltestusers.SeatNumber.ToString(),
											" ",
											this.modelstudentinfos.StudentName,
											Convert.ToString('\n'),
											"\n",
											this.modelstudentinfos.StuInClassNo,
											"\n",
											this.modelJC_ClassInfos.ClassName
										});
									}
									else
									{
										dataRow[m] = string.Concat(new string[]
										{
											this.modeltestusers.SeatNumber.ToString(),
											" ",
											this.modelstudentinfos.StudentName,
											Convert.ToString('\n'),
											"\n",
											this.modelstudentinfos.StudentCode,
											"\n",
											this.modelJC_ClassInfos.ClassName
										});
									}
								}
								else
								{
									dataRow[m] = " ";
								}
								num2++;
							}
							else
							{
								bool flag7 = num3 < listByVW.Tables[0].Rows.Count;
								if (flag7)
								{
									this.modeltestusers = this.blltestusers.GetModel(new Guid(listByVW.Tables[0].Rows[num3]["TestUserId"].ToString()));
									this.modelstudentinfos = this.bllstudentinfos.GetModel(this.modeltestusers.UserId);
									this.modelJC_ClassInfos = this.bllJC_ClassInfos.GetModel(this.modelstudentinfos.ClassID);
									bool flag8 = this.dropShowDao.Value == "2";
									if (flag8)
									{
										dataRow[m] = string.Concat(new string[]
										{
											this.modeltestusers.SeatNumber.ToString(),
											" ",
											this.modelstudentinfos.StudentName,
											"\n",
											this.modelstudentinfos.StuInClassNo,
											"\n",
											this.modelJC_ClassInfos.ClassName
										});
									}
									else
									{
										dataRow[m] = string.Concat(new string[]
										{
											this.modeltestusers.SeatNumber.ToString(),
											" ",
											this.modelstudentinfos.StudentName,
											"\n",
											this.modelstudentinfos.StudentCode,
											"\n",
											this.modelJC_ClassInfos.ClassName
										});
									}
								}
								else
								{
									dataRow[m] = " ";
								}
								num3--;
							}
						}
						dataTable.Rows.Add(dataRow);
					}
				}
				bool flag9 = value == 2;
				if (flag9)
				{
					for (int n = 0; n < num; n++)
					{
						int num4 = n;
						DataRow dataRow2 = dataTable.NewRow();
						for (int num5 = 0; num5 < array.Length; num5++)
						{
							bool flag10 = num5 % 2 == 0;
							if (flag10)
							{
								bool flag11 = n < array2[num5];
								if (flag11)
								{
									bool flag12 = num4 < listByVW.Tables[0].Rows.Count;
									if (flag12)
									{
										this.modeltestusers = this.blltestusers.GetModel(new Guid(listByVW.Tables[0].Rows[num4]["TestUserId"].ToString()));
										bool flag13 = this.modeltestusers != null;
										if (flag13)
										{
											this.modeltestusers = this.blltestusers.GetModel(new Guid(listByVW.Tables[0].Rows[num4]["TestUserId"].ToString()));
											this.modelstudentinfos = this.bllstudentinfos.GetModel(this.modeltestusers.UserId);
											bool flag14 = this.modelstudentinfos != null;
											if (flag14)
											{
												this.modelJC_ClassInfos = this.bllJC_ClassInfos.GetModel(this.modelstudentinfos.ClassID);
												bool flag15 = this.dropShowDao.Value == "2";
												if (flag15)
												{
													dataRow2[num5] = string.Concat(new string[]
													{
														this.modeltestusers.SeatNumber.ToString(),
														" ",
														this.modelstudentinfos.StudentName,
														"\n",
														this.modelstudentinfos.StuInClassNo,
														"\n",
														this.modelJC_ClassInfos.ClassName
													});
												}
												else
												{
													dataRow2[num5] = string.Concat(new string[]
													{
														this.modeltestusers.SeatNumber.ToString(),
														" ",
														this.modelstudentinfos.StudentName,
														"\n",
														this.modelstudentinfos.StudentCode,
														"\n",
														this.modelJC_ClassInfos.ClassName
													});
												}
											}
										}
									}
									else
									{
										dataRow2[num5] = " ";
									}
								}
								else
								{
									dataRow2[num5] = " ";
								}
								bool flag16 = num5 + 1 < array2.Length;
								if (flag16)
								{
									num4 = num4 + array2[num5] + array2[num5 + 1] - 1 - 2 * n;
								}
							}
							else
							{
								bool flag17 = n < array2[num5];
								if (flag17)
								{
									bool flag18 = num4 < listByVW.Tables[0].Rows.Count;
									if (flag18)
									{
										this.modeltestusers = this.blltestusers.GetModel(new Guid(listByVW.Tables[0].Rows[num4]["TestUserId"].ToString()));
										this.modelstudentinfos = this.bllstudentinfos.GetModel(this.modeltestusers.UserId);
										this.modelJC_ClassInfos = this.bllJC_ClassInfos.GetModel(this.modelstudentinfos.ClassID);
										bool flag19 = this.dropShowDao.Value == "2";
										if (flag19)
										{
											dataRow2[num5] = string.Concat(new string[]
											{
												this.modeltestusers.SeatNumber.ToString(),
												" ",
												this.modelstudentinfos.StudentName,
												"\n",
												this.modelstudentinfos.StuInClassNo,
												"\n",
												this.modelJC_ClassInfos.ClassName
											});
										}
										else
										{
											dataRow2[num5] = string.Concat(new string[]
											{
												this.modeltestusers.SeatNumber.ToString(),
												" ",
												this.modelstudentinfos.StudentName,
												"\n",
												this.modelstudentinfos.StudentCode,
												"\n",
												this.modelJC_ClassInfos.ClassName
											});
										}
									}
									else
									{
										dataRow2[num5] = " ";
									}
								}
								else
								{
									dataRow2[num5] = " ";
								}
								num4 = num4 + 1 + 2 * n;
							}
						}
						dataTable.Rows.Add(dataRow2);
					}
				}
			}
			return dataTable;
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x0008E368 File Offset: 0x0008C568
		private List<WordMLHelper.PKC_UserTicket> GetUserTicketList(string strWhere)
		{
			DataTable dataTable = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 0, "TestId,UserId,RoomId,TicketNumber,SeatNumber", strWhere, "SeatNumber asc", null).Tables[0];
			List<WordMLHelper.PKC_UserTicket> list = new List<WordMLHelper.PKC_UserTicket>();
			int count = dataTable.Rows.Count;
			bool flag = count > 0;
			if (flag)
			{
				for (int i = 0; i < count; i++)
				{
					this.modelstudentinfos = this.bllstudentinfos.GetModel(new Guid(dataTable.Rows[i]["UserId"].ToString()));
					this.modelrooms = this.bllrooms.GetModel(new Guid(dataTable.Rows[i]["RoomId"].ToString()));
					this.modeltests = this.blltests.GetModel(new Guid(dataTable.Rows[i]["TestId"].ToString()));
					list.Add(new WordMLHelper.PKC_UserTicket
					{
						StudentName = this.modelstudentinfos.StudentName,
						TicketNumber = dataTable.Rows[i]["TicketNumber"].ToString(),
						SeatNumber = int.Parse(dataTable.Rows[i]["SeatNumber"].ToString()),
						RoomTitle = this.modelrooms.RoomTitle,
						RoomLoaction = this.modelrooms.RoomLocation
					});
				}
			}
			return list;
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0008E50C File Offset: 0x0008C70C
		private void ExportTicketToWordByXmls(string strClass, string docPath)
		{
			WordMLHelper wordMLHelper = new WordMLHelper();
			WordMLHelper wordMLHelper2 = new WordMLHelper();
			string xmlPath = base.Server.MapPath("~/Admin/pkc_manage/userfiles/stuexamcard.xml");
			wordMLHelper2.CreateXmlDom(xmlPath);
			wordMLHelper.CreateXmlDom(xmlPath);
			ArrayList arrayList = new ArrayList();
			DataSet listByVW = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 0, "*", strClass, "TicketNumber", null);
			foreach (object obj in listByVW.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				Dictionary<string, WordMLHelper.WordTable> dictionary2 = new Dictionary<string, WordMLHelper.WordTable>();
				wordMLHelper2.CreateXmlDom(xmlPath);
				dictionary.Clear();
				this.modelstudentinfos = this.bllstudentinfos.GetModel(new Guid(dataRow["UserId"].ToString()));
				this.modelrooms = this.bllrooms.GetModel((Guid)dataRow["RoomId"]);
				dictionary.Add("cnname", this.modelstudentinfos.StudentName);
				dictionary.Add("roomname", this.modelrooms.RoomNum.ToString());
				dictionary.Add("seatnumber", dataRow["SeatNumber"].ToString());
				dictionary.Add("ticketnumber", dataRow["TicketNumber"].ToString());
				bool flag = this.dropShowDao.Value == "2";
				if (flag)
				{
					dictionary.Add("studentcode", this.modelstudentinfos.StuInClassNo);
				}
				else
				{
					dictionary.Add("studentcode", this.modelstudentinfos.StudentCode);
				}
				this.modelJC_ClassInfos = this.bllJC_ClassInfos.GetModel((Guid)dataRow["MyClassId"]);
				dictionary.Add("classname", "[" + this.modelJC_ClassInfos.ClassName + "]");
				dictionary.Add("roomaddress", this.modelrooms.RoomLocation);
				wordMLHelper2.ReplaceNodeText(dictionary);
				string vwName = "PKC_Subjects";
				int top = 0;
				string fldName = "SubjectName,StartTime,EndTime";
				string[] array = new string[5];
				array[0] = "TestId='";
				array[1] = this.id;
				array[2] = "' and (PropertyCode=3 or PropertyCode=";
				int num = 3;
				object obj2 = dataRow["PropertyCode"];
				array[num] = ((obj2 != null) ? obj2.ToString() : null);
				array[4] = ")";
				DataTable dataTable = GetRecordByPageOrder.GetListByVW(vwName, top, fldName, string.Concat(array), "OrderNum", null).Tables[0];
				dictionary2.Clear();
				DataTable dataTable2 = new DataTable("tbTeachers");
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = Type.GetType("System.String");
				dataColumn.ColumnName = "考试科目";
				dataTable2.Columns.Add(dataColumn);
				DataColumn dataColumn2 = new DataColumn();
				dataColumn2.DataType = Type.GetType("System.String");
				dataColumn2.ColumnName = "开始时间";
				dataTable2.Columns.Add(dataColumn2);
				DataColumn dataColumn3 = new DataColumn();
				dataColumn3.DataType = Type.GetType("System.String");
				dataColumn3.ColumnName = "结束时间";
				dataTable2.Columns.Add(dataColumn3);
				foreach (object obj3 in dataTable.Rows)
				{
					DataRow dataRow2 = (DataRow)obj3;
					DataRow dataRow3 = dataTable2.NewRow();
					dataRow3[0] = dataRow2["SubjectName"];
					bool flag2 = !string.IsNullOrEmpty(dataRow2["StartTime"].ToString());
					if (flag2)
					{
						dataRow3[1] = ((DateTime)dataRow2["StartTime"]).ToString("MM/dd hh:mm");
					}
					else
					{
						dataRow3[1] = "";
					}
					bool flag3 = !string.IsNullOrEmpty(dataRow2["EndTime"].ToString());
					if (flag3)
					{
						dataRow3[2] = ((DateTime)dataRow2["EndTime"]).ToString("MM/dd hh:mm");
					}
					else
					{
						dataRow3[2] = "";
					}
					dataTable2.Rows.Add(dataRow3);
				}
				Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
				foreach (object obj4 in dataTable2.Columns)
				{
					DataColumn dataColumn4 = (DataColumn)obj4;
					dictionary3.Add(dataColumn4.ColumnName, dataColumn4.ColumnName);
				}
				wordMLHelper2.ReplaceNodeTable(dataTable2, dictionary3);
				arrayList.Add(wordMLHelper2.GetDocSection());
			}
			wordMLHelper.MerginDoc(arrayList);
			wordMLHelper.Save(docPath);
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x0008EA74 File Offset: 0x0008CC74
		protected void btnExportByRoom_Click(object sender, EventArgs e)
		{
			bool flag = base.Request.QueryString["id"] != null;
			if (flag)
			{
				bool flag2 = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and isnull(TicketNumber,'')<>''", null) <= 0;
				if (flag2)
				{
					MessageBox.Show(this, "请先导入学生，然后排考场，再可执行此操作！");
				}
				else
				{
					this.modeltests = this.blltests.GetModel(new Guid(this.id));
					DataSet model = GetRecordByPageOrder.GetModel("PKC_TestUsers", "UserId", "TestId='" + this.modeltests.TestId.ToString() + "'", null);
					this.modelstudentinfos = this.bllstudentinfos.GetModel(new Guid(model.Tables[0].Rows[0]["UserId"].ToString()));
					string str = base.Server.MapPath(CodeTable.GetDirectoryTemp(this.modelstudentinfos.ColumnPath, base.UserName, CodeTable.FileType.files));
					DataTable dataTable = GetRecordByPageOrder.GetListByVW("PKC_Rooms", 0, "*", "TestId='" + this.id + "'and IsUsing=1", "RoomNum", null).Tables[0];
					bool flag3 = dataTable.Rows.Count > 0;
					if (flag3)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							string text = str + this.modeltests.TestTitle + "\\考场信息";
							bool flag4 = !Directory.Exists(text);
							if (flag4)
							{
								Directory.CreateDirectory(text);
							}
							string str2 = text;
							string str3 = "\\第";
							object obj2 = dataRow["RoomNum"];
							string docPath = str2 + str3 + ((obj2 != null) ? obj2.ToString() : null) + "考场考生基本信息.doc";
							string tbName = "PKC_TestUsers";
							string[] array = new string[5];
							array[0] = "TestId='";
							array[1] = this.id;
							array[2] = "' and RoomId='";
							int num = 3;
							object obj3 = dataRow["RoomId"];
							array[num] = ((obj3 != null) ? obj3.ToString() : null);
							array[4] = "'";
							int count = GetRecordByPageOrder.GetCount(tbName, string.Concat(array), null);
							string vwName = "PKC_TestUsers";
							int top = 0;
							string fldName = "SeatNumber,UserId,TicketNumber";
							string[] array2 = new string[5];
							array2[0] = "TestId='";
							array2[1] = this.id;
							array2[2] = "' and RoomId='";
							int num2 = 3;
							object obj4 = dataRow["RoomId"];
							array2[num2] = ((obj4 != null) ? obj4.ToString() : null);
							array2[4] = "'";
							DataSet listByVW = GetRecordByPageOrder.GetListByVW(vwName, top, fldName, string.Concat(array2), "SeatNumber", null);
							this.modelrooms = this.bllrooms.GetModel(new Guid(dataRow["RoomId"].ToString()));
							this.ExportRoomAssginToWordByXmls(listByVW.Tables[0], docPath, this.id, this.modelrooms, count);
						}
						this.PackFiles(str + this.modeltests.TestTitle + "\\全部考场信息.zip", str + this.modeltests.TestTitle + "\\考场信息");
						this.DownLoadFile(this.modeltests.TestTitle + "全部考场信息.zip", str + this.modeltests.TestTitle + "\\全部考场信息.zip", "application/x-zip-compressed");
					}
					else
					{
						MessageBox.Show(this, "请先设置排考场，再可执行此操作！");
					}
				}
			}
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0008EE1C File Offset: 0x0008D01C
		protected void btnExportByLayout_Click(object sender, EventArgs e)
		{
			bool flag = base.Request.QueryString["id"] != null;
			if (flag)
			{
				bool flag2 = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and isnull(TicketNumber,'')<>''", null) <= 0;
				if (flag2)
				{
					MessageBox.Show(this, "请先导入学生，然后排考场，再可执行此操作！");
				}
				else
				{
					this.modeltests = this.blltests.GetModel(new Guid(this.id));
					DataSet model = GetRecordByPageOrder.GetModel("PKC_TestUsers", "UserId", "TestId='" + this.modeltests.TestId.ToString() + "'", null);
					this.modelstudentinfos = this.bllstudentinfos.GetModel(new Guid(model.Tables[0].Rows[0]["UserId"].ToString()));
					string str = base.Server.MapPath(CodeTable.GetDirectoryTemp(this.modelstudentinfos.ColumnPath, base.UserName, CodeTable.FileType.files));
					string text = str + this.modeltests.TestTitle + "\\布局";
					bool flag3 = !Directory.Exists(text);
					if (flag3)
					{
						Directory.CreateDirectory(text);
					}
					string text2 = text + "\\全部考场布局图.doc";
					this.ExportLayoutToWordByXmls(text2);
					this.DownLoadFile("考场布局图.doc", text2, "application/octet-stream");
				}
			}
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0008EF98 File Offset: 0x0008D198
		protected void btnExportByCheck_Click(object sender, EventArgs e)
		{
			bool flag = base.Request.QueryString["id"] != null;
			if (flag)
			{
				bool flag2 = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and isnull(TicketNumber,'')<>''", null) <= 0;
				if (flag2)
				{
					MessageBox.Show(this, "请先导入学生，然后排考场，再可执行此操作！");
				}
				else
				{
					this.modeltests = this.blltests.GetModel(new Guid(this.id));
					DataSet model = GetRecordByPageOrder.GetModel("PKC_TestUsers", "UserId", "TestId='" + this.modeltests.TestId.ToString() + "'", null);
					this.modelstudentinfos = this.bllstudentinfos.GetModel(new Guid(model.Tables[0].Rows[0]["UserId"].ToString()));
					string str = base.Server.MapPath(CodeTable.GetDirectoryTemp(this.modelstudentinfos.ColumnPath, base.UserName, CodeTable.FileType.files));
					DataTable dataTable = GetRecordByPageOrder.GetListByVW("PKC_Rooms", 0, "*", "TestId='" + this.id + "'and IsUsing=1", "RoomNum", null).Tables[0];
					bool flag3 = dataTable.Rows.Count > 0;
					if (flag3)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							this.modelrooms = this.bllrooms.GetModel(new Guid(dataRow["RoomId"].ToString()));
							string text = str + "\\" + this.modeltests.TestTitle + "\\考场考生信息核对";
							bool flag4 = !Directory.Exists(text);
							if (flag4)
							{
								Directory.CreateDirectory(text);
							}
							string str2 = text;
							string str3 = "\\第";
							object obj2 = dataRow["RoomNum"];
							string docPath = str2 + str3 + ((obj2 != null) ? obj2.ToString() : null) + "考场签到表.doc";
							string vwName = "PKC_TestUsers";
							int top = 0;
							string fldName = "SeatNumber,UserId,TicketNumber";
							string str4 = "RoomId='";
							object obj3 = dataRow["RoomId"];
							DataSet listByVW = GetRecordByPageOrder.GetListByVW(vwName, top, fldName, str4 + ((obj3 != null) ? obj3.ToString() : null) + "'", "SeatNumber", null);
							string tbName = "PKC_TestUsers";
							string[] array = new string[5];
							array[0] = "TestId='";
							array[1] = this.id;
							array[2] = "' and RoomId='";
							int num = 3;
							object obj4 = dataRow["RoomId"];
							array[num] = ((obj4 != null) ? obj4.ToString() : null);
							array[4] = "'";
							int count = GetRecordByPageOrder.GetCount(tbName, string.Concat(array), null);
							string[] array2 = new string[5];
							array2[0] = "TestId='";
							array2[1] = this.id;
							array2[2] = "' and RoomId='";
							int num2 = 3;
							object obj5 = dataRow["RoomId"];
							array2[num2] = ((obj5 != null) ? obj5.ToString() : null);
							array2[4] = "'";
							this.strWhere = string.Concat(array2);
							this.ExportStudentPicInfoToWordByXml(docPath, this.modelrooms, this.GetUserPicList(this.strWhere), count);
						}
						this.PackFiles(str + "\\" + this.modeltests.TestTitle + "\\全部考场考生信息核对.zip", str + "\\" + this.modeltests.TestTitle + "\\考场考生信息核对");
						this.DownLoadFile("全部考场考生信息核对.zip", str + "\\" + this.modeltests.TestTitle + "\\全部考场考生信息核对.zip", "application/x-zip-compressed");
					}
					else
					{
						MessageBox.Show(this, "请先设置排考场，再可执行此操作！");
					}
				}
			}
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0008F36C File Offset: 0x0008D56C
		protected void btnExportByClass_Click(object sender, EventArgs e)
		{
			bool flag = base.Request.QueryString["id"] != null;
			if (flag)
			{
				bool flag2 = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and isnull(TicketNumber,'')<>''", null) <= 0;
				if (flag2)
				{
					MessageBox.Show(this, "请先导入学生，然后排考场，再可执行此操作！");
				}
				else
				{
					this.modeltests = this.blltests.GetModel(new Guid(this.id));
					string text = "";
					string text2 = "";
					this.modelJC_GradeInfos = this.bllJC_GradeInfos.GetModel(this.modeltests.GradeId);
					foreach (object obj in GetRecordByPageOrder.GetListByVW("JC_ClassInfos", 0, "ID", "GradeId='" + this.modeltests.GradeId.ToString() + "'", "ClassName", null).Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.modelJC_ClassInfos = this.bllJC_ClassInfos.GetModel((Guid)dataRow["ID"]);
						DataSet model = GetRecordByPageOrder.GetModel("JC_StudentInfos", "ColumnPath", "ClassID='" + this.modelJC_ClassInfos.ID.ToString() + "'", null);
						bool flag3 = model != null && model.Tables.Count != 0 && model.Tables[0].Rows.Count != 0;
						if (flag3)
						{
							text2 = base.Server.MapPath(CodeTable.GetDirectoryTemp(model.Tables[0].Rows[0]["ColumnPath"].ToString(), base.UserName, CodeTable.FileType.files));
							text = string.Concat(new string[]
							{
								text2,
								"\\",
								this.modeltests.TestTitle,
								"\\",
								this.modelJC_GradeInfos.GradeName
							});
							bool flag4 = !Directory.Exists(text);
							if (flag4)
							{
								Directory.CreateDirectory(text);
							}
							string docPath = text + "\\" + this.modelJC_ClassInfos.ClassName + ".doc";
							this.ExportStuAssginToWordByXml(docPath, this.modelJC_ClassInfos);
						}
					}
					this.PackFiles(text2 + "\\" + this.modeltests.TestTitle + "\\全部班级.zip", text);
					this.DownLoadFile(this.modeltests.TestTitle + "全部班级.zip", text2 + "\\" + this.modeltests.TestTitle + "\\全部班级.zip", "application/x-zip-compressed");
				}
			}
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x0008F67C File Offset: 0x0008D87C
		protected void btnExportByTicket_Click(object sender, EventArgs e)
		{
			bool flag = base.Request.QueryString["id"] != null;
			if (flag)
			{
				bool flag2 = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and isnull(TicketNumber,'')<>''", null) <= 0;
				if (flag2)
				{
					MessageBox.Show(this, "请先导入学生，然后排考场，再可执行此操作！");
				}
				else
				{
					this.modeltests = this.blltests.GetModel(new Guid(this.id));
					string text = "";
					string text2 = "";
					string str = "'";
					Guid guid = default(Guid);
					string text3 = str + guid.ToString() + "'";
					bool flag3 = false;
					while (!flag3)
					{
						DataSet listByVW = GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 0, "UserId", string.Concat(new string[]
						{
							"TestId='",
							this.id,
							"' and MyClassId not in(",
							text3,
							") and isnull(TicketNumber,'')<>''"
						}), " UserId", null);
						bool flag4 = listByVW.Tables[0].Rows.Count != 0;
						if (flag4)
						{
							this.modelstudentinfos = this.bllstudentinfos.GetModel(new Guid(listByVW.Tables[0].Rows[0]["UserId"].ToString()));
							string str2 = text3;
							string str3 = ",'";
							guid = this.modelstudentinfos.ClassID;
							text3 = str2 + str3 + guid.ToString() + "'";
							this.modelJC_ClassInfos = this.bllJC_ClassInfos.GetModel(this.modelstudentinfos.ClassID);
							this.modelJC_GradeInfos = this.bllJC_GradeInfos.GetModel(this.modelJC_ClassInfos.GradeId);
							text2 = base.Server.MapPath(CodeTable.GetDirectoryTemp(this.modelstudentinfos.ColumnPath, base.UserName, CodeTable.FileType.files));
							text = string.Concat(new string[]
							{
								text2,
								"\\",
								this.modeltests.TestTitle,
								"\\",
								this.modelJC_GradeInfos.GradeName,
								"准考证"
							});
							bool flag5 = !Directory.Exists(text);
							if (flag5)
							{
								Directory.CreateDirectory(text);
							}
							string docPath = text + "\\" + this.modelJC_ClassInfos.ClassName + "学生准考证.doc";
							string[] array = new string[5];
							array[0] = "TestId='";
							array[1] = this.id;
							array[2] = "' and MyClassId='";
							int num = 3;
							guid = this.modelstudentinfos.ClassID;
							array[num] = guid.ToString();
							array[4] = "'";
							string strClass = string.Concat(array);
							this.ExportTicketToWordByXmls(strClass, docPath);
						}
						else
						{
							flag3 = true;
						}
					}
					this.PackFiles(text2 + "\\" + this.modeltests.TestTitle + "\\准考证.zip", text);
					this.DownLoadFile(this.modeltests.TestTitle + "全部班级学生准考证.zip", text2 + "\\" + this.modeltests.TestTitle + "\\准考证.zip", "application/x-zip-compressed");
				}
			}
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x0008F9B0 File Offset: 0x0008DBB0
		protected void btnExportAllStudents_Click(object sender, EventArgs e)
		{
			bool flag = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and isnull(TicketNumber,'')<>''", null) <= 0;
			if (flag)
			{
				MessageBox.Show(this, "请先导入学生，然后排考场，再可执行此操作！");
			}
			else
			{
				this.modeltests = this.blltests.GetModel(new Guid(this.id));
				this.modelJC_GradeInfos = this.bllJC_GradeInfos.GetModel(this.modeltests.GradeId);
				DataSet model = GetRecordByPageOrder.GetModel("JC_StudentInfos", "ColumnPath", "GradeID='" + this.modelJC_GradeInfos.ID.ToString() + "'", null);
				bool flag2 = model != null && model.Tables.Count != 0 && model.Tables[0].Rows.Count != 0;
				if (flag2)
				{
					string str = base.Server.MapPath(CodeTable.GetDirectoryTemp(model.Tables[0].Rows[0]["ColumnPath"].ToString(), base.UserName, CodeTable.FileType.files));
					string text = str + "\\" + this.modeltests.TestTitle + "\\";
					bool flag3 = !Directory.Exists(text);
					if (flag3)
					{
						Directory.CreateDirectory(text);
					}
					string text2 = text + this.modelJC_GradeInfos.GradeName + "全年级学生总表.doc";
					this.ExportAllStudentsToWordByXmls(text2);
					this.DownLoadFile(this.modeltests.TestTitle + "学生总表.doc", text2, "application/ms-word");
				}
			}
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x0008FB5D File Offset: 0x0008DD5D
		protected void Button1_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("pkc_layout_show.aspx");
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x0008FB74 File Offset: 0x0008DD74
		protected void btnAbilityValue_Click(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(this.ddlTests.SelectedValue) && !this.ddlTests.SelectedValue.ToString().Equals("0");
			if (flag)
			{
				foreach (object obj in GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 0, "*", "TestId='" + this.id + "'", "AbilityValue asc", null).Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.modeltestusers = this.blltestusers.GetModel(new Guid(dataRow["TestUserId"].ToString()));
					decimal num = 0m;
					foreach (object obj2 in GetRecordByPageOrder.GetListByVW("JC_TestScores", 0, "ScoreTotal", string.Concat(new string[]
					{
						"UserID='",
						dataRow["UserId"].ToString(),
						"'and TestID='",
						this.ddlTests.SelectedValue,
						"'"
					}), "SubjectCode asc", null).Tables[0].Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						num += decimal.Parse(dataRow2["ScoreTotal"].ToString());
					}
					this.modeltestusers.AbilityValue = new decimal?(num);
					this.blltestusers.Update(this.modeltestusers);
				}
				this.BindData();
			}
			else
			{
				MessageBox.Show(this, "请选择一次考试！");
			}
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0008FD94 File Offset: 0x0008DF94
		protected void btnExportAllStudentsToExcel_Click(object sender, EventArgs e)
		{
			bool flag = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and isnull(TicketNumber,'')<>''", null) <= 0;
			if (flag)
			{
				MessageBox.Show(this, "请先导入学生，然后排考场，再可执行此操作！");
			}
			else
			{
				this.modeltests = this.blltests.GetModel(new Guid(this.id));
				this.modelJC_GradeInfos = this.bllJC_GradeInfos.GetModel(this.modeltests.GradeId);
				DataSet model = GetRecordByPageOrder.GetModel("JC_StudentInfos", "ColumnPath", "GradeID='" + this.modelJC_GradeInfos.ID.ToString() + "'", null);
				bool flag2 = model != null && model.Tables.Count != 0 && model.Tables[0].Rows.Count != 0;
				if (flag2)
				{
					string directoryTemp = CodeTable.GetDirectoryTemp(model.Tables[0].Rows[0]["ColumnPath"].ToString(), base.UserName, CodeTable.FileType.files);
					string text = directoryTemp + "全年级学生总表.xls";
					DataTable allStudent = this.blltestusers.getAllStudent(new Guid(this.id));
					DataToExcel.ExportEasy(allStudent, "", text, base.Server.MapPath("/"));
					base.Response.ContentType = "application/x-zip-compressed";
					base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode("全年级学生总表.xls"));
					base.Response.TransmitFile(base.Server.MapPath(text));
				}
			}
		}

		// Token: 0x04000B61 RID: 2913
		private string id;

		// Token: 0x04000B62 RID: 2914
		private string tp;

		// Token: 0x04000B63 RID: 2915
		private string strWhere;

		// Token: 0x04000B64 RID: 2916
		private YunEdu.BLL.PKC_Tests blltests = new YunEdu.BLL.PKC_Tests();

		// Token: 0x04000B65 RID: 2917
		private YunEdu.Model.PKC_Tests modeltests = new YunEdu.Model.PKC_Tests();

		// Token: 0x04000B66 RID: 2918
		private YunEdu.BLL.PKC_Rooms bllrooms = new YunEdu.BLL.PKC_Rooms();

		// Token: 0x04000B67 RID: 2919
		private YunEdu.Model.PKC_Rooms modelrooms = new YunEdu.Model.PKC_Rooms();

		// Token: 0x04000B68 RID: 2920
		private YunEdu.BLL.PKC_TestUsers blltestusers = new YunEdu.BLL.PKC_TestUsers();

		// Token: 0x04000B69 RID: 2921
		private YunEdu.Model.PKC_TestUsers modeltestusers = new YunEdu.Model.PKC_TestUsers();

		// Token: 0x04000B6A RID: 2922
		private YunEdu.BLL.JC_StudentInfos bllstudentinfos = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000B6B RID: 2923
		private YunEdu.Model.JC_StudentInfos modelstudentinfos = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000B6C RID: 2924
		private YunEdu.BLL.JC_SchoolInfos bllJC_SchoolInfos = new YunEdu.BLL.JC_SchoolInfos();

		// Token: 0x04000B6D RID: 2925
		private YunEdu.Model.JC_SchoolInfos modelJC_SchoolInfos = new YunEdu.Model.JC_SchoolInfos();

		// Token: 0x04000B6E RID: 2926
		private YunEdu.BLL.JC_GradeInfos bllJC_GradeInfos = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000B6F RID: 2927
		private YunEdu.Model.JC_GradeInfos modelJC_GradeInfos = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x04000B70 RID: 2928
		private YunEdu.BLL.JC_ClassInfos bllJC_ClassInfos = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000B71 RID: 2929
		private YunEdu.Model.JC_ClassInfos modelJC_ClassInfos = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x04000B72 RID: 2930
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000B73 RID: 2931
		private YunEdu.BLL.JC_Message bllmessage = new YunEdu.BLL.JC_Message();

		// Token: 0x04000B74 RID: 2932
		private YunEdu.BLL.JC_MessageRead bllmessageread = new YunEdu.BLL.JC_MessageRead();

		// Token: 0x04000B75 RID: 2933
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000B76 RID: 2934
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000B77 RID: 2935
		public int ticketNum = 1;

		// Token: 0x04000B78 RID: 2936
		protected HtmlForm form1;

		// Token: 0x04000B79 RID: 2937
		protected Panel pnlAdminTop;

		// Token: 0x04000B7A RID: 2938
		protected Panel pnlArea;

		// Token: 0x04000B7B RID: 2939
		protected Panel pnlSchool;

		// Token: 0x04000B7C RID: 2940
		protected DropDownList S1;

		// Token: 0x04000B7D RID: 2941
		protected DropDownList S2;

		// Token: 0x04000B7E RID: 2942
		protected DropDownList S3;

		// Token: 0x04000B7F RID: 2943
		protected DropDownList ddlChildSchool;

		// Token: 0x04000B80 RID: 2944
		protected Panel pnlclass;

		// Token: 0x04000B81 RID: 2945
		protected DropDownList ddlGrade;

		// Token: 0x04000B82 RID: 2946
		protected DropDownList ddlClass;

		// Token: 0x04000B83 RID: 2947
		protected Panel pnlroom;

		// Token: 0x04000B84 RID: 2948
		protected DropDownList ddlRoom;

		// Token: 0x04000B85 RID: 2949
		protected DropDownList dorpShowSize;

		// Token: 0x04000B86 RID: 2950
		protected DropDownList ddlPropertyCode;

		// Token: 0x04000B87 RID: 2951
		protected DropDownList dropType;

		// Token: 0x04000B88 RID: 2952
		protected TextBox inputName;

		// Token: 0x04000B89 RID: 2953
		protected Button btnSearch;

		// Token: 0x04000B8A RID: 2954
		protected GridView gvTestUsersList;

		// Token: 0x04000B8B RID: 2955
		protected AspNetPager AspNetPager1;

		// Token: 0x04000B8C RID: 2956
		protected Panel pnlButtons;

		// Token: 0x04000B8D RID: 2957
		protected CheckBox chkAll1;

		// Token: 0x04000B8E RID: 2958
		protected Button btnImport;

		// Token: 0x04000B8F RID: 2959
		protected Panel pnlAbility;

		// Token: 0x04000B90 RID: 2960
		protected DropDownList ddlTests;

		// Token: 0x04000B91 RID: 2961
		protected Button btnAbilityValue;

		// Token: 0x04000B92 RID: 2962
		protected Button btnPKC;

		// Token: 0x04000B93 RID: 2963
		protected Button btnDel;

		// Token: 0x04000B94 RID: 2964
		protected Button btnDelAll;

		// Token: 0x04000B95 RID: 2965
		protected Button btnBack;

		// Token: 0x04000B96 RID: 2966
		protected Panel pnlExpor;

		// Token: 0x04000B97 RID: 2967
		protected HtmlSelect dropShowDao;

		// Token: 0x04000B98 RID: 2968
		protected Button btnExportByClass;

		// Token: 0x04000B99 RID: 2969
		protected Button btnExportByRoom;

		// Token: 0x04000B9A RID: 2970
		protected Button btnExportByCheck;

		// Token: 0x04000B9B RID: 2971
		protected Button btnExportByLayout;

		// Token: 0x04000B9C RID: 2972
		protected Button btnExportByTicket;

		// Token: 0x04000B9D RID: 2973
		protected Button btnExportAllStudents;

		// Token: 0x04000B9E RID: 2974
		protected Button btnExportAllStudentsToExcel;

		// Token: 0x04000B9F RID: 2975
		protected Panel pnlHeadmaster;

		// Token: 0x04000BA0 RID: 2976
		protected CheckBox CheckBox1;

		// Token: 0x04000BA1 RID: 2977
		protected Button Button1;

		// Token: 0x04000BA2 RID: 2978
		protected HtmlGenericControl spnMessage;

		// Token: 0x04000BA3 RID: 2979
		protected HiddenField hidSchoolId;

		// Token: 0x04000BA4 RID: 2980
		protected HiddenField hidChildSchool;

		// Token: 0x04000BA5 RID: 2981
		protected HiddenField hidGradeId;

		// Token: 0x04000BA6 RID: 2982
		protected HiddenField hidClassId;

		// Token: 0x04000BA7 RID: 2983
		protected HiddenField hidContentCode;
	}
}
