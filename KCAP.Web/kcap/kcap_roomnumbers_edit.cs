using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using KCAP.BLL;
using KCAP.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace KCAP.Web.kcap
{
	// Token: 0x0200000E RID: 14
	public class kcap_roomnumbers_edit : Page
	{
		// Token: 0x0600003A RID: 58 RVA: 0x00006F3C File Offset: 0x0000513C
		protected void Page_Load(object sender, EventArgs e)
		{
			AdminCommonJC adminCommonJC = new AdminCommonJC();
			if (!adminCommonJC.User.Identity.IsAuthenticated)
			{
				base.Server.Transfer("/error.aspx?id=-1");
			}
			else
			{
				Guid.TryParse(base.Request.QueryString["examid"], out this.examId);
				Guid.TryParse(base.Request.QueryString["roomnumbersid"], out this.roomnumbersid);
				if (!base.IsPostBack)
				{
					this.BindData();
				}
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00006FD0 File Offset: 0x000051D0
		private void BindData()
		{
			KCAP.Model.kcap_room_numbers model = this.bllRoomnumbers.GetModel(this.roomnumbersid);
			if (model != null)
			{
				this.ddlRoom.DataSource = new KCAP.BLL.kcap_rooms().GetList(0, "ColumnId=" + model.ColumnId, "Sort");
				this.ddlRoom.DataTextField = "Name";
				this.ddlRoom.DataValueField = "Id";
				this.ddlRoom.DataBind();
				this.txtNumber.Text = model.Number;
				this.txtSort.Text = model.Sort.ToString();
				this.ddlRoom.SelectedValue = model.RoomId.ToString();
			}
			else
			{
				KCAP.Model.kcap_exam model2 = new KCAP.BLL.kcap_exam().GetModel(this.examId);
				if (model2 != null)
				{
					this.ddlRoom.DataSource = new KCAP.BLL.kcap_rooms().GetList(0, "ColumnId=" + model2.ColumnId, "Sort");
					this.ddlRoom.DataTextField = "Name";
					this.ddlRoom.DataValueField = "Id";
					this.ddlRoom.DataBind();
				}
			}
			this.ddlRoom.Items.Insert(0, new ListItem("==选择班级==", ""));
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00007150 File Offset: 0x00005350
		protected void btnSave_Click(object sender, EventArgs e)
		{
			KCAP.Model.kcap_exam model = new KCAP.BLL.kcap_exam().GetModel(this.examId);
			if (model == null)
			{
				throw new Exception("考试不存在！");
			}
			KCAP.Model.kcap_room_numbers kcap_room_numbers = this.bllRoomnumbers.GetModel(this.roomnumbersid);
			if (kcap_room_numbers == null)
			{
				if (this.bllRoomnumbers.GetRecordCount(string.Concat(new object[]
				{
					"ExamId='",
					model.Id,
					"'AND RoomId='",
					this.ddlRoom.SelectedValue,
					"'"
				})) > 0)
				{
					MessageBox.ResponseScript(this, "parent.layer.alert('其它考场已存在该班级!',{title:'提示',icon:5});");
					return;
				}
				kcap_room_numbers = new KCAP.Model.kcap_room_numbers();
				kcap_room_numbers.ColumnId = model.ColumnId;
				kcap_room_numbers.Columnpath = model.Columnpath;
				kcap_room_numbers.ExamId = model.Id;
				kcap_room_numbers.Number = this.txtNumber.Text.Trim();
				kcap_room_numbers.RoomId = new Guid(this.ddlRoom.SelectedValue);
				kcap_room_numbers.Sort = new int?(int.Parse(this.txtSort.Text));
				this.bllRoomnumbers.Add(kcap_room_numbers);
			}
			else
			{
				if (this.bllRoomnumbers.GetRecordCount(string.Concat(new object[]
				{
					"ExamId='",
					model.Id,
					"'AND Id!='",
					kcap_room_numbers.Id,
					"'AND RoomId='",
					this.ddlRoom.SelectedValue,
					"'"
				})) > 0)
				{
					MessageBox.ResponseScript(this, "parent.layer.alert('其它考场已存在该班级!',{title:'提示',icon:5});");
					return;
				}
				kcap_room_numbers.Number = this.txtNumber.Text.Trim();
				kcap_room_numbers.RoomId = new Guid(this.ddlRoom.SelectedValue);
				kcap_room_numbers.Sort = new int?(int.Parse(this.txtSort.Text));
				this.bllRoomnumbers.Update(kcap_room_numbers);
			}
			MessageBox.ResponseScript(this, "Close();");
		}

		// Token: 0x04000076 RID: 118
		private KCAP.BLL.kcap_room_numbers bllRoomnumbers = new KCAP.BLL.kcap_room_numbers();

		// Token: 0x04000077 RID: 119
		private Guid examId = Guid.Empty;

		// Token: 0x04000078 RID: 120
		private Guid roomnumbersid = Guid.Empty;

		// Token: 0x04000079 RID: 121
		protected HtmlForm form1;

		// Token: 0x0400007A RID: 122
		protected TextBox txtNumber;

		// Token: 0x0400007B RID: 123
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x0400007C RID: 124
		protected DropDownList ddlRoom;

		// Token: 0x0400007D RID: 125
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x0400007E RID: 126
		protected TextBox txtSort;

		// Token: 0x0400007F RID: 127
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04000080 RID: 128
		protected RegularExpressionValidator RegularExpressionValidator2;

		// Token: 0x04000081 RID: 129
		protected Button btnSave;
	}
}
