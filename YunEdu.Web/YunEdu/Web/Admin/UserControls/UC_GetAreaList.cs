using System;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.UserControls
{
	// Token: 0x020001E1 RID: 481
	[ToolboxItem(typeof(UC_GetAreaList))]
	public class UC_GetAreaList : UserControl
	{
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000DD5 RID: 3541 RVA: 0x00128F59 File Offset: 0x00127159
		// (set) Token: 0x06000DD6 RID: 3542 RVA: 0x00128F61 File Offset: 0x00127161
		[Category("默认")]
		[Description("默认赋值“学期”")]
		public bool DefaultTerm { get; set; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000DD7 RID: 3543 RVA: 0x00128F6A File Offset: 0x0012716A
		// (set) Token: 0x06000DD8 RID: 3544 RVA: 0x00128F72 File Offset: 0x00127172
		[Description("“学生”页面是否显示学期控件")]
		[Category("可见")]
		public bool StudentShowTerm { get; set; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x00128F7B File Offset: 0x0012717B
		// (set) Token: 0x06000DDA RID: 3546 RVA: 0x00128F83 File Offset: 0x00127183
		[Category("可见")]
		[Description("“家长”页面是否显示其它控件")]
		public bool ParentsShowOther { get; set; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000DDB RID: 3547 RVA: 0x00128F8C File Offset: 0x0012718C
		// (set) Token: 0x06000DDC RID: 3548 RVA: 0x00128F94 File Offset: 0x00127194
		[Category("可见")]
		[Description("显示/隐藏“学校”")]
		public bool IsSchool { get; set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000DDD RID: 3549 RVA: 0x00128F9D File Offset: 0x0012719D
		// (set) Token: 0x06000DDE RID: 3550 RVA: 0x00128FA5 File Offset: 0x001271A5
		[Description("显示/隐藏“年级”")]
		[Category("可见")]
		public bool IsGrade { get; set; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000DDF RID: 3551 RVA: 0x00128FAE File Offset: 0x001271AE
		// (set) Token: 0x06000DE0 RID: 3552 RVA: 0x00128FB6 File Offset: 0x001271B6
		[Category("可见")]
		[Description("显示/隐藏“班级”")]
		public bool IsClass { get; set; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000DE1 RID: 3553 RVA: 0x00128FBF File Offset: 0x001271BF
		// (set) Token: 0x06000DE2 RID: 3554 RVA: 0x00128FC7 File Offset: 0x001271C7
		[Description("显示/隐藏“学期”")]
		[Category("可见")]
		public bool IsTerm { get; set; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x00128FD0 File Offset: 0x001271D0
		// (set) Token: 0x06000DE4 RID: 3556 RVA: 0x00128FD8 File Offset: 0x001271D8
		[Category("可见")]
		[Description("显示/隐藏“科目”")]
		public bool IsSubject { get; set; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x00128FE1 File Offset: 0x001271E1
		// (set) Token: 0x06000DE6 RID: 3558 RVA: 0x00128FE9 File Offset: 0x001271E9
		[Category("可见")]
		[Description("显示/隐藏“家长孩子的班级”")]
		public bool IsParents { get; set; }

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x00128FF2 File Offset: 0x001271F2
		[Category("自定义属性")]
		[Description("只读“家长”的值")]
		public string ParentsValue
		{
			get
			{
				return this.hfldParents.Value;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x00128FFF File Offset: 0x001271FF
		// (set) Token: 0x06000DE9 RID: 3561 RVA: 0x00129007 File Offset: 0x00127207
		[Description("获取/设置“科目”的值")]
		[Category("自定义属性")]
		public string SubjectValue { get; set; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000DEA RID: 3562 RVA: 0x00129010 File Offset: 0x00127210
		// (set) Token: 0x06000DEB RID: 3563 RVA: 0x00129018 File Offset: 0x00127218
		[Category("自定义属性")]
		[Description("获取/设置“班级”的值")]
		public string ClassValue { get; set; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000DEC RID: 3564 RVA: 0x00129021 File Offset: 0x00127221
		// (set) Token: 0x06000DED RID: 3565 RVA: 0x00129029 File Offset: 0x00127229
		[Description("获取/设置“年级”")]
		[Category("自定义属性")]
		public string GradeValue { get; set; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000DEE RID: 3566 RVA: 0x00129032 File Offset: 0x00127232
		// (set) Token: 0x06000DEF RID: 3567 RVA: 0x0012903A File Offset: 0x0012723A
		[Description("获取/设置“学期”的值")]
		[Category("自定义属性")]
		public string TermValue { get; set; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x00129043 File Offset: 0x00127243
		// (set) Token: 0x06000DF1 RID: 3569 RVA: 0x0012904B File Offset: 0x0012724B
		[Description("获取/设置“学校”的值")]
		[Category("自定义属性")]
		public string SchoolValue { get; set; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x00129054 File Offset: 0x00127254
		// (set) Token: 0x06000DF3 RID: 3571 RVA: 0x0012905C File Offset: 0x0012725C
		[Description("获取/设置“县区”的值")]
		[Category("自定义属性")]
		public string CountyValue { get; set; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000DF4 RID: 3572 RVA: 0x00129065 File Offset: 0x00127265
		// (set) Token: 0x06000DF5 RID: 3573 RVA: 0x0012906D File Offset: 0x0012726D
		[Description("获取/设置“地市”的值")]
		[Category("自定义属性")]
		public string CityValue { get; set; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x00129076 File Offset: 0x00127276
		// (set) Token: 0x06000DF7 RID: 3575 RVA: 0x0012907E File Offset: 0x0012727E
		public string ControlSchoolValue { get; set; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000DF8 RID: 3576 RVA: 0x00129087 File Offset: 0x00127287
		// (set) Token: 0x06000DF9 RID: 3577 RVA: 0x0012908F File Offset: 0x0012728F
		[Description("启用/禁用“科目”")]
		[Category("视图")]
		public bool EnabledSubject { get; set; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000DFA RID: 3578 RVA: 0x00129098 File Offset: 0x00127298
		// (set) Token: 0x06000DFB RID: 3579 RVA: 0x001290A0 File Offset: 0x001272A0
		[Category("视图")]
		[Description("启用/禁用“班级”")]
		public bool EnabledClass { get; set; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000DFC RID: 3580 RVA: 0x001290A9 File Offset: 0x001272A9
		// (set) Token: 0x06000DFD RID: 3581 RVA: 0x001290B1 File Offset: 0x001272B1
		[Description("启用/禁用“年级”")]
		[Category("视图")]
		public bool EnabledGrade { get; set; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000DFE RID: 3582 RVA: 0x001290BA File Offset: 0x001272BA
		// (set) Token: 0x06000DFF RID: 3583 RVA: 0x001290C2 File Offset: 0x001272C2
		[Category("视图")]
		[Description("启用/禁用“学期”")]
		public bool EnabledTerm { get; set; }

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000E00 RID: 3584 RVA: 0x001290CB File Offset: 0x001272CB
		// (set) Token: 0x06000E01 RID: 3585 RVA: 0x001290D3 File Offset: 0x001272D3
		[Description("启用“学校”")]
		[Category("视图")]
		public bool EnabledSchool { get; set; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000E02 RID: 3586 RVA: 0x001290DC File Offset: 0x001272DC
		// (set) Token: 0x06000E03 RID: 3587 RVA: 0x001290E4 File Offset: 0x001272E4
		[Description("启用/禁用“县区”")]
		[Category("视图")]
		public bool EnabledCounty { get; set; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000E04 RID: 3588 RVA: 0x001290ED File Offset: 0x001272ED
		// (set) Token: 0x06000E05 RID: 3589 RVA: 0x001290F5 File Offset: 0x001272F5
		[Category("视图")]
		[Description("启用/禁用“地市”")]
		public bool EnabledCity { get; set; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000E06 RID: 3590 RVA: 0x001290FE File Offset: 0x001272FE
		// (set) Token: 0x06000E07 RID: 3591 RVA: 0x00129106 File Offset: 0x00127306
		[Description("自动服务器控件回发")]
		[Category("自动回发")]
		public bool Class_AutoPostBack { get; set; }

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000E08 RID: 3592 RVA: 0x0012910F File Offset: 0x0012730F
		// (set) Token: 0x06000E09 RID: 3593 RVA: 0x00129117 File Offset: 0x00127317
		[Category("自动回发")]
		[Description("自动服务器控件回发")]
		public bool Grade_AtuoPostBack { get; set; }

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000E0A RID: 3594 RVA: 0x00129120 File Offset: 0x00127320
		// (set) Token: 0x06000E0B RID: 3595 RVA: 0x00129128 File Offset: 0x00127328
		[Category("自动回发")]
		[Description("自动服务器控件回发")]
		public bool School_AtuoPostBack { get; set; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000E0C RID: 3596 RVA: 0x00129131 File Offset: 0x00127331
		public string CityClientID
		{
			get
			{
				return this.dropCity.ClientID;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000E0D RID: 3597 RVA: 0x0012913E File Offset: 0x0012733E
		public string CountyClientID
		{
			get
			{
				return this.dropCounty.ClientID;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000E0E RID: 3598 RVA: 0x0012914B File Offset: 0x0012734B
		public string SchoolClientID
		{
			get
			{
				return this.dropSchool.ClientID;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000E0F RID: 3599 RVA: 0x00129158 File Offset: 0x00127358
		public string ChildSchoolClientID
		{
			get
			{
				return this.dropChildSchool.ClientID;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000E10 RID: 3600 RVA: 0x00129165 File Offset: 0x00127365
		public string GradeClientID
		{
			get
			{
				return this.dropGrade.ClientID;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000E11 RID: 3601 RVA: 0x00129172 File Offset: 0x00127372
		public string ClassClientID
		{
			get
			{
				return this.dropClass.ClientID;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000E12 RID: 3602 RVA: 0x0012917F File Offset: 0x0012737F
		public string TeacherClassClientID
		{
			get
			{
				return this.ddlTeacherClass.ClientID;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000E13 RID: 3603 RVA: 0x0012918C File Offset: 0x0012738C
		public string TermClientID
		{
			get
			{
				return this.dropTerm.ClientID;
			}
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x0012919C File Offset: 0x0012739C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.InitData();
				this.ddlTeacherClass.AutoPostBack = (this.dropClass.AutoPostBack = this.Class_AutoPostBack);
				this.dropGrade.AutoPostBack = this.Grade_AtuoPostBack;
				this.dropChildSchool.AutoPostBack = (this.dropSchool.AutoPostBack = this.School_AtuoPostBack);
				if (this.Grade_AtuoPostBack || this.Class_AutoPostBack || this.School_AtuoPostBack)
				{
					this.hfldAutoPostBack.Value = "true";
				}
			}
			this.dropTerm.Style["display"] = "none";
			this.SubjectValue = this.hfldSubject.Value;
			this.GradeValue = this.hfldGrade.Value;
			this.TermValue = this.hfldTerm.Value;
			this.CountyValue = this.hfldCounty.Value;
			this.CityValue = this.hfldCity.Value;
			if (!string.IsNullOrEmpty(this.hfldChildSchool.Value))
			{
				this.SchoolValue = this.hfldChildSchool.Value;
			}
			else
			{
				this.SchoolValue = this.hfldSchool.Value;
			}
			if (!string.IsNullOrEmpty(this.hfldTeacherClass.Value))
			{
				YunEdu.Model.JC_ClassInfos model = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(this.hfldTeacherClass.Value));
				this.GradeValue = model.GradeId.ToString();
				this.ClassValue = this.hfldTeacherClass.Value;
			}
			else
			{
				this.ClassValue = this.hfldClass.Value;
			}
			this.Default();
		}

		// Token: 0x06000E15 RID: 3605 RVA: 0x00129344 File Offset: 0x00127544
		private void InitData()
		{
			AdminCommonJC adminCommonJC = new AdminCommonJC();
			if (!string.IsNullOrEmpty(this.SubjectValue) || !string.IsNullOrEmpty(this.TermValue) || !string.IsNullOrEmpty(this.ClassValue) || !string.IsNullOrEmpty(this.GradeValue) || !string.IsNullOrEmpty(this.SchoolValue) || !string.IsNullOrEmpty(this.CountyValue) || !string.IsNullOrEmpty(this.CityValue))
			{
				if (!string.IsNullOrEmpty(this.SubjectValue))
				{
					this.hfldSubject.Value = this.SubjectValue;
				}
				if (!string.IsNullOrEmpty(this.ClassValue))
				{
					if (adminCommonJC.RoleLevel.Contains(6.ToString()) && !adminCommonJC.RoleLevel.Contains(4.ToString()))
					{
						this.IsTerm = (this.IsClass = (this.IsGrade = false));
						this.hfldTeacherClass.Value = this.ClassValue;
						YunEdu.Model.JC_ClassInfos model = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(this.ClassValue));
						this.SchoolParentCode(model.SchoolId, new YunEdu.BLL.BM_Areas().GetModel(int.Parse(model.SchoolId)).ColumnDepth);
						this.ddlTeacherClass.Visible = true;
					}
					else
					{
						this.hfldClass.Value = this.ClassValue;
						YunEdu.Model.JC_ClassInfos model2 = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(this.ClassValue));
						this.hfldGrade.Value = model2.GradeId.ToString();
						DataSet list = new YunEdu.BLL.JC_TermInfos().GetList("SchoolYear='" + model2.SchoolYear + "' and SchoolColumnId=" + model2.SchoolId.ToString());
						if (list.Tables[0].Rows.Count > 0)
						{
							this.hfldTerm.Value = list.Tables[0].Rows[0]["ID"].ToString();
						}
						if (adminCommonJC.modelAreaUser.ColumnDepth < 4)
						{
							this.IsSchool = true;
						}
						this.SchoolParentCode(model2.SchoolId, new YunEdu.BLL.BM_Areas().GetModel(int.Parse(model2.SchoolId)).ColumnDepth);
					}
				}
				if (!string.IsNullOrEmpty(this.GradeValue))
				{
					this.hfldGrade.Value = this.GradeValue;
					YunEdu.Model.JC_GradeInfos model3 = new YunEdu.BLL.JC_GradeInfos().GetModel(new Guid(this.GradeValue));
					this.hfldTerm.Value = model3.TermID.ToString();
					if (adminCommonJC.modelAreaUser.ColumnDepth < 4)
					{
						this.IsSchool = true;
					}
					this.SchoolParentCode(model3.SchoolColumnId.ToString(), new YunEdu.BLL.BM_Areas().GetModel(model3.SchoolColumnId.Value).ColumnDepth);
				}
				if (!string.IsNullOrEmpty(this.TermValue))
				{
					this.hfldTerm.Value = this.TermValue;
					YunEdu.Model.JC_TermInfos model4 = new YunEdu.BLL.JC_TermInfos().GetModel(new Guid(this.TermValue));
					if (adminCommonJC.modelAreaUser.ColumnDepth < 4)
					{
						this.IsSchool = true;
					}
					this.SchoolParentCode(model4.SchoolColumnId.ToString(), new YunEdu.BLL.BM_Areas().GetModel(model4.SchoolColumnId).ColumnDepth);
				}
				if (!string.IsNullOrEmpty(this.SchoolValue))
				{
					this.SchoolParentCode(this.SchoolValue, new YunEdu.BLL.BM_Areas().GetModel(int.Parse(this.SchoolValue)).ColumnDepth);
				}
				if (!string.IsNullOrEmpty(this.CountyValue))
				{
					this.hfldCounty.Value = this.CountyValue;
					this.hfldCity.Value = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(this.CountyValue)).ParentID.ToString();
				}
				if (!string.IsNullOrEmpty(this.CityValue))
				{
					this.hfldCity.Value = this.CityValue;
				}
				this.dropCity.Enabled = this.EnabledCity;
				this.dropCounty.Enabled = this.EnabledCounty;
				this.dropSchool.Enabled = this.EnabledSchool;
				this.dropGrade.Enabled = this.EnabledGrade;
				this.dropTerm.Enabled = this.EnabledTerm;
				this.dropSubject.Enabled = this.EnabledSubject;
				this.dropClass.Enabled = this.EnabledClass;
				if (adminCommonJC.RoleLevel.Contains(6.ToString()) && !adminCommonJC.RoleLevel.Contains(4.ToString()))
				{
					this.ddlTeacherClass.Enabled = this.EnabledClass;
				}
			}
			else if (adminCommonJC.modelAreaUser != null)
			{
				if (adminCommonJC.RoleLevel.Contains(8.ToString()))
				{
					this.hfldParents.Value = adminCommonJC.UserId;
					this.IsParents = true;
					if (this.ParentsShowOther)
					{
						DataSet list2 = new YunEdu.BLL.JC_StudentInfos().GetList("id in (select StudentId from JC_FamilyInfos where UserId ='" + adminCommonJC.UserId + "' )");
						if (list2.Tables[0].Rows.Count > 0)
						{
							this.hfldClass.Value = list2.Tables[0].Rows[0]["ClassID"].ToString();
							this.hfldGrade.Value = list2.Tables[0].Rows[0]["GradeID"].ToString();
							DataSet list3 = new YunEdu.BLL.JC_TermInfos().GetList(string.Concat(new object[]
							{
								"SchoolYear='",
								list2.Tables[0].Rows[0]["SchoolYear"],
								"' and SchoolColumnId=",
								list2.Tables[0].Rows[0]["ColumnId"]
							}));
							if (list3.Tables[0].Rows.Count > 0)
							{
								this.hfldTerm.Value = list3.Tables[0].Rows[0]["ID"].ToString();
							}
							this.SchoolParentCode(list2.Tables[0].Rows[0]["ColumnId"].ToString(), new YunEdu.BLL.BM_Areas().GetModel((int)list2.Tables[0].Rows[0]["ColumnId"]).ColumnDepth);
						}
					}
					else
					{
						this.pnlArea.Visible = false;
					}
				}
				else if (adminCommonJC.RoleLevel.Contains(6.ToString()) && !adminCommonJC.RoleLevel.Contains(4.ToString()))
				{
					this.IsClass = (this.IsGrade = false);
					this.SchoolParentCode(adminCommonJC.modelAreaUser.ColumnID.ToString(), adminCommonJC.modelAreaUser.ColumnDepth);
					this.IsTerm = false;
					this.ddlTeacherClass.Visible = true;
					DataSet currentTerm = new YunEdu.BLL.JC_TermInfos().GetCurrentTerm(adminCommonJC.modelAreaUser.ColumnID.ToString());
					if (currentTerm.Tables[0].Rows.Count > 0)
					{
						this.hfldTerm.Value = currentTerm.Tables[0].Rows[0]["ID"].ToString();
					}
				}
				else if (adminCommonJC.RoleLevel.Contains(7.ToString()))
				{
					YunEdu.Model.JC_StudentInfos model5 = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(adminCommonJC.UserId));
					if (model5 != null)
					{
						this.hfldClass.Value = model5.ClassID.ToString();
						this.hfldGrade.Value = model5.GradeID.ToString();
						DataSet list4 = new YunEdu.BLL.JC_TermInfos().GetList("SchoolYear='" + model5.SchoolYear + "' and SchoolColumnId=" + model5.ColumnId.ToString());
						if (list4.Tables[0].Rows.Count > 0)
						{
							this.hfldTerm.Value = list4.Tables[0].Rows[0]["ID"].ToString();
						}
						this.IsTerm = (this.IsClass = (this.IsGrade = true));
						this.dropClass.Style["display"] = (this.dropGrade.Style["display"] = (this.dropTerm.Style["display"] = "none"));
						this.dropTerm.Enabled = (this.dropClass.Enabled = (this.dropGrade.Enabled = false));
						if (this.StudentShowTerm)
						{
							this.dropTerm.Style["display"] = string.Empty;
							this.dropTerm.Enabled = true;
						}
						this.SchoolParentCode(model5.ColumnId.ToString(), new YunEdu.BLL.BM_Areas().GetModel(model5.ColumnId.Value).ColumnDepth);
					}
				}
				else
				{
					switch (adminCommonJC.modelAreaUser.ColumnDepth)
					{
					case 2:
						this.hfldCity.Value = adminCommonJC.modelAreaUser.ColumnID.ToString();
						this.dropCity.Enabled = false;
						this.dropCity.Style["display"] = "none";
						break;
					case 3:
						this.hfldCounty.Value = adminCommonJC.modelAreaUser.ColumnID.ToString();
						this.hfldCity.Value = adminCommonJC.modelAreaUser.ParentID.ToString();
						this.dropCity.Enabled = false;
						this.dropCounty.Enabled = false;
						this.dropCity.Style["display"] = "none";
						this.dropCounty.Style["display"] = "none";
						break;
					case 4:
						this.SchoolParentCode(adminCommonJC.modelAreaUser.ColumnID.ToString(), 4);
						break;
					case 5:
						this.SchoolParentCode(adminCommonJC.modelAreaUser.ColumnID.ToString(), 5);
						break;
					}
					DataSet currentTerm2 = new YunEdu.BLL.JC_TermInfos().GetCurrentTerm(adminCommonJC.modelAreaUser.ColumnID.ToString());
					if (currentTerm2.Tables[0].Rows.Count > 0)
					{
						this.hfldTerm.Value = currentTerm2.Tables[0].Rows[0]["ID"].ToString();
					}
				}
			}
			this.hfldCity.Visible = this.dropCity.Visible;
			this.hfldCounty.Visible = this.dropCounty.Visible;
			this.hfldSchool.Visible = this.dropSchool.Visible;
			this.dropGrade.Visible = (this.hfldGrade.Visible = this.IsGrade);
			this.dropClass.Visible = (this.hfldClass.Visible = this.IsClass);
			this.dropSubject.Visible = (this.hfldSubject.Visible = this.IsSubject);
			this.hfldParents.Visible = this.IsParents;
			if (this.IsSchool)
			{
				switch (adminCommonJC.modelAreaUser.ColumnDepth)
				{
				case 4:
					this.dropSchool.Style["display"] = string.Empty;
					return;
				case 5:
					this.dropChildSchool.Style["display"] = string.Empty;
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x00129FE3 File Offset: 0x001281E3
		public void AutoPostBack()
		{
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x00129FE8 File Offset: 0x001281E8
		private void Default()
		{
			if (this.DefaultTerm && !string.IsNullOrEmpty(this.SchoolValue))
			{
				DataSet list = new YunEdu.BLL.JC_TermInfos().GetList("SchoolColumnId=" + this.SchoolValue + " and IsCurrentTerm='True'");
				if (list.Tables[0].Rows.Count > 0)
				{
					this.TermValue = (this.hfldTerm.Value = list.Tables[0].Rows[0]["ID"].ToString());
				}
				else
				{
					this.EnabledTerm = true;
				}
				this.dropTerm.Enabled = this.EnabledTerm;
			}
			if (!string.IsNullOrEmpty(this.ControlSchoolValue))
			{
				this.SchoolValue = this.ControlSchoolValue;
			}
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x0012A0B8 File Offset: 0x001282B8
		private void SchoolParentCode(string SchoolID, int Depth)
		{
			if (Depth == 4)
			{
				this.hfldSchool.Value = SchoolID;
				this.dropSchool.Enabled = (this.EnabledSchool = false);
				if (!this.IsSchool)
				{
					this.dropSchool.Style["display"] = "none";
					this.dropChildSchool.Style["display"] = "none";
				}
			}
			else if (Depth == 5)
			{
				this.hfldChildSchool.Value = SchoolID;
				this.hfldSchool.Value = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(SchoolID)).ParentID.ToString();
				this.dropSchool.Enabled = (this.EnabledSchool = false);
				this.dropSchool.Style["display"] = "none";
				this.dropChildSchool.Enabled = false;
				if (!this.IsSchool)
				{
					this.ViewState["ChildSchoolIsShow"] = false;
				}
			}
			this.hfldCounty.Value = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(this.hfldSchool.Value)).ParentID.ToString();
			this.hfldCity.Value = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(this.hfldCounty.Value)).ParentID.ToString();
			this.dropCity.Enabled = (this.EnabledCity = (this.dropCounty.Enabled = (this.EnabledCounty = false)));
			this.dropCity.Style["display"] = "none";
			this.dropCounty.Style["display"] = "none";
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000E19 RID: 3609 RVA: 0x0012A2A0 File Offset: 0x001284A0
		// (remove) Token: 0x06000E1A RID: 3610 RVA: 0x0012A2D8 File Offset: 0x001284D8
		[Description("“年级”在更改索引选定后触发")]
		[Category("操作")]
		public event EventHandler ClassSelectIndexChanged;

		// Token: 0x06000E1B RID: 3611 RVA: 0x0012A30D File Offset: 0x0012850D
		protected void dropClass_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.ClassSelectIndexChanged != null && this.hfldAutoPostBack.Value == "true")
			{
				this.ClassSelectIndexChanged(this, e);
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000E1C RID: 3612 RVA: 0x0012A33C File Offset: 0x0012853C
		// (remove) Token: 0x06000E1D RID: 3613 RVA: 0x0012A374 File Offset: 0x00128574
		[Category("操作")]
		[Description("“年级”在更改索引选定后触发")]
		public event EventHandler GradeSelectIndexChanged;

		// Token: 0x06000E1E RID: 3614 RVA: 0x0012A3A9 File Offset: 0x001285A9
		protected void dropGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.GradeSelectIndexChanged != null && this.hfldAutoPostBack.Value == "true")
			{
				this.GradeSelectIndexChanged(this, e);
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000E1F RID: 3615 RVA: 0x0012A3D8 File Offset: 0x001285D8
		// (remove) Token: 0x06000E20 RID: 3616 RVA: 0x0012A410 File Offset: 0x00128610
		[Description("“学校”在更改索引选定后触发")]
		[Category("操作")]
		public event EventHandler SchoolSelectIndexChanged;

		// Token: 0x06000E21 RID: 3617 RVA: 0x0012A445 File Offset: 0x00128645
		protected void dropSchool_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.SchoolSelectIndexChanged != null && this.hfldAutoPostBack.Value == "true")
			{
				this.SchoolSelectIndexChanged(this, e);
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000E22 RID: 3618 RVA: 0x0012A474 File Offset: 0x00128674
		// (remove) Token: 0x06000E23 RID: 3619 RVA: 0x0012A4AC File Offset: 0x001286AC
		[Description("“附属学校”在更改索引选定后触发")]
		[Category("操作")]
		public event EventHandler ChildSchoolSelectIndexChanged;

		// Token: 0x06000E24 RID: 3620 RVA: 0x0012A4E1 File Offset: 0x001286E1
		protected void dropChildSchool_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.ChildSchoolSelectIndexChanged != null && this.hfldAutoPostBack.Value == "true")
			{
				this.ChildSchoolSelectIndexChanged(this, e);
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000E25 RID: 3621 RVA: 0x0012A510 File Offset: 0x00128710
		// (remove) Token: 0x06000E26 RID: 3622 RVA: 0x0012A548 File Offset: 0x00128748
		[Description("“教师所带的班级”在更改索引选定后触发")]
		[Category("操作")]
		public event EventHandler TeacherClassSelectIndexChanged;

		// Token: 0x06000E27 RID: 3623 RVA: 0x0012A57D File Offset: 0x0012877D
		protected void ddlTeacherClass_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.TeacherClassSelectIndexChanged != null && this.hfldAutoPostBack.Value == "true")
			{
				this.TeacherClassSelectIndexChanged(this, e);
			}
		}

		// Token: 0x04001DF0 RID: 7664
		protected Panel pnlArea;

		// Token: 0x04001DF1 RID: 7665
		protected DropDownList dropCity;

		// Token: 0x04001DF2 RID: 7666
		protected DropDownList dropCounty;

		// Token: 0x04001DF3 RID: 7667
		protected DropDownList dropSchool;

		// Token: 0x04001DF4 RID: 7668
		protected DropDownList dropChildSchool;

		// Token: 0x04001DF5 RID: 7669
		protected DropDownList dropTerm;

		// Token: 0x04001DF6 RID: 7670
		protected DropDownList dropGrade;

		// Token: 0x04001DF7 RID: 7671
		protected DropDownList dropClass;

		// Token: 0x04001DF8 RID: 7672
		protected DropDownList dropSubject;

		// Token: 0x04001DF9 RID: 7673
		protected DropDownList ddlTeacherClass;

		// Token: 0x04001DFA RID: 7674
		protected HiddenField hfldCity;

		// Token: 0x04001DFB RID: 7675
		protected HiddenField hfldCounty;

		// Token: 0x04001DFC RID: 7676
		protected HiddenField hfldSchool;

		// Token: 0x04001DFD RID: 7677
		protected HiddenField hfldChildSchool;

		// Token: 0x04001DFE RID: 7678
		protected HiddenField hfldTerm;

		// Token: 0x04001DFF RID: 7679
		protected HiddenField hfldGrade;

		// Token: 0x04001E00 RID: 7680
		protected HiddenField hfldClass;

		// Token: 0x04001E01 RID: 7681
		protected HiddenField hfldSubject;

		// Token: 0x04001E02 RID: 7682
		protected HiddenField hfldParents;

		// Token: 0x04001E03 RID: 7683
		protected HiddenField hfldTeacherClass;

		// Token: 0x04001E04 RID: 7684
		protected HiddenField hfldAutoPostBack;
	}
}
