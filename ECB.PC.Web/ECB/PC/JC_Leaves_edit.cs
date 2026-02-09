using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000087 RID: 135
	public class JC_Leaves_edit : AdminCommonJC
	{
		// Token: 0x0600036C RID: 876 RVA: 0x00042404 File Offset: 0x00040604
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.RoleLevel.Contains(7.ToString());
			if (flag)
			{
				throw new Exception("此功能仅限学生使用！");
			}
			bool flag2 = base.Request.QueryString["action"] != null && base.Request.QueryString["ID"] != null;
			if (flag2)
			{
				this._act = base.Request.QueryString["action"].ToString();
				this._id = new Guid(base.Request.QueryString["ID"]);
			}
			bool flag3 = !base.IsPostBack;
			if (flag3)
			{
				DataTable dt = this.bllDic.GetList("DictTypeId=64 and DictValue<>'3'").Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlLeaveType, dt, "", "DictText", "DictValue", "请假类型", "0");
				bool flag4 = this._id != Guid.Empty;
				if (flag4)
				{
					this.ShowEditInfo(this._id);
				}
				else
				{
					this.ShowAddInfo();
				}
			}
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00042534 File Offset: 0x00040734
		private void ShowEditInfo(Guid id)
		{
			this.modelLeaves = this.bllLeaves.GetModel(id);
			bool flag = this.modelLeaves != null;
			if (flag)
			{
				YunEdu.Model.BM_Areas model = this.bllArea.GetModel(this.modelLeaves.SchoolColumnID.Value);
				bool flag2 = model != null;
				if (flag2)
				{
					this.hidSchoolId.Value = this.modelLeaves.SchoolColumnID.ToString();
					this.lblSchool.Text = this.bllArea.GetModel(this.modelLeaves.SchoolColumnID.Value).AreaName;
				}
				YunEdu.Model.JC_TermInfos model2 = this.bllTermInfos.GetModel(this.modelLeaves.TermID);
				bool flag3 = model2 != null;
				if (flag3)
				{
					this.lblTerm.Text = "[" + model2.SchoolYear + "]" + model2.TermName;
				}
				YunEdu.Model.JC_GradeInfos model3 = this.bllGradeInfos.GetModel(this.modelLeaves.GradeID);
				bool flag4 = model3 != null;
				if (flag4)
				{
					this.lblGrade.Text = model3.GradeName;
				}
				YunEdu.Model.JC_ClassInfos model4 = this.bllClassInfos.GetModel(this.modelLeaves.ClassID);
				bool flag5 = model4 != null;
				if (flag5)
				{
					this.lblClass.Text = model4.ClassName;
				}
				this.txtContents.Text = this.modelLeaves.LeaveReason;
				this.ddlLeaveType.SelectedValue = this.modelLeaves.LeaveTypeCode;
				this.txtBeginDate.Text = Convert.ToDateTime(this.modelLeaves.BeginTime).ToString("yyyy-MM-dd hh:mm");
				this.txtEndDate.Text = Convert.ToDateTime(this.modelLeaves.EndTime).ToString("yyyy-MM-dd hh:mm");
			}
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0004272C File Offset: 0x0004092C
		private void ShowAddInfo()
		{
			this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			this.lblSchool.Text = base.modelAreaUser.AreaName;
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			this.lblTerm.Text = "[" + jc_TermInfos.SchoolYear + "]" + jc_TermInfos.TermName;
			this.modeStudentInfos = this.bllStudentInfos.GetModel(new Guid(base.UserId));
			YunEdu.Model.JC_GradeInfos model = this.bllGradeInfos.GetModel(this.modeStudentInfos.GradeID);
			bool flag = model != null;
			if (flag)
			{
				this.lblGrade.Text = model.GradeName;
			}
			YunEdu.Model.JC_ClassInfos model2 = this.bllClassInfos.GetModel(this.modeStudentInfos.ClassID);
			bool flag2 = model2 != null;
			if (flag2)
			{
				this.lblClass.Text = model2.ClassName;
			}
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00042838 File Offset: 0x00040A38
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			bool flag = this._id != Guid.Empty && this._act == CodeTable.ActionType.Edit.ToString();
			if (flag)
			{
				this.modelLeaves = this.bllLeaves.GetModel(this._id);
				bool flag2 = !this.modelLeaves.IsPass;
				if (flag2)
				{
					this.modelLeaves.LeaveReason = StringHelper.FilterIllegalWords(this.txtContents.Text);
					this.modelLeaves.LeaveTypeCode = this.ddlLeaveType.SelectedValue;
					this.modelLeaves.BeginTime = new DateTime?(Convert.ToDateTime(this.txtBeginDate.Text));
					this.modelLeaves.EndTime = new DateTime?(Convert.ToDateTime(this.txtEndDate.Text));
					bool flag3 = this.bllLeaves.Update(this.modelLeaves);
					if (flag3)
					{
						MessageBox.ResponseScript(this, "alert('修改成功!');closeEdit('refresh');");
					}
					else
					{
						MessageBox.ResponseScript(this, "alert('修改失败!');");
					}
				}
				else
				{
					MessageBox.ResponseScript(this, "alert('当前请假申请已经审核通过，不可修改!');closeEdit('refresh');");
				}
			}
			else
			{
				bool flag4 = this._act == CodeTable.ActionType.Add.ToString();
				if (flag4)
				{
					this.modeStudentInfos = this.bllStudentInfos.GetModel(new Guid(base.UserId));
					YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
					this.modelLeaves.ID = Guid.NewGuid();
					this.modelLeaves.GradeID = this.modeStudentInfos.GradeID;
					this.modelLeaves.ClassID = this.modeStudentInfos.ClassID;
					this.modelLeaves.UserTypeCode = "4";
					this.modelLeaves.UserID = new Guid(base.UserId);
					this.modelLeaves.TermID = jc_TermInfos.ID;
					this.modelLeaves.SchoolColumnID = new int?(base.modelAreaUser.ColumnID);
					this.modelLeaves.SchoolColumnPath = base.modelAreaUser.ColumnPath;
					this.modelLeaves.LeaveTypeCode = this.ddlLeaveType.SelectedValue;
					this.modelLeaves.LeaveReason = StringHelper.FilterIllegalWords(this.txtContents.Text);
					this.modelLeaves.IsPass = false;
					this.modelLeaves.IsInnerNote = false;
					this.modelLeaves.IsSmsNote = false;
					this.modelLeaves.BeginTime = new DateTime?(Convert.ToDateTime(this.txtBeginDate.Text));
					this.modelLeaves.EndTime = new DateTime?(Convert.ToDateTime(this.txtEndDate.Text));
					this.modelLeaves.SchoolYear = jc_TermInfos.SchoolYear;
					string empty = string.Empty;
					bool flag5 = this.bllLeaves.Add(this.modelLeaves);
					if (flag5)
					{
						YunEdu.Model.JC_ClassInfos model = this.bllClassInfos.GetModel(this.modelLeaves.ClassID);
						bool flag6 = model != null && !string.IsNullOrEmpty(model.TeacherNo);
						if (flag6)
						{
							string msg_content = "{\"content\":\"您有一条请假审批，请及时审核！\",\"url\":\"/htmls/app-list/student-leave-check.html?id=" + this.modelLeaves.ID.ToString() + "\",\"pcUrl\":\"\"}";
							List<ECB.PC.Model.xy_app_msg> list = new List<ECB.PC.Model.xy_app_msg>();
							List<ECB.PC.Model.xy_app_msg_receive> list2 = new List<ECB.PC.Model.xy_app_msg_receive>();
							this.modelxy_app_msg = new ECB.PC.Model.xy_app_msg();
							this.modelxy_app_msg.id = Guid.NewGuid();
							this.modelxy_app_msg.cateId = "01";
							this.modelxy_app_msg.catePath = "01";
							this.modelxy_app_msg.businessId = this.modelLeaves.ID.ToString();
							this.modelxy_app_msg.send_time = new DateTime?(DateTime.Now);
							this.modelxy_app_msg.send_userId = new Guid(base.UserId);
							this.modelxy_app_msg.msg_type = new int?(2);
							this.modelxy_app_msg.receive_type = new int?(3);
							this.modelxy_app_msg.receive_num = new int?(1);
							this.modelxy_app_msg.msg_title = "请假申请";
							this.modelxy_app_msg.msg_content = msg_content;
							this.modelxy_app_msg.receive_num = new int?(1);
							list.Add(this.modelxy_app_msg);
							this.modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();
							this.modelxy_app_msg_receive.msgId = this.modelxy_app_msg.id;
							this.modelxy_app_msg_receive.cateId = this.modelxy_app_msg.cateId;
							this.modelxy_app_msg_receive.catePath = this.modelxy_app_msg.catePath;
							this.modelxy_app_msg_receive.userId = new YunEdu.BLL.UserInfos().GetModelByUserNo(model.TeacherNo).UserID;
							this.modelxy_app_msg_receive.msg_title = this.modelxy_app_msg.msg_title;
							this.modelxy_app_msg_receive.msg_content = this.modelxy_app_msg.msg_content;
							this.modelxy_app_msg_receive.send_time = this.modelxy_app_msg.send_time;
							list2.Add(this.modelxy_app_msg_receive);
							this.bllxy_app_msg_receive.Addappmsg(list, list2);
							MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
						}
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
					}
				}
			}
		}

		// Token: 0x04000763 RID: 1891
		private YunEdu.BLL.JC_ClassInfos bllClassInfos = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000764 RID: 1892
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000765 RID: 1893
		private YunEdu.BLL.JC_TermInfos bllTermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04000766 RID: 1894
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000767 RID: 1895
		private YunEdu.BLL.JC_GradeInfos bllGradeInfos = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000768 RID: 1896
		private YunEdu.BLL.JC_StudentInfos bllStudentInfos = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000769 RID: 1897
		private YunEdu.BLL.JC_FamilyInfos bllFamily = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x0400076A RID: 1898
		private YunEdu.BLL.Site_Dictionary bllDic = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x0400076B RID: 1899
		private YunEdu.Model.JC_StudentInfos modeStudentInfos = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x0400076C RID: 1900
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x0400076D RID: 1901
		private ECB.PC.BLL.JC_Leaves bllLeaves = new ECB.PC.BLL.JC_Leaves();

		// Token: 0x0400076E RID: 1902
		private ECB.PC.Model.JC_Leaves modelLeaves = new ECB.PC.Model.JC_Leaves();

		// Token: 0x0400076F RID: 1903
		private ECB.PC.Model.xy_app_msg modelxy_app_msg = new ECB.PC.Model.xy_app_msg();

		// Token: 0x04000770 RID: 1904
		private ECB.PC.BLL.xy_app_msg bllxy_app_msg = new ECB.PC.BLL.xy_app_msg();

		// Token: 0x04000771 RID: 1905
		private ECB.PC.Model.xy_app_msg_receive modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();

		// Token: 0x04000772 RID: 1906
		private ECB.PC.BLL.xy_app_msg_receive bllxy_app_msg_receive = new ECB.PC.BLL.xy_app_msg_receive();

		// Token: 0x04000773 RID: 1907
		private ECB.PC.Model.xy_app_msg_cate modelxy_app_msg_cate = new ECB.PC.Model.xy_app_msg_cate();

		// Token: 0x04000774 RID: 1908
		private ECB.PC.BLL.xy_app_msg_cate bllxy_app_msg_cate = new ECB.PC.BLL.xy_app_msg_cate();

		// Token: 0x04000775 RID: 1909
		private Guid _id;

		// Token: 0x04000776 RID: 1910
		protected HtmlForm form1;

		// Token: 0x04000777 RID: 1911
		protected Label lblSchool;

		// Token: 0x04000778 RID: 1912
		protected HiddenField hidSchoolId;

		// Token: 0x04000779 RID: 1913
		protected Label lblTerm;

		// Token: 0x0400077A RID: 1914
		protected Label lblGrade;

		// Token: 0x0400077B RID: 1915
		protected Label lblClass;

		// Token: 0x0400077C RID: 1916
		protected DropDownList ddlLeaveType;

		// Token: 0x0400077D RID: 1917
		protected CustomValidator CustomValidator1;

		// Token: 0x0400077E RID: 1918
		protected TextBox txtContents;

		// Token: 0x0400077F RID: 1919
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000780 RID: 1920
		protected TextBox txtBeginDate;

		// Token: 0x04000781 RID: 1921
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04000782 RID: 1922
		protected TextBox txtEndDate;

		// Token: 0x04000783 RID: 1923
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x04000784 RID: 1924
		protected Button btnSubmit;
	}
}
