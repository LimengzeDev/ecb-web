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
	// Token: 0x02000022 RID: 34
	public class admin_Finance_Loans_cu : AdminCommonJC
	{
		// Token: 0x060000E0 RID: 224 RVA: 0x000182E0 File Offset: 0x000164E0
		protected void Page_Load(object sender, EventArgs e)
		{
			string str = DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]).Substring(0, 2);
			this._redirectMenuId = DESEncrypt.Encrypt(this.bll_modules.GetList("ModuleId like '" + str + "%' and  IsShow=1 and ModuleUrl like '/oa/admin/Finance/My_admin_Finance_Loans.aspx%'").Tables[0].Rows[0]["ModuleId"].ToString());
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack)
			{
				this.DefaultDataBound();
				if (text != null && text != "")
				{
					int loanID = Convert.ToInt32(base.Request.QueryString["id"]);
					this.ShowInfo(loanID);
				}
			}
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000183B0 File Offset: 0x000165B0
		private void ShowInfo(int LoanID)
		{
			this.modelLoans = this.bllLoans.GetModel(LoanID);
			this.txtLoanName.Value = this.modelLoans.LoanName;
			this.txtLoanNo.Value = this.modelLoans.LoanNo;
			this.txtPartAName.Value = this.modelLoans.PartAName;
			this.txtPartAFaren.Value = this.modelLoans.PartAFaren;
			this.txtPartAZhiZhao.Value = this.modelLoans.PartAZhiZhao;
			this.txtPartAPhone.Value = this.modelLoans.PartAPhone;
			this.txtPartAPlace.Value = this.modelLoans.PartAPlace;
			this.txtPartAIdCard.Value = this.modelLoans.PartAIdCard;
			this.txtPartBName.Value = this.modelLoans.PartBName;
			this.txtPartBFaren.Value = this.modelLoans.PartBFaren;
			this.txtPartBZhiZhao.Value = this.modelLoans.PartBZhiZhao;
			this.txtPartBPhone.Value = this.modelLoans.PartBPhone;
			this.txtPartBPlace.Value = this.modelLoans.PartBPlace;
			this.txtPartBIdCard.Value = this.modelLoans.PartBIdCard;
			this.txtLoanContent.Value = this.modelLoans.LoanContent;
			this.txtLoanMoney.Value = this.modelLoans.LoanMoney.ToString();
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00018540 File Offset: 0x00016740
		private void DefaultDataBound()
		{
			string autoNumber = GetRecordByPageOrder.GetAutoNumber("JK", "OA_Finance_Loans", "LoanNo");
			this.txtLoanNo.Value = autoNumber;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00018570 File Offset: 0x00016770
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string value = this.txtLoanName.Value;
			string value2 = this.txtLoanNo.Value;
			string value3 = this.txtPartAName.Value;
			string value4 = this.txtPartAFaren.Value;
			string value5 = this.txtPartAZhiZhao.Value;
			string value6 = this.txtPartAPhone.Value;
			string value7 = this.txtPartAPlace.Value;
			string value8 = this.txtPartAIdCard.Value;
			string value9 = this.txtPartBName.Value;
			string value10 = this.txtPartBFaren.Value;
			string value11 = this.txtPartBZhiZhao.Value;
			string value12 = this.txtPartBPhone.Value;
			string value13 = this.txtPartBPlace.Value;
			string value14 = this.txtPartBIdCard.Value;
			string value15 = this.txtLoanContent.Value;
			decimal value16 = decimal.Parse(this.txtLoanMoney.Value);
			string text = base.Request.QueryString["id"];
			this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(base.UserId));
			if (text != "" && text != null)
			{
				this.modelLoans = this.bllLoans.GetModel(int.Parse(text));
				if (!string.IsNullOrWhiteSpace(value2))
				{
					this.modelLoans.LoanName = value;
					this.modelLoans.LoanNo = value2;
					this.modelLoans.PartAName = value3;
					this.modelLoans.PartAFaren = value4;
					this.modelLoans.PartAZhiZhao = value5;
					this.modelLoans.PartAPhone = value6;
					this.modelLoans.PartAPlace = value7;
					this.modelLoans.PartAIdCard = value8;
					this.modelLoans.PartBName = value9;
					this.modelLoans.PartBFaren = value10;
					this.modelLoans.PartBZhiZhao = value11;
					this.modelLoans.PartBPhone = value12;
					this.modelLoans.PartBPlace = value13;
					this.modelLoans.PartBIdCard = value14;
					this.modelLoans.LoanContent = value15;
					this.modelLoans.LoanMoney = new decimal?(value16);
					this.modelLoans.CreateUser = new Guid(base.UserId);
					this.modelLoans.CreateTime = new DateTime?(DateTime.Now);
					this.bllLoans.Update(this.modelLoans);
					MessageBox.ShowAndRedirect(this, "修改成功", "My_admin_Finance_Loans.aspx?MenuId=" + this._redirectMenuId);
					return;
				}
				MessageBox.Show(this, "不能为空");
				return;
			}
			else
			{
				if (string.IsNullOrWhiteSpace(value2))
				{
					MessageBox.Show(this, "不能为空");
					return;
				}
				if (!this.bllLoans.Exists(this.modelLoans.LoanID))
				{
					this.modelLoans.LoanName = value;
					this.modelLoans.LoanNo = value2;
					this.modelLoans.PartAName = value3;
					this.modelLoans.PartAFaren = value4;
					this.modelLoans.PartAZhiZhao = value5;
					this.modelLoans.PartAPhone = value6;
					this.modelLoans.PartAPlace = value7;
					this.modelLoans.PartAIdCard = value8;
					this.modelLoans.PartBName = value9;
					this.modelLoans.PartBFaren = value10;
					this.modelLoans.PartBZhiZhao = value11;
					this.modelLoans.PartBPhone = value12;
					this.modelLoans.PartBPlace = value13;
					this.modelLoans.PartBIdCard = value14;
					this.modelLoans.LoanContent = value15;
					this.modelLoans.LoanMoney = new decimal?(value16);
					this.modelLoans.CreateUser = new Guid(base.UserId);
					this.modelLoans.CreateTime = new DateTime?(DateTime.Now);
					this.modelLoans.AreaId = new int?(base.modelAreaUser.ColumnID);
					this.modelLoans.AreaPath = base.modelAreaUser.ColumnPath;
					this.bllLoans.Add(this.modelLoans);
					string contentId = DbHelperSQL.Query("select top 1 LoanID from OA_Finance_Loans  order by LoanID desc", null).Tables[0].Rows[0][0].ToString();
					this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(base.UserId));
					if (this.modelUserinfo != null)
					{
						DataSet schoolManager = this.bllUserinfo.getSchoolManager(this.modelUserinfo);
						if (schoolManager != null && schoolManager.Tables.Count > 0 && schoolManager.Tables[0].Rows.Count > 0)
						{
							foreach (object obj in schoolManager.Tables[0].Rows)
							{
								DataRow dataRow = (DataRow)obj;
								this.bllmessage.AddMessage(new Guid(dataRow["UserId"].ToString()), CodeTable.MessageType.jie_kuan, contentId);
							}
						}
					}
					MessageBox.ShowAndRedirect(this, "添加成功", "My_admin_Finance_Loans.aspx?MenuId=" + this._redirectMenuId);
					return;
				}
				MessageBox.Show(this, "该报借款号已存在");
				return;
			}
		}

		// Token: 0x040000DF RID: 223
		private OA_Finance_Loans bllLoans = new OA_Finance_Loans();

		// Token: 0x040000E0 RID: 224
		private OA_Finance_Loanss modelLoans = new OA_Finance_Loanss();

		// Token: 0x040000E1 RID: 225
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x040000E2 RID: 226
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x040000E3 RID: 227
		private OA.BLL.JC_Message bllmessage = new OA.BLL.JC_Message();

		// Token: 0x040000E4 RID: 228
		private OA.Model.JC_Message modelmessage = new OA.Model.JC_Message();

		// Token: 0x040000E5 RID: 229
		private YunEdu.BLL.aspnet_Modules bll_modules = new YunEdu.BLL.aspnet_Modules();

		// Token: 0x040000E6 RID: 230
		public string _redirectMenuId = string.Empty;

		// Token: 0x040000E7 RID: 231
		protected HtmlForm form1;

		// Token: 0x040000E8 RID: 232
		protected Literal Literal1;

		// Token: 0x040000E9 RID: 233
		protected HtmlInputText txtLoanName;

		// Token: 0x040000EA RID: 234
		protected HtmlInputText txtLoanNo;

		// Token: 0x040000EB RID: 235
		protected HtmlInputText txtLoanContent;

		// Token: 0x040000EC RID: 236
		protected HtmlInputText txtPartAName;

		// Token: 0x040000ED RID: 237
		protected HtmlInputText txtPartAFaren;

		// Token: 0x040000EE RID: 238
		protected HtmlInputText txtPartAPhone;

		// Token: 0x040000EF RID: 239
		protected HtmlInputText txtPartAIdCard;

		// Token: 0x040000F0 RID: 240
		protected HtmlInputText txtPartAZhiZhao;

		// Token: 0x040000F1 RID: 241
		protected HtmlInputText txtPartAPlace;

		// Token: 0x040000F2 RID: 242
		protected HtmlInputText txtPartBName;

		// Token: 0x040000F3 RID: 243
		protected HtmlInputText txtPartBFaren;

		// Token: 0x040000F4 RID: 244
		protected HtmlInputText txtPartBPhone;

		// Token: 0x040000F5 RID: 245
		protected HtmlInputText txtPartBIdCard;

		// Token: 0x040000F6 RID: 246
		protected HtmlInputText txtPartBZhiZhao;

		// Token: 0x040000F7 RID: 247
		protected HtmlInputText txtPartBPlace;

		// Token: 0x040000F8 RID: 248
		protected HtmlInputText txtLoanMoney;

		// Token: 0x040000F9 RID: 249
		protected Button btnSubmit;
	}
}
