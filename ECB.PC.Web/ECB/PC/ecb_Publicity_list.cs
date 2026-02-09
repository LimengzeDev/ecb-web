using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200004D RID: 77
	public class ecb_Publicity_list : AdminCommonJC
	{
		// Token: 0x060001E8 RID: 488 RVA: 0x00024FE0 File Offset: 0x000231E0
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class.UserId = base.UserId;
				this.Area_Class.RoleLevel = base.RoleLevel;
				this.Area_Class.IsTermEnable = false;
				this.Bind();
			}
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0002504C File Offset: 0x0002324C
		private void Bind()
		{
			string showField = "*,case a.SendType WHEN 0 THEN '全校'  when 2 THEN CASE a.Ids WHEN '0' THEN '全体班牌' ELSE '班牌：'+ STUFF(( SELECT ',' + v.ClassName FROM JC_ClassInfos v WHERE ClassTypeCode<>4 AND  PATINDEX('%,' + RTRIM(v.PlaceId) + ',%',',' + replace(a.Ids,'|',',') + ',')>0 FOR XML PATH('')), 1, 1, '') END WHEN 3 THEN CASE a.Ids WHEN '0' THEN '全体功能室' ELSE '功能室：'+ STUFF(( SELECT ',' + v.RoomName FROM dbo.ecb_FunctionRoom v WHERE  PATINDEX('%,' + RTRIM(v.PlaceId) + ',%',',' + replace(a.Ids,'|',',') + ',')>0 FOR XML PATH('')), 1, 1, '') END WHEN 4 THEN CASE a.Ids WHEN '0' THEN '全体楼牌' ELSE '楼牌：'+ STUFF(( SELECT ',' + v.Name FROM dbo.ecb_loupai_info v WHERE  PATINDEX('%,' + RTRIM(v.PlaceId) + ',%',',' + replace(a.Ids,'|',',') + ',')>0 FOR XML PATH('')), 1, 1, '') END  END as Name";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("dbo.ecb_welcome_message", this.strWhere(), null);
			DataTable dataSource = GetRecordByPageOrder.GetList("dbo.ecb_welcome_message a ", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, this.strWhere(), "EndTime  desc,StarTime DESC", null).Tables[0];
			this.rptMessageList.DataSource = dataSource;
			this.rptMessageList.DataBind();
		}

		// Token: 0x060001EA RID: 490 RVA: 0x000250D0 File Offset: 0x000232D0
		private string strWhere()
		{
			string text = " type=2 and ColumnId=" + base.modelAreaUser.ColumnID.ToString() + " and SendType IS NOT NULL ";
			bool flag = !base.RoleLevel.Contains(4.ToString());
			if (flag)
			{
				text += " and SendType=2 AND (1=2 ";
				DataTable dataTable = new YunEdu.BLL.JC_ClassInfos().GetList("TeacherNo='" + base.UserName + "'", "*", "OrderId").Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					text = text + " OR Ids='" + dataRow["PlaceId"].ToString() + "'";
				}
				text += ")";
			}
			bool flag2 = !string.IsNullOrEmpty(this.hidClassId.Value);
			if (flag2)
			{
				text += "  AND (1=2 ";
				DataTable dataTable2 = new ECB.PC.BLL.ecb_ClassBrands().GetList("ClassId='" + this.hidClassId.Value + "'").Tables[0];
				foreach (object obj2 in dataTable2.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					text = text + " OR  CHARINDEX('" + dataRow2["SeriaNo"].ToString() + "',Ids)>0 ";
				}
				ECB.PC.Model.JC_ClassInfos model = new ECB.PC.BLL.JC_ClassInfos().GetModel(new Guid(this.hidClassId.Value));
				bool flag3 = model != null;
				if (flag3)
				{
					text = text + " OR CHARINDEX('" + model.PlaceId.ToString() + "',Ids)>0 )";
				}
				text += ")";
			}
			bool flag4 = this.ddlSendType.SelectedValue != "-1";
			if (flag4)
			{
				text = text + " AND SendType = '" + this.ddlSendType.SelectedValue + "'";
			}
			return text;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00025348 File Offset: 0x00023548
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00025348 File Offset: 0x00023548
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00025354 File Offset: 0x00023554
		protected void rptMessageList_ItemCommand(object source, RepeaterCommandEventArgs e)
		{
			Guid guid = Guid.Parse(e.CommandArgument.ToString());
			bool flag = guid != Guid.Empty;
			if (flag)
			{
				bool flag2 = e.CommandName == "Del";
				if (flag2)
				{
					bool flag3 = this.bllWelcome_message.Delete(guid);
					if (flag3)
					{
						MessageBox.ResponseScript(this, "showMessage('true','删除成功！',1,'')");
						this.Bind();
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','删除失败！',0,'')");
					}
				}
				bool flag4 = e.CommandName == "Submit";
				if (flag4)
				{
					DateTime now = DateTime.Now;
					this.modelMessage = this.bllWelcome_message.GetModel(guid);
					this.modelMessage.StarTime = new DateTime?(now);
					this.modelMessage.EndTime = new DateTime?(now.AddMinutes(10.0));
					bool flag5 = this.bllWelcome_message.Add(this.modelMessage);
					if (flag5)
					{
						string seriaNO = this.GetSeriaNO(this.modelMessage.SendType.ToString(), this.modelMessage.ColumnId.ToString(), this.modelMessage.Ids);
						MessageBox.ResponseScript(this, "showMessage('true','发布成功！',1,'" + seriaNO + "')");
						this.Bind();
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','发布失败！',0,'')");
					}
				}
			}
		}

		// Token: 0x060001EE RID: 494 RVA: 0x000254D0 File Offset: 0x000236D0
		protected void rptMessageList_ItemDataBound(object sender, RepeaterItemEventArgs e)
		{
			DateTime dateTime = Convert.ToDateTime(((DataRowView)e.Item.DataItem)["EndTime"].ToString());
			DateTime dateTime2 = Convert.ToDateTime(((DataRowView)e.Item.DataItem)["StarTime"].ToString());
			Label label = (Label)e.Item.FindControl("lblShowTime");
			Label label2 = (Label)e.Item.FindControl("lblTime");
			Label label3 = (Label)e.Item.FindControl("hidTime");
			label.Text = this.checkTime(dateTime - dateTime2);
			bool flag = dateTime > DateTime.Now && dateTime2 < DateTime.Now;
			if (flag)
			{
				TimeSpan time = dateTime - DateTime.Now;
				label3.Text = time.TotalSeconds.ToString();
				label2.Text = this.checkTime(time);
			}
			bool flag2 = dateTime2 > DateTime.Now;
			if (flag2)
			{
				label2.Text = "未开始";
			}
			bool flag3 = dateTime < DateTime.Now;
			if (flag3)
			{
				label2.Text = "展示结束";
			}
			LinkButton linkButton = (LinkButton)e.Item.FindControl("lbDel");
			linkButton.Attributes.Add("onclick", "return _confirm()");
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00025644 File Offset: 0x00023844
		protected string GetSeriaNO(string sendType, string ColumnId, string ids)
		{
			int num = int.Parse(sendType);
			string text = string.Empty;
			string str = string.Empty;
			string strWhere = "";
			bool flag = sendType == "0";
			if (flag)
			{
				DataTable dataTable = this.bllClassBrands.GetList("ColumnId='" + ColumnId + "' ").Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string str2 = text;
					object obj2 = dataRow["SeriaNO"];
					text = str2 + ((obj2 != null) ? obj2.ToString() : null) + "|";
				}
			}
			else
			{
				bool flag2 = sendType == "1" || sendType == "2";
				if (flag2)
				{
					bool flag3 = !string.IsNullOrEmpty(ids) && ids != "0";
					if (flag3)
					{
						str = ids.Replace("|", "','");
						bool flag4 = sendType == "2";
						if (flag4)
						{
							strWhere = " PlaceId in ('" + str + "')";
						}
					}
					else
					{
						bool flag5 = sendType == "1" || sendType == "2";
						if (flag5)
						{
							strWhere = " PlaceId IN (SELECT PlaceId FROM dbo.JC_ClassInfos WHERE ColumnId='" + ColumnId + "') ";
						}
					}
					DataTable dataTable2 = this.bllClassBrands.GetList(strWhere).Tables[0];
					foreach (object obj3 in dataTable2.Rows)
					{
						DataRow dataRow2 = (DataRow)obj3;
						string str3 = text;
						object obj4 = dataRow2["SeriaNO"];
						text = str3 + ((obj4 != null) ? obj4.ToString() : null) + "|";
					}
				}
				else
				{
					bool flag6 = sendType == "3";
					if (flag6)
					{
						bool flag7 = !string.IsNullOrEmpty(ids) && ids != "0";
						if (flag7)
						{
							str = ids.Replace("|", "','");
							strWhere = "PlaceId in ('" + str + "')";
						}
						else
						{
							strWhere = " PlaceId IN (SELECT  PlaceId FROM dbo.ecb_FunctionRoom WHERE ColumnId='" + ColumnId + "') ";
						}
						DataTable dataTable2 = this.bllClassBrands.GetList(strWhere).Tables[0];
						foreach (object obj5 in dataTable2.Rows)
						{
							DataRow dataRow3 = (DataRow)obj5;
							string str4 = text;
							object obj6 = dataRow3["SeriaNO"];
							text = str4 + ((obj6 != null) ? obj6.ToString() : null) + "|";
						}
					}
					else
					{
						bool flag8 = sendType == "4";
						if (flag8)
						{
							bool flag9 = !string.IsNullOrEmpty(ids) && ids != "0";
							if (flag9)
							{
								str = ids.Replace("|", "','");
								strWhere = "PlaceId in ('" + str + "')";
							}
							else
							{
								strWhere = " PlaceId IN (SELECT  PlaceId FROM dbo.ecb_loupai_info WHERE ColumnId='" + ColumnId + "') ";
							}
							DataTable dataTable2 = this.bllClassBrands.GetList(strWhere).Tables[0];
							foreach (object obj7 in dataTable2.Rows)
							{
								DataRow dataRow4 = (DataRow)obj7;
								string str5 = text;
								object obj8 = dataRow4["SeriaNO"];
								text = str5 + ((obj8 != null) ? obj8.ToString() : null) + "|";
							}
						}
					}
				}
			}
			bool flag10 = text.Length > 0;
			if (flag10)
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text;
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00025A84 File Offset: 0x00023C84
		public string checkTime(TimeSpan time)
		{
			string text = "";
			int days = time.Days;
			int hours = time.Hours;
			int minutes = time.Minutes;
			int seconds = time.Seconds;
			bool flag = days > 0;
			if (flag)
			{
				text = text + days.ToString() + "天";
			}
			bool flag2 = hours > 0;
			if (flag2)
			{
				text = text + hours.ToString() + "时";
			}
			bool flag3 = minutes > 0;
			if (flag3)
			{
				text = text + this.check(minutes) + "分";
			}
			bool flag4 = seconds > 0;
			if (flag4)
			{
				text = text + this.check(seconds) + "秒";
			}
			return text;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00025B40 File Offset: 0x00023D40
		public string check(int i)
		{
			bool flag = i < 10 && i > 0;
			string result;
			if (flag)
			{
				result = "0" + i.ToString();
			}
			else
			{
				result = i.ToString();
			}
			return result;
		}

		// Token: 0x04000443 RID: 1091
		private ECB.PC.BLL.ecb_welcome_message bllWelcome_message = new ECB.PC.BLL.ecb_welcome_message();

		// Token: 0x04000444 RID: 1092
		private ECB.PC.Model.ecb_welcome_message modelMessage = new ECB.PC.Model.ecb_welcome_message();

		// Token: 0x04000445 RID: 1093
		private ECB.PC.BLL.ecb_ClassBrands bllClassBrands = new ECB.PC.BLL.ecb_ClassBrands();

		// Token: 0x04000446 RID: 1094
		protected HtmlForm form1;

		// Token: 0x04000447 RID: 1095
		protected Panel pnlButtons;

		// Token: 0x04000448 RID: 1096
		protected Area_Class Area_Class;

		// Token: 0x04000449 RID: 1097
		protected HiddenField hidClassId;

		// Token: 0x0400044A RID: 1098
		protected DropDownList ddlSendType;

		// Token: 0x0400044B RID: 1099
		protected Button btnSearch;

		// Token: 0x0400044C RID: 1100
		protected HtmlInputButton btnAdd;

		// Token: 0x0400044D RID: 1101
		protected Repeater rptMessageList;

		// Token: 0x0400044E RID: 1102
		protected Panel pnlPage;

		// Token: 0x0400044F RID: 1103
		protected AspNetPager AspNetPager1;
	}
}
