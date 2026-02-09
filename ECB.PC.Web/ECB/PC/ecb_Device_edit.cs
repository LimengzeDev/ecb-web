using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000017 RID: 23
	public class ecb_Device_edit : AdminCommonJC
	{
		// Token: 0x06000075 RID: 117 RVA: 0x0000B344 File Offset: 0x00009544
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["id"]);
			if (flag)
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.Id);
			}
			this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				this.Bind();
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000B3C4 File Offset: 0x000095C4
		public void Bind()
		{
			this.modelDevice = this.bllDevice.GetModel(this.Id);
			bool flag = this.modelDevice != null;
			if (flag)
			{
				this.txtDeviceName.Text = this.modelDevice.DeviceName;
				this.txtDeviceNo.Text = this.modelDevice.DeviceNo;
				this.txtPlace.Text = this.modelDevice.Place;
				this.Area_Basic.DefaultColumnPath = this.modelDevice.ColumnPath;
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000B454 File Offset: 0x00009654
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			ECB.PC.BLL.ecb_Device ecb_Device = this.bllDevice;
			string[] array = new string[7];
			array[0] = "ID !='";
			int num = 1;
			Guid id = this.Id;
			array[num] = id.ToString();
			array[2] = "' AND DeviceNo='";
			array[3] = this.txtDeviceNo.Text.Trim();
			array[4] = "' AND ColumnId='";
			array[5] = this.Area_Basic.CurrentColumnId.ToString();
			array[6] = "'";
			bool flag = ecb_Device.GetRecordCount(string.Concat(array)) <= 0;
			if (flag)
			{
				this.modelDevice = this.bllDevice.GetModel(this.Id);
				bool flag2 = this.modelDevice != null;
				if (flag2)
				{
					this.modelDevice.DeviceNo = this.txtDeviceNo.Text.Trim();
					this.modelDevice.DeviceName = StringHelper.FilterIllegalWords(this.txtDeviceName.Text.Trim());
					this.modelDevice.Place = StringHelper.FilterIllegalWords(this.txtPlace.Text.Trim());
					this.modelDevice.ColumnId = Convert.ToInt32(this.Area_Basic.CurrentColumnId);
					this.modelDevice.ColumnPath = this.Area_Basic.CurrentColumnPath;
					this.modelDevice.CreateDate = DateTime.Now;
					this.modelDevice.CreateUserId = new Guid(base.UserId);
					bool flag3 = this.bllDevice.Update(this.modelDevice);
					if (flag3)
					{
						MessageBox.ResponseScript(this, "showMessage('true','编辑成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','编辑失败！',0)");
					}
				}
				else
				{
					this.modelDevice = new ECB.PC.Model.ecb_Device();
					this.modelDevice.DeviceNo = this.txtDeviceNo.Text.Trim();
					this.modelDevice.DeviceName = StringHelper.FilterIllegalWords(this.txtDeviceName.Text.Trim());
					this.modelDevice.Place = StringHelper.FilterIllegalWords(this.txtPlace.Text.Trim());
					this.modelDevice.ColumnId = Convert.ToInt32(this.Area_Basic.CurrentColumnId);
					this.modelDevice.ColumnPath = this.Area_Basic.CurrentColumnPath;
					this.modelDevice.CreateDate = DateTime.Now;
					this.modelDevice.CreateUserId = new Guid(base.UserId);
					bool flag4 = this.bllDevice.Add(this.modelDevice);
					if (flag4)
					{
						MessageBox.ResponseScript(this, "showMessage('true','新增成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','新增失败！',0)");
					}
				}
			}
			else
			{
				MessageBox.ResponseScript(this, "showMessage('false','设备编号" + this.txtDeviceNo.Text.Trim() + "已经存在！',0)");
			}
		}

		// Token: 0x04000144 RID: 324
		private ECB.PC.BLL.ecb_Device bllDevice = new ECB.PC.BLL.ecb_Device();

		// Token: 0x04000145 RID: 325
		private ECB.PC.Model.ecb_Device modelDevice = new ECB.PC.Model.ecb_Device();

		// Token: 0x04000146 RID: 326
		public Guid Id = Guid.Empty;

		// Token: 0x04000147 RID: 327
		protected HtmlForm form1;

		// Token: 0x04000148 RID: 328
		protected Area_Basic Area_Basic;

		// Token: 0x04000149 RID: 329
		protected TextBox txtDeviceNo;

		// Token: 0x0400014A RID: 330
		protected TextBox txtDeviceName;

		// Token: 0x0400014B RID: 331
		protected TextBox txtPlace;

		// Token: 0x0400014C RID: 332
		protected Button btnSubmit;
	}
}
