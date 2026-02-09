using System;
using System.Collections.Generic;
using System.Data;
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
	// Token: 0x02000089 RID: 137
	public class JC_Leaves_pass : AdminCommonJC
	{
		// Token: 0x0600037B RID: 891 RVA: 0x00043780 File Offset: 0x00041980
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["ID"]);
			if (flag)
			{
				this.id = base.Request.QueryString["ID"];
				string a = base.Request.QueryString["action"];
				bool flag2 = !base.IsPostBack;
				if (flag2)
				{
					this.modelLeaves = this.bllLeaves.GetModel(new Guid(this.id));
					bool flag3 = this.modelLeaves != null;
					if (flag3)
					{
						bool flag4 = a == CodeTable.ActionType.View.ToString();
						if (flag4)
						{
							this.InitViewPage(this.modelLeaves);
						}
						else
						{
							this.InitAuditPage(this.modelLeaves);
						}
					}
				}
				return;
			}
			throw new Exception("参数错误！");
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0004386C File Offset: 0x00041A6C
		private void InitViewPage(YunEdu.Model.JC_Leaves model)
		{
			this.trAction.Visible = false;
			this.lblName.Text = this.bllUser.GetCName(model.UserID);
			YunEdu.Model.JC_GradeInfos model2 = new YunEdu.BLL.JC_GradeInfos().GetModel(model.GradeID);
			bool flag = model2 != null;
			if (flag)
			{
				this.lblGrade.Text = model2.GradeName;
			}
			YunEdu.Model.JC_ClassInfos model3 = new YunEdu.BLL.JC_ClassInfos().GetModel(model.ClassID);
			bool flag2 = model3 != null;
			if (flag2)
			{
				this.lblClass.Text = model3.ClassName;
			}
			DataTable dataTable = this.bllDic.GetList("DictTypeId=64").Tables[0];
			DataRow[] array = dataTable.Select(string.Format("DictTypeId=64 and DictValue='{0}'", model.LeaveTypeCode));
			this.lblLeaveType.Text = array[0]["DictText"].ToString();
			this.lblReason.Text = model.LeaveReason;
			this.lblBegin.Text = model.BeginTime.Value.ToString("yyyy-MM-dd hh:mm");
			this.lblEnd.Text = model.EndTime.Value.ToString("yyyy-MM-dd hh:mm");
			this.lblIsRead.Text = "未阅";
			DataTable dataTable2 = this.bllMsgreceive.GetList(" msgId in (SELECT id FROM dbo.xy_app_msg WHERE businessId='" + model.ID.ToString() + "')").Tables[0];
			this.modeStudentInfos = this.bllStudentInfos.GetModel(model.UserID);
			DataTable dataTable3 = this.bllFamily.GetListByStudentId(" StudentCode='" + this.modeStudentInfos.StudentCode + "'").Tables[0];
			bool flag3 = dataTable3 != null && dataTable3.Rows.Count > 0;
			if (flag3)
			{
				foreach (object obj in dataTable3.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					DataTable dataTable4 = dataTable2;
					string str = " userId='";
					object obj2 = dataRow["id"];
					DataRow[] array2 = dataTable4.Select(str + ((obj2 != null) ? obj2.ToString() : null) + "' and isRead=1");
					bool flag4 = array2.Length != 0;
					if (flag4)
					{
						this.lblIsRead.Text = "已阅";
						break;
					}
				}
			}
			bool flag5 = model.IsPassBy != Guid.Empty;
			if (flag5)
			{
				this.lblResult.Text = (model.IsPass ? "通过" : "不通过");
				this.lblPassBy.Text = this.bllUser.GetCName(model.IsPassBy);
				this.lblPassDate.Text = model.IsPassDate.Value.ToString("yyyy-MM-dd hh:mm");
			}
			this.bllRead.ReadMessage(CodeTable.MessageType.qing_jia, model.ID.ToString(), new Guid(base.UserId));
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00043BBC File Offset: 0x00041DBC
		private void InitAuditPage(YunEdu.Model.JC_Leaves model)
		{
			this.trResult.Visible = false;
			this.trPassBy.Visible = false;
			this.trPassDate.Visible = false;
			this.lblName.Text = this.bllUser.GetCName(model.UserID);
			YunEdu.Model.JC_GradeInfos model2 = new YunEdu.BLL.JC_GradeInfos().GetModel(model.GradeID);
			bool flag = model2 != null;
			if (flag)
			{
				this.lblGrade.Text = model2.GradeName;
			}
			YunEdu.Model.JC_ClassInfos model3 = new YunEdu.BLL.JC_ClassInfos().GetModel(model.ClassID);
			bool flag2 = model3 != null;
			if (flag2)
			{
				this.lblClass.Text = model3.ClassName;
			}
			DataTable dataTable = this.bllDic.GetList("DictTypeId=64").Tables[0];
			DataRow[] array = dataTable.Select(string.Format("DictTypeId=64 and DictValue='{0}'", model.LeaveTypeCode));
			this.lblLeaveType.Text = array[0]["DictText"].ToString();
			this.lblReason.Text = model.LeaveReason;
			this.lblBegin.Text = model.BeginTime.Value.ToString("yyyy-MM-dd hh:mm");
			this.lblEnd.Text = model.EndTime.Value.ToString("yyyy-MM-dd hh:mm");
			this.lblIsRead.Text = "";
			bool flag3 = model.IsPassBy != Guid.Empty;
			if (flag3)
			{
				this.trAction.Visible = false;
			}
			this.bllRead.ReadMessage(CodeTable.MessageType.qing_jia, model.ID.ToString(), new Guid(base.UserId));
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00043D84 File Offset: 0x00041F84
		private void SendMessage(YunEdu.Model.JC_Leaves model)
		{
			this.modeStudentInfos = this.bllStudentInfos.GetModel(model.UserID);
			YunEdu.Model.JC_ClassInfos model2 = this.bllClassInfos.GetModel(model.ClassID);
			bool flag = model2 != null && !string.IsNullOrEmpty(model2.TeacherNo);
			if (flag)
			{
				string msg_content = "{\"content\":\"请假审核结果。\",\"url\":\"/htmls/app-list/student-leave-check.html?id=" + model.ID.ToString() + "\",\"pcUrl\":\"\"}";
				List<ECB.PC.Model.xy_app_msg> list = new List<ECB.PC.Model.xy_app_msg>();
				List<ECB.PC.Model.xy_app_msg_receive> list2 = new List<ECB.PC.Model.xy_app_msg_receive>();
				DataTable dataTable = this.bllFamily.GetListByStudentId(" StudentId='" + this.modeStudentInfos.ID.ToString() + "'").Tables[0];
				int num = 0;
				this.modelxy_app_msg = new ECB.PC.Model.xy_app_msg();
				this.modelxy_app_msg.id = Guid.NewGuid();
				this.modelxy_app_msg.cateId = "01";
				this.modelxy_app_msg.catePath = "01";
				this.modelxy_app_msg.businessId = model.ID.ToString();
				this.modelxy_app_msg.send_time = new DateTime?(DateTime.Now);
				this.modelxy_app_msg.send_userId = new Guid(base.UserId);
				this.modelxy_app_msg.msg_type = new int?(2);
				this.modelxy_app_msg.receive_type = new int?(3);
				this.modelxy_app_msg.receive_num = new int?(dataTable.Rows.Count + 1);
				this.modelxy_app_msg.msg_title = (model.IsPass ? "请假审核通过!" : "请假审核不通过");
				this.modelxy_app_msg.msg_content = msg_content;
				bool flag2 = dataTable != null && dataTable.Rows.Count > 0;
				if (flag2)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();
						this.modelxy_app_msg_receive.msgId = this.modelxy_app_msg.id;
						this.modelxy_app_msg_receive.cateId = this.modelxy_app_msg.cateId;
						this.modelxy_app_msg_receive.catePath = this.modelxy_app_msg.catePath;
						this.modelxy_app_msg_receive.userId = new Guid(dataRow["UserId"].ToString());
						this.modelxy_app_msg_receive.msg_title = this.modelxy_app_msg.msg_title;
						bool isPass = model.IsPass;
						if (isPass)
						{
							this.modelxy_app_msg_receive.msg_content = string.Concat(new string[]
							{
								"{\"content\":\"审核通过：",
								this.bllUser.GetCName(model.UserID),
								"的请假申请已通过，请知晓！\",\"url\":\"/htmls/app-list/student-leave-detail.html?id=",
								model.ID.ToString(),
								"\",\"pcUrl\":\"\"}"
							});
						}
						else
						{
							this.modelxy_app_msg_receive.msg_content = string.Concat(new string[]
							{
								"{\"content\":\"审核不通过：",
								this.bllUser.GetCName(model.UserID),
								"的请假申请未通过，请知晓！\",\"url\":\"/htmls/app-list/student-leave-detail.html?id=",
								model.ID.ToString(),
								"\",\"pcUrl\":\"\"}"
							});
						}
						this.modelxy_app_msg_receive.send_time = this.modelxy_app_msg.send_time;
						list2.Add(this.modelxy_app_msg_receive);
						num++;
					}
				}
				this.modelxy_app_msg.receive_num = new int?(num);
				list.Add(this.modelxy_app_msg);
				this.bllxy_app_msg_receive.Addappmsg(list, list2);
			}
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0004417C File Offset: 0x0004237C
		protected void btnPass_Click(object sender, EventArgs e)
		{
			this.modelLeaves = this.bllLeaves.GetModel(new Guid(this.id));
			bool flag = this.modelLeaves != null;
			if (flag)
			{
				this.modelLeaves.IsPass = true;
				this.modelLeaves.IsPassBy = new Guid(base.UserId);
				this.modelLeaves.IsPassDate = new DateTime?(DateTime.Now);
				bool flag2 = this.bllLeaves.Update(this.modelLeaves);
				if (flag2)
				{
					this.SendMessage(this.modelLeaves);
					MessageBox.ResponseScript(this, "showMessage('true','审核成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','审核失败！',0)");
				}
			}
			else
			{
				MessageBox.ResponseScript(this, "showMessage('true','要审核的信息不存在！',1)");
			}
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00044240 File Offset: 0x00042440
		protected void btnUnPassed_Click(object sender, EventArgs e)
		{
			this.modelLeaves = this.bllLeaves.GetModel(new Guid(this.id));
			bool flag = this.modelLeaves != null;
			if (flag)
			{
				this.modelLeaves.IsPass = false;
				this.modelLeaves.IsPassBy = new Guid(base.UserId);
				this.modelLeaves.IsPassDate = new DateTime?(DateTime.Now);
				bool flag2 = this.bllLeaves.Update(this.modelLeaves);
				if (flag2)
				{
					this.SendMessage(this.modelLeaves);
					MessageBox.ResponseScript(this, "showMessage('true','审核成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','审核失败！',0)");
				}
			}
			else
			{
				MessageBox.ResponseScript(this, "showMessage('true','要审核的信息不存在！',1)");
			}
		}

		// Token: 0x04000796 RID: 1942
		private YunEdu.BLL.JC_Leaves bllLeaves = new YunEdu.BLL.JC_Leaves();

		// Token: 0x04000797 RID: 1943
		private YunEdu.Model.JC_Leaves modelLeaves = new YunEdu.Model.JC_Leaves();

		// Token: 0x04000798 RID: 1944
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000799 RID: 1945
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x0400079A RID: 1946
		private YunEdu.BLL.Site_Dictionary bllDic = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x0400079B RID: 1947
		private YunEdu.BLL.JC_Message bllMsg = new YunEdu.BLL.JC_Message();

		// Token: 0x0400079C RID: 1948
		private YunEdu.BLL.JC_MessageRead bllRead = new YunEdu.BLL.JC_MessageRead();

		// Token: 0x0400079D RID: 1949
		private ECB.PC.BLL.xy_app_msg_receive bllMsgreceive = new ECB.PC.BLL.xy_app_msg_receive();

		// Token: 0x0400079E RID: 1950
		private YunEdu.BLL.JC_StudentInfos bllStudentInfos = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x0400079F RID: 1951
		private YunEdu.Model.JC_StudentInfos modeStudentInfos = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x040007A0 RID: 1952
		private YunEdu.BLL.JC_FamilyInfos bllFamily = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x040007A1 RID: 1953
		private YunEdu.BLL.JC_ClassInfos bllClassInfos = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x040007A2 RID: 1954
		private ECB.PC.Model.xy_app_msg modelxy_app_msg = new ECB.PC.Model.xy_app_msg();

		// Token: 0x040007A3 RID: 1955
		private ECB.PC.BLL.xy_app_msg bllxy_app_msg = new ECB.PC.BLL.xy_app_msg();

		// Token: 0x040007A4 RID: 1956
		private ECB.PC.Model.xy_app_msg_receive modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();

		// Token: 0x040007A5 RID: 1957
		private ECB.PC.BLL.xy_app_msg_receive bllxy_app_msg_receive = new ECB.PC.BLL.xy_app_msg_receive();

		// Token: 0x040007A6 RID: 1958
		private ECB.PC.Model.xy_app_msg_cate modelxy_app_msg_cate = new ECB.PC.Model.xy_app_msg_cate();

		// Token: 0x040007A7 RID: 1959
		private ECB.PC.BLL.xy_app_msg_cate bllxy_app_msg_cate = new ECB.PC.BLL.xy_app_msg_cate();

		// Token: 0x040007A8 RID: 1960
		private string id;

		// Token: 0x040007A9 RID: 1961
		protected HtmlForm form1;

		// Token: 0x040007AA RID: 1962
		protected Label lblName;

		// Token: 0x040007AB RID: 1963
		protected Label lblGrade;

		// Token: 0x040007AC RID: 1964
		protected Label lblClass;

		// Token: 0x040007AD RID: 1965
		protected Label lblLeaveType;

		// Token: 0x040007AE RID: 1966
		protected Label lblBegin;

		// Token: 0x040007AF RID: 1967
		protected Label lblEnd;

		// Token: 0x040007B0 RID: 1968
		protected Label lblReason;

		// Token: 0x040007B1 RID: 1969
		protected Label lblIsRead;

		// Token: 0x040007B2 RID: 1970
		protected HtmlTableRow trResult;

		// Token: 0x040007B3 RID: 1971
		protected Label lblResult;

		// Token: 0x040007B4 RID: 1972
		protected HtmlTableRow trPassBy;

		// Token: 0x040007B5 RID: 1973
		protected Label lblPassBy;

		// Token: 0x040007B6 RID: 1974
		protected HtmlTableRow trPassDate;

		// Token: 0x040007B7 RID: 1975
		protected Label lblPassDate;

		// Token: 0x040007B8 RID: 1976
		protected HtmlTableRow trAction;

		// Token: 0x040007B9 RID: 1977
		protected Button btnPassed;

		// Token: 0x040007BA RID: 1978
		protected Button btnUnPassed;
	}
}
