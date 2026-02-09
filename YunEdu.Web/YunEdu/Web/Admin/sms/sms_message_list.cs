using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.Web.Admin.sms
{
	// Token: 0x0200008F RID: 143
	public class sms_message_list : AdminCommonJC
	{
		// Token: 0x0600036B RID: 875 RVA: 0x0003C734 File Offset: 0x0003A934
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				if (base.RoleLevel.Contains(4.ToString()))
				{
					this.btnTryAll.Visible = true;
				}
				DataTable dt = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=84").Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlSendStatus, dt, 84, "请选择", "");
				this.BindData();
			}
		}

		// Token: 0x0600036C RID: 876 RVA: 0x0003C7A4 File Offset: 0x0003A9A4
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(this.txtSendUser.Text.Trim()))
			{
				stringBuilder.Append(" SendUserName like '" + DataSecurity.FilteSQLStr(this.txtSendUser.Text.Trim()) + "%'");
			}
			if (!string.IsNullOrEmpty(this.ddlSendStatus.SelectedValue))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append(" SendStatus=" + this.ddlSendStatus.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.txtBegin.Text.Trim()))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append(" SendTime>=convert(datetime,'" + DataSecurity.FilteSQLStr(this.txtBegin.Text.Trim()) + "')");
			}
			if (!string.IsNullOrEmpty(this.txtEnd.Text.Trim()))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append(" SendTime<=convert(datetime,'" + DataSecurity.FilteSQLStr(this.txtEnd.Text.Trim()) + "')");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600036D RID: 877 RVA: 0x0003C8F0 File Offset: 0x0003AAF0
		private void BindData()
		{
			DataSet dataSource = new DataSet();
			string where = this.GetWhere();
			int recordsCount;
			if (base.RoleLevel.Contains(4.ToString()))
			{
				dataSource = this.bll_SmsRecords.GetRecords(base.modelAreaUser.ColumnID.ToString(), this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, where, "");
				recordsCount = this.bll_SmsRecords.GetRecordsCount(base.modelAreaUser.ColumnID.ToString(), where, "");
			}
			else if (base.RoleLevel.Contains(7.ToString()) || base.RoleLevel.Contains(8.ToString()) || base.RoleLevel.Contains(6.ToString()))
			{
				dataSource = this.bll_SmsRecords.GetRecords(base.modelAreaUser.ColumnID.ToString(), this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, where, base.UserId);
				recordsCount = this.bll_SmsRecords.GetRecordsCount(base.modelAreaUser.ColumnID.ToString(), where, base.UserId);
			}
			else
			{
				dataSource = this.bll_SmsRecords.GetRecords(base.modelAreaUser.ColumnID.ToString(), this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, where, "");
				recordsCount = this.bll_SmsRecords.GetRecordsCount(base.modelAreaUser.ColumnID.ToString(), where, "");
			}
			this.AspNetPager1.RecordCount = recordsCount;
			this.gvConfigs.DataSource = dataSource;
			this.gvConfigs.DataBind();
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0003CAB9 File Offset: 0x0003ACB9
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0003CAC1 File Offset: 0x0003ACC1
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0003CACC File Offset: 0x0003ACCC
		protected void btnTryAll_Click(object sender, EventArgs e)
		{
			string text = "";
			int columnID = base.modelAreaUser.ColumnID;
			string columnPath = new YunEdu.BLL.BM_Areas().GetModel(columnID).ColumnPath;
			DataTable dtUsers = this.bllUserInfos.GetList("ColumnId=" + columnID).Tables[0];
			text += this.Try(dtUsers, columnID, columnPath);
			DataTable dtUsers2 = this.bllFamily.GetList("UserId IS NOT NULL AND ColumnId=" + columnID).Tables[0];
			text += this.Try(dtUsers2, columnID, columnPath);
			DataTable dataTable = this.bllStudent.GetList("ColumnId=" + columnID).Tables[0];
			dataTable.Columns["ID"].ColumnName = "UserId";
			text += this.Try(dataTable, columnID, columnPath);
			if (text == "")
			{
				this.lblmsg.Text = "试用成功";
			}
			else
			{
				this.lblmsg.Text = text;
			}
			base.ClientScript.RegisterStartupScript(base.GetType(), "hide", "<script>Hide();</script>");
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0003CC08 File Offset: 0x0003AE08
		private string Try(DataTable dtUsers, int columnid, string columnpath)
		{
			string format = "begin tran\r\n                                  begin try  \r\n                                    {0}\r\n                                  end try\r\n                                  begin catch\r\n                                    if(@@trancount>0)\r\n                                      rollback tran\r\n                                  end catch\r\n                                  if(@@trancount>0)\r\n                                    commit tran";
			DataTable dataTable = this.bllModule.GetList("IsTry=1 and IsEnable=1").Tables[0];
			if (dataTable.Rows.Count == 0)
			{
				return "无试用模块";
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in dtUsers.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				foreach (object obj2 in dataTable.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					int num = 0;
					int num2 = 0;
					if (dataRow2["TryTimes"] != null)
					{
						int.TryParse(dataRow2["TryTimes"].ToString(), out num);
					}
					if (dataRow2["TryDays"] != null)
					{
						int.TryParse(dataRow2["TryDays"].ToString(), out num2);
					}
					YunEdu.Model.SMS_TryModule model = this.bll_tryModule.GetModel(new Guid(dataRow2["id"].ToString()), new Guid(dataRow["UserID"].ToString()));
					if (model == null)
					{
						stringBuilder.Append(string.Format("INSERT INTO [SMS_TryModule]\r\n                       (id,[ColumnId],[ColumnPath],[UserId],[ModuleId],[TryTimes],[TryUsedTimes],[TryStartTime],[TryEndTime])\r\n                 VALUES ('{0}',{1},'{2}','{3}','{4}',{5},{6},'{7}','{8}')", new object[]
						{
							Guid.NewGuid(),
							columnid,
							columnpath,
							dataRow["UserId"],
							dataRow2["ID"],
							num,
							0,
							DateTime.Now,
							DateTime.Now.AddDays((double)num2)
						}));
					}
					else
					{
						stringBuilder.Append(string.Format(" update SMS_TryModule set [TryTimes]={0},[TryUsedTimes]={1},[TryStartTime]='{2}',[TryEndTime]='{3}' where ModuleId='{4}' and [UserId]='{5}'", new object[]
						{
							num,
							0,
							DateTime.Now,
							DateTime.Now.AddDays((double)num2),
							model.ModuleId,
							model.UserId
						}));
					}
				}
			}
			if (stringBuilder.Length <= 0)
			{
				return "无人员信息";
			}
			if (DbHelperSQL.ExecuteSql(string.Format(format, stringBuilder.ToString()), null) > 0)
			{
				return "";
			}
			return "试用失败,数据回滚!";
		}

		// Token: 0x04000706 RID: 1798
		private YunEdu.BLL.SMS_Records bll_SmsRecords = new YunEdu.BLL.SMS_Records();

		// Token: 0x04000707 RID: 1799
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000708 RID: 1800
		private YunEdu.BLL.JC_FamilyInfos bllFamily = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x04000709 RID: 1801
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x0400070A RID: 1802
		private YunEdu.BLL.SMS_TryModule bll_tryModule = new YunEdu.BLL.SMS_TryModule();

		// Token: 0x0400070B RID: 1803
		private YunEdu.BLL.Payment_Module bllModule = new YunEdu.BLL.Payment_Module();

		// Token: 0x0400070C RID: 1804
		protected HtmlForm form1;

		// Token: 0x0400070D RID: 1805
		protected TextBox txtSendUser;

		// Token: 0x0400070E RID: 1806
		protected DropDownList ddlSendStatus;

		// Token: 0x0400070F RID: 1807
		protected TextBox txtBegin;

		// Token: 0x04000710 RID: 1808
		protected TextBox txtEnd;

		// Token: 0x04000711 RID: 1809
		protected Button btnSearch;

		// Token: 0x04000712 RID: 1810
		protected Button btnTryAll;

		// Token: 0x04000713 RID: 1811
		protected Label lblmsg;

		// Token: 0x04000714 RID: 1812
		protected GridView gvConfigs;

		// Token: 0x04000715 RID: 1813
		protected Panel pnlPage;

		// Token: 0x04000716 RID: 1814
		protected AspNetPager AspNetPager1;
	}
}
