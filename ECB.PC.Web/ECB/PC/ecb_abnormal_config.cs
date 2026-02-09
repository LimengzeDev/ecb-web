using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000004 RID: 4
	public class ecb_abnormal_config : AdminCommonJC
	{
		// Token: 0x0600000B RID: 11 RVA: 0x00002730 File Offset: 0x00000930
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Show();
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002754 File Offset: 0x00000954
		public void Show()
		{
			ECB.PC.Model.ecb_abnormal_config model = new ECB.PC.BLL.ecb_abnormal_config().GetModel(base.modelAreaUser.ColumnID);
			bool flag = model != null;
			if (flag)
			{
				this.txtAttendance.Text = model.Attendance.ToString();
				this.txtLeave.Text = model.Leave.ToString();
				this.txtTimeTable.Text = model.TimeTable.ToString();
				this.txtDevice.Text = model.Device.ToString();
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002808 File Offset: 0x00000A08
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			ECB.PC.Model.ecb_abnormal_config ecb_abnormal_config = new ECB.PC.BLL.ecb_abnormal_config().GetModel(base.modelAreaUser.ColumnID);
			bool flag = ecb_abnormal_config != null;
			if (flag)
			{
				ecb_abnormal_config.ColumnId = base.modelAreaUser.ColumnID.ToString();
				ecb_abnormal_config.ColumnPath = base.modelAreaUser.ColumnPath;
				ecb_abnormal_config.Attendance = new decimal?(Convert.ToDecimal(this.txtAttendance.Text.Trim()));
				ecb_abnormal_config.Leave = new decimal?(Convert.ToDecimal(this.txtLeave.Text.Trim()));
				ecb_abnormal_config.TimeTable = new decimal?(Convert.ToDecimal(this.txtTimeTable.Text.Trim()));
				ecb_abnormal_config.Device = new decimal?(Convert.ToDecimal(this.txtDevice.Text.Trim()));
				ecb_abnormal_config.LastEditor = new Guid(base.UserId);
				ecb_abnormal_config.LastEditTime = new DateTime?(DateTime.Now);
				bool flag2 = new ECB.PC.BLL.ecb_abnormal_config().Update(ecb_abnormal_config);
				if (flag2)
				{
					MessageBox.ResponseScript(this, "showMessage('true','保存成功！',1)");
					this.Show();
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','保存失败！',0)");
				}
			}
			else
			{
				ecb_abnormal_config = new ECB.PC.Model.ecb_abnormal_config();
				ecb_abnormal_config.ColumnId = base.modelAreaUser.ColumnID.ToString();
				ecb_abnormal_config.ColumnPath = base.modelAreaUser.ColumnPath;
				ecb_abnormal_config.Attendance = new decimal?(Convert.ToDecimal(this.txtAttendance.Text.Trim()));
				ecb_abnormal_config.Leave = new decimal?(Convert.ToDecimal(this.txtLeave.Text.Trim()));
				ecb_abnormal_config.TimeTable = new decimal?(Convert.ToDecimal(this.txtTimeTable.Text.Trim()));
				ecb_abnormal_config.Device = new decimal?(Convert.ToDecimal(this.txtDevice.Text.Trim()));
				ecb_abnormal_config.LastEditor = new Guid(base.UserId);
				ecb_abnormal_config.LastEditTime = new DateTime?(DateTime.Now);
				bool flag3 = new ECB.PC.BLL.ecb_abnormal_config().Add(ecb_abnormal_config);
				if (flag3)
				{
					MessageBox.ResponseScript(this, "showMessage('true','保存成功！',1)");
					this.Show();
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','保存失败！',0)");
				}
			}
		}

		// Token: 0x0400001A RID: 26
		protected HtmlForm form1;

		// Token: 0x0400001B RID: 27
		protected Panel Panel4;

		// Token: 0x0400001C RID: 28
		protected TextBox txtLeave;

		// Token: 0x0400001D RID: 29
		protected TextBox txtTimeTable;

		// Token: 0x0400001E RID: 30
		protected TextBox txtDevice;

		// Token: 0x0400001F RID: 31
		protected TextBox txtAttendance;

		// Token: 0x04000020 RID: 32
		protected Button btnSubmit;
	}
}
