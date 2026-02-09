using System;
using System.Collections;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NPOI.HSSF.UserModel;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.Admin.pkc_manage
{
	// Token: 0x020000B8 RID: 184
	public class pkc_rooms_list : AdminCommonJC
	{
		// Token: 0x06000504 RID: 1284 RVA: 0x00071178 File Offset: 0x0006F378
		protected void Page_Load(object sender, EventArgs e)
		{
			this.GetArea();
			bool flag = base.Request.QueryString["id"] != null;
			if (flag)
			{
				this.id = base.Request.QueryString["id"].ToString();
				this.tp = base.Request.QueryString["tp"].ToString();
				bool flag2 = !base.IsPostBack;
				if (flag2)
				{
					this.InitControls();
					this.BindData();
				}
			}
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x000707E6 File Offset: 0x0006E9E6
		protected void btnBack_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("pkc_tests_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00071208 File Offset: 0x0006F408
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = string.Empty;
			string text2 = string.Empty;
			bool flag = !base.IsPostBack;
			if (flag)
			{
				text = base.modelAreaUser.ColumnID.ToString();
				text2 = base.modelAreaUser.ColumnPath;
			}
			else
			{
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
				}
			}
			stringBuilder.Append(string.Concat(new string[]
			{
				"(SchoolId=",
				text,
				" or SchoolPath like '",
				text2,
				"|%')"
			}));
			bool flag5 = !string.IsNullOrEmpty(this.hidGradeId.Value);
			if (flag5)
			{
				bool flag6 = stringBuilder.Length > 0;
				if (flag6)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append(" a.GradeId='" + this.hidGradeId.Value + "'");
			}
			bool flag7 = !string.IsNullOrEmpty(this.hidClassId.Value);
			if (flag7)
			{
				bool flag8 = stringBuilder.Length > 0;
				if (flag8)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append(" a.ClassId='" + this.hidClassId.Value + "'");
			}
			bool flag9 = !string.IsNullOrEmpty(this.ddlRoomNum.SelectedValue) && !this.ddlRoomNum.SelectedValue.ToString().Equals("0");
			if (flag9)
			{
				bool flag10 = stringBuilder.Length > 0;
				if (flag10)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append(" a.RoomId='" + this.ddlRoomNum.SelectedValue.ToString() + "'");
			}
			bool flag11 = !string.IsNullOrEmpty(this.ddltype.SelectedValue) && !this.ddltype.SelectedValue.ToString().Equals("0");
			if (flag11)
			{
				bool flag12 = stringBuilder.Length > 0;
				if (flag12)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append(" a.Roomtype='" + this.ddltype.SelectedValue.ToString() + "'");
			}
			stringBuilder.Append(" and a.TestId='" + this.id + "'");
			bool flag13 = !string.IsNullOrEmpty(this.dorpShowSize.SelectedValue) && !this.dorpShowSize.SelectedValue.ToString().Equals("0");
			if (flag13)
			{
				this.AspNetPager1.PageSize = int.Parse(this.dorpShowSize.SelectedValue);
			}
			bool flag14 = !string.IsNullOrEmpty(this.dropType.SelectedValue) && !this.dropType.SelectedValue.ToString().Equals("0");
			if (flag14)
			{
				bool flag15 = stringBuilder.Length > 0;
				if (flag15)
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
						stringBuilder.Append("RoomLocation like '%" + this.inputName.Text + "%'");
					}
				}
				else
				{
					stringBuilder.Append("RoomTitle like '%" + this.inputName.Text + "%'");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00071660 File Offset: 0x0006F860
		private void BindData()
		{
			int num = 0;
			int num2 = 0;
			foreach (object obj in GetRecordByPageOrder.GetListByVW("PKC_Rooms", 0, "RoomLayout,RoomCapacity", "TestId='" + this.id + "' and IsEnabled = 1", "RoomNum asc", null).Tables[0].Rows)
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
					num2 += int.Parse(dataRow["RoomCapacity"].ToString());
				}
				catch (Exception)
				{
				}
			}
			string text2 = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "'", null).ToString();
			this.modeltests = this.blltests.GetModel(new Guid(this.id));
			GetRecordByPageOrder.BindColumnList("PKC_Tests", "TestId,TestTitle", "TestTitle", "TestId", "ColumnId=" + this.modeltests.ColumnId.ToString(), "TestAddDate desc", this.ddl_TestName, "0", true, "选择考试");
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("PKC_Rooms a left join PKC_Tests b on a.TestId=b.TestId left join BM_Areas c on a.SchoolId=c.ColumnID", where, null);
			this.AspNetPager1.CustomInfoHTML = string.Concat(new string[]
			{
				"共有<font color=red>",
				this.AspNetPager1.RecordCount.ToString(),
				"</font>条记录,可安排<font color=red>",
				num.ToString(),
				"</font>人，最多可安排<font color=red>",
				num2.ToString(),
				"</font>人。当前第<font color=red>",
				this.AspNetPager1.CurrentPageIndex.ToString(),
				"/",
				this.AspNetPager1.PageCount.ToString(),
				"</font>页,每页<font color=red>",
				this.AspNetPager1.PageSize.ToString(),
				"</font>条记录&nbsp &nbsp本次考试考生<font color=red>",
				text2,
				"</font>人"
			});
			DataSet list = GetRecordByPageOrder.GetList("PKC_Rooms a left join PKC_Tests b on a.TestId=b.TestId left join BM_Areas c on a.SchoolId=c.ColumnID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.TestTitle,c.AreaName", where, "RoomNum asc", null);
			this.gvRoomList.DataSource = list;
			this.gvRoomList.DataBind();
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00071980 File Offset: 0x0006FB80
		private void BindTermInfos(string schoolId, string selectedValue = "")
		{
			YunEdu.BLL.JC_TermInfos jc_TermInfos = new YunEdu.BLL.JC_TermInfos();
			DataSet list = jc_TermInfos.GetList("SchoolColumnId=" + schoolId);
			bool flag = list != null && list.Tables.Count > 0;
			if (flag)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlTerm, list.Tables[0], "", "FullTermName", "ID", "请选择", "");
				bool flag2 = !string.IsNullOrEmpty(selectedValue);
				if (flag2)
				{
					this.ddlTerm.SelectedValue = selectedValue;
					this.hidTermId.Value = selectedValue;
					this.BindGradeInfos(new Guid(selectedValue), this.hidGradeId.Value);
				}
			}
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00071A34 File Offset: 0x0006FC34
		private void BindGradeInfos(Guid termId, string selectedValue = "")
		{
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			DataSet dataSet = new DataSet();
			bool flag = base.RoleLevel.Contains(4.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(1.ToString());
			if (flag)
			{
				YunEdu.BLL.JC_GradeInfos jc_GradeInfos2 = jc_GradeInfos;
				int top = 0;
				string str = "TermID='";
				Guid guid = termId;
				dataSet = jc_GradeInfos2.GetList(top, str + guid.ToString() + "'", "OrderId");
			}
			else
			{
				bool flag2 = base.RoleLevel.Contains(6.ToString());
				if (flag2)
				{
					dataSet = GetRecordByPageOrder.GetModel(string.Format("JC_Subjects a join JC_GradeInfos b on a.GradeID=b.ID and a.TeacherNo='{0}'", base.UserName), " distinct b.ID,b.GradeName", "", null);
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
							YunEdu.BLL.JC_GradeInfos jc_GradeInfos3 = jc_GradeInfos;
							int top2 = 0;
							string str2 = "TermID='";
							Guid guid = termId;
							dataSet = jc_GradeInfos3.GetList(top2, str2 + guid.ToString() + "'", "OrderId");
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

		// Token: 0x0600050B RID: 1291 RVA: 0x00071D04 File Offset: 0x0006FF04
		private void BindClassInfos(Guid gradeId, string selectedValue = "")
		{
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
			DataSet dataSet = new DataSet();
			bool flag = base.RoleLevel.Contains(4.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(1.ToString());
			if (flag)
			{
				dataSet = jc_ClassInfos.GetList(0, string.Format("GradeId='{0}'", gradeId.ToString()), "OrderId");
			}
			else
			{
				bool flag2 = base.RoleLevel.Contains(6.ToString());
				if (flag2)
				{
					dataSet = GetRecordByPageOrder.GetModel(string.Format("JC_Subjects a join JC_ClassInfos b on a.ClassID=b.ID and a.TeacherNo='{0}' and a.GradeID='{1}'", base.UserName, gradeId), "b.ID,b.ClassName", "", null);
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

		// Token: 0x0600050C RID: 1292 RVA: 0x00071FC0 File Offset: 0x000701C0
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
				GetRecordByPageOrder.BindDropDownList(this.ddlTerm, null, "", "GradeName", "ID", "请选择学期", "");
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
					this.BindTermInfos(array[3], this.hidTermId.Value);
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
					this.BindTermInfos(array[4], this.hidTermId.Value);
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

		// Token: 0x0600050D RID: 1293 RVA: 0x00072588 File Offset: 0x00070788
		private void InitControls()
		{
			GetRecordByPageOrder.BindColumnList("PKC_Rooms", "RoomId,RoomNum", "RoomNum", "RoomId", "TestId='" + this.id + "'", "RoomNum asc", this.ddlRoomNum, "0", true, "考场号");
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x000725DC File Offset: 0x000707DC
		protected void btnRoomLayout_Click(object sender, EventArgs e)
		{
			string value = this.txtRoomLayout.Value;
			string value2 = this.sltRoomType.Value;
			int num = 0;
			string[] array = value.Split(new char[]
			{
				'|'
			});
			int[] array2 = new int[array.Length];
			int i = 0;
			while (i < array.Length)
			{
				int num2;
				bool flag = int.TryParse(array[i], out num2);
				if (flag)
				{
					bool flag2 = int.Parse(array[i]) <= 20;
					if (flag2)
					{
						array2[i] = Convert.ToInt32(array[i]);
						i++;
						continue;
					}
					MessageBox.Show(this, "每列长度不可以超过20个人！请重新输入");
				}
				else
				{
					MessageBox.Show(this, "请输入正确的格式和数字！");
				}
				return;
			}
			for (int j = 0; j < array2.Length; j++)
			{
				num += array2[j];
			}
			bool flag3 = value2.Equals("1");
			if (flag3)
			{
				for (int k = 0; k < array.Length; k++)
				{
					bool flag4 = array[0].Equals(array[k]);
					if (!flag4)
					{
						MessageBox.Show(this, "考场类型要与考场布局相匹配，考场类型为S的必须列数相等！");
						return;
					}
				}
			}
			int num3 = 0;
			int num4 = 0;
			foreach (object obj in this.gvRoomList.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				bool flag5 = checkBox != null;
				if (flag5)
				{
					bool @checked = checkBox.Checked;
					if (@checked)
					{
						num4++;
						this.modelrooms = this.bllrooms.GetModel(new Guid(this.gvRoomList.DataKeys[gridViewRow.RowIndex][0].ToString()));
						int num5 = num;
						int? roomCapacity = this.modelrooms.RoomCapacity;
						bool flag6 = num5 <= roomCapacity.GetValueOrDefault() & roomCapacity != null;
						if (flag6)
						{
							this.modelrooms.RoomType = new int?(int.Parse(value2));
							this.modelrooms.RoomLayout = this.txtRoomLayout.Value;
							this.bllrooms.Update(this.modelrooms);
						}
						else
						{
							num3++;
						}
					}
				}
			}
			bool flag7 = num4 == 0;
			if (flag7)
			{
				MessageBox.Show(this, "请选择要修改的记录！");
				return;
			}
			bool flag8 = num3 == 0;
			if (flag8)
			{
				MessageBox.Show(this, "修改成功！");
			}
			else
			{
				MessageBox.Show(this, "批量修改失败！存在考场布局编排的人数大于考场容量的考场!");
			}
			this.BindData();
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x000728B4 File Offset: 0x00070AB4
		protected void btnDelete_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			foreach (object obj in this.gvRoomList.Rows)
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
						bool flag2 = !this.bllrooms.Delete(new Guid(this.gvRoomList.DataKeys[gridViewRow.RowIndex][0].ToString()));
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

		// Token: 0x06000510 RID: 1296 RVA: 0x000729D8 File Offset: 0x00070BD8
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x000729E4 File Offset: 0x00070BE4
		protected void btnSort_Click(object sender, EventArgs e)
		{
			bool flag = this.gvRoomList.Rows.Count < 1;
			if (!flag)
			{
				bool flag2 = false;
				int num = 0;
				foreach (object obj in this.gvRoomList.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					string g = this.gvRoomList.DataKeys[gridViewRow.RowIndex][0].ToString();
					this.modelrooms = this.bllrooms.GetModel(new Guid(g));
					bool flag3 = ((TextBox)gridViewRow.FindControl("txtSort")).Text.Trim() == string.Empty;
					if (flag3)
					{
						int value = 0;
					}
					else
					{
						int value;
						bool flag4 = int.TryParse(((TextBox)gridViewRow.FindControl("txtSort")).Text.Trim(), out value);
						if (flag4)
						{
							int count = GetRecordByPageOrder.GetCount("PKC_Rooms", string.Concat(new string[]
							{
								"TestId='",
								this.id,
								"' and RoomNum='",
								value.ToString(),
								"'"
							}), null);
							bool flag5 = count == 0;
							if (flag5)
							{
								this.modelrooms.RoomNum = new int?(value);
								flag2 = this.bllrooms.Update(this.modelrooms);
							}
							else
							{
								foreach (object obj2 in GetRecordByPageOrder.GetModel("PKC_Rooms", "RoomId", string.Concat(new string[]
								{
									"TestId='",
									this.id,
									"' and RoomNum='",
									value.ToString(),
									"'"
								}), null).Tables[0].Rows)
								{
									DataRow dataRow = (DataRow)obj2;
									this.modelrooms2 = this.bllrooms2.GetModel(new Guid(dataRow["RoomId"].ToString()));
									this.modelrooms2.RoomNum = new int?(0);
									this.bllrooms2.Update(this.modelrooms2);
								}
								this.modelrooms.RoomNum = new int?(value);
								flag2 = this.bllrooms.Update(this.modelrooms);
							}
						}
						else
						{
							num++;
						}
					}
				}
				bool flag6 = num == 0;
				if (flag6)
				{
					bool flag7 = flag2;
					if (flag7)
					{
						MessageBox.Show(this, "保存考场号成功！");
						this.BindData();
					}
					else
					{
						MessageBox.Show(this, "保存考场号失败！");
					}
				}
				else
				{
					MessageBox.Show(this, "保存考场号失败！存在考场号不符合规范，请输入纯数字，并且考场号不能重复");
				}
				this.BindData();
			}
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x000729D8 File Offset: 0x00070BD8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00072D04 File Offset: 0x00070F04
		protected void btnReuseRooms_Click(object sender, EventArgs e)
		{
			string text = this.ddl_TestName.SelectedValue.ToString();
			bool flag = !string.IsNullOrWhiteSpace(text) && !text.Equals("0");
			if (flag)
			{
				foreach (object obj in GetRecordByPageOrder.GetListByVW("PKC_Rooms", 0, "*", "TestId='" + text + "'", "CreateDate desc", null).Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					try
					{
						this.modelrooms = this.bllrooms.GetModel(new Guid(dataRow["RoomId"].ToString()));
						bool flag2 = this.modelrooms != null;
						if (flag2)
						{
							string roomTitle = this.modelrooms.RoomTitle;
							int value = this.modelrooms.RoomNum.Value;
							string roomLocation = this.modelrooms.RoomLocation;
							string roomLayout = this.modelrooms.RoomLayout;
							int value2 = this.modelrooms.RoomType.Value;
							bool isEnabled = this.modelrooms.IsEnabled;
							int value3 = this.modelrooms.SchoolId.Value;
							string schoolPath = this.modelrooms.SchoolPath;
							string roomInstruction = this.modelrooms.RoomInstruction;
							int value4 = this.modelrooms.RoomCapacity.Value;
							int count = GetRecordByPageOrder.GetCount("PKC_Rooms", string.Concat(new string[]
							{
								"TestId='",
								this.id,
								"' and RoomNum='",
								value.ToString(),
								"'"
							}), null);
							bool flag3 = count == 0;
							if (flag3)
							{
								this.modelrooms = new YunEdu.Model.PKC_Rooms();
								this.modelrooms.TestId = new Guid(this.id);
								this.modelrooms.RoomTitle = roomTitle;
								this.modelrooms.RoomType = new int?(value2);
								this.modelrooms.RoomNum = new int?(value);
								this.modelrooms.RoomLocation = roomLocation;
								this.modelrooms.RoomLayout = roomLayout;
								this.modelrooms.IsEnabled = isEnabled;
								this.modelrooms.CreateDate = new DateTime?(DateTime.Now);
								this.modelrooms.SchoolId = new int?(value3);
								this.modelrooms.SchoolPath = schoolPath;
								this.modelrooms.RoomCapacity = new int?(value4);
								this.modelrooms.RoomInstruction = roomInstruction;
								this.modeltests = this.blltests.GetModel(new Guid(this.id));
								this.modelrooms.SchoolYear = this.modeltests.SchoolYear;
								this.bllrooms.Add(this.modelrooms);
							}
						}
					}
					catch (Exception)
					{
					}
				}
				this.BindData();
			}
			else
			{
				MessageBox.Show(this, "请选择考试！");
			}
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x0007305C File Offset: 0x0007125C
		protected void btnImpotRooms_Click(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.fupScore.FileName.Length == 0;
				if (flag)
				{
					this.lblMessage.Text = "你没有选择导入的Excel文件！";
					return;
				}
				bool flag2 = Path.GetExtension(this.fupScore.FileName) != ".xls" && Path.GetExtension(this.fupScore.FileName) != ".xlsx";
				if (flag2)
				{
					this.lblMessage.Text = "请选择Excel格式“*.xls,*.xlsx”的文件！";
					return;
				}
				UpLoad upLoad = new UpLoad();
				UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fupScore, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
				DataTable excelData = this.GetExcelData(uploadFileInfo.RelativePath);
				this.ImportData(excelData);
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, "出现错误：" + ex.Message);
			}
			this.BindData();
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00073160 File Offset: 0x00071360
		private DataTable GetExcelData(string fileName)
		{
			string path = base.Server.MapPath(fileName);
			HSSFWorkbook hssfworkbook;
			using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read))
			{
				hssfworkbook = new HSSFWorkbook(fileStream);
			}
			HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.GetSheetAt(0);
			IEnumerator rowEnumerator = hssfsheet.GetRowEnumerator();
			DataTable dataTable = new DataTable();
			bool flag = rowEnumerator.MoveNext();
			if (flag)
			{
				HSSFRow hssfrow = (HSSFRow)rowEnumerator.Current;
				for (int i = 0; i < (int)hssfrow.LastCellNum; i++)
				{
					HSSFCell hssfcell = (HSSFCell)hssfrow.GetCell(i);
					bool flag2 = hssfcell != null;
					if (flag2)
					{
						dataTable.Columns.Add(hssfcell.ToString().Trim());
					}
				}
				while (rowEnumerator.MoveNext())
				{
					object obj = rowEnumerator.Current;
					HSSFRow hssfrow2 = (HSSFRow)obj;
					DataRow dataRow = dataTable.NewRow();
					for (int j = 0; j < (int)hssfrow2.LastCellNum; j++)
					{
						HSSFCell hssfcell2 = (HSSFCell)hssfrow2.GetCell(j);
						bool flag3 = hssfcell2 != null;
						if (flag3)
						{
							dataRow[j] = hssfcell2.ToString().Trim();
						}
						else
						{
							dataRow[j] = null;
						}
					}
					dataTable.Rows.Add(dataRow);
				}
				return dataTable;
			}
			throw new Exception("无效格式");
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x000732E4 File Offset: 0x000714E4
		private void ImportData(DataTable dt)
		{
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				bool flag = !this.CheckExcel(dt);
				if (flag)
				{
					MessageBox.Show(this, "导入失败！");
				}
				else
				{
					int num = 0;
					int i = 0;
					while (i < dt.Rows.Count)
					{
						bool flag2 = !string.IsNullOrEmpty(dt.Rows[i]["考场名称"].ToString());
						if (flag2)
						{
							int num2 = 0;
							string[] array = dt.Rows[i]["考场布局"].ToString().Split(new char[]
							{
								'|'
							});
							int[] array2 = new int[array.Length];
							for (int j = 0; j < array.Length; j++)
							{
								array2[j] = Convert.ToInt32(array[j]);
							}
							for (int k = 0; k < array2.Length; k++)
							{
								num2 += array2[k];
							}
							bool flag3 = num2 <= int.Parse(dt.Rows[i]["考场容量"].ToString());
							if (flag3)
							{
								int count = GetRecordByPageOrder.GetCount("PKC_Rooms", string.Concat(new string[]
								{
									"TestId='",
									this.id,
									"' and RoomNum='",
									dt.Rows[i]["考场号"].ToString(),
									"'"
								}), null);
								bool flag4 = count == 0;
								if (flag4)
								{
									YunEdu.Model.PKC_Rooms pkc_Rooms = new YunEdu.Model.PKC_Rooms();
									pkc_Rooms.TestId = new Guid(this.id);
									pkc_Rooms.SchoolId = new int?(base.modelAreaUser.ColumnID);
									pkc_Rooms.SchoolPath = base.modelAreaUser.ColumnPath;
									pkc_Rooms.CreateDate = new DateTime?(DateTime.Now);
									pkc_Rooms.RoomTitle = dt.Rows[i]["考场名称"].ToString();
									bool flag5 = !string.IsNullOrEmpty(dt.Rows[i]["考场号"].ToString());
									if (flag5)
									{
										pkc_Rooms.RoomNum = new int?(int.Parse(dt.Rows[i]["考场号"].ToString()));
									}
									pkc_Rooms.RoomLocation = dt.Rows[i]["考场所在位置"].ToString();
									pkc_Rooms.RoomLayout = dt.Rows[i]["考场布局"].ToString();
									pkc_Rooms.RoomInstruction = dt.Rows[i]["考场说明"].ToString();
									pkc_Rooms.RoomCapacity = new int?(int.Parse(dt.Rows[i]["考场容量"].ToString()));
									bool flag6 = dt.Rows[i]["是否可用"].ToString().Equals("是");
									if (flag6)
									{
										pkc_Rooms.IsEnabled = true;
									}
									else
									{
										pkc_Rooms.IsEnabled = false;
									}
									bool flag7 = dt.Rows[i]["考场类型"].ToString().Equals("川型");
									if (flag7)
									{
										pkc_Rooms.RoomType = new int?(2);
									}
									else
									{
										pkc_Rooms.RoomType = new int?(1);
									}
									bool flag8 = !string.IsNullOrEmpty(dt.Rows[i]["关联班级"].ToString());
									if (flag8)
									{
										YunEdu.Model.JC_ClassInfos model = jc_ClassInfos.GetModel(dt.Rows[i]["关联班级"].ToString(), base.modelAreaUser.ColumnID.ToString());
										bool flag9 = model != null;
										if (!flag9)
										{
											stringBuilder.Append("<li style=\"color: Black;display:inline;\">导入失败!关联班级 " + dt.Rows[i]["关联班级"].ToString() + "不存在！</li>");
											goto IL_45C;
										}
										pkc_Rooms.ClassId = model.ID;
									}
									new YunEdu.BLL.PKC_Rooms().Add(pkc_Rooms);
									num++;
								}
							}
						}
						IL_45C:
						i++;
						continue;
						goto IL_45C;
					}
					stringBuilder.Append("<li style=\"color: Black;display:inline;\">成功导入 " + num.ToString() + "个 考场！</li>");
					Label label = this.lblMessage;
					label.Text += stringBuilder.ToString();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x000737CC File Offset: 0x000719CC
		private bool CheckExcel(DataTable dt)
		{
			bool result = false;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = false;
			bool flag7 = false;
			bool flag8 = false;
			string text = string.Empty;
			bool flag9 = dt.Columns.Contains("考场名称");
			if (flag9)
			{
				flag = true;
			}
			bool flag10 = dt.Columns.Contains("是否可用");
			if (flag10)
			{
				flag5 = true;
			}
			bool flag11 = dt.Columns.Contains("考场布局");
			if (flag11)
			{
				flag6 = true;
			}
			bool flag12 = dt.Columns.Contains("考场容量");
			if (flag12)
			{
				flag7 = true;
			}
			bool flag13 = dt.Columns.Contains("考场说明");
			if (flag13)
			{
				flag8 = true;
			}
			bool flag14 = dt.Columns.Contains("考场号");
			if (flag14)
			{
				flag2 = true;
			}
			bool flag15 = dt.Columns.Contains("考场所在位置");
			if (flag15)
			{
				flag3 = true;
			}
			bool flag16 = dt.Columns.Contains("考场类型");
			if (flag16)
			{
				flag4 = true;
			}
			bool flag17 = !flag;
			if (flag17)
			{
				text += "<li>“考场名称”标题未找到</li>";
			}
			bool flag18 = !flag5;
			if (flag18)
			{
				text += "<li>“是否可用”标题未找到</li>";
			}
			bool flag19 = !flag6;
			if (flag19)
			{
				text += "<li>“考场布局”标题未找到</li>";
			}
			bool flag20 = !flag7;
			if (flag20)
			{
				text += "<li>“考场容量”标题未找到</li>";
			}
			bool flag21 = !flag8;
			if (flag21)
			{
				text += "<li>“考场说明”标题未找到</li>";
			}
			bool flag22 = !flag2;
			if (flag22)
			{
				text += "<li>“考场号”标题未找到</li>";
			}
			bool flag23 = !flag3;
			if (flag23)
			{
				text += "<li>“考场所在位置”标题未找到</li>";
			}
			bool flag24 = !flag4;
			if (flag24)
			{
				text += "<li>“考场类型”标题未找到</li>";
			}
			bool flag25 = flag && flag2 && flag3 && flag4 && flag5 && flag6 && flag7 && flag8;
			if (flag25)
			{
				result = true;
			}
			else
			{
				text += "<li>导入文件的标题内容格式不正确！</li>";
			}
			this.lblMessage.Text = text;
			return result;
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x000739D4 File Offset: 0x00071BD4
		protected void btnDownloadRooms_Click(object sender, EventArgs e)
		{
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("考场模板.xls", Encoding.UTF8));
			string filename = base.Server.MapPath("/Admin/pkc_manage/userfiles/考场模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x04000A24 RID: 2596
		private string id;

		// Token: 0x04000A25 RID: 2597
		private string tp;

		// Token: 0x04000A26 RID: 2598
		private YunEdu.BLL.PKC_Rooms bllrooms = new YunEdu.BLL.PKC_Rooms();

		// Token: 0x04000A27 RID: 2599
		private YunEdu.Model.PKC_Rooms modelrooms = new YunEdu.Model.PKC_Rooms();

		// Token: 0x04000A28 RID: 2600
		private YunEdu.BLL.PKC_Rooms bllrooms2 = new YunEdu.BLL.PKC_Rooms();

		// Token: 0x04000A29 RID: 2601
		private YunEdu.Model.PKC_Rooms modelrooms2 = new YunEdu.Model.PKC_Rooms();

		// Token: 0x04000A2A RID: 2602
		private YunEdu.BLL.PKC_Tests blltests = new YunEdu.BLL.PKC_Tests();

		// Token: 0x04000A2B RID: 2603
		private YunEdu.Model.PKC_Tests modeltests = new YunEdu.Model.PKC_Tests();

		// Token: 0x04000A2C RID: 2604
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000A2D RID: 2605
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000A2E RID: 2606
		protected HtmlForm form1;

		// Token: 0x04000A2F RID: 2607
		protected Panel pnlButtons;

		// Token: 0x04000A30 RID: 2608
		protected Button btnOpen;

		// Token: 0x04000A31 RID: 2609
		protected Panel pnlSet;

		// Token: 0x04000A32 RID: 2610
		protected Button btnAdd;

		// Token: 0x04000A33 RID: 2611
		protected Button btnSort;

		// Token: 0x04000A34 RID: 2612
		protected Panel pnlImpotRooms;

		// Token: 0x04000A35 RID: 2613
		protected FileUpload fupScore;

		// Token: 0x04000A36 RID: 2614
		protected Button btnImpotRooms;

		// Token: 0x04000A37 RID: 2615
		protected Button btnDownloadRooms;

		// Token: 0x04000A38 RID: 2616
		protected Button btnDel;

		// Token: 0x04000A39 RID: 2617
		protected Button btnBack;

		// Token: 0x04000A3A RID: 2618
		protected Panel pnlRooms;

		// Token: 0x04000A3B RID: 2619
		protected Button btnRoomLayout;

		// Token: 0x04000A3C RID: 2620
		protected HtmlSelect sltRoomType;

		// Token: 0x04000A3D RID: 2621
		protected HtmlInputText txtRoomLayout;

		// Token: 0x04000A3E RID: 2622
		protected DropDownList ddl_TestName;

		// Token: 0x04000A3F RID: 2623
		protected Button btnReuseRooms;

		// Token: 0x04000A40 RID: 2624
		protected Button btnSelect;

		// Token: 0x04000A41 RID: 2625
		protected Panel pnlRoomLayout;

		// Token: 0x04000A42 RID: 2626
		protected Panel pnlSearch;

		// Token: 0x04000A43 RID: 2627
		protected Panel pnlArea;

		// Token: 0x04000A44 RID: 2628
		protected Panel pnlSchool;

		// Token: 0x04000A45 RID: 2629
		protected DropDownList S1;

		// Token: 0x04000A46 RID: 2630
		protected DropDownList S2;

		// Token: 0x04000A47 RID: 2631
		protected DropDownList S3;

		// Token: 0x04000A48 RID: 2632
		protected DropDownList ddlChildSchool;

		// Token: 0x04000A49 RID: 2633
		protected DropDownList ddlTerm;

		// Token: 0x04000A4A RID: 2634
		protected DropDownList ddlGrade;

		// Token: 0x04000A4B RID: 2635
		protected DropDownList ddlClass;

		// Token: 0x04000A4C RID: 2636
		protected DropDownList dorpShowSize;

		// Token: 0x04000A4D RID: 2637
		protected DropDownList ddlRoomNum;

		// Token: 0x04000A4E RID: 2638
		protected DropDownList ddltype;

		// Token: 0x04000A4F RID: 2639
		protected DropDownList dropType;

		// Token: 0x04000A50 RID: 2640
		protected TextBox inputName;

		// Token: 0x04000A51 RID: 2641
		protected Button btnSearch;

		// Token: 0x04000A52 RID: 2642
		protected GridView gvRoomList;

		// Token: 0x04000A53 RID: 2643
		protected AspNetPager AspNetPager1;

		// Token: 0x04000A54 RID: 2644
		protected Label lblMessage;

		// Token: 0x04000A55 RID: 2645
		protected HiddenField hidSchoolId;

		// Token: 0x04000A56 RID: 2646
		protected HiddenField hidChildSchool;

		// Token: 0x04000A57 RID: 2647
		protected HiddenField hidTermId;

		// Token: 0x04000A58 RID: 2648
		protected HiddenField hidGradeId;

		// Token: 0x04000A59 RID: 2649
		protected HiddenField hidClassId;

		// Token: 0x04000A5A RID: 2650
		protected HiddenField hidContentCode;
	}
}
