using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using HYKQ.BLL;
using HYKQ.Common;
using HYKQ.Model;
using ThoughtWorks.QRCode.Codec;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace HYKQ.Web.hykq
{
	// Token: 0x02000005 RID: 5
	public class HY_MeetingInfo_list : AdminCommonJC
	{
		// Token: 0x06000012 RID: 18 RVA: 0x00004660 File Offset: 0x00002860
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.ddlRoom.DataSource = new HYKQ.BLL.HY_Room().GetList("ColumnId='" + base.modelAreaUser.ColumnID + "' ORDER BY OrderId ");
				this.ddlRoom.DataTextField = "RoomName";
				this.ddlRoom.DataValueField = "Id";
				this.ddlRoom.DataBind();
				this.ddlRoom.Items.Insert(0, new ListItem("==请选择==", "-1"));
				this.Bind();
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00004708 File Offset: 0x00002908
		private void Bind()
		{
			string where = this.GetWhere();
			string text = " HY_MeetingInfo ";
			string showField = " * ";
			string orderField = " CreateTime desc";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00004780 File Offset: 0x00002980
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("ColumnId =" + base.modelAreaUser.ColumnID);
			if (this.ddlRoom.SelectedValue != "-1")
			{
				stringBuilder.Append(" and  RoomId='" + this.ddlRoom.SelectedValue + "'");
			}
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" AND CHARINDEX('{0}',Name)>0 ", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00004833 File Offset: 0x00002A33
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00004840 File Offset: 0x00002A40
		public string getRemind(int Remind)
		{
			string result = "false";
			if (Remind == 1)
			{
				result = "true";
			}
			return result;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000486C File Offset: 0x00002A6C
		public string getPublish(int Publish)
		{
			string result = "false";
			if (Publish == 1)
			{
				result = "true";
			}
			return result;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00004898 File Offset: 0x00002A98
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000048A4 File Offset: 0x00002AA4
		protected void imgbtnRemind_Command(object sender, CommandEventArgs e)
		{
			if (!string.IsNullOrEmpty(e.CommandArgument.ToString()))
			{
				this.model_MeetingInfo = this.bll_MeetingInfo.GetModel(new Guid(e.CommandArgument.ToString()));
				if (this.model_MeetingInfo != null)
				{
					if (this.model_MeetingInfo.StartTime > DateTime.Now)
					{
						if (this.model_MeetingInfo.Remind != 1)
						{
							this.model_MeetingInfo.Remind = 1;
							this.bll_MeetingInfo.Update(this.model_MeetingInfo);
						}
						else
						{
							this.model_MeetingInfo.Remind = 0;
							this.bll_MeetingInfo.Update(this.model_MeetingInfo);
						}
						this.Bind();
					}
				}
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00004978 File Offset: 0x00002B78
		public void Coder(Guid Id)
		{
			this.model_MeetingInfo = this.bll_MeetingInfo.GetModel(Id);
			if (this.model_MeetingInfo != null)
			{
				string text = base.Server.MapPath("/UserFiles/hykq/temp/" + DateTime.Now.ToString("MMddHHmmssfff") + "/");
				string xmlPath = base.Server.MapPath("~/hykq/templates/hykqCode.xml");
				WordMLHelper wordMLHelper = new WordMLHelper();
				wordMLHelper.CreateXmlDom(xmlPath);
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				Dictionary<string, WordMLHelper.WordPic> dictionary2 = new Dictionary<string, WordMLHelper.WordPic>();
				dictionary.Add("$Title", this.model_MeetingInfo.Name);
				HYKQ.Model.HY_Room model = new HYKQ.BLL.HY_Room().GetModel(this.model_MeetingInfo.RoomId);
				if (model != null)
				{
					dictionary.Add("$Room", model.RoomName);
				}
				dictionary.Add("$StaTime", this.model_MeetingInfo.StartTime.ToString("yyyy-MM-dd HH:mm"));
				dictionary.Add("$EndTime", this.model_MeetingInfo.EndTime.ToString("yyyy-MM-dd HH:mm"));
				wordMLHelper.ReplaceNodeText(dictionary);
				string content = string.Concat(new object[]
				{
					"http://",
					HttpContext.Current.Request.Url.Authority.ToString(),
					"/hykq/m/hy_sign.html?id=",
					this.model_MeetingInfo.Id
				});
				Bitmap bitmap = new QRCodeEncoder
				{
					QRCodeEncodeMode = QRCodeEncoder.ENCODE_MODE.BYTE,
					QRCodeVersion = 0,
					QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.M
				}.Encode(content);
				string text2 = text + DateTime.Now.ToString("yyyyMMddHHmmssffff") + ".jpg";
				if (!Directory.Exists(text))
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(text);
					directoryInfo.Create();
				}
				bitmap.Save(text2);
				dictionary2.Add("$P", new WordMLHelper.WordPic
				{
					PicPath = text2,
					Height = 200,
					Width = 200
				});
				if (text2 != "" && File.Exists(text2))
				{
					wordMLHelper.InsertImage(text2, dictionary2, true, "");
				}
				else
				{
					wordMLHelper.InsertImage(text2, dictionary2, false, "二维码");
				}
				string str = this.model_MeetingInfo.Name + DateTime.Now.ToString("yyyyMMddHHss");
				wordMLHelper.Save(text + str + ".doc");
				FileInfo fileInfo = new FileInfo(text + str + ".doc");
				base.Response.Clear();
				base.Response.ClearContent();
				base.Response.ClearHeaders();
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(this.model_MeetingInfo.Name + ".doc", Encoding.UTF8));
				base.Response.AddHeader("Content-Length", fileInfo.Length.ToString());
				base.Response.AddHeader("Content-Transfer-Encoding", "binary");
				base.Response.ContentType = "application/octet-stream";
				base.Response.ContentEncoding = Encoding.GetEncoding("gb2312");
				base.Response.WriteFile(text + str + ".doc");
				base.Response.Flush();
				base.Response.End();
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00004D30 File Offset: 0x00002F30
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Code")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string g = this.gvInfo.DataKeys[index][0].ToString();
				this.Coder(new Guid(g));
			}
			if (e.CommandName == "Release")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string g = this.gvInfo.DataKeys[index][0].ToString();
				this.model_MeetingInfo = this.bll_MeetingInfo.GetModel(new Guid(g));
				if (this.model_MeetingInfo != null)
				{
					bool flag;
					if (this.model_MeetingInfo.Publish != 1)
					{
						this.model_MeetingInfo.Publish = 1;
						this.model_MeetingInfo.PublishBy = new Guid(base.UserId);
						this.model_MeetingInfo.PublishTime = DateTime.Now;
						this.bll_MeetingInfo.Update(this.model_MeetingInfo);
						flag = true;
					}
					else
					{
						this.model_MeetingInfo.Publish = 0;
						this.model_MeetingInfo.PublishBy = new Guid(base.UserId);
						this.model_MeetingInfo.PublishTime = DateTime.Now;
						this.bll_MeetingInfo.Update(this.model_MeetingInfo);
						flag = true;
					}
					if (flag)
					{
						string[] array = this.model_MeetingInfo.RemindType.Split(new char[]
						{
							'|'
						});
						foreach (string a in array)
						{
							if (a == Convert.ToString(2))
							{
								List<string> list = new List<string>();
								DataSet list2 = new HYKQ.BLL.HY_Room().GetList(0, "p.UserId,UserName", "dbo.HY_PeopleAttend p LEFT JOIN dbo.aspnet_Membership b ON p.UserId=b.UserId LEFT JOIN dbo.aspnet_Users c ON p.UserId=c.UserId", "MeetingId='" + this.model_MeetingInfo.Id + "'", "UserName");
								this.model_Room = this.bll_Room.GetModel(this.model_MeetingInfo.RoomId);
								if (list2 != null && list2.Tables[0].Rows.Count > 0 && this.model_Room != null)
								{
									foreach (object obj in list2.Tables[0].Rows)
									{
										DataRow dataRow = (DataRow)obj;
										list.Add(dataRow["UserName"].ToString());
									}
									QySendMessageApi qySendMessageApi = new QySendMessageApi();
									QyTextMessage qyTextMessage = new QyTextMessage();
									QyText qyText = new QyText();
									if (this.model_MeetingInfo.Publish != 1)
									{
										qyText.content = string.Concat(new string[]
										{
											"原定于：",
											this.model_MeetingInfo.StartTime.ToString("yyyy-MM-dd HH:mm"),
											"\n在：",
											this.model_Room.RoomAddr,
											"\n召开的会议",
											this.model_MeetingInfo.Depth,
											"已取消,敬请注意！"
										});
									}
									else
									{
										qyText.content = string.Concat(new string[]
										{
											new YunEdu.BLL.aspnet_Users().GetCName(new Guid(base.UserId)),
											"邀您参加会议：",
											this.model_MeetingInfo.Depth,
											"\n召开时间：",
											this.model_MeetingInfo.StartTime.ToString("yyyy-MM-dd"),
											"\n地点：",
											this.model_Room.RoomAddr,
											"(",
											this.model_Room.RoomName,
											")\n"
										});
										if (this.model_MeetingInfo.SignIn == 1 && this.model_MeetingInfo.SignOut == 1)
										{
											QyText qyText2 = qyText;
											qyText2.content += "本次会议需要签到考勤 - 离开打卡敬请注意！";
										}
										else if (this.model_MeetingInfo.SignIn == 1 && this.model_MeetingInfo.SignOut != 1)
										{
											QyText qyText3 = qyText;
											qyText3.content += "本次会议需要签到考勤敬请注意！";
										}
										else if (this.model_MeetingInfo.SignOut == 1 && this.model_MeetingInfo.SignIn != 1)
										{
											QyText qyText4 = qyText;
											qyText4.content += "本次会议需要离开打卡敬请注意！";
										}
									}
									qyTextMessage.text = qyText;
									qyTextMessage.agentid = CommonApi.GetAgentId((AgentList)31, "");
									qyTextMessage.touser = string.Join("|", list);
									QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyTextMessage);
								}
							}
						}
					}
					this.Bind();
				}
			}
			if (e.CommandName == "Del")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string g = this.gvInfo.DataKeys[index][0].ToString();
				this.bll_MeetingInfo.Delete(new Guid(g));
				this.Bind();
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000052F8 File Offset: 0x000034F8
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_MeetingInfo = this.bll_MeetingInfo.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_MeetingInfo != null)
				{
					YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.model_MeetingInfo.Master);
					if (model != null)
					{
						Label label = (Label)e.Row.FindControl("lblMaster");
						label.Text = model.CName;
					}
					HYKQ.Model.HY_Room model2 = new HYKQ.BLL.HY_Room().GetModel(this.model_MeetingInfo.RoomId);
					if (model2 != null)
					{
						Label label2 = (Label)e.Row.FindControl("lblRoom");
						label2.Text = model2.RoomName;
					}
					ImageButton imageButton = e.Row.FindControl("imgbtnRemind") as ImageButton;
					if (imageButton != null)
					{
						if (this.model_MeetingInfo.Remind != 1)
						{
							imageButton.ToolTip = "点击打开";
						}
						else
						{
							imageButton.ToolTip = "点击关闭";
						}
						if (this.model_MeetingInfo.StartTime <= DateTime.Now)
						{
							if (DateTime.Now < this.model_MeetingInfo.EndTime)
							{
								imageButton.ToolTip = "会议已经开始 不允许修改";
							}
							else
							{
								imageButton.ToolTip = "会议已经结束 不允许修改";
							}
							imageButton.Enabled = false;
						}
					}
					Label label3 = (Label)e.Row.FindControl("lblRemindType");
					string[] array = this.model_MeetingInfo.RemindType.Split(new char[]
					{
						'|'
					});
					string text = "";
					int num = 0;
					foreach (string remind_Value in array)
					{
						if (num == 0)
						{
							text += CommonEnum.GetRemind_Description(remind_Value);
						}
						else
						{
							text = text + "、" + CommonEnum.GetRemind_Description(remind_Value);
						}
						num++;
					}
					label3.Text = text;
					LinkButton linkButton = (LinkButton)e.Row.FindControl("btnCode");
					linkButton.CommandArgument = e.Row.RowIndex.ToString();
					LinkButton linkButton2 = (LinkButton)e.Row.FindControl("btnRelease");
					linkButton2.CommandArgument = e.Row.RowIndex.ToString();
					if (this.model_MeetingInfo.Publish != 1)
					{
						linkButton2.Text = "发布会议";
					}
					else
					{
						linkButton2.Text = "取消会议";
					}
					if (this.model_MeetingInfo.StartTime < DateTime.Now)
					{
						linkButton2.Visible = false;
					}
					HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnSign");
					if (this.model_MeetingInfo.Publish != 1)
					{
						hyperLink.Visible = false;
					}
					else
					{
						hyperLink.Visible = true;
					}
					LinkButton linkButton3 = (LinkButton)e.Row.FindControl("btnDel");
					if (this.model_MeetingInfo.Publish != 1 || DateTime.Now > this.model_MeetingInfo.EndTime)
					{
						linkButton3.CommandArgument = e.Row.RowIndex.ToString();
						linkButton3.Attributes.Add("onclick", "return _confirm()");
					}
					else
					{
						linkButton3.Visible = false;
					}
				}
			}
		}

		// Token: 0x0400002B RID: 43
		private HYKQ.Model.HY_MeetingInfo model_MeetingInfo = new HYKQ.Model.HY_MeetingInfo();

		// Token: 0x0400002C RID: 44
		private HYKQ.BLL.HY_MeetingInfo bll_MeetingInfo = new HYKQ.BLL.HY_MeetingInfo();

		// Token: 0x0400002D RID: 45
		private HYKQ.Model.HY_Room model_Room = new HYKQ.Model.HY_Room();

		// Token: 0x0400002E RID: 46
		private HYKQ.BLL.HY_Room bll_Room = new HYKQ.BLL.HY_Room();

		// Token: 0x0400002F RID: 47
		protected HtmlForm form1;

		// Token: 0x04000030 RID: 48
		protected Panel pnlSearch;

		// Token: 0x04000031 RID: 49
		protected DropDownList ddlRoom;

		// Token: 0x04000032 RID: 50
		protected TextBox txtKeywords;

		// Token: 0x04000033 RID: 51
		protected Button btnSearch;

		// Token: 0x04000034 RID: 52
		protected HtmlInputButton btnAdd;

		// Token: 0x04000035 RID: 53
		protected GridView gvInfo;

		// Token: 0x04000036 RID: 54
		protected Panel pnlPage;

		// Token: 0x04000037 RID: 55
		protected AspNetPager AspNetPager1;
	}
}
