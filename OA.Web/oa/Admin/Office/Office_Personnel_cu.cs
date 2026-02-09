using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using OA.Modules;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Office
{
	// Token: 0x0200008F RID: 143
	public class Office_Personnel_cu : AdminCommonJC
	{
		// Token: 0x06000311 RID: 785 RVA: 0x0003D9C8 File Offset: 0x0003BBC8
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack && text != null && text != "")
			{
				Guid userID = new Guid(base.Request.QueryString["id"]);
				this.BindDropdownList();
				this.ShowInfo(userID);
			}
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0003DA2C File Offset: 0x0003BC2C
		protected void BindDropdownList()
		{
			this.dropDept.Items.Add(new ListItem("==请选择部门==", "0"));
			DataTable dataTable = this.blldept.GetList(0, "AreaID=" + base.modelAreaUser.ColumnID, "DeptOrder Asc,DeptID Asc").Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["ParentID"].ToString().Trim() == "0" && this.cid != Convert.ToInt32(dataRow["DeptID"]))
					{
						this.dropDept.Items.Add(new ListItem(dataRow["DeptName"].ToString(), dataRow["DeptID"].ToString()));
						this.bindChildItem(this.dropDept, dataTable, dataRow["DeptID"].ToString(), 1);
					}
				}
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0003DB78 File Offset: 0x0003BD78
		private void bindChildItem(HtmlSelect d, DataTable dt, string id, int length)
		{
			DataRow[] array = dt.Select("ParentID=" + id, "DeptOrder Asc,DeptID Asc");
			for (int i = 0; i < array.Length; i++)
			{
				if (this.cid != Convert.ToInt32(array[i]["DeptID"]))
				{
					this.dropDept.Items.Add(new ListItem(UIFunction.SpaceLength(length) + "├ " + array[i]["DeptName"].ToString(), array[i]["DeptID"].ToString()));
					this.bindChildItem(d, dt, array[i]["DeptID"].ToString(), length + 1);
				}
			}
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0003DC34 File Offset: 0x0003BE34
		private void ShowInfo(Guid UserID)
		{
			this.modelUserinfo = this.bllUserinfo.GetModel(UserID);
			this.txtUserName.Value = this.modelUserinfo.UserName;
			this.dropDept.Value = this.modelUserinfo.DeptID.ToString();
			this.txtCnName.Value = this.modelUserinfo.CnName;
			this.txtShowName.Value = this.modelUserinfo.ShowName;
			this.txtUserFace.Value = this.modelUserinfo.UserFace;
			this.txtQQ.Value = this.modelUserinfo.QQ;
			this.txtMsn.Value = this.modelUserinfo.Msn;
			this.txtEmail.Value = this.modelUserinfo.Email;
			this.txtCardId.Value = this.modelUserinfo.CardId;
			this.txtSex.Value = this.modelUserinfo.Sex;
			this.txtBirthday.Value = this.modelUserinfo.Birthday.ToString();
			this.txtAddress.Value = this.modelUserinfo.Address;
			this.txtZipCode.Value = this.modelUserinfo.ZipCode;
			this.txtPhone.Value = this.modelUserinfo.Phone.ToString();
			this.txtMobilePhone.Value = this.modelUserinfo.MobilePhone;
			this.chkisWork.Checked = this.modelUserinfo.isWork;
			this.txtWorkingTime.Value = this.modelUserinfo.WorkingTime.ToString();
			this.txtGraduateSchool.Value = this.modelUserinfo.GraduateSchool;
			this.txtGraduateTime.Value = this.modelUserinfo.GraduateTime.ToString();
			this.txtMajorName.Value = this.modelUserinfo.MajorName;
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0003DE48 File Offset: 0x0003C048
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string value = this.txtUserName.Value;
			string value2 = this.txtCnName.Value;
			string value3 = this.txtShowName.Value;
			string value4 = this.txtUserFace.Value;
			string value5 = this.txtQQ.Value;
			string value6 = this.txtMsn.Value;
			string value7 = this.txtEmail.Value;
			string value8 = this.txtCardId.Value;
			string value9 = this.txtSex.Value;
			string value10 = this.txtAddress.Value;
			string value11 = this.txtZipCode.Value;
			string value12 = this.txtPhone.Value;
			string value13 = this.txtMobilePhone.Value;
			bool @checked = this.chkisWork.Checked;
			string value14 = this.txtWorkingTime.Value;
			string value15 = this.txtGraduateSchool.Value;
			string value16 = this.txtGraduateTime.Value;
			string value17 = this.txtMajorName.Value;
			string text = base.Request.QueryString["id"];
			if (text != "" && text != null)
			{
				this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(text));
			}
			else
			{
				this.modelUserinfo = new OA.Model.OA_UserInfo();
				this.modelUserinfo.UserID = Guid.NewGuid();
			}
			this.modelUserinfo.UserName = value;
			this.modelUserinfo.DeptID = new int?(int.Parse(this.dropDept.Value));
			this.modelUserinfo.CnName = value2;
			this.modelUserinfo.ShowName = value3;
			this.modelUserinfo.UserFace = value4;
			this.modelUserinfo.QQ = value5;
			this.modelUserinfo.Msn = value6;
			this.modelUserinfo.Email = value7;
			this.modelUserinfo.CardId = value8;
			this.modelUserinfo.Sex = value9;
			this.modelUserinfo.Birthday = new DateTime?(DateTime.Parse(string.IsNullOrWhiteSpace(this.txtBirthday.Value) ? "1753-1-1" : this.txtBirthday.Value));
			this.modelUserinfo.Address = value10;
			this.modelUserinfo.ZipCode = value11;
			this.modelUserinfo.Phone = value12;
			this.modelUserinfo.MobilePhone = value13;
			this.modelUserinfo.isWork = @checked;
			this.modelUserinfo.WorkingTime = new DateTime?(DateTime.Parse(string.IsNullOrWhiteSpace(this.txtWorkingTime.Value) ? "1753-1-1" : this.txtWorkingTime.Value));
			this.modelUserinfo.GraduateSchool = value15;
			this.modelUserinfo.GraduateTime = new DateTime?(DateTime.Parse(string.IsNullOrWhiteSpace(this.txtGraduateTime.Value) ? "1753-1-1" : this.txtGraduateTime.Value));
			this.modelUserinfo.MajorName = value17;
			this.modelUserinfo.CreateTime = new DateTime?(DateTime.Now);
			if (text != "" && text != null)
			{
				if (!string.IsNullOrWhiteSpace(value))
				{
					this.bllUserinfo.Update(this.modelUserinfo);
					MessageBox.ShowAndRedirect(this, "修改成功", "Office_Personnel.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
					return;
				}
				MessageBox.Show(this, "用户名不能为空");
				return;
			}
			else
			{
				if (string.IsNullOrWhiteSpace(value))
				{
					MessageBox.Show(this, "用户名不能为空");
					return;
				}
				if (!this.bllUserinfo.Exists(this.modelUserinfo.UserID))
				{
					this.bllUserinfo.Add(this.modelUserinfo);
					MessageBox.ShowAndRedirect(this, "添加成功", "Office_Personnel.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
					return;
				}
				MessageBox.Show(this, "该用户已存在");
				return;
			}
		}

		// Token: 0x0400070F RID: 1807
		private OA.BLL.OA_Department blldept = new OA.BLL.OA_Department();

		// Token: 0x04000710 RID: 1808
		private OA.Model.OA_Department modeldept = new OA.Model.OA_Department();

		// Token: 0x04000711 RID: 1809
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x04000712 RID: 1810
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x04000713 RID: 1811
		private int cid;

		// Token: 0x04000714 RID: 1812
		protected HtmlForm form1;

		// Token: 0x04000715 RID: 1813
		protected HtmlInputText txtUserName;

		// Token: 0x04000716 RID: 1814
		protected HtmlInputText txtCnName;

		// Token: 0x04000717 RID: 1815
		protected HtmlInputText txtShowName;

		// Token: 0x04000718 RID: 1816
		protected HtmlInputText txtQQ;

		// Token: 0x04000719 RID: 1817
		protected HtmlInputText txtMsn;

		// Token: 0x0400071A RID: 1818
		protected HtmlInputText txtUserFace;

		// Token: 0x0400071B RID: 1819
		protected HtmlInputText txtEmail;

		// Token: 0x0400071C RID: 1820
		protected HtmlInputText txtCardId;

		// Token: 0x0400071D RID: 1821
		protected HtmlInputText txtSex;

		// Token: 0x0400071E RID: 1822
		protected HtmlInputText txtBirthday;

		// Token: 0x0400071F RID: 1823
		protected HtmlInputText txtPhone;

		// Token: 0x04000720 RID: 1824
		protected HtmlInputText txtMobilePhone;

		// Token: 0x04000721 RID: 1825
		protected HtmlInputText txtAddress;

		// Token: 0x04000722 RID: 1826
		protected HtmlSelect dropDept;

		// Token: 0x04000723 RID: 1827
		protected CheckBox chkisWork;

		// Token: 0x04000724 RID: 1828
		protected HtmlInputText txtWorkingTime;

		// Token: 0x04000725 RID: 1829
		protected HtmlInputText txtMajorName;

		// Token: 0x04000726 RID: 1830
		protected HtmlInputText txtGraduateSchool;

		// Token: 0x04000727 RID: 1831
		protected HtmlInputText txtGraduateTime;

		// Token: 0x04000728 RID: 1832
		protected HtmlInputText txtZipCode;

		// Token: 0x04000729 RID: 1833
		protected Button btnSubmit;
	}
}
