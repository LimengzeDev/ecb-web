using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000150 RID: 336
	public class JC_GradeInfos_edit : AdminCommonJC
	{
		// Token: 0x06000959 RID: 2393 RVA: 0x000C95F4 File Offset: 0x000C77F4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["MenuId"] != null)
			{
				this._strMenuId = base.Request.QueryString["MenuId"];
			}
			if (base.Request.QueryString["act"] != null && base.Request.QueryString["id"] != null)
			{
				this._act = base.Request.QueryString["act"].ToString();
				this._id = new Guid(base.Request.QueryString["id"]);
				try
				{
					this.modGradInfos = this.blGradInfos.GetModel(this._id);
					this.Area_Basic.DefaultColumnPath = this.modGradInfos.SchoolColumnPath;
					goto IL_F4;
				}
				catch (Exception)
				{
					throw new Exception("信息获取失败!");
				}
			}
			this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			IL_F4:
			if (!base.IsPostBack)
			{
				this.DefaultShow();
				if (this._act == CodeTable.ActionType.Edit.ToString())
				{
					this.ddlEduStage.Enabled = false;
					this.ddlGrade.Enabled = false;
					if (this._id != Guid.Empty)
					{
						try
						{
							this.ShowInfo(this._id);
						}
						catch (Exception)
						{
							throw new Exception("信息初始化失败!");
						}
					}
				}
			}
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x000C977C File Offset: 0x000C797C
		private void DefaultShow()
		{
			DataTable dt = this.blDictionary.GetList("DictTypeId = 39").Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlEduStage, dt, "", "DictText", "DictValue", "请选择教育阶段", "");
			this.ddlClassRule.Items.Clear();
			CodeTable.BindDropDownList(this.ddlClassRule, typeof(CodeTable.Namerule));
			this.lblMessage.Text = "*传统命名规则:初一（1）班,初二（1）班,初三（1）班; *九年制命名规则:七（1）班,八（1）班,九（1）班";
			this.lblClassDesc.Text = "*自动生成的默认班级性质为:同科 默认班级类型:普通班";
			if (this.txtOrder.Value == "")
			{
				this.txtOrder.Value = "99";
			}
			this.txtClassCount.Value = "0";
			if (this.ddlEduStage.Items.Count == 0)
			{
				this.ddlEduStage.Items.Insert(0, new ListItem("==请选择教育阶段==", ""));
			}
			if (this.ddlGrade.Items.Count == 0)
			{
				this.ddlGrade.Items.Insert(0, new ListItem("==请选择年级==", "0"));
			}
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x000C98AC File Offset: 0x000C7AAC
		private void ShowInfo(Guid ID)
		{
			this.ddlEduStage.SelectedValue = this.modGradInfos.EduStageCode;
			this.InitGradeCode();
			this.ddlGrade.SelectedValue = this.modGradInfos.GradeCode;
			this.hidSchoolYear.Value = this.modGradInfos.SchoolYear;
			this.txtGradeDesc.Text = this.modGradInfos.GradeDesc.ToString();
			this.txtOrder.Value = this.modGradInfos.OrderId.ToString();
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x000C9940 File Offset: 0x000C7B40
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.ddlGrade.SelectedIndex >= 1 && this.ddlEduStage.SelectedIndex >= 1)
				{
					if (this.Area_Basic.CurrentLevel < 4)
					{
						MessageBox.Show(this, "没有找到当前选择的学校！");
					}
					else
					{
						string schoolYear = base.ModelTermInfos(this.Area_Basic.CurrentColumnId.ToString()).SchoolYear;
						if (string.IsNullOrEmpty(schoolYear))
						{
							MessageBox.Show(this, "没有找到当前学期!");
						}
						else
						{
							if (this._act == CodeTable.ActionType.Add.ToString())
							{
								if (this.blGradInfos.GetList(string.Format("SchoolColumnId={0} and GradeCode='{1}'and SchoolYear='{2}'", this.Area_Basic.CurrentColumnId, this.ddlGrade.SelectedValue, schoolYear)).Tables[0].Rows.Count != 0)
								{
									MessageBox.Show(this, "该学年此年级已存在！");
									return;
								}
								this._id = Guid.NewGuid();
							}
							int num = 0;
							if (!int.TryParse(schoolYear.Substring(0, 4), out num))
							{
								MessageBox.Show(this, "当前学年数据有误，请检查后重试！");
							}
							else
							{
								this.modGradInfos.ID = this._id;
								this.modGradInfos.OrderId = new int?(Convert.ToInt32(this.txtOrder.Value));
								this.modGradInfos.GradeDesc = this.txtGradeDesc.Text;
								if (this._act == CodeTable.ActionType.Add.ToString())
								{
									this.modGradInfos.SchoolColumnId = this.Area_Basic.CurrentColumnId;
									this.modGradInfos.SchoolColumnPath = this.Area_Basic.CurrentColumnPath;
									if (this.ddlClassRule.SelectedValue == 2.ToString())
									{
										string selectedValue;
										if ((selectedValue = this.ddlGrade.SelectedValue) != null)
										{
											if (selectedValue == "21")
											{
												this.modGradInfos.GradeName = "七年级";
												goto IL_286;
											}
											if (selectedValue == "22")
											{
												this.modGradInfos.GradeName = "八年级";
												goto IL_286;
											}
											if (selectedValue == "23")
											{
												this.modGradInfos.GradeName = "九年级";
												goto IL_286;
											}
										}
										this.modGradInfos.GradeName = this.ddlGrade.SelectedItem.Text;
									}
									else
									{
										this.modGradInfos.GradeName = this.ddlGrade.SelectedItem.Text;
									}
									IL_286:
									this.modGradInfos.GradeCode = this.ddlGrade.SelectedValue;
									this.modGradInfos.EduStageCode = this.ddlEduStage.SelectedValue;
									this.modGradInfos.SchoolYear = schoolYear;
									this.modGradInfos.EnterSchoolYear = num - int.Parse(this.ddlGrade.SelectedValue.Substring(1, 1)) + 1;
									this.modGradInfos.TermID = base.ModelTermInfos(this.Area_Basic.CurrentColumnId.ToString()).ID;
									this.modGradInfos.ClassNum = new int?(Convert.ToInt32(this.txtClassCount.Value));
									if (this.blGradInfos.Add(this.modGradInfos) && this.AddClass(this._id, Convert.ToInt32(this.txtClassCount.Value), this.Area_Basic.CurrentColumnId.Value, this.Area_Basic.CurrentColumnPath))
									{
										MessageBox.ShowAndRedirect(this, "添加成功", "JC_GradeInfos_list.aspx?MenuId=" + this._strMenuId);
									}
								}
								else if (this.blGradInfos.Update(this.modGradInfos))
								{
									MessageBox.ShowAndRedirect(this, "保存成功", "JC_GradeInfos_list.aspx?MenuId=" + this._strMenuId);
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x000C9D40 File Offset: 0x000C7F40
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x000C9D49 File Offset: 0x000C7F49
		protected void ddlEduStage_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitGradeCode();
			if (this.ddlEduStage.SelectedValue == "2")
			{
				this.trRule.Visible = true;
				return;
			}
			this.trRule.Visible = false;
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x000C9D84 File Offset: 0x000C7F84
		private void InitGradeCode()
		{
			if (string.IsNullOrEmpty(this.ddlEduStage.SelectedValue))
			{
				return;
			}
			DataTable dt = this.blDictionary.GetList(string.Format("DictTypeId =40 and DictValue like '{0}%'", this.ddlEduStage.SelectedValue)).Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dt, "", "DictText", "DictValue", "请选择年级", "0");
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x000C9DF8 File Offset: 0x000C7FF8
		private bool AddClass(Guid id, int nClassCount, int schoolId, string columnPath)
		{
			string classFormat = this.GetClassFormat();
			if (string.IsNullOrEmpty(classFormat))
			{
				MessageBox.Show(this, "批量生成班级失败！");
				return false;
			}
			YunEdu.BLL.ecb_place ecb_place = new YunEdu.BLL.ecb_place();
			for (int i = 1; i < nClassCount + 1; i++)
			{
				this.modeClassInfos.ClassName = string.Format(classFormat, i);
				this.modeClassInfos.ClassTypeCode = "1";
				this.modeClassInfos.ClassPropertyCode = "3";
				this.modeClassInfos.SchoolId = schoolId.ToString();
				this.modeClassInfos.SchoolColumnPath = columnPath;
				this.modeClassInfos.GradeId = id;
				this.modeClassInfos.OrderId = new int?(i);
				this.modeClassInfos.SchoolYear = base.ModelTermInfos(schoolId.ToString()).SchoolYear;
				this.modeClassInfos.ID = Guid.NewGuid();
				if (this.trRule.Visible)
				{
					this.modeClassInfos.Namerule = this.ddlClassRule.SelectedValue;
				}
				if (this.chkIsCreatePlace.Checked)
				{
					YunEdu.Model.ecb_place ecb_place2 = new YunEdu.Model.ecb_place();
					ecb_place2.ColumnId = new int?(schoolId);
					ecb_place2.ColumnPath = columnPath;
					ecb_place2.Name = this.modeClassInfos.ClassName;
					ecb_place2.CategoryCode = "01";
					ecb_place.Add(ecb_place2);
					this.modeClassInfos.PlaceId = ecb_place2.Id;
				}
				this.blClassInfos.Add(this.modeClassInfos);
			}
			return true;
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x000C9F70 File Offset: 0x000C8170
		private string GetClassFormat()
		{
			string selectedValue;
			switch (selectedValue = this.ddlGrade.SelectedValue)
			{
			case "51":
				return "托（{0}）班";
			case "52":
				return "小（{0}）班";
			case "53":
				return "中（{0}）班";
			case "54":
				return "大（{0}）班";
			case "55":
				return "学前（{0}）班";
			case "11":
				return "一（{0}）班";
			case "12":
				return "二（{0}）班";
			case "13":
				return "三（{0}）班";
			case "14":
				return "四（{0}）班";
			case "15":
				return "五（{0}）班";
			case "16":
				return "六（{0}）班";
			case "21":
				if (this.ddlClassRule.SelectedValue == 1.ToString())
				{
					return "初一（{0}）班";
				}
				return "七（{0}）班";
			case "22":
				if (this.ddlClassRule.SelectedValue == 1.ToString())
				{
					return "初二（{0}）班";
				}
				return "八（{0}）班";
			case "23":
				if (this.ddlClassRule.SelectedValue == 1.ToString())
				{
					return "初三（{0}）班";
				}
				return "九（{0}）班";
			case "31":
				return "高一（{0}）班";
			case "32":
				return "高二（{0}）班";
			case "33":
				return "高三（{0}）班";
			case "41":
				return "大一（{0}）班";
			case "42":
				return "大二（{0}）班";
			case "43":
				return "大三（{0}）班";
			case "44":
				return "大四（{0}）班";
			}
			return this.ddlGrade.SelectedItem.Text + "（{0}）班";
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x000CA220 File Offset: 0x000C8420
		protected void CustomValidator1_ServerValidate(object source, ServerValidateEventArgs args)
		{
			if (string.IsNullOrEmpty(this.ddlEduStage.SelectedValue))
			{
				args.IsValid = false;
				return;
			}
			args.IsValid = true;
		}

		// Token: 0x040011CC RID: 4556
		private YunEdu.Model.JC_GradeInfos modGradInfos = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x040011CD RID: 4557
		private YunEdu.BLL.JC_GradeInfos blGradInfos = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x040011CE RID: 4558
		private YunEdu.BLL.JC_TermInfos blTermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x040011CF RID: 4559
		private YunEdu.Model.JC_TermInfos modTermInfos = new YunEdu.Model.JC_TermInfos();

		// Token: 0x040011D0 RID: 4560
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040011D1 RID: 4561
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040011D2 RID: 4562
		private YunEdu.BLL.Site_Dictionary blDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x040011D3 RID: 4563
		private YunEdu.BLL.Site_DictType blDictType = new YunEdu.BLL.Site_DictType();

		// Token: 0x040011D4 RID: 4564
		private YunEdu.BLL.JC_ClassInfos blClassInfos = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x040011D5 RID: 4565
		private YunEdu.Model.JC_ClassInfos modeClassInfos = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x040011D6 RID: 4566
		private AdminCommon ac = new AdminCommon();

		// Token: 0x040011D7 RID: 4567
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x040011D8 RID: 4568
		private string _strMenuId;

		// Token: 0x040011D9 RID: 4569
		private Guid _id;

		// Token: 0x040011DA RID: 4570
		protected HtmlForm form1;

		// Token: 0x040011DB RID: 4571
		protected Area_Basic Area_Basic;

		// Token: 0x040011DC RID: 4572
		protected HiddenField hidSchoolYear;

		// Token: 0x040011DD RID: 4573
		protected DropDownList ddlEduStage;

		// Token: 0x040011DE RID: 4574
		protected CustomValidator CustomValidator1;

		// Token: 0x040011DF RID: 4575
		protected DropDownList ddlGrade;

		// Token: 0x040011E0 RID: 4576
		protected CustomValidator CustomValidator3;

		// Token: 0x040011E1 RID: 4577
		protected HtmlTableRow trRule;

		// Token: 0x040011E2 RID: 4578
		protected DropDownList ddlClassRule;

		// Token: 0x040011E3 RID: 4579
		protected Label lblMessage;

		// Token: 0x040011E4 RID: 4580
		protected HtmlInputText txtClassCount;

		// Token: 0x040011E5 RID: 4581
		protected Label lblClassCount;

		// Token: 0x040011E6 RID: 4582
		protected CheckBox chkIsCreatePlace;

		// Token: 0x040011E7 RID: 4583
		protected HtmlInputText txtOrder;

		// Token: 0x040011E8 RID: 4584
		protected Label lblOrder;

		// Token: 0x040011E9 RID: 4585
		protected TextBox txtGradeDesc;

		// Token: 0x040011EA RID: 4586
		protected Button btnSubmit;

		// Token: 0x040011EB RID: 4587
		protected Label lblClassDesc;
	}
}
