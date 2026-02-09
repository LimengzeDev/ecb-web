using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.DBUtility;

namespace OA.Web.oa.Admin.Finance
{
	// Token: 0x02000020 RID: 32
	public class admin_Finance_Advances_cu : AdminCommonJC
	{
		// Token: 0x060000DA RID: 218 RVA: 0x00017D18 File Offset: 0x00015F18
		protected void Page_Load(object sender, EventArgs e)
		{
			this._t = base.Request.QueryString["t"];
			this._menuId = base.Request.QueryString["MenuId"];
			this._dMenuId = DESEncrypt.Decrypt(this._menuId);
			if (string.IsNullOrEmpty(this._t))
			{
				this._isRedirect = true;
			}
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack && text != null && text != "")
			{
				int advanceID = Convert.ToInt32(base.Request.QueryString["id"]);
				this.ShowInfo(advanceID);
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00017DD0 File Offset: 0x00015FD0
		private void ShowInfo(int AdvanceID)
		{
			this.modelAdvances = this.bllAdvances.GetModel(AdvanceID);
			this.modelUserinfo = this.bllUserinfo.GetModel(this.modelAdvances.AdvanceUser);
			string cname = new OA.BLL.aspnet_Users().GetCName(this.modelAdvances.AdvanceUser);
			this.txtAdvanceUser.Value = cname;
			this.txtAdvanceReason.Value = this.modelAdvances.AdvanceReason;
			this.txtAdvanceMoney.Value = this.modelAdvances.AdvanceMoney.ToString();
			this.txtAdvanceTime.Value = this.modelAdvances.AdvanceTime.ToString();
			this.txtHuanKuanTime.Value = this.modelAdvances.HuanKuanTime.ToString();
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00017EB0 File Offset: 0x000160B0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string value = this.txtAdvanceReason.Value;
			decimal value2 = decimal.Parse(this.txtAdvanceMoney.Value);
			this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(base.UserId));
			string text = base.Request.QueryString["id"];
			string text2 = "My_admin_Finance_Advances.aspx";
			if (this._isRedirect)
			{
				text2 = text2 + "?MenuId=" + this._menuId;
			}
			else
			{
				text2 = text2 + "?MenuId=" + DESEncrypt.Encrypt(this._t);
			}
			if (text != "" && text != null)
			{
				this.modelAdvances = this.bllAdvances.GetModel(int.Parse(text));
				if (!string.IsNullOrWhiteSpace(value))
				{
					this.modelAdvances.AdvanceUser = new Guid(base.UserId);
					this.modelAdvances.AdvanceTime = new DateTime?(DateTime.Parse(this.txtAdvanceTime.Value));
					this.modelAdvances.HuanKuanTime = new DateTime?(DateTime.Parse(this.txtHuanKuanTime.Value));
					this.modelAdvances.AdvanceReason = value;
					this.modelAdvances.AdvanceMoney = new decimal?(value2);
					this.bllAdvances.Update(this.modelAdvances);
					MessageBox.ShowAndRedirect(this, "修改成功", text2);
					return;
				}
				MessageBox.Show(this, "不能为空");
				return;
			}
			else
			{
				if (string.IsNullOrWhiteSpace(value))
				{
					MessageBox.Show(this, "不能为空");
					return;
				}
				if (!this.bllAdvances.Exists(this.modelAdvances.AdvanceID))
				{
					this.modelAdvances.AdvanceUser = new Guid(base.UserId);
					this.modelAdvances.AdvanceTime = new DateTime?(DateTime.Parse(this.txtAdvanceTime.Value));
					this.modelAdvances.HuanKuanTime = new DateTime?(DateTime.Parse(this.txtHuanKuanTime.Value));
					this.modelAdvances.AdvanceReason = value;
					this.modelAdvances.AdvanceMoney = new decimal?(value2);
					this.modelAdvances.AreaId = new int?(base.modelAreaUser.ColumnID);
					this.modelAdvances.AreaPath = base.modelAreaUser.ColumnPath;
					this.bllAdvances.Add(this.modelAdvances);
					string contentId = DbHelperSQL.Query("select top 1 AdvanceID from OA_Finance_Advances order by AdvanceID desc", null).Tables[0].Rows[0][0].ToString();
					this.modelsiteuser = this.bllsiteuser.GetModel(new Guid(base.UserId));
					if (this.modelsiteuser != null)
					{
						DataSet schoolManager = this.bllsiteuser.getSchoolManager(this.modelsiteuser);
						if (schoolManager != null && schoolManager.Tables.Count > 0 && schoolManager.Tables[0].Rows.Count > 0)
						{
							foreach (object obj in schoolManager.Tables[0].Rows)
							{
								DataRow dataRow = (DataRow)obj;
								this.bllmessage.AddMessage(new Guid(dataRow["UserId"].ToString()), CodeTable.MessageType.yu_zhi, contentId);
							}
						}
					}
					MessageBox.ShowAndRedirect(this, "添加成功", text2);
					return;
				}
				MessageBox.Show(this, "已存在");
				return;
			}
		}

		// Token: 0x040000C3 RID: 195
		private OA.BLL.OA_Finance_Advances bllAdvances = new OA.BLL.OA_Finance_Advances();

		// Token: 0x040000C4 RID: 196
		private OA.Model.OA_Finance_Advances modelAdvances = new OA.Model.OA_Finance_Advances();

		// Token: 0x040000C5 RID: 197
		private OA.BLL.UserInfos bllUserinfo = new OA.BLL.UserInfos();

		// Token: 0x040000C6 RID: 198
		private OA.Model.UserInfos modelUserinfo = new OA.Model.UserInfos();

		// Token: 0x040000C7 RID: 199
		private OA.Model.OA_UserInfo modelsiteuser = new OA.Model.OA_UserInfo();

		// Token: 0x040000C8 RID: 200
		private OA.BLL.OA_UserInfo bllsiteuser = new OA.BLL.OA_UserInfo();

		// Token: 0x040000C9 RID: 201
		private OA.BLL.JC_Message bllmessage = new OA.BLL.JC_Message();

		// Token: 0x040000CA RID: 202
		private OA.Model.JC_Message modelmessage = new OA.Model.JC_Message();

		// Token: 0x040000CB RID: 203
		private YunEdu.BLL.aspnet_Modules bll_modules = new YunEdu.BLL.aspnet_Modules();

		// Token: 0x040000CC RID: 204
		public string _menuId = string.Empty;

		// Token: 0x040000CD RID: 205
		private string _dMenuId = string.Empty;

		// Token: 0x040000CE RID: 206
		public string _t = string.Empty;

		// Token: 0x040000CF RID: 207
		public bool _isRedirect;

		// Token: 0x040000D0 RID: 208
		protected HtmlForm form1;

		// Token: 0x040000D1 RID: 209
		protected Literal Literal1;

		// Token: 0x040000D2 RID: 210
		protected HtmlInputText txtAdvanceUser;

		// Token: 0x040000D3 RID: 211
		protected HtmlInputText txtAdvanceMoney;

		// Token: 0x040000D4 RID: 212
		protected HtmlInputText txtAdvanceReason;

		// Token: 0x040000D5 RID: 213
		protected HtmlInputText txtAdvanceTime;

		// Token: 0x040000D6 RID: 214
		protected HtmlInputText txtHuanKuanTime;

		// Token: 0x040000D7 RID: 215
		protected Button btnSubmit;
	}
}
