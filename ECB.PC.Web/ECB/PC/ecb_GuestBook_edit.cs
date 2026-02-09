using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000029 RID: 41
	public class ecb_GuestBook_edit : AdminCommonJC
	{
		// Token: 0x060000DE RID: 222 RVA: 0x00012978 File Offset: 0x00010B78
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["id"]);
			if (flag)
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.Id);
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				bool flag3 = this.Id == Guid.Empty;
				if (flag3)
				{
					bool flag4 = base.RoleLevel.Contains(6.ToString());
					if (flag4)
					{
						this.AdminRoleLevel += "Teacher|";
					}
					bool flag5 = base.RoleLevel.Contains(7.ToString());
					if (flag5)
					{
						this.AdminRoleLevel += "Students|";
						this.modelStudent = this.bllStudent.GetModel(new Guid(base.UserId));
						bool flag6 = this.modelStudent != null;
						if (flag6)
						{
							bool flag7 = this.modelStudent.ClassID != Guid.Empty;
							if (flag7)
							{
								DataTable dataTable = this.bllSubject.GetClassTeacher(" ClassID='" + this.modelStudent.ClassID.ToString() + "'").Tables[0];
								bool flag8 = dataTable.Rows.Count > 0;
								if (flag8)
								{
									for (int i = 0; i < dataTable.Rows.Count; i++)
									{
										this.cboxTeacher.Items.Insert(i, new ListItem(dataTable.Rows[i]["DictText"].ToString() + "-" + dataTable.Rows[i]["TName"].ToString(), dataTable.Rows[i]["UserID"].ToString()));
									}
								}
							}
							DataTable dataTable2 = this.bllGuestBook.GetList("a.*,DictText", "dbo.JC_FamilyInfos a LEFT JOIN Site_Dictionary b ON a.RelationCode=b.DictValue AND  DictTypeId=26", " ID IN (SELECT FamilyId FROM dbo.JC_StudentFamily WHERE  StudentId='" + this.modelStudent.ID.ToString() + "')", "DictTextOrder").Tables[0];
							bool flag9 = dataTable2.Rows.Count > 0;
							if (flag9)
							{
								for (int j = 0; j < dataTable2.Rows.Count; j++)
								{
									this.cboxParent.Items.Insert(j, new ListItem(dataTable2.Rows[j]["DictText"].ToString() + "-" + dataTable2.Rows[j]["Name"].ToString(), dataTable2.Rows[j]["UserId"].ToString()));
								}
							}
						}
					}
					bool flag10 = base.RoleLevel.Contains(8.ToString());
					if (flag10)
					{
						this.AdminRoleLevel += "Parents|";
						YunEdu.Model.JC_FamilyInfos modelByUserId = new YunEdu.BLL.JC_FamilyInfos().GetModelByUserId(base.UserId);
						bool flag11 = modelByUserId != null;
						if (flag11)
						{
							DataTable dataTable3 = new YunEdu.BLL.JC_StudentInfos().GetList(string.Concat(new string[]
							{
								" ID IN (SELECT StudentId FROM dbo.JC_StudentFamily WHERE  FamilyId='",
								modelByUserId.ID.ToString(),
								"') and ColumnId=",
								base.modelAreaUser.ColumnID.ToString(),
								" ORDER BY StudentName"
							})).Tables[0];
							bool flag12 = dataTable3.Rows.Count > 0;
							if (flag12)
							{
								for (int k = 0; k < dataTable3.Rows.Count; k++)
								{
									this.cboxChildren.Items.Insert(k, new ListItem(dataTable3.Rows[k]["StudentName"].ToString(), dataTable3.Rows[k]["ID"].ToString()));
								}
							}
						}
					}
				}
				else
				{
					this.btnSubmit.Visible = false;
					this.modelGuestBook = this.bllGuestBook.GetModel(this.Id);
					bool flag13 = this.modelGuestBook != null;
					if (flag13)
					{
						YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.modelGuestBook.SendUserId);
						bool flag14 = model != null;
						if (flag14)
						{
							this.lblSend.Text = model.CName;
						}
						model = new YunEdu.BLL.aspnet_Membership().GetModel(this.modelGuestBook.ReceiveUserId);
						bool flag15 = model != null;
						if (flag15)
						{
							this.lblReceive.Text = model.CName;
						}
						this.lblSendTime.Text = this.modelGuestBook.SendTime.ToString("yyyy-MM-dd HH:mm:ss");
						this.txtContent.Text = this.modelGuestBook.Content;
						bool flag16 = this.modelGuestBook.MsgType == 0;
						if (flag16)
						{
							this.playeramr.Style.Add("display", "block");
							this.TimeSpan = this.modelGuestBook.TimeSpan;
							this.Guest = this.FileToBase64Str(base.Server.MapPath("/") + this.modelGuestBook.Content);
							this.txtContent.Visible = false;
						}
						DataTable dataTable4 = this.bllxy_app_msg_receive.GetRead(this.modelGuestBook.ID).Tables[0];
						foreach (object obj in dataTable4.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							this.modelxy_app_msg_receive = this.bllxy_app_msg_receive.GetModel(new Guid(dataRow["Id"].ToString()));
							this.modelxy_app_msg_receive.isRead = new int?(1);
							this.bllxy_app_msg_receive.Update(this.modelxy_app_msg_receive);
							string msg_content = "{\"content\":\"您发送的留言对方已读！\",\"url\":\"/htmls/app-list/guest-book.html\",\"pcUrl\":\"\"}";
							this.modelxy_app_msg = new ECB.PC.Model.xy_app_msg();
							this.modelxy_app_msg.id = Guid.NewGuid();
							this.modelxy_app_msg.cateId = "06";
							this.modelxy_app_msg.catePath = "06";
							this.modelxy_app_msg.businessId = this.Id.ToString();
							this.modelxy_app_msg.send_time = new DateTime?(DateTime.Now);
							this.modelxy_app_msg.send_userId = this.modelGuestBook.ReceiveUserId;
							this.modelxy_app_msg.msg_type = new int?(2);
							this.modelxy_app_msg.receive_type = new int?(2);
							this.modelxy_app_msg.msg_title = "留言已读回执";
							this.modelxy_app_msg.msg_content = msg_content;
							this.modelxy_app_msg.receive_num = new int?(1);
							this.modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();
							this.modelxy_app_msg_receive.msgId = this.modelxy_app_msg.id;
							this.modelxy_app_msg_receive.cateId = this.modelxy_app_msg.cateId;
							this.modelxy_app_msg_receive.catePath = this.modelxy_app_msg.catePath;
							this.modelxy_app_msg_receive.userId = this.modelGuestBook.SendUserId;
							this.modelxy_app_msg_receive.msg_title = this.modelxy_app_msg.msg_title;
							this.modelxy_app_msg_receive.msg_content = this.modelxy_app_msg.msg_content;
							this.modelxy_app_msg_receive.send_time = this.modelxy_app_msg.send_time;
							List<ECB.PC.Model.xy_app_msg> list = new List<ECB.PC.Model.xy_app_msg>();
							List<ECB.PC.Model.xy_app_msg_receive> list2 = new List<ECB.PC.Model.xy_app_msg_receive>();
							list.Add(this.modelxy_app_msg);
							list2.Add(this.modelxy_app_msg_receive);
							this.bllxy_app_msg_receive.Addappmsg(list, list2);
						}
					}
				}
			}
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00013204 File Offset: 0x00011404
		public string FileToBase64Str(string filePath)
		{
			string text = string.Empty;
			string result;
			try
			{
				using (FileStream fileStream = new FileStream(filePath, FileMode.Open))
				{
					byte[] array = new byte[fileStream.Length];
					fileStream.Read(array, 0, array.Length);
					text = Convert.ToBase64String(array);
					fileStream.Close();
				}
				result = text;
			}
			catch (Exception)
			{
				result = text;
			}
			return result;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00013280 File Offset: 0x00011480
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			DateTime now = DateTime.Now;
			try
			{
				List<ECB.PC.Model.xy_app_msg> list = new List<ECB.PC.Model.xy_app_msg>();
				List<ECB.PC.Model.xy_app_msg_receive> list2 = new List<ECB.PC.Model.xy_app_msg_receive>();
				foreach (object obj in this.cboxTeacher.Items)
				{
					ListItem listItem = (ListItem)obj;
					bool selected = listItem.Selected;
					if (selected)
					{
						this.Id = Guid.NewGuid();
						this.modelGuestBook = new ECB.PC.Model.ecb_GuestBook();
						this.modelGuestBook.ID = this.Id;
						this.modelGuestBook.ColumnId = base.modelAreaUser.ColumnID;
						this.modelGuestBook.ColumnPath = base.modelAreaUser.ColumnPath;
						this.modelGuestBook.SendUserId = new Guid(base.UserId);
						this.modelGuestBook.ReceiveUserId = new Guid(listItem.Value);
						this.modelGuestBook.Content = StringHelper.FilterIllegalWords(this.txtContent.Text.Trim());
						this.modelGuestBook.SendTime = now;
						this.modelGuestBook.MsgType = 1;
						bool flag = this.bllGuestBook.Add(this.modelGuestBook);
						if (flag)
						{
							string msg_content = "{\"content\":\"您有一条新的留言！\",\"url\":\"/htmls/app-list/guest-book.html\",\"pcUrl\":\"\"}";
							this.modelxy_app_msg = new ECB.PC.Model.xy_app_msg();
							this.modelxy_app_msg.id = Guid.NewGuid();
							this.modelxy_app_msg.cateId = "06";
							this.modelxy_app_msg.catePath = "06";
							this.modelxy_app_msg.businessId = this.Id.ToString();
							this.modelxy_app_msg.send_time = new DateTime?(DateTime.Now);
							this.modelxy_app_msg.send_userId = new Guid(base.UserId);
							this.modelxy_app_msg.msg_type = new int?(2);
							this.modelxy_app_msg.receive_type = new int?(2);
							this.modelxy_app_msg.msg_title = "发布留言";
							this.modelxy_app_msg.msg_content = msg_content;
							this.modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();
							this.modelxy_app_msg_receive.msgId = this.modelxy_app_msg.id;
							this.modelxy_app_msg_receive.cateId = this.modelxy_app_msg.cateId;
							this.modelxy_app_msg_receive.catePath = this.modelxy_app_msg.catePath;
							this.modelxy_app_msg_receive.userId = new Guid(listItem.Value);
							this.modelxy_app_msg_receive.msg_title = this.modelxy_app_msg.msg_title;
							this.modelxy_app_msg_receive.msg_content = this.modelxy_app_msg.msg_content;
							this.modelxy_app_msg_receive.send_time = this.modelxy_app_msg.send_time;
							list2.Add(this.modelxy_app_msg_receive);
							this.modelxy_app_msg.receive_num = new int?(1);
							list.Add(this.modelxy_app_msg);
						}
					}
				}
				foreach (object obj2 in this.cboxParent.Items)
				{
					ListItem listItem2 = (ListItem)obj2;
					bool selected2 = listItem2.Selected;
					if (selected2)
					{
						this.Id = Guid.NewGuid();
						this.modelGuestBook = new ECB.PC.Model.ecb_GuestBook();
						this.modelGuestBook.ID = this.Id;
						this.modelGuestBook.ColumnId = base.modelAreaUser.ColumnID;
						this.modelGuestBook.ColumnPath = base.modelAreaUser.ColumnPath;
						this.modelGuestBook.SendUserId = new Guid(base.UserId);
						this.modelGuestBook.ReceiveUserId = new Guid(listItem2.Value);
						this.modelGuestBook.Content = StringHelper.FilterIllegalWords(this.txtContent.Text.Trim());
						this.modelGuestBook.SendTime = now;
						this.modelGuestBook.MsgType = 1;
						bool flag2 = this.bllGuestBook.Add(this.modelGuestBook);
						if (flag2)
						{
							string msg_content2 = "{\"content\":\"您有一条新的留言！\",\"url\":\"/htmls/app-list/guest-book.html\",\"pcUrl\":\"\"}";
							this.modelxy_app_msg = new ECB.PC.Model.xy_app_msg();
							this.modelxy_app_msg.id = Guid.NewGuid();
							this.modelxy_app_msg.cateId = "06";
							this.modelxy_app_msg.catePath = "06";
							this.modelxy_app_msg.businessId = this.Id.ToString();
							this.modelxy_app_msg.send_time = new DateTime?(DateTime.Now);
							this.modelxy_app_msg.send_userId = new Guid(base.UserId);
							this.modelxy_app_msg.msg_type = new int?(2);
							this.modelxy_app_msg.receive_type = new int?(2);
							this.modelxy_app_msg.msg_title = "发布留言";
							this.modelxy_app_msg.msg_content = msg_content2;
							this.modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();
							this.modelxy_app_msg_receive.msgId = this.modelxy_app_msg.id;
							this.modelxy_app_msg_receive.cateId = this.modelxy_app_msg.cateId;
							this.modelxy_app_msg_receive.catePath = this.modelxy_app_msg.catePath;
							this.modelxy_app_msg_receive.userId = new Guid(listItem2.Value);
							this.modelxy_app_msg_receive.msg_title = this.modelxy_app_msg.msg_title;
							this.modelxy_app_msg_receive.msg_content = this.modelxy_app_msg.msg_content;
							this.modelxy_app_msg_receive.send_time = this.modelxy_app_msg.send_time;
							list2.Add(this.modelxy_app_msg_receive);
							this.modelxy_app_msg.receive_num = new int?(1);
							list.Add(this.modelxy_app_msg);
						}
					}
				}
				foreach (object obj3 in this.cboxChildren.Items)
				{
					ListItem listItem3 = (ListItem)obj3;
					bool selected3 = listItem3.Selected;
					if (selected3)
					{
						this.Id = Guid.NewGuid();
						this.modelGuestBook = new ECB.PC.Model.ecb_GuestBook();
						this.modelGuestBook.ID = this.Id;
						this.modelGuestBook.ColumnId = base.modelAreaUser.ColumnID;
						this.modelGuestBook.ColumnPath = base.modelAreaUser.ColumnPath;
						this.modelGuestBook.SendUserId = new Guid(base.UserId);
						this.modelGuestBook.ReceiveUserId = new Guid(listItem3.Value);
						this.modelGuestBook.Content = StringHelper.FilterIllegalWords(this.txtContent.Text.Trim());
						this.modelGuestBook.SendTime = now;
						this.modelGuestBook.MsgType = 1;
						bool flag3 = this.bllGuestBook.Add(this.modelGuestBook);
						if (flag3)
						{
							string msg_content3 = "{\"content\":\"您有一条新的留言！\",\"url\":\"/htmls/app-list/guest-book.html\",\"pcUrl\":\"\"}";
							this.modelxy_app_msg = new ECB.PC.Model.xy_app_msg();
							this.modelxy_app_msg.id = Guid.NewGuid();
							this.modelxy_app_msg.cateId = "06";
							this.modelxy_app_msg.catePath = "06";
							this.modelxy_app_msg.businessId = this.Id.ToString();
							this.modelxy_app_msg.send_time = new DateTime?(DateTime.Now);
							this.modelxy_app_msg.send_userId = new Guid(base.UserId);
							this.modelxy_app_msg.msg_type = new int?(2);
							this.modelxy_app_msg.receive_type = new int?(2);
							this.modelxy_app_msg.msg_title = "发布留言";
							this.modelxy_app_msg.msg_content = msg_content3;
							this.modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();
							this.modelxy_app_msg_receive.msgId = this.modelxy_app_msg.id;
							this.modelxy_app_msg_receive.cateId = this.modelxy_app_msg.cateId;
							this.modelxy_app_msg_receive.catePath = this.modelxy_app_msg.catePath;
							this.modelxy_app_msg_receive.userId = new Guid(listItem3.Value);
							this.modelxy_app_msg_receive.msg_title = this.modelxy_app_msg.msg_title;
							this.modelxy_app_msg_receive.msg_content = this.modelxy_app_msg.msg_content;
							this.modelxy_app_msg_receive.send_time = this.modelxy_app_msg.send_time;
							list2.Add(this.modelxy_app_msg_receive);
							this.modelxy_app_msg.receive_num = new int?(1);
							list.Add(this.modelxy_app_msg);
						}
					}
				}
				string value = this.hidStudent.Value;
				bool flag4 = !string.IsNullOrEmpty(value) && value != "0";
				if (flag4)
				{
					foreach (string g in value.Split(new char[]
					{
						','
					}))
					{
						this.Id = Guid.NewGuid();
						this.modelGuestBook = new ECB.PC.Model.ecb_GuestBook();
						this.modelGuestBook.ID = this.Id;
						this.modelGuestBook.ColumnId = base.modelAreaUser.ColumnID;
						this.modelGuestBook.ColumnPath = base.modelAreaUser.ColumnPath;
						this.modelGuestBook.SendUserId = new Guid(base.UserId);
						this.modelGuestBook.ReceiveUserId = new Guid(g);
						this.modelGuestBook.Content = StringHelper.FilterIllegalWords(this.txtContent.Text.Trim());
						this.modelGuestBook.SendTime = now;
						this.modelGuestBook.MsgType = 1;
						bool flag5 = this.bllGuestBook.Add(this.modelGuestBook);
						if (flag5)
						{
							string msg_content4 = "{\"content\":\"您有一条新的留言！\",\"url\":\"/htmls/app-list/guest-book.html\",\"pcUrl\":\"\"}";
							this.modelxy_app_msg = new ECB.PC.Model.xy_app_msg();
							this.modelxy_app_msg.id = Guid.NewGuid();
							this.modelxy_app_msg.cateId = "06";
							this.modelxy_app_msg.catePath = "06";
							this.modelxy_app_msg.businessId = this.Id.ToString();
							this.modelxy_app_msg.send_time = new DateTime?(DateTime.Now);
							this.modelxy_app_msg.send_userId = new Guid(base.UserId);
							this.modelxy_app_msg.msg_type = new int?(2);
							this.modelxy_app_msg.receive_type = new int?(2);
							this.modelxy_app_msg.msg_title = "发布留言";
							this.modelxy_app_msg.msg_content = msg_content4;
							this.modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();
							this.modelxy_app_msg_receive.msgId = this.modelxy_app_msg.id;
							this.modelxy_app_msg_receive.cateId = this.modelxy_app_msg.cateId;
							this.modelxy_app_msg_receive.catePath = this.modelxy_app_msg.catePath;
							this.modelxy_app_msg_receive.userId = new Guid(g);
							this.modelxy_app_msg_receive.msg_title = this.modelxy_app_msg.msg_title;
							this.modelxy_app_msg_receive.msg_content = this.modelxy_app_msg.msg_content;
							this.modelxy_app_msg_receive.send_time = this.modelxy_app_msg.send_time;
							list2.Add(this.modelxy_app_msg_receive);
							this.modelxy_app_msg.receive_num = new int?(1);
							list.Add(this.modelxy_app_msg);
						}
					}
				}
				bool flag6 = this.bllxy_app_msg_receive.Addappmsg(list, list2);
				if (flag6)
				{
					MessageBox.ResponseScript(this, "showMessage('true','发布成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','发布失败！',0)");
				}
			}
			catch (Exception)
			{
				MessageBox.ResponseScript(this, "showMessage('false','发布失败！',0)");
			}
		}

		// Token: 0x0400022D RID: 557
		public string AdminRoleLevel = "";

		// Token: 0x0400022E RID: 558
		private ECB.PC.BLL.JC_Subjects bllSubject = new ECB.PC.BLL.JC_Subjects();

		// Token: 0x0400022F RID: 559
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000230 RID: 560
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000231 RID: 561
		private ECB.PC.BLL.ecb_GuestBook bllGuestBook = new ECB.PC.BLL.ecb_GuestBook();

		// Token: 0x04000232 RID: 562
		private ECB.PC.Model.ecb_GuestBook modelGuestBook = new ECB.PC.Model.ecb_GuestBook();

		// Token: 0x04000233 RID: 563
		public Guid Id = Guid.Empty;

		// Token: 0x04000234 RID: 564
		private ECB.PC.Model.xy_app_msg modelxy_app_msg = new ECB.PC.Model.xy_app_msg();

		// Token: 0x04000235 RID: 565
		private ECB.PC.BLL.xy_app_msg bllxy_app_msg = new ECB.PC.BLL.xy_app_msg();

		// Token: 0x04000236 RID: 566
		private ECB.PC.Model.xy_app_msg_receive modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();

		// Token: 0x04000237 RID: 567
		private ECB.PC.BLL.xy_app_msg_receive bllxy_app_msg_receive = new ECB.PC.BLL.xy_app_msg_receive();

		// Token: 0x04000238 RID: 568
		private ECB.PC.Model.xy_app_msg_cate modelxy_app_msg_cate = new ECB.PC.Model.xy_app_msg_cate();

		// Token: 0x04000239 RID: 569
		private ECB.PC.BLL.xy_app_msg_cate bllxy_app_msg_cate = new ECB.PC.BLL.xy_app_msg_cate();

		// Token: 0x0400023A RID: 570
		public string Guest = "";

		// Token: 0x0400023B RID: 571
		public int TimeSpan = 0;

		// Token: 0x0400023C RID: 572
		protected HtmlForm form1;

		// Token: 0x0400023D RID: 573
		protected CheckBoxList cboxTeacher;

		// Token: 0x0400023E RID: 574
		protected HiddenField hidTeacher;

		// Token: 0x0400023F RID: 575
		protected CheckBoxList cboxParent;

		// Token: 0x04000240 RID: 576
		protected HiddenField hidParent;

		// Token: 0x04000241 RID: 577
		protected TextBox txtStudent;

		// Token: 0x04000242 RID: 578
		protected HiddenField hidStudent;

		// Token: 0x04000243 RID: 579
		protected CheckBoxList cboxChildren;

		// Token: 0x04000244 RID: 580
		protected HiddenField hidChildren;

		// Token: 0x04000245 RID: 581
		protected Label lblSend;

		// Token: 0x04000246 RID: 582
		protected Label lblReceive;

		// Token: 0x04000247 RID: 583
		protected Label lblSendTime;

		// Token: 0x04000248 RID: 584
		protected TextBox txtContent;

		// Token: 0x04000249 RID: 585
		protected HtmlGenericControl playeramr;

		// Token: 0x0400024A RID: 586
		protected Button btnSubmit;
	}
}
