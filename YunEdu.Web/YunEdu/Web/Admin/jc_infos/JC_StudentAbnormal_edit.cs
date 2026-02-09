using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020000D4 RID: 212
	public class JC_StudentAbnormal_edit : AdminCommonJC
	{
		// Token: 0x060005D2 RID: 1490 RVA: 0x000808C8 File Offset: 0x0007EAC8
		protected void Page_Load(object sender, EventArgs e)
		{
			this._abnormalType = base.Request.QueryString["abnormalType"];
			this._studentId = base.Request.QueryString["studentId"];
			if (!base.IsPostBack && !string.IsNullOrEmpty(this._abnormalType))
			{
				CodeTable.AbnormalType abnormalType = (CodeTable.AbnormalType)Enum.Parse(typeof(CodeTable.AbnormalType), this._abnormalType);
				this.lblAbormalType.Text = EnumDescription.GetDescription(abnormalType);
				this.InitPageView(abnormalType);
				this.BindStudentInfo(this._studentId);
			}
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00080964 File Offset: 0x0007EB64
		private void InitPageView(CodeTable.AbnormalType abnormalType)
		{
			switch (abnormalType)
			{
			case CodeTable.AbnormalType.liu_ji:
				this.pnlSchool.Visible = false;
				this.tr_abormalTo.Visible = false;
				this.tr_begin_date.Attributes["display"] = "none";
				this.txtBeginDate.Text = DateTime.Now.ToShortDateString();
				return;
			case CodeTable.AbnormalType.tiao_ji:
			case CodeTable.AbnormalType.shi_du:
			case CodeTable.AbnormalType.fu_xue:
			case CodeTable.AbnormalType.ting_xue:
			case CodeTable.AbnormalType.zhuanxue_zhuanchu:
			case CodeTable.AbnormalType.zhuanxue_zhuanru:
			case CodeTable.AbnormalType.tui_xue:
			case CodeTable.AbnormalType.chuo_xue:
			case CodeTable.AbnormalType.zhengchang_siwang:
			case CodeTable.AbnormalType.feizhengchang_siwang:
			case CodeTable.AbnormalType.jie_du:
			case CodeTable.AbnormalType.jiedu_zhuanzhengshi:
			case CodeTable.AbnormalType.shidu_zhuanzhengshi:
			case CodeTable.AbnormalType.kaichu_xueji:
				break;
			case CodeTable.AbnormalType.xiu_xue:
				this.pnlSchool.Visible = false;
				this.lblToSchool.Visible = true;
				break;
			default:
				return;
			}
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00080A20 File Offset: 0x0007EC20
		private string TranslateCode(DataTable dict, string typeId, string code)
		{
			dict.DefaultView.RowFilter = string.Format("DictTypeId={0} and DictValue='{1}'", typeId, code);
			string result = string.Empty;
			if (dict.DefaultView.Count > 0)
			{
				result = dict.DefaultView.ToTable().Rows[0]["DictText"].ToString();
			}
			return result;
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00080A80 File Offset: 0x0007EC80
		private void BindStudentInfo(string studentId)
		{
			Guid id;
			if (!string.IsNullOrEmpty(studentId) && Guid.TryParse(studentId, out id))
			{
				YunEdu.Model.JC_StudentInfos model = this.bllStudent.GetModel(id);
				if (model != null)
				{
					DataTable dict = this.bllDict.GetList("DictTypeId in (27,62,43)").Tables[0];
					this.lblStudentCode.Text = model.StudentCode;
					this.lblName.Text = model.StudentName;
					this.lblSex.Text = this.TranslateCode(dict, "27", model.Sex);
					this.lblBirthDay.Text = model.BirthDay.Value.ToString("yyyy-MM-dd");
					this.lblNative.Text = model.Native;
					this.lblToSchoolMethod.Text = this.TranslateCode(dict, "62", model.AttendSchoolCode);
					this.lblIdCardNo.Text = model.IdCardNo;
					this.lblSource.Text = this.TranslateCode(dict, "43", model.StudentSourceCode);
					YunEdu.Model.BM_Areas model2 = this.bllArea.GetModel(model.ColumnId.Value);
					this.lblFromSchool.Text = model2.AreaName;
					this.lblToSchool.Text = model2.AreaName;
					YunEdu.Model.JC_GradeInfos model3 = this.bllGrade.GetModel(model.GradeID);
					YunEdu.Model.JC_TermInfos model4 = this.bllTerm.GetModel(model3.TermID);
					this.lblTerm.Text = model4.TermName;
				}
			}
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x00080C10 File Offset: 0x0007EE10
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this._abnormalType))
			{
				MessageBox.Show(this, "没有选择异动类型！");
				return;
			}
			Guid id;
			if (string.IsNullOrEmpty(this._studentId) || !Guid.TryParse(this._studentId, out id))
			{
				MessageBox.Show(this, "没有选择异动的学生！");
				return;
			}
			YunEdu.Model.JC_StudentInfos model = this.bllStudent.GetModel(id);
			YunEdu.Model.JC_GradeInfos model2 = this.bllGrade.GetModel(model.GradeID);
			CodeTable.AbnormalType value = (CodeTable.AbnormalType)Enum.Parse(typeof(CodeTable.AbnormalType), this._abnormalType);
			YunEdu.Model.JC_StudentAbnormal jc_StudentAbnormal = new YunEdu.Model.JC_StudentAbnormal();
			DateTime minValue = DateTime.MinValue;
			DateTime minValue2 = DateTime.MinValue;
			DateTime.TryParse(this.txtBeginDate.Text.Trim(), out minValue);
			DateTime.TryParse(this.txtEndDate.Text.Trim(), out minValue2);
			if (minValue != DateTime.MinValue)
			{
				jc_StudentAbnormal.AbnormalStartTime = new DateTime?(minValue);
			}
			if (minValue2 != DateTime.MinValue)
			{
				jc_StudentAbnormal.AbnormalEndTime = new DateTime?(minValue2);
			}
			jc_StudentAbnormal.AbnormalReason = DataSecurity.FilteSQLStrAll(this.txtReason.Text.Trim());
			jc_StudentAbnormal.AbnormalType = this._abnormalType;
			jc_StudentAbnormal.ApprovalNumber = this.txtApprovalNumber.Text.Trim();
			jc_StudentAbnormal.CreateDate = new DateTime?(DateTime.Now);
			jc_StudentAbnormal.CreateUserId = new Guid(base.UserId);
			jc_StudentAbnormal.FromClassId = model.ClassID;
			jc_StudentAbnormal.FromGradeId = model.GradeID;
			jc_StudentAbnormal.FromSchool = model.ColumnId;
			jc_StudentAbnormal.FromTermId = model2.TermID;
			jc_StudentAbnormal.IsPassed = true;
			jc_StudentAbnormal.PassByUserId = new Guid(base.UserId);
			jc_StudentAbnormal.PassDate = new DateTime?(DateTime.Now);
			jc_StudentAbnormal.Remark = this.txtRemark.Text.Trim();
			jc_StudentAbnormal.UserId = model.ID;
			jc_StudentAbnormal.SchoolYear = model2.SchoolYear;
			switch (value)
			{
			case CodeTable.AbnormalType.liu_ji:
			case CodeTable.AbnormalType.tiao_ji:
			case CodeTable.AbnormalType.shi_du:
			case CodeTable.AbnormalType.xiu_xue:
			case CodeTable.AbnormalType.ting_xue:
			case CodeTable.AbnormalType.tui_xue:
			case CodeTable.AbnormalType.chuo_xue:
			case CodeTable.AbnormalType.zhengchang_siwang:
			case CodeTable.AbnormalType.feizhengchang_siwang:
			case CodeTable.AbnormalType.jie_du:
			case CodeTable.AbnormalType.kaichu_xueji:
				model.AbormalStatus = new int?((int)value);
				break;
			case CodeTable.AbnormalType.fu_xue:
			case CodeTable.AbnormalType.jiedu_zhuanzhengshi:
			case CodeTable.AbnormalType.shidu_zhuanzhengshi:
				model.AbormalStatus = null;
				break;
			}
			if (this.bllStudent.Update(model))
			{
				this.bllStudentAbnormal.Add(jc_StudentAbnormal);
				this.pnlSuccess.Visible = true;
				this.pnlAbormalInfos.Visible = false;
			}
		}

		// Token: 0x04000BA5 RID: 2981
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000BA6 RID: 2982
		private YunEdu.BLL.Site_Dictionary bllDict = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000BA7 RID: 2983
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000BA8 RID: 2984
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04000BA9 RID: 2985
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000BAA RID: 2986
		private YunEdu.BLL.JC_StudentAbnormal bllStudentAbnormal = new YunEdu.BLL.JC_StudentAbnormal();

		// Token: 0x04000BAB RID: 2987
		private string _abnormalType = string.Empty;

		// Token: 0x04000BAC RID: 2988
		private string _studentId = string.Empty;

		// Token: 0x04000BAD RID: 2989
		protected HtmlForm form1;

		// Token: 0x04000BAE RID: 2990
		protected Panel pnlAbormalInfos;

		// Token: 0x04000BAF RID: 2991
		protected Label lblStudentCode;

		// Token: 0x04000BB0 RID: 2992
		protected Label lblName;

		// Token: 0x04000BB1 RID: 2993
		protected Label lblSex;

		// Token: 0x04000BB2 RID: 2994
		protected Label lblBirthDay;

		// Token: 0x04000BB3 RID: 2995
		protected Label lblNative;

		// Token: 0x04000BB4 RID: 2996
		protected Label lblToSchoolMethod;

		// Token: 0x04000BB5 RID: 2997
		protected Label lblIdCardNo;

		// Token: 0x04000BB6 RID: 2998
		protected Label lblSource;

		// Token: 0x04000BB7 RID: 2999
		protected Label lblAbormalType;

		// Token: 0x04000BB8 RID: 3000
		protected TextBox txtReason;

		// Token: 0x04000BB9 RID: 3001
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000BBA RID: 3002
		protected Label lblFromSchool;

		// Token: 0x04000BBB RID: 3003
		protected HtmlTableRow tr_abormalTo;

		// Token: 0x04000BBC RID: 3004
		protected Panel pnlSchool;

		// Token: 0x04000BBD RID: 3005
		protected DropDownList ddlS1;

		// Token: 0x04000BBE RID: 3006
		protected DropDownList ddlS2;

		// Token: 0x04000BBF RID: 3007
		protected DropDownList ddlS3;

		// Token: 0x04000BC0 RID: 3008
		protected Label lblToSchool;

		// Token: 0x04000BC1 RID: 3009
		protected HtmlTableRow tr_begin_date;

		// Token: 0x04000BC2 RID: 3010
		protected TextBox txtBeginDate;

		// Token: 0x04000BC3 RID: 3011
		protected TextBox txtEndDate;

		// Token: 0x04000BC4 RID: 3012
		protected TextBox txtApprovalNumber;

		// Token: 0x04000BC5 RID: 3013
		protected Label lblTerm;

		// Token: 0x04000BC6 RID: 3014
		protected TextBox txtRemark;

		// Token: 0x04000BC7 RID: 3015
		protected Button btnSubmit;

		// Token: 0x04000BC8 RID: 3016
		protected Panel pnlSuccess;
	}
}
