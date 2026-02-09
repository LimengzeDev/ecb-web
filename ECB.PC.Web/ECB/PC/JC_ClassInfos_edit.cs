using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using XYArea.Grade;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200007C RID: 124
	public class JC_ClassInfos_edit : AdminCommonJC
	{
		// Token: 0x06000310 RID: 784 RVA: 0x00039AD0 File Offset: 0x00037CD0
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Grade1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Grade1.RoleLevel = base.RoleLevel;
			this.Area_Grade1.UserId = base.UserId;
			this.Area_Grade1.UserName = base.UserName;
			bool flag = base.Request.QueryString["ID"] != null;
			if (flag)
			{
				this.id = base.Request.QueryString["ID"].ToString();
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				this.DropClassType();
				DataTable dt = this.bll_ecb_place.GetClassPlaceList(base.modelAreaUser.ColumnID).Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlPlace, dt, "", "Name", "Id", "请选择", "");
				CodeTable.BindDropDownList(this.ddlRule, typeof(CodeTable.Namerule));
				bool flag3 = !string.IsNullOrWhiteSpace(this.id);
				if (flag3)
				{
					this.Show();
				}
			}
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00039BFC File Offset: 0x00037DFC
		private void DropClassType()
		{
			DataTable dataTable = new YunEdu.BLL.Site_DictType().GetList("DictTypeNo='C2' OR DictTypeNo='ClassProperty'").Tables[0];
			DataTable dt = new YunEdu.BLL.Site_Dictionary().GetAllList().Tables[0];
			dataTable.DefaultView.RowFilter = "DictTypeNo='C2'";
			bool flag = dataTable.DefaultView.Count > 0;
			if (flag)
			{
				GetRecordByPageOrder.BindDropDownList(this.dropType, dt, (int)dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"], "请选择类型", "");
			}
			dataTable.DefaultView.RowFilter = "DictTypeNo='ClassProperty'";
			bool flag2 = dataTable.DefaultView.Count > 0;
			if (flag2)
			{
				GetRecordByPageOrder.BindDropDownList(this.dropProperty, dt, (int)dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"], "请选择性质", "");
			}
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00039D00 File Offset: 0x00037F00
		private void Add()
		{
			bool flag = this.ddlNominate.SelectedValue == "0";
			string text;
			if (flag)
			{
				text = this.spanClassHeadName.InnerText.Trim() + "（" + this.txtName.Text.Trim() + "）班";
			}
			else
			{
				text = this.txtNonName.Text.Trim();
			}
			bool flag2 = this.bllClass.GetRecordCount(string.Format("GradeId='{0}' AND ClassName='{1}'", this.Area_Grade1.GradeId, text)) > 0;
			if (flag2)
			{
				MessageBox.Show(this, "添加失败：" + text + " 已存在！");
			}
			else
			{
				ECB.PC.Model.JC_ClassInfos jc_ClassInfos = new ECB.PC.Model.JC_ClassInfos();
				jc_ClassInfos.ClassName = text;
				jc_ClassInfos.ClassTypeCode = this.dropType.SelectedValue;
				jc_ClassInfos.ClassPropertyCode = this.dropProperty.SelectedValue;
				jc_ClassInfos.SchoolId = this.Area_Grade1.CurrentColumnId.Value.ToString();
				jc_ClassInfos.SchoolColumnPath = this.Area_Grade1.CurrentColumnPath;
				jc_ClassInfos.GradeId = new Guid(this.Area_Grade1.GradeId);
				jc_ClassInfos.ClassDesc = StringHelper.ToText(this.txtSummary.Text);
				bool flag3 = !string.IsNullOrEmpty(this.hidTeacherNo.Value);
				if (flag3)
				{
					jc_ClassInfos.HeadTeacherName = new YunEdu.BLL.UserInfos().GetModelByUserNo(this.hidTeacherNo.Value).TName;
				}
				bool @checked = this.chkIsCreatePlace.Checked;
				if (@checked)
				{
					bool flag4 = this.bll_ecb_place.GetRecordCount(string.Concat(new string[]
					{
						"Name='",
						jc_ClassInfos.ClassName,
						"' AND ColumnId='",
						this.Area_Grade1.CurrentColumnId.Value.ToString(),
						"'"
					})) > 0;
					if (flag4)
					{
						MessageBox.Show(this, "当前班级已经存在同名场地，请勿重复创建！");
						return;
					}
					ECB.PC.Model.ecb_place ecb_place = new ECB.PC.Model.ecb_place();
					ecb_place.ColumnId = new int?(this.Area_Grade1.CurrentColumnId.Value);
					ecb_place.ColumnPath = this.Area_Grade1.CurrentColumnPath;
					ecb_place.Name = jc_ClassInfos.ClassName;
					ecb_place.CategoryCode = "01";
					ecb_place.Id = Guid.NewGuid();
					this.bll_ecb_place.Add(ecb_place);
					jc_ClassInfos.PlaceId = ecb_place.Id;
				}
				else
				{
					bool flag5 = !string.IsNullOrEmpty(this.ddlPlace.SelectedValue);
					if (flag5)
					{
						Guid guid = new Guid(this.ddlPlace.SelectedValue);
						ECB.PC.BLL.JC_ClassInfos jc_ClassInfos2 = this.bllClass;
						string str = "PlaceId='";
						Guid guid2 = guid;
						bool flag6 = jc_ClassInfos2.GetRecordCount(str + guid2.ToString() + "'") > 0;
						if (flag6)
						{
							MessageBox.Show(this, "当前场地已被其他班级绑定，请重新选择！");
							return;
						}
						jc_ClassInfos.PlaceId = guid;
					}
				}
				jc_ClassInfos.TeacherNo = this.hidTeacherNo.Value;
				jc_ClassInfos.ClassroomAddress = this.txtAddress.Text;
				YunEdu.Model.JC_GradeInfos model = this.bllGrade.GetModel(jc_ClassInfos.GradeId);
				jc_ClassInfos.SchoolYear = model.SchoolYear;
				bool visible = this.trRule.Visible;
				if (visible)
				{
					jc_ClassInfos.Namerule = this.ddlRule.SelectedValue;
				}
				jc_ClassInfos.OrderId = new int?(int.Parse(this.txtSort.Text));
				jc_ClassInfos.ID = Guid.NewGuid();
				bool flag7 = new ECB.PC.BLL.JC_ClassInfos().Add(jc_ClassInfos);
				if (flag7)
				{
					bool flag8 = model != null;
					if (flag8)
					{
						model.ClassNum++;
						this.bllGrade.Update(model);
					}
					MessageBox.ResponseScript(this, "alert('添加成功!');closeEdit('refresh');");
				}
				else
				{
					MessageBox.Show(this, "添加失败");
				}
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0003A124 File Offset: 0x00038324
		private void Show()
		{
			ECB.PC.Model.JC_ClassInfos jc_ClassInfos = new ECB.PC.Model.JC_ClassInfos();
			jc_ClassInfos = new ECB.PC.BLL.JC_ClassInfos().GetModel(new Guid(this.id));
			bool flag = jc_ClassInfos != null;
			if (flag)
			{
				this.txtBzrName.Text = jc_ClassInfos.HeadTeacherName;
				this.hidTeacherNo.Value = jc_ClassInfos.TeacherNo;
				this.txtSort.Text = jc_ClassInfos.OrderId.ToString();
				this.txtSummary.Text = StringHelper.ToHtml(jc_ClassInfos.ClassDesc);
				this.txtAddress.Text = jc_ClassInfos.ClassroomAddress;
				this.dropType.SelectedValue = jc_ClassInfos.ClassTypeCode;
				this.dropProperty.SelectedValue = jc_ClassInfos.ClassPropertyCode;
				DataTable dataTable = this.bllGrade.GetGradeBySchoolId(jc_ClassInfos.SchoolId).Tables[0];
				bool flag2 = base.RoleLevel.Contains(6.ToString()) && !base.RoleLevel.Contains(4.ToString());
				if (flag2)
				{
					dataTable = new YunEdu.BLL.JC_Subjects().GetTeachGrade(int.Parse(jc_ClassInfos.SchoolId), base.UserName).Tables[0];
				}
				this.Area_Grade1.CurrentColumnPath = jc_ClassInfos.SchoolColumnPath;
				this.Area_Grade1.GradeId = jc_ClassInfos.GradeId.ToString();
				this.ClassHeadName();
				bool flag3 = jc_ClassInfos.ClassName.IndexOf("（") > 0 && jc_ClassInfos.ClassName.IndexOf("）") > 0;
				if (flag3)
				{
					this.trName.Visible = true;
					this.trNonName.Visible = false;
					this.txtName.Text = jc_ClassInfos.ClassName.Substring(jc_ClassInfos.ClassName.IndexOf("（") + 1, jc_ClassInfos.ClassName.IndexOf("）") - jc_ClassInfos.ClassName.IndexOf("（") - 1);
					this.ddlNominate.SelectedValue = "0";
				}
				else
				{
					this.trName.Visible = false;
					this.trNonName.Visible = true;
					this.txtNonName.Text = jc_ClassInfos.ClassName;
					this.ddlNominate.SelectedValue = "1";
				}
				bool flag4 = !string.IsNullOrEmpty(jc_ClassInfos.Namerule);
				if (flag4)
				{
					this.ddlRule.SelectedValue = jc_ClassInfos.Namerule;
					this.trRule.Visible = true;
				}
				this.ddlPlace.SelectedValue = jc_ClassInfos.PlaceId.ToString();
				this.trIsCreatePlace.Visible = false;
			}
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0003A3F0 File Offset: 0x000385F0
		private void Edit()
		{
			ECB.PC.Model.JC_ClassInfos model = new ECB.PC.BLL.JC_ClassInfos().GetModel(new Guid(this.id));
			bool flag = model != null;
			if (flag)
			{
				bool flag2 = this.ddlNominate.SelectedValue == "0";
				string text;
				if (flag2)
				{
					text = this.spanClassHeadName.InnerText.Trim() + "（" + this.txtName.Text.Trim() + "）班";
				}
				else
				{
					text = this.txtNonName.Text.Trim();
				}
				bool flag3 = model.ClassName != text && this.bllClass.GetRecordCount(string.Format("GradeId='{0}' AND ClassName='{1}'", this.Area_Grade1.GradeId, text)) > 0;
				if (flag3)
				{
					MessageBox.Show(this, "修改失败：" + text + " 已存在！");
				}
				else
				{
					ECB.PC.Model.JC_ClassInfos jc_ClassInfos = new ECB.PC.Model.JC_ClassInfos();
					jc_ClassInfos.ID = model.ID;
					jc_ClassInfos.ClassName = text;
					jc_ClassInfos.ClassTypeCode = this.dropType.SelectedValue;
					jc_ClassInfos.ClassPropertyCode = this.dropProperty.SelectedValue;
					jc_ClassInfos.SchoolId = this.Area_Grade1.CurrentColumnId.Value.ToString();
					jc_ClassInfos.SchoolColumnPath = this.Area_Grade1.CurrentColumnPath;
					jc_ClassInfos.GradeId = new Guid(this.Area_Grade1.GradeId);
					jc_ClassInfos.ClassDesc = StringHelper.ToText(this.txtSummary.Text);
					bool flag4 = !string.IsNullOrEmpty(this.hidTeacherNo.Value);
					if (flag4)
					{
						jc_ClassInfos.HeadTeacherName = new YunEdu.BLL.UserInfos().GetModelByUserNo(this.hidTeacherNo.Value).TName;
					}
					bool flag5 = !string.IsNullOrEmpty(this.ddlPlace.SelectedValue);
					if (flag5)
					{
						Guid guid = new Guid(this.ddlPlace.SelectedValue);
						bool flag6 = jc_ClassInfos.PlaceId != guid;
						if (flag6)
						{
							ECB.PC.BLL.JC_ClassInfos jc_ClassInfos2 = this.bllClass;
							string[] array = new string[5];
							array[0] = "PlaceId='";
							int num = 1;
							Guid guid2 = guid;
							array[num] = guid2.ToString();
							array[2] = "' and ID<>'";
							array[3] = jc_ClassInfos.ID.ToString();
							array[4] = "'";
							bool flag7 = jc_ClassInfos2.GetRecordCount(string.Concat(array)) > 0;
							if (flag7)
							{
								MessageBox.Show(this, "当前场地已被其他班级绑定，请重新选择！");
								return;
							}
							jc_ClassInfos.PlaceId = guid;
						}
					}
					jc_ClassInfos.TeacherNo = this.hidTeacherNo.Value;
					jc_ClassInfos.ClassroomAddress = this.txtAddress.Text;
					jc_ClassInfos.SchoolYear = model.SchoolYear;
					bool visible = this.trRule.Visible;
					if (visible)
					{
						jc_ClassInfos.Namerule = this.ddlRule.SelectedValue;
					}
					int value = 0;
					int.TryParse(this.txtSort.Text, out value);
					jc_ClassInfos.OrderId = new int?(value);
					bool flag8 = new ECB.PC.BLL.JC_ClassInfos().Update(jc_ClassInfos);
					bool flag9 = flag8;
					if (flag9)
					{
						MessageBox.ResponseScript(this, "alert('修改成功!');closeEdit('refresh');");
					}
					else
					{
						MessageBox.Show(this, "修改失败");
					}
				}
			}
			else
			{
				MessageBox.Show(this, "修改失败：数据不存在或被删除");
			}
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0003A740 File Offset: 0x00038940
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			bool flag = this.id == string.Empty;
			if (flag)
			{
				this.Add();
			}
			else
			{
				this.Edit();
			}
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0003A778 File Offset: 0x00038978
		private void ClassHeadName()
		{
			YunEdu.Model.JC_GradeInfos model = this.bllGrade.GetModel(new Guid(this.Area_Grade1.GradeId));
			DataSet list = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId = 40");
			bool flag = model != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0;
			if (flag)
			{
				list.Tables[0].DefaultView.RowFilter = "DictValue > 20 AND DictValue < 30 AND DictValue = '" + model.GradeCode + "'";
				bool flag2 = list.Tables[0].DefaultView.Count > 0;
				if (flag2)
				{
					this.trRule.Visible = true;
					bool flag3 = this.ddlRule.SelectedValue == 1.ToString();
					if (flag3)
					{
						this.spanClassHeadName.InnerText = list.Tables[0].DefaultView.ToTable().Rows[0]["DictText"].ToString();
					}
					else
					{
						bool flag4 = this.ddlRule.SelectedValue == 2.ToString();
						if (flag4)
						{
							string gradeCode = model.GradeCode;
							string a = gradeCode;
							if (!(a == "21"))
							{
								if (!(a == "22"))
								{
									if (a == "23")
									{
										this.spanClassHeadName.InnerText = "九";
									}
								}
								else
								{
									this.spanClassHeadName.InnerText = "八";
								}
							}
							else
							{
								this.spanClassHeadName.InnerText = "七";
							}
						}
					}
				}
				else
				{
					this.trRule.Visible = false;
					list.Tables[0].DefaultView.RowFilter = "DictValue > 30 AND DictValue = '" + model.GradeCode + "'";
					bool flag5 = list.Tables[0].DefaultView.Count > 0;
					if (flag5)
					{
						this.spanClassHeadName.InnerText = list.Tables[0].DefaultView.ToTable().Rows[0]["DictText"].ToString();
					}
					else
					{
						list.Tables[0].DefaultView.RowFilter = "DictValue < 20 AND DictValue = '" + model.GradeCode + "'";
						bool flag6 = list.Tables[0].DefaultView.Count > 0;
						if (flag6)
						{
							this.spanClassHeadName.InnerText = list.Tables[0].DefaultView.ToTable().Rows[0]["DictText"].ToString().Substring(0, 1);
						}
					}
				}
			}
			else
			{
				this.trRule.Visible = false;
			}
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0003AA7C File Offset: 0x00038C7C
		protected void ddlRule_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.ClassHeadName();
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0003AA88 File Offset: 0x00038C88
		protected void Area_Grade1_GradeSelectChanged(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(this.Area_Grade1.GradeId);
			if (flag)
			{
				this.ClassHeadName();
			}
			else
			{
				this.spanClassHeadName.InnerText = string.Empty;
			}
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0003AACC File Offset: 0x00038CCC
		protected void ddlNominate_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool flag = this.ddlNominate.SelectedValue == "0";
			if (flag)
			{
				this.trName.Visible = true;
				this.trNonName.Visible = false;
			}
			else
			{
				this.trName.Visible = false;
				this.trNonName.Visible = true;
			}
		}

		// Token: 0x0400066F RID: 1647
		private DataSet ds = new DataSet();

		// Token: 0x04000670 RID: 1648
		private ECB.PC.BLL.JC_ClassInfos bllClass = new ECB.PC.BLL.JC_ClassInfos();

		// Token: 0x04000671 RID: 1649
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000672 RID: 1650
		private ECB.PC.BLL.ecb_place bll_ecb_place = new ECB.PC.BLL.ecb_place();

		// Token: 0x04000673 RID: 1651
		private string id = string.Empty;

		// Token: 0x04000674 RID: 1652
		protected HtmlForm form1;

		// Token: 0x04000675 RID: 1653
		protected Area_Grade Area_Grade1;

		// Token: 0x04000676 RID: 1654
		protected CustomValidator CustomValidator1;

		// Token: 0x04000677 RID: 1655
		protected HtmlTableRow tr1;

		// Token: 0x04000678 RID: 1656
		protected DropDownList ddlNominate;

		// Token: 0x04000679 RID: 1657
		protected HtmlTableRow trRule;

		// Token: 0x0400067A RID: 1658
		protected DropDownList ddlRule;

		// Token: 0x0400067B RID: 1659
		protected HtmlTableRow trName;

		// Token: 0x0400067C RID: 1660
		protected HtmlGenericControl spanClassHeadName;

		// Token: 0x0400067D RID: 1661
		protected TextBox txtName;

		// Token: 0x0400067E RID: 1662
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x0400067F RID: 1663
		protected RegularExpressionValidator RegularExpressionValidator1;

		// Token: 0x04000680 RID: 1664
		protected HtmlTableRow trNonName;

		// Token: 0x04000681 RID: 1665
		protected TextBox txtNonName;

		// Token: 0x04000682 RID: 1666
		protected DropDownList dropType;

		// Token: 0x04000683 RID: 1667
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000684 RID: 1668
		protected DropDownList dropProperty;

		// Token: 0x04000685 RID: 1669
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04000686 RID: 1670
		protected HtmlTableRow trIsCreatePlace;

		// Token: 0x04000687 RID: 1671
		protected CheckBox chkIsCreatePlace;

		// Token: 0x04000688 RID: 1672
		protected DropDownList ddlPlace;

		// Token: 0x04000689 RID: 1673
		protected TextBox txtBzrName;

		// Token: 0x0400068A RID: 1674
		protected HiddenField hidTeacherNo;

		// Token: 0x0400068B RID: 1675
		protected TextBox txtAddress;

		// Token: 0x0400068C RID: 1676
		protected TextBox txtSummary;

		// Token: 0x0400068D RID: 1677
		protected TextBox txtSort;

		// Token: 0x0400068E RID: 1678
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x0400068F RID: 1679
		protected RegularExpressionValidator RegularExpressionValidator2;

		// Token: 0x04000690 RID: 1680
		protected Button btnSubmit;
	}
}
