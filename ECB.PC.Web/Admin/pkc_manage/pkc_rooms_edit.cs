using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.Admin.pkc_manage
{
	// Token: 0x020000B7 RID: 183
	public class pkc_rooms_edit : AdminCommonJC
	{
		// Token: 0x060004FD RID: 1277 RVA: 0x00070724 File Offset: 0x0006E924
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = base.Request.QueryString["id"] != null;
			if (flag)
			{
				this.id = base.Request.QueryString["id"].ToString();
			}
			bool flag2 = base.Request.QueryString["testid"] != "";
			if (flag2)
			{
				this._testid = base.Request.QueryString["testid"].ToString();
			}
			else
			{
				this._testid = "00000000-0000-0000-0000-000000000000";
				this.tp = true;
			}
			bool flag3 = !this.Page.IsPostBack;
			if (flag3)
			{
				this.DefaultDataBound();
			}
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x000707E6 File Offset: 0x0006E9E6
		protected void btnBack_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("pkc_tests_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00070814 File Offset: 0x0006EA14
		private void DefaultDataBound()
		{
			bool flag = this.tp;
			if (flag)
			{
				this.pnlRoomNum.Visible = false;
			}
			bool flag2 = this.id != "" && this.id != null;
			if (flag2)
			{
				this.modelrooms = this.bllrooms.GetModel(new Guid(this.id));
				bool flag3 = this.modelrooms != null;
				if (flag3)
				{
					this.txtRoomTitle.Value = this.modelrooms.RoomTitle;
					this.txtRoomNum.Value = this.modelrooms.RoomNum.ToString();
					this.txtRoomLocation.Value = this.modelrooms.RoomLocation;
					this.sltRoomType.Value = this.modelrooms.RoomType.ToString();
					this.txtRoomLayout.Value = this.modelrooms.RoomLayout;
					this.ckbIsEnabled.Checked = this.modelrooms.IsEnabled;
					this.txtRoomCapacity.Value = this.modelrooms.RoomCapacity.ToString();
					this.txtRemark.Text = this.modelrooms.RoomInstruction;
				}
			}
			bool flag4 = !string.IsNullOrEmpty(this._testid);
			if (flag4)
			{
				this.modeltests = this.blltests.GetModel(new Guid(this._testid));
				bool flag5 = this.modeltests != null;
				if (flag5)
				{
					ECB.PC.BLL.JC_ClassInfos jc_ClassInfos = new ECB.PC.BLL.JC_ClassInfos();
					DataSet list = jc_ClassInfos.GetList("GradeId='" + this.modeltests.GradeId.ToString() + "'");
					GetRecordByPageOrder.BindDropDownList(this.ddlClass, list.Tables[0], "", "ClassName", "ID", "请选择", "");
					bool flag6 = this.modelrooms != null;
					if (flag6)
					{
						this.ddlClass.SelectedValue = this.modelrooms.ClassId.ToString();
					}
				}
			}
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00070A60 File Offset: 0x0006EC60
		protected bool isNumberic(string message)
		{
			Regex regex = new Regex("^\\d+$");
			return regex.IsMatch(message);
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00070A90 File Offset: 0x0006EC90
		protected void btnAddRoom_Click(object sender, EventArgs e)
		{
			string text = "add";
			bool flag = this.id != "" && this.id != null;
			if (flag)
			{
				text = "edit";
				this.modelrooms = this.bllrooms.GetModel(new Guid(this.id));
			}
			else
			{
				this.modelrooms = new YunEdu.Model.PKC_Rooms();
			}
			string roomTitle = StringHelper.FilterIllegalWords(this.txtRoomTitle.Value);
			string value = this.txtRoomNum.Value;
			string roomLocation = StringHelper.FilterIllegalWords(this.txtRoomLocation.Value);
			string value2 = this.sltRoomType.Value;
			string value3 = this.txtRoomLayout.Value;
			string value4 = this.txtRoomCapacity.Value;
			string roomInstruction = StringHelper.FilterIllegalWords(this.txtRemark.Text);
			Guid empty = Guid.Empty;
			bool flag2 = !this.tp;
			if (flag2)
			{
				bool flag3 = this.isNumberic(value);
				bool flag4 = !flag3;
				if (flag4)
				{
					MessageBox.Show(this, "考场号不能为空，且必须为纯数字");
					return;
				}
			}
			string[] array = value3.Split(new char[]
			{
				'|'
			});
			for (int i = 0; i < array.Length; i++)
			{
				int num;
				bool flag5 = int.TryParse(array[i], out num);
				if (!flag5)
				{
					MessageBox.Show(this, "请输入正确的格式和数字！");
					return;
				}
				bool flag6 = int.Parse(array[i]) <= 20;
				if (!flag6)
				{
					MessageBox.Show(this, "每列长度不可以超过20个人！请重新输入");
					return;
				}
			}
			bool flag7 = value2.Equals("1");
			if (flag7)
			{
				for (int j = 0; j < array.Length; j++)
				{
					bool flag8 = array[0].Equals(array[j]);
					if (!flag8)
					{
						MessageBox.Show(this, "考场类型要与考场布局相匹配，考场类型为S的必须列数相等！");
						return;
					}
				}
			}
			bool flag9 = !string.IsNullOrEmpty(this.ddlClass.SelectedValue);
			if (flag9)
			{
				string text2 = string.Concat(new string[]
				{
					"TestId='",
					this._testid,
					"' and ClassId='",
					this.ddlClass.SelectedValue,
					"'"
				});
				bool flag10 = !text.Equals("add");
				if (flag10)
				{
					text2 = text2 + " and RoomId<>'" + this.modelrooms.RoomId.ToString() + "'";
				}
				bool flag11 = this.bllrooms.GetRecordCount(text2) > 0;
				if (flag11)
				{
					MessageBox.Show(this, "当前班级已经做过关联，请重新选择！");
					return;
				}
				empty = new Guid(this.ddlClass.SelectedValue);
			}
			this.modelrooms.RoomTitle = roomTitle;
			bool flag12 = !this.tp;
			if (flag12)
			{
				this.modelrooms.RoomNum = new int?(int.Parse(value));
				this.modeltests = this.blltests.GetModel(new Guid(this._testid));
				this.modelrooms.SchoolYear = this.modeltests.SchoolYear;
			}
			this.modelrooms.RoomLocation = roomLocation;
			this.modelrooms.RoomType = new int?(int.Parse(value2));
			this.modelrooms.RoomLayout = value3;
			this.modelrooms.CreateDate = new DateTime?(DateTime.Now);
			this.modelrooms.IsEnabled = this.ckbIsEnabled.Checked;
			this.modelrooms.ClassId = empty;
			this.modelrooms.RoomCapacity = new int?(int.Parse(value4));
			this.modelrooms.RoomInstruction = roomInstruction;
			int num2 = 0;
			string[] array2 = value3.Split(new char[]
			{
				'|'
			});
			int[] array3 = new int[array2.Length];
			for (int k = 0; k < array2.Length; k++)
			{
				array3[k] = Convert.ToInt32(array2[k]);
			}
			for (int l = 0; l < array3.Length; l++)
			{
				num2 += array3[l];
			}
			int num3 = num2;
			int? roomCapacity = this.modelrooms.RoomCapacity;
			bool flag13 = num3 <= roomCapacity.GetValueOrDefault() & roomCapacity != null;
			if (flag13)
			{
				int count = GetRecordByPageOrder.GetCount("PKC_Rooms", string.Concat(new string[]
				{
					"TestId='",
					this._testid,
					"' and RoomNum='",
					value,
					"'"
				}), null);
				bool flag14 = count == 0;
				if (flag14)
				{
					bool flag15 = text.Equals("add");
					if (flag15)
					{
						bool flag16 = this._testid != null;
						if (flag16)
						{
							this.modelrooms.TestId = new Guid(this._testid);
						}
						this.modelrooms.SchoolId = new int?(base.modelAreaUser.ColumnID);
						this.modelrooms.SchoolPath = base.modelAreaUser.ColumnPath;
						bool flag17 = this.bllrooms.Add(this.modelrooms);
						if (flag17)
						{
							MessageBox.Show(this, "添加成功!");
							this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg1", "<script>Reload();</script>");
						}
					}
					else
					{
						bool flag18 = this.bllrooms.Update(this.modelrooms);
						if (flag18)
						{
							MessageBox.Show(this, "编辑成功!");
							this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>Reload();</script>");
						}
					}
				}
				else
				{
					string a = GetRecordByPageOrder.GetModelField("PKC_Rooms", "RoomId", string.Concat(new string[]
					{
						"TestId='",
						this._testid,
						"' and RoomNum='",
						value,
						"'"
					})).ToString();
					bool flag19 = text.Equals("edit") && a == this.id;
					if (flag19)
					{
						bool flag20 = this.bllrooms.Update(this.modelrooms);
						if (flag20)
						{
							MessageBox.Show(this, "编辑成功!");
							this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>Reload();</script>");
						}
					}
					else
					{
						MessageBox.Show(this, "此考场号已存在，请确保考场号不重复!");
					}
				}
			}
			else
			{
				MessageBox.Show(this, "考场布局编排的人数大于考场容量!");
			}
		}

		// Token: 0x04000A11 RID: 2577
		private YunEdu.BLL.PKC_Rooms bllrooms = new YunEdu.BLL.PKC_Rooms();

		// Token: 0x04000A12 RID: 2578
		private YunEdu.Model.PKC_Rooms modelrooms = new YunEdu.Model.PKC_Rooms();

		// Token: 0x04000A13 RID: 2579
		private YunEdu.BLL.PKC_Tests blltests = new YunEdu.BLL.PKC_Tests();

		// Token: 0x04000A14 RID: 2580
		private YunEdu.Model.PKC_Tests modeltests = new YunEdu.Model.PKC_Tests();

		// Token: 0x04000A15 RID: 2581
		private string id = "";

		// Token: 0x04000A16 RID: 2582
		private string _testid = "";

		// Token: 0x04000A17 RID: 2583
		private bool tp = false;

		// Token: 0x04000A18 RID: 2584
		protected HtmlForm form1;

		// Token: 0x04000A19 RID: 2585
		protected HtmlInputText txtRoomTitle;

		// Token: 0x04000A1A RID: 2586
		protected Panel pnlRoomNum;

		// Token: 0x04000A1B RID: 2587
		protected HtmlInputText txtRoomNum;

		// Token: 0x04000A1C RID: 2588
		protected HtmlInputCheckBox ckbIsEnabled;

		// Token: 0x04000A1D RID: 2589
		protected DropDownList ddlClass;

		// Token: 0x04000A1E RID: 2590
		protected HtmlInputText txtRoomLocation;

		// Token: 0x04000A1F RID: 2591
		protected HtmlSelect sltRoomType;

		// Token: 0x04000A20 RID: 2592
		protected HtmlInputText txtRoomLayout;

		// Token: 0x04000A21 RID: 2593
		protected HtmlInputText txtRoomCapacity;

		// Token: 0x04000A22 RID: 2594
		protected TextBox txtRemark;

		// Token: 0x04000A23 RID: 2595
		protected Button btnAdd;
	}
}
