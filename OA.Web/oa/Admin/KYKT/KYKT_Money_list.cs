using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Model;
using YunEdu.BLL;
using YunEdu.Common;

namespace OA.Web.oa.Admin.KYKT
{
	// Token: 0x0200006E RID: 110
	public class KYKT_Money_list : Page
	{
		// Token: 0x0600027B RID: 635 RVA: 0x00032010 File Offset: 0x00030210
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.btnDel.Visible = false;
				DataTable dt = this.bll_dict.GetList("DictTypeId=93").Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlNameP, dt, 93, "请选择", "");
				if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
				{
					this.hidID.Value = base.Request.QueryString["id"];
					this.yusuanID = int.Parse(base.Request.QueryString["id"].ToString());
				}
				if (!string.IsNullOrEmpty(base.Request.QueryString["CID"]))
				{
					this.hidCID.Value = base.Request.QueryString["CID"];
				}
				if (!string.IsNullOrEmpty(base.Request.QueryString["type"]) && !string.IsNullOrEmpty(base.Request.QueryString["projectId"]))
				{
					this.hidEditType.Value = base.Request.QueryString["type"];
					this.type = base.Request.QueryString["type"];
					this.hidProjectId.Value = base.Request.QueryString["projectId"].ToString();
					string str = this.bll_project.GetModel(new Guid(this.hidProjectId.Value)).StartTime.Value.ToString("yyyy-MM-dd");
					this.txtUseTime.Attributes.Add("OnClick", "WdatePicker({dateFmt:'yyyy-MM-dd',minDate:'" + str + "'})");
					string a;
					if ((a = this.type) != null)
					{
						if (!(a == "PEdit"))
						{
							if (a == "CEdit")
							{
								this.BindCMoney();
							}
						}
						else
						{
							this.BindPMoney();
						}
					}
					if (base.Request.QueryString["type"] == "PEdit" || base.Request.QueryString["type"] == "PAdd")
					{
						this.div_c.Visible = false;
						this.hidShowType.Value = "parent";
						this.showtype = "parent";
						return;
					}
					this.div_p.Visible = false;
					this.hidShowType.Value = "child";
					this.showtype = "child";
				}
			}
		}

		// Token: 0x0600027C RID: 636 RVA: 0x000322C8 File Offset: 0x000304C8
		private void BindPMoney()
		{
			this.model_money = this.bll_money.GetModel(this.yusuanID);
			if (this.model_money != null)
			{
				this.ddlNameP.SelectedValue = this.model_money.About;
				this.txtMoneyP.Text = this.model_money.AllOfMoney.ToString();
				this.btnDel.Visible = true;
			}
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0003233C File Offset: 0x0003053C
		private void BindCMoney()
		{
			this.model_money = this.bll_money.GetModel(int.Parse(base.Request.QueryString["cid"].ToString()));
			if (this.model_money != null)
			{
				this.txtNameC.Text = this.model_money.Name;
				this.txtNameUseOf.Text = this.model_money.UseOfMoney;
				this.txtMoneyC.Text = this.model_money.AllOfMoney.ToString();
				this.txtUseTime.Text = ((this.model_money.SpentTime == null) ? "" : this.model_money.SpentTime.Value.ToString("yyyy-MM-dd"));
				this.txtJingBan.Text = new YunEdu.BLL.aspnet_Users().GetCName(this.model_money.UserOfJingBan);
				this.hidJinBan.Value = this.model_money.UserOfJingBan.ToString();
				this.txtBaoXiao.Text = new YunEdu.BLL.aspnet_Users().GetCName(this.model_money.UserOfBaoXiao);
				this.hidBaoXiao.Value = this.model_money.UserOfBaoXiao.ToString();
				this.btnDel.Visible = true;
			}
		}

		// Token: 0x0600027E RID: 638 RVA: 0x000324B4 File Offset: 0x000306B4
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			if (this.hidShowType.Value == "child")
			{
				decimal num = 0m;
				if (!decimal.TryParse(this.txtMoneyC.Text, out num))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('金额不能为非数字!');</script>");
					return;
				}
				if (this.hidEditType.Value == "CEdit")
				{
					this.model_money = this.bll_money.GetModel(int.Parse(this.hidCID.Value));
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(this.model_money.AllOfMoney.ToString());
					decimal oldMoney = Convert.ToDecimal(stringBuilder.ToString());
					this.model_money.Name = this.txtNameC.Text;
					this.model_money.UseOfMoney = this.txtNameUseOf.Text;
					this.model_money.AllOfMoney = new decimal?(Convert.ToDecimal(this.txtMoneyC.Text));
					this.model_money.UserOfJingBan = new Guid(this.hidJinBan.Value);
					this.model_money.UserOfBaoXiao = new Guid(this.hidBaoXiao.Value);
					this.model_money.SpentTime = new DateTime?(Convert.ToDateTime(this.txtUseTime.Text));
					if (!this.CheckChildIsOver(this.model_money.ProjectID, this.txtMoneyC.Text, this.model_money.ParentID.Value, oldMoney))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('详细经费相加超过预算经费!'); </script>");
						return;
					}
					if (this.bll_money.Update(this.model_money))
					{
						this.bll_project.UpdataSpentData(this.model_money.ProjectID);
						this.bll_money.UpdataSpentData(this.model_money.ParentID.Value);
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('编辑成功!'); ColseWindow();</script>");
						return;
					}
				}
				else if (this.hidEditType.Value == "CAdd")
				{
					this.model_money.Name = this.txtNameC.Text;
					this.model_money.UseOfMoney = this.txtNameUseOf.Text;
					this.model_money.ParentID = new int?(int.Parse(this.hidID.Value));
					this.model_money.AllOfMoney = new decimal?(Convert.ToDecimal(this.txtMoneyC.Text));
					this.model_money.UserOfJingBan = new Guid(this.hidJinBan.Value);
					this.model_money.UserOfBaoXiao = new Guid(this.hidBaoXiao.Value);
					this.model_money.Depth = new int?(1);
					this.model_money.SpentTime = new DateTime?(Convert.ToDateTime(this.txtUseTime.Text));
					this.model_money.About = "";
					this.model_money.ProjectID = new Guid(this.hidProjectId.Value);
					if (!this.CheckChildIsOver(this.model_money.ProjectID, this.txtMoneyC.Text, this.model_money.ParentID.Value))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('详细经费相加超过预算经费!'); </script>");
						return;
					}
					if (this.bll_money.Add(this.model_money) > 0)
					{
						this.bll_project.UpdataSpentData(this.model_money.ProjectID);
						this.bll_money.UpdataSpentData(this.model_money.ParentID.Value);
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('新增成功!'); ColseWindow();</script>");
						return;
					}
				}
			}
			else if (this.hidShowType.Value == "parent")
			{
				decimal num2 = 0m;
				if (decimal.TryParse(this.txtMoneyP.Text, out num2))
				{
					if (this.hidEditType.Value == "PEdit")
					{
						this.model_money = this.bll_money.GetModel(int.Parse(this.hidID.Value));
						if (!this.CheckParentIsOver(new Guid(this.hidProjectId.Value), this.txtMoneyP.Text, this.model_money.AllOfMoney.ToString()))
						{
							base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('预算经费相加超过总经费!'); </script>");
							return;
						}
						this.model_money.AllOfMoney = new decimal?(Convert.ToDecimal(this.txtMoneyP.Text));
						this.model_money.About = this.ddlNameP.SelectedValue;
						if (this.bll_money.Update(this.model_money))
						{
							base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('编辑成功!'); ColseWindow();</script>");
							return;
						}
					}
					else if (this.hidEditType.Value == "PAdd")
					{
						if (!this.CheckParentIsOver(new Guid(this.hidProjectId.Value), this.txtMoneyP.Text))
						{
							base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('预算经费相加超过总经费!'); </script>");
							return;
						}
						this.model_money.ParentID = new int?(0);
						this.model_money.AllOfMoney = new decimal?(Convert.ToDecimal(this.txtMoneyP.Text));
						this.model_money.About = this.ddlNameP.SelectedValue;
						this.model_money.Depth = new int?(0);
						this.model_money.ProjectID = new Guid(this.hidProjectId.Value);
						this.model_money.Name = "";
						this.model_money.SpentTime = new DateTime?(DateTime.Now);
						this.model_money.UseOfMoney = "";
						this.model_money.SpentOfMonty = new decimal?(0m);
						if (this.bll_money.Add(this.model_money) > 0)
						{
							base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('新增成功!'); ColseWindow();</script>");
							return;
						}
					}
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('金额不能为非数字!');</script>");
				}
			}
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00032B48 File Offset: 0x00030D48
		protected void btnDel_Click(object sender, EventArgs e)
		{
			if (this.hidShowType.Value == "child")
			{
				if (this.bll_money.Delete(int.Parse(this.hidCID.Value)))
				{
					this.bll_money.UpdataSpentData(int.Parse(this.hidID.Value));
					this.bll_project.UpdataSpentData(new Guid(this.hidProjectId.Value));
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('删除成功!'); ColseWindow();</script>");
					return;
				}
			}
			else if (this.hidShowType.Value == "parent")
			{
				if (this.bll_money.GetList("ParentID ='" + this.hidID.Value + "' AND Depth = 1 ").Tables[0].Rows.Count > 0)
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('请先删除预算下的详情列!');</script>");
					return;
				}
				if (this.bll_money.Delete(int.Parse(this.hidID.Value)))
				{
					this.bll_project.UpdataSpentData(new Guid(this.hidProjectId.Value));
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('删除成功!'); ColseWindow();</script>");
				}
			}
		}

		// Token: 0x06000280 RID: 640 RVA: 0x00032CA8 File Offset: 0x00030EA8
		private bool CheckParentIsOver(Guid projectId, string money)
		{
			bool result = false;
			decimal d = Convert.ToDecimal(this.bll_money.GetAllParentMoney(projectId));
			decimal value = this.bll_project.GetModel(projectId).MoneyAll.Value;
			decimal d2 = Convert.ToDecimal(money);
			if (value >= d + d2)
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000281 RID: 641 RVA: 0x00032D00 File Offset: 0x00030F00
		private bool CheckParentIsOver(Guid projectId, string money, string oldMoney)
		{
			bool result = false;
			decimal d = Convert.ToDecimal(this.bll_money.GetAllParentMoney(projectId));
			decimal value = this.bll_project.GetModel(projectId).MoneyAll.Value;
			decimal d2 = Convert.ToDecimal(money);
			decimal d3 = Convert.ToDecimal(oldMoney);
			if (value >= d - d3 + d2)
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000282 RID: 642 RVA: 0x00032D64 File Offset: 0x00030F64
		private bool CheckChildIsOver(Guid projectId, string money, int pid)
		{
			bool result = false;
			decimal d = Convert.ToDecimal(this.bll_money.GetAllChildMoney(projectId, pid));
			decimal d2 = Convert.ToDecimal(money);
			decimal value = this.bll_money.GetModel(pid).AllOfMoney.Value;
			if (value >= d + d2)
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00032DBC File Offset: 0x00030FBC
		private bool CheckChildIsOver(Guid projectId, string money, int pid, decimal oldMoney)
		{
			bool result = false;
			decimal d = Convert.ToDecimal(this.bll_money.GetAllChildMoney(projectId, pid));
			decimal d2 = Convert.ToDecimal(money);
			decimal value = this.bll_money.GetModel(pid).AllOfMoney.Value;
			if (value >= d + d2 - oldMoney)
			{
				result = true;
			}
			return result;
		}

		// Token: 0x0400054D RID: 1357
		private OA.BLL.OA_KYXM_Money bll_money = new OA.BLL.OA_KYXM_Money();

		// Token: 0x0400054E RID: 1358
		private OA.Model.OA_KYXM_Money model_money = new OA.Model.OA_KYXM_Money();

		// Token: 0x0400054F RID: 1359
		private OA.BLL.OA_KYXM_Project bll_project = new OA.BLL.OA_KYXM_Project();

		// Token: 0x04000550 RID: 1360
		private Site_Dictionary bll_dict = new Site_Dictionary();

		// Token: 0x04000551 RID: 1361
		public string type = string.Empty;

		// Token: 0x04000552 RID: 1362
		public string showtype = string.Empty;

		// Token: 0x04000553 RID: 1363
		public int yusuanID;

		// Token: 0x04000554 RID: 1364
		protected HtmlForm form2;

		// Token: 0x04000555 RID: 1365
		protected HtmlGenericControl div_p;

		// Token: 0x04000556 RID: 1366
		protected DropDownList ddlNameP;

		// Token: 0x04000557 RID: 1367
		protected TextBox txtMoneyP;

		// Token: 0x04000558 RID: 1368
		protected HtmlGenericControl div_c;

		// Token: 0x04000559 RID: 1369
		protected TextBox txtNameC;

		// Token: 0x0400055A RID: 1370
		protected TextBox txtNameUseOf;

		// Token: 0x0400055B RID: 1371
		protected TextBox txtMoneyC;

		// Token: 0x0400055C RID: 1372
		protected TextBox txtJingBan;

		// Token: 0x0400055D RID: 1373
		protected Label btnJingBan;

		// Token: 0x0400055E RID: 1374
		protected HiddenField hidJinBan;

		// Token: 0x0400055F RID: 1375
		protected TextBox txtBaoXiao;

		// Token: 0x04000560 RID: 1376
		protected Label btnBaoXiao;

		// Token: 0x04000561 RID: 1377
		protected HiddenField hidBaoXiao;

		// Token: 0x04000562 RID: 1378
		protected TextBox txtUseTime;

		// Token: 0x04000563 RID: 1379
		protected Button btnAdd;

		// Token: 0x04000564 RID: 1380
		protected Button btnDel;

		// Token: 0x04000565 RID: 1381
		protected HiddenField hidEditType;

		// Token: 0x04000566 RID: 1382
		protected HiddenField hidShowType;

		// Token: 0x04000567 RID: 1383
		protected HiddenField hidID;

		// Token: 0x04000568 RID: 1384
		protected HiddenField hidProjectId;

		// Token: 0x04000569 RID: 1385
		protected HiddenField hidCID;
	}
}
