using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Services;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using DBSX.BLL;
using DBSX.Common;
using DBSX.Model;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;

namespace DBSX.Web.dbsx
{
	// Token: 0x02000006 RID: 6
	public class DBSX_Records_edit : AdminCommonJC
	{
		// Token: 0x06000017 RID: 23 RVA: 0x000036C4 File Offset: 0x000018C4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.ID);
			}
			if (!base.IsPostBack)
			{
				CommonEnum.DropDownList(this.ddlCategory, typeof(CommonEnum.Category));
				CommonEnum.DropDownList(this.ddlLevel, typeof(CommonEnum.Level));
				this.ddlCategory.Items.RemoveAt(0);
				this.ddlLevel.Items.RemoveAt(0);
				this.ddlLevel.Items.RemoveAt(2);
				this.ddlLevel.Items.FindByValue("2").Selected = true;
				if (base.modelAreaUser.ColumnDepth >= 4 && !base.RoleLevel.Contains(4.ToString()))
				{
					this.ddlLevel.Items.RemoveAt(0);
				}
				if (this.ID != Guid.Empty)
				{
					this.Show();
				}
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000037E0 File Offset: 0x000019E0
		public void Show()
		{
			base.CheckIsHistory(false);
			this.model_Records = this.bll_Records.GetModel(this.ID);
			if (this.model_Records != null)
			{
				this.ddlCategory.SelectedValue = this.model_Records.Category;
				this.ddlLevel.SelectedValue = this.model_Records.Level;
				if (this.model_Records.Level == "1")
				{
					this.AddPel.Style.Add("display", "table-row");
					this.txtUserName.Value = new aspnet_Users().GetCName(this.model_Records.UserId);
				}
				this.txtStartIndate.Text = string.Format("{0:yyyy-MM-dd HH:mm:ss}", this.model_Records.StartTime);
				this.txtEndIndate.Text = string.Format("{0:yyyy-MM-dd HH:mm:ss}", this.model_Records.EndTime);
				this.txtContent.Text = this.model_Records.Content;
				string isTF = string.Empty;
				if (this.model_Records.IsNeedRemind)
				{
					isTF = "true";
				}
				else
				{
					isTF = "false";
				}
				this.Rbl(isTF, this.rblIsNeedRemind);
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00003924 File Offset: 0x00001B24
		public void Rbl(string IsTF, RadioButtonList RadioButtonList)
		{
			foreach (object obj in RadioButtonList.Items)
			{
				ListItem listItem = (ListItem)obj;
				if (listItem.Value == IsTF)
				{
					listItem.Selected = true;
				}
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000398C File Offset: 0x00001B8C
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (this.ID != Guid.Empty)
			{
				this.Update();
				return;
			}
			this.Add();
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000039B4 File Offset: 0x00001BB4
		public void Add()
		{
			this.model_Records = new DBSX.Model.DBSX_Records();
			this.model_Records.ColumnId = new int?(base.modelAreaUser.ColumnID);
			this.model_Records.ColumnPath = base.modelAreaUser.ColumnPath;
			this.model_Records.Category = this.ddlCategory.SelectedValue;
			this.model_Records.Content = this.txtContent.Text;
			this.model_Records.StartTime = new DateTime?(Convert.ToDateTime(this.txtStartIndate.Text));
			this.model_Records.EndTime = new DateTime?(Convert.ToDateTime(this.txtEndIndate.Text));
			if (this.rblIsNeedRemind.SelectedValue == "false")
			{
				this.model_Records.IsNeedRemind = false;
			}
			else
			{
				this.model_Records.IsNeedRemind = true;
			}
			this.model_Records.IsRemindedZN = false;
			this.model_Records.IsRemindedWX = false;
			this.model_Records.Level = this.ddlLevel.SelectedValue;
			this.model_Records.Creator = new Guid(base.UserId);
			this.model_Records.CreateTime = new DateTime?(DateTime.Now);
			bool flag = false;
			if (this.ddlLevel.SelectedValue != "1")
			{
				this.model_Records.UserId = new Guid(base.UserId);
				flag = this.bll_Records.Add(this.model_Records);
			}
			else if (!string.IsNullOrEmpty(this.inrwid.Value))
			{
				try
				{
					List<Users> list = JsonConvert.DeserializeObject<List<Users>>(this.inrwid.Value);
					List<string> list2 = new List<string>();
					foreach (Users users in list)
					{
						if (!list2.Contains(users.UserName))
						{
							list2.Add(users.UserName);
						}
					}
					if (list2 != null && list2.Count > 0)
					{
						foreach (string text in list2)
						{
							string userId = new aspnet_Users().GetUserId(text);
							if (string.IsNullOrEmpty(userId) || userId == "")
							{
								DataTable dataTable = new UserInfos().GetList("UserNo='" + text + "'").Tables[0];
								if (dataTable != null)
								{
									this.model_Records.UserId = new Guid(dataTable.Rows[0]["UserID"].ToString());
								}
							}
							if (!string.IsNullOrEmpty(userId) && userId != "")
							{
								this.model_Records.UserId = new Guid(userId);
							}
							if (!this.bll_Records.Add(this.model_Records))
							{
								flag = false;
								break;
							}
							flag = true;
						}
					}
				}
				catch (Exception)
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('保存失败！保存过程中发生未知错误');CloseBox();</script>");
				}
			}
			if (flag)
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('保存成功');CloseBox(1);</script>");
				return;
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('保存失败');CloseBox();</script>");
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00003D68 File Offset: 0x00001F68
		public void Update()
		{
			this.model_Records = this.bll_Records.GetModel(this.ID);
			if (this.model_Records != null)
			{
				this.model_Records.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_Records.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_Records.Category = this.ddlCategory.SelectedValue;
				this.model_Records.Content = this.txtContent.Text;
				this.model_Records.StartTime = new DateTime?(Convert.ToDateTime(this.txtStartIndate.Text));
				this.model_Records.EndTime = new DateTime?(Convert.ToDateTime(this.txtEndIndate.Text));
				if (this.rblIsNeedRemind.SelectedValue == "false")
				{
					this.model_Records.IsNeedRemind = false;
				}
				else
				{
					this.model_Records.IsNeedRemind = true;
				}
				this.model_Records.Level = this.ddlLevel.SelectedValue;
				this.model_Records.Creator = new Guid(base.UserId);
				this.model_Records.CreateTime = new DateTime?(DateTime.Now);
				bool flag = false;
				if (this.ddlLevel.SelectedValue != "1")
				{
					this.model_Records.UserId = new Guid(base.UserId);
					flag = this.bll_Records.Update(this.model_Records);
				}
				else
				{
					if (!string.IsNullOrEmpty(this.inrwid.Value))
					{
						try
						{
							this.bll_Records.Delete(this.ID);
							List<Users> list = JsonConvert.DeserializeObject<List<Users>>(this.inrwid.Value);
							if (list != null && list.Count > 0)
							{
								foreach (Users users in list)
								{
									this.model_Records.UserId = new Guid(new aspnet_Users().GetUserId(users.UserName));
									flag = this.bll_Records.Add(this.model_Records);
								}
							}
							goto IL_246;
						}
						catch (Exception)
						{
							return;
						}
					}
					flag = this.bll_Records.Update(this.model_Records);
				}
				IL_246:
				if (flag)
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('保存成功');CloseBox(1);</script>");
					return;
				}
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('保存失败');CloseBox();</script>");
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00004014 File Offset: 0x00002214
		[WebMethod]
		public static string GetName(string NameList)
		{
			string text = "";
			if (!string.IsNullOrEmpty(NameList))
			{
				try
				{
					List<Users> list = JsonConvert.DeserializeObject<List<Users>>(NameList);
					List<string> list2 = new List<string>();
					foreach (Users users in list)
					{
						if (!list2.Contains(users.UserName))
						{
							list2.Add(users.UserName);
						}
					}
					if (list2 != null && list2.Count > 0)
					{
						foreach (string text2 in list2)
						{
							string userId = new aspnet_Users().GetUserId(text2);
							if (string.IsNullOrEmpty(userId))
							{
								DataTable dataTable = new UserInfos().GetList("UserNo='" + text2 + "'").Tables[0];
								if (dataTable != null)
								{
									if (text != "")
									{
										text = text + "、" + dataTable.Rows[0]["TName"].ToString();
									}
									else
									{
										text = dataTable.Rows[0]["TName"].ToString();
									}
								}
							}
							if (!string.IsNullOrEmpty(userId))
							{
								string cname = new aspnet_Users().GetCName(new Guid(userId));
								if (text != "")
								{
									text = text + "、" + cname;
								}
								else
								{
									text = cname;
								}
							}
						}
					}
				}
				catch (Exception)
				{
					return text;
				}
				return text;
			}
			return text;
		}

		// Token: 0x04000039 RID: 57
		private new Guid ID = Guid.Empty;

		// Token: 0x0400003A RID: 58
		private DBSX.BLL.DBSX_Records bll_Records = new DBSX.BLL.DBSX_Records();

		// Token: 0x0400003B RID: 59
		private DBSX.Model.DBSX_Records model_Records = new DBSX.Model.DBSX_Records();

		// Token: 0x0400003C RID: 60
		protected HtmlForm form1;

		// Token: 0x0400003D RID: 61
		protected HtmlInputHidden inrwid;

		// Token: 0x0400003E RID: 62
		protected DropDownList ddlCategory;

		// Token: 0x0400003F RID: 63
		protected DropDownList ddlLevel;

		// Token: 0x04000040 RID: 64
		protected HtmlTableRow AddPel;

		// Token: 0x04000041 RID: 65
		protected HtmlInputText txtUserName;

		// Token: 0x04000042 RID: 66
		protected TextBox txtStartIndate;

		// Token: 0x04000043 RID: 67
		protected Label Label2;

		// Token: 0x04000044 RID: 68
		protected TextBox txtEndIndate;

		// Token: 0x04000045 RID: 69
		protected Label lblTime;

		// Token: 0x04000046 RID: 70
		protected TextBox txtContent;

		// Token: 0x04000047 RID: 71
		protected RadioButtonList rblIsNeedRemind;

		// Token: 0x04000048 RID: 72
		protected Button btnsubmit;

		// Token: 0x04000049 RID: 73
		protected Button btncancel;
	}
}
