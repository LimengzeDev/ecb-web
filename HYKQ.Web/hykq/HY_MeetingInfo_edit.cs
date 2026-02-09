using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using HYKQ.BLL;
using HYKQ.Common;
using HYKQ.Model;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.Common;

namespace HYKQ.Web.hykq
{
	// Token: 0x02000004 RID: 4
	public class HY_MeetingInfo_edit : AdminCommonJC
	{
		// Token: 0x0600000B RID: 11 RVA: 0x00003440 File Offset: 0x00001640
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				Guid.TryParse(base.Request.QueryString["ID"], out this.ID);
			}
			if (!base.IsPostBack)
			{
				this.Bind();
				CommonEnum.CheckBoxList(this.cbxlist, typeof(CommonEnum.RemindType));
				foreach (object obj in this.cbxlist.Items)
				{
					ListItem listItem = (ListItem)obj;
					if (listItem.Value.ToString() == Convert.ToString(2))
					{
						listItem.Selected = true;
					}
				}
				if (this.ID != Guid.Empty)
				{
					this.Show();
				}
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00003558 File Offset: 0x00001758
		public void Bind()
		{
			this.ddlRoom.DataSource = new HYKQ.BLL.HY_Room().GetList("ColumnId='" + base.modelAreaUser.ColumnID + "' ORDER BY OrderId ");
			this.ddlRoom.DataTextField = "RoomName";
			this.ddlRoom.DataValueField = "Id";
			this.ddlRoom.DataBind();
			this.ddlRoom.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000035EC File Offset: 0x000017EC
		public void Show()
		{
			this.model_MeetingInfo = this.bll_MeetingInfo.GetModel(this.ID);
			if (this.model_MeetingInfo != null)
			{
				this.txtName.Text = StringHelper.ToHtml(this.model_MeetingInfo.Name);
				this.txtDepth.Text = StringHelper.ToHtml(this.model_MeetingInfo.Depth);
				string[] array = this.bll_MeetingInfo.GetselUser(this.model_MeetingInfo.Id, true);
				this.hidMaster.Value = array[1];
				this.ddlRoom.SelectedValue = this.model_MeetingInfo.RoomId.ToString();
				this.txtStaTime.Text = this.model_MeetingInfo.StartTime.ToString("yyyy-MM-dd HH:mm");
				this.txtEndTime.Text = this.model_MeetingInfo.EndTime.ToString("yyyy-MM-dd HH:mm");
				double totalMilliseconds = this.model_MeetingInfo.EndTime.Subtract(this.model_MeetingInfo.StartTime).Duration().TotalMilliseconds;
				double d = totalMilliseconds / 1000.0 / 60.0 / 60.0;
				string text = Math.Floor(d).ToString();
				double num = totalMilliseconds / 1000.0 / 60.0 % 60.0;
				this.lblHYtime.Text = string.Concat(new object[]
				{
					text,
					"小时",
					num,
					"分钟"
				});
				string[] array2 = this.bll_MeetingInfo.GetselUser(this.model_MeetingInfo.Id, false);
				this.hidUserId.Value = array2[1];
				string[] array3 = this.model_MeetingInfo.RemindType.Split(new char[]
				{
					'|'
				});
				foreach (string b in array3)
				{
					foreach (object obj in this.cbxlist.Items)
					{
						ListItem listItem = (ListItem)obj;
						if (listItem.Value == b)
						{
							listItem.Selected = true;
						}
					}
				}
				List<UploadFile_Info> list = new List<UploadFile_Info>();
				DataSet list2 = this.bll_Attachments.GetList("MeetingId='" + this.model_MeetingInfo.Id + "'");
				if (list2.Tables[0].Rows.Count > 0)
				{
					foreach (object obj2 in list2.Tables[0].Rows)
					{
						DataRow row = (DataRow)obj2;
						this.model_Attachments = this.bll_Attachments.DataRowToModel(row);
						list.Add(new UploadFile_Info
						{
							Name = this.model_Attachments.AttachName,
							Path = this.model_Attachments.Attachment
						});
					}
				}
				if (this.model_MeetingInfo.Remind == 1)
				{
					this.chkRemind.Checked = true;
					this.dl_RemindTime.Style.Add("display", "block");
				}
				else
				{
					this.chkRemind.Checked = false;
					this.dl_RemindTime.Style.Add("display", "none");
				}
				this.txtRemindTime.Text = this.model_MeetingInfo.RemindTime.ToString("yyyy-MM-dd HH:mm");
				if (this.model_MeetingInfo.SignIn == 1)
				{
					this.chkSignIn.Checked = true;
					this.dl_SignInTime.Style.Add("display", "block");
				}
				else
				{
					this.chkSignIn.Checked = false;
					this.dl_SignInTime.Style.Add("display", "none");
				}
				this.txtSignInTime.Text = this.model_MeetingInfo.SignInTime.ToString("yyyy-MM-dd HH:mm");
				if (this.model_MeetingInfo.SignOut == 1)
				{
					this.chkSignOut.Checked = true;
					this.dl_SignOutTime.Style.Add("display", "block");
				}
				else
				{
					this.chkSignOut.Checked = false;
					this.dl_SignOutTime.Style.Add("display", "none");
				}
				this.txtSignOutTime.Text = this.model_MeetingInfo.SignOutTime.ToString("yyyy-MM-dd HH:mm");
				MessageBox.ResponseScript(this, "$.uploadFile_List=JSON.parse('" + JsonConvert.SerializeObject(list) + "');");
				if (DateTime.Now > this.model_MeetingInfo.StartTime && this.model_MeetingInfo.Publish == 1)
				{
					this.txtName.Enabled = (this.txtDepth.Enabled = (this.ddlRoom.Enabled = (this.txtStaTime.Enabled = (this.txtEndTime.Enabled = (this.chkSignIn.Enabled = (this.chkSignOut.Enabled = (this.txtRemindTime.Enabled = (this.txtSignInTime.Enabled = (this.txtSignOutTime.Enabled = (this.cbxlist.Enabled = false))))))))));
					this.btnSelMaster.Attributes.Add("disabled", "disabled");
					this.btnClearMaster.Attributes.Add("disabled", "disabled");
					this.btnSelUserId.Attributes.Add("disabled", "disabled");
					this.btnClearUserId.Attributes.Add("disabled", "disabled");
					this.Judge = true;
					this.chkRemind.Enabled = false;
				}
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00003CFC File Offset: 0x00001EFC
		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.hidMaster.Value.Trim()) && !string.IsNullOrEmpty(this.hidUserId.Value))
			{
				if (this.bll_MeetingInfo.GetRecordCount(string.Concat(new object[]
				{
					"Id !='",
					this.ID,
					"' and RoomId='",
					this.ddlRoom.SelectedValue,
					"' and ColumnId='",
					base.modelAreaUser.ColumnID,
					"' and NOT ((endTime < '",
					Convert.ToDateTime(this.txtStaTime.Text),
					"') OR (startTime > '",
					Convert.ToDateTime(this.txtEndTime.Text),
					"'))"
				})) <= 0)
				{
					if (this.ID != Guid.Empty)
					{
						this.model_MeetingInfo = this.bll_MeetingInfo.GetModel(this.ID);
					}
					else
					{
						this.model_MeetingInfo = new HYKQ.Model.HY_MeetingInfo();
						this.model_MeetingInfo.Id = Guid.NewGuid();
						this.model_MeetingInfo.CreateTime = DateTime.Now;
						this.model_MeetingInfo.Creator = new Guid(base.UserId);
						DataTable dataTable = this.bll_MeetingInfo.GetList("NO LIKE '" + DateTime.Now.ToString("yyyyMMdd") + "%' ORDER BY NO DESC").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							this.model_MeetingInfo.NO = Convert.ToString(Convert.ToDouble(dataTable.Rows[0]["NO"].ToString()) + 1.0);
						}
						else
						{
							this.model_MeetingInfo.NO = DateTime.Now.ToString("yyyyMMdd").ToString() + "001";
						}
						this.model_MeetingInfo.Publish = 0;
						this.model_MeetingInfo.PublishBy = Guid.Empty;
						this.model_MeetingInfo.PublishTime = DateTime.Now;
					}
					this.model_MeetingInfo.Name = StringHelper.ToText(this.txtName.Text);
					this.model_MeetingInfo.Depth = StringHelper.ToText(this.txtDepth.Text);
					this.model_MeetingInfo.RoomId = new Guid(this.ddlRoom.SelectedValue);
					this.model_MeetingInfo.StartTime = Convert.ToDateTime(this.txtStaTime.Text);
					this.model_MeetingInfo.EndTime = Convert.ToDateTime(this.txtEndTime.Text);
					string text = "";
					int num = 0;
					foreach (object obj in this.cbxlist.Items)
					{
						ListItem listItem = (ListItem)obj;
						if (listItem.Selected)
						{
							if (num == 0)
							{
								text += listItem.Value;
							}
							else
							{
								text = text + "|" + listItem.Value;
							}
							num++;
						}
					}
					this.model_MeetingInfo.RemindType = text;
					if (this.chkRemind.Checked)
					{
						this.model_MeetingInfo.Remind = 1;
					}
					else
					{
						this.model_MeetingInfo.Remind = 0;
					}
					this.model_MeetingInfo.RemindTime = Convert.ToDateTime(this.txtRemindTime.Text.Trim());
					if (this.chkSignIn.Checked)
					{
						this.model_MeetingInfo.SignIn = 1;
					}
					else
					{
						this.model_MeetingInfo.SignIn = 0;
					}
					this.model_MeetingInfo.SignInTime = Convert.ToDateTime(this.txtSignInTime.Text.Trim());
					if (this.chkSignOut.Checked)
					{
						this.model_MeetingInfo.SignOut = 1;
					}
					else
					{
						this.model_MeetingInfo.SignOut = 0;
					}
					this.model_MeetingInfo.SignOutTime = Convert.ToDateTime(this.txtSignOutTime.Text.Trim());
					this.model_MeetingInfo.ColumnId = base.modelAreaUser.ColumnID;
					this.model_MeetingInfo.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_MeetingInfo.LastEditBy = new Guid(base.UserId);
					this.model_MeetingInfo.LastEditTime = DateTime.Now;
					if (!string.IsNullOrEmpty(this.hidMaster.Value))
					{
						string value = "[" + this.hidMaster.Value.TrimEnd(new char[]
						{
							','
						}) + "]";
						List<selUser> list = JsonConvert.DeserializeObject<List<selUser>>(value);
						if (list.Count > 0)
						{
							this.model_MeetingInfo.Master = new Guid(list[0].UserId);
						}
					}
					List<HYKQ.Model.HY_PeopleAttend> viewers = this.GetViewers();
					List<HYKQ.Model.HY_Attachments> files = this.GetFiles();
					if (this.ID != Guid.Empty)
					{
						if (this.bll_MeetingInfo.Update(this.model_MeetingInfo, viewers, files))
						{
							base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('编辑成功！');CloseBox(1);</script>");
						}
					}
					else if (this.bll_MeetingInfo.Add(this.model_MeetingInfo, viewers, files))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('添加成功！');CloseBox(1);</script>");
					}
				}
				else
				{
					HYKQ.Model.HY_Room model = new HYKQ.BLL.HY_Room().GetModel(new Guid(this.ddlRoom.SelectedValue));
					double totalMilliseconds = Convert.ToDateTime(this.txtEndTime.Text.Trim()).Subtract(Convert.ToDateTime(this.txtStaTime.Text.Trim())).Duration().TotalMilliseconds;
					double d = totalMilliseconds / 1000.0 / 60.0 / 60.0;
					string text2 = Math.Floor(d).ToString();
					double num2 = totalMilliseconds / 1000.0 / 60.0 % 60.0;
					this.lblHYtime.Text = string.Concat(new object[]
					{
						text2,
						"小时",
						num2,
						"分钟"
					});
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('会议室(" + model.RoomName + ")存在相同时间段的会议，请检查！');</script>");
				}
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00004468 File Offset: 0x00002668
		private List<HYKQ.Model.HY_PeopleAttend> GetViewers()
		{
			string value = string.Empty;
			List<HYKQ.Model.HY_PeopleAttend> list = new List<HYKQ.Model.HY_PeopleAttend>();
			if (!string.IsNullOrEmpty(this.hidUserId.Value))
			{
				value = "[" + this.hidUserId.Value.TrimEnd(new char[]
				{
					','
				}) + "]";
				List<selUser> list2 = JsonConvert.DeserializeObject<List<selUser>>(value);
				foreach (selUser selUser in list2)
				{
					list.Add(new HYKQ.Model.HY_PeopleAttend
					{
						UserId = new Guid(selUser.UserId),
						Type = 2,
						Name = selUser.Name
					});
				}
			}
			return list;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000455C File Offset: 0x0000275C
		private List<HYKQ.Model.HY_Attachments> GetFiles()
		{
			List<HYKQ.Model.HY_Attachments> list = new List<HYKQ.Model.HY_Attachments>();
			if (!string.IsNullOrEmpty(this.hidUploadFile.Value))
			{
				List<UploadFile_Info> list2 = JsonConvert.DeserializeObject<List<UploadFile_Info>>(this.hidUploadFile.Value);
				foreach (UploadFile_Info uploadFile_Info in list2)
				{
					list.Add(new HYKQ.Model.HY_Attachments
					{
						AttachName = uploadFile_Info.Name,
						Attachment = uploadFile_Info.Path
					});
				}
			}
			return list;
		}

		// Token: 0x0400000A RID: 10
		public new Guid ID = Guid.Empty;

		// Token: 0x0400000B RID: 11
		public bool Judge = false;

		// Token: 0x0400000C RID: 12
		private HYKQ.Model.HY_MeetingInfo model_MeetingInfo = new HYKQ.Model.HY_MeetingInfo();

		// Token: 0x0400000D RID: 13
		private HYKQ.BLL.HY_MeetingInfo bll_MeetingInfo = new HYKQ.BLL.HY_MeetingInfo();

		// Token: 0x0400000E RID: 14
		private HYKQ.Model.HY_Attachments model_Attachments = new HYKQ.Model.HY_Attachments();

		// Token: 0x0400000F RID: 15
		private HYKQ.BLL.HY_Attachments bll_Attachments = new HYKQ.BLL.HY_Attachments();

		// Token: 0x04000010 RID: 16
		protected HtmlForm form1;

		// Token: 0x04000011 RID: 17
		protected TextBox txtName;

		// Token: 0x04000012 RID: 18
		protected TextBox txtDepth;

		// Token: 0x04000013 RID: 19
		protected HtmlGenericControl txtMaster;

		// Token: 0x04000014 RID: 20
		protected HiddenField hidMaster;

		// Token: 0x04000015 RID: 21
		protected HtmlInputButton btnSelMaster;

		// Token: 0x04000016 RID: 22
		protected HtmlInputButton btnClearMaster;

		// Token: 0x04000017 RID: 23
		protected DropDownList ddlRoom;

		// Token: 0x04000018 RID: 24
		protected TextBox txtStaTime;

		// Token: 0x04000019 RID: 25
		protected TextBox txtEndTime;

		// Token: 0x0400001A RID: 26
		protected Label lblHYtime;

		// Token: 0x0400001B RID: 27
		protected HtmlGenericControl txtUserId;

		// Token: 0x0400001C RID: 28
		protected HiddenField hidUserId;

		// Token: 0x0400001D RID: 29
		protected HtmlInputButton btnSelUserId;

		// Token: 0x0400001E RID: 30
		protected HtmlInputButton btnClearUserId;

		// Token: 0x0400001F RID: 31
		protected HiddenField hidUploadFile;

		// Token: 0x04000020 RID: 32
		protected CheckBoxList cbxlist;

		// Token: 0x04000021 RID: 33
		protected CheckBox chkRemind;

		// Token: 0x04000022 RID: 34
		protected HtmlGenericControl dl_RemindTime;

		// Token: 0x04000023 RID: 35
		protected TextBox txtRemindTime;

		// Token: 0x04000024 RID: 36
		protected CheckBox chkSignIn;

		// Token: 0x04000025 RID: 37
		protected HtmlGenericControl dl_SignInTime;

		// Token: 0x04000026 RID: 38
		protected TextBox txtSignInTime;

		// Token: 0x04000027 RID: 39
		protected CheckBox chkSignOut;

		// Token: 0x04000028 RID: 40
		protected HtmlGenericControl dl_SignOutTime;

		// Token: 0x04000029 RID: 41
		protected TextBox txtSignOutTime;

		// Token: 0x0400002A RID: 42
		protected Button btnSave;
	}
}
