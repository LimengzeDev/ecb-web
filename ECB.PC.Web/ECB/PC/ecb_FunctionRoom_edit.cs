using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000021 RID: 33
	public class ecb_FunctionRoom_edit : AdminCommonJC
	{
		// Token: 0x060000AA RID: 170 RVA: 0x0000EE48 File Offset: 0x0000D048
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
				this.Bind();
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000EEB0 File Offset: 0x0000D0B0
		public void Bind()
		{
			this.modelRoom = this.bllRoom.GetModel(this.Id);
			bool flag = this.modelRoom != null;
			if (flag)
			{
				this.txtRoomName.Text = this.modelRoom.RoomName;
				this.txtRoomAddress.Text = this.modelRoom.RoomAddress;
				StringBuilder stringBuilder = new StringBuilder("[");
				bool flag2 = this.modelRoom.ImgUrl.Contains("|");
				if (flag2)
				{
					string[] array = this.modelRoom.ImgUrl.Split(new char[]
					{
						'|'
					});
					foreach (string text in array)
					{
						stringBuilder.Append(string.Concat(new string[]
						{
							"{\"Path\":\"",
							text,
							"\",\"Name\":\"",
							Regex.Split(text, "//", RegexOptions.IgnoreCase)[0],
							"\"},"
						}));
						this.ImgName = this.ImgName + Regex.Split(text, "//", RegexOptions.IgnoreCase)[0].ToString() + "|";
					}
				}
				else
				{
					bool flag3 = !string.IsNullOrEmpty(this.modelRoom.ImgUrl);
					if (flag3)
					{
						stringBuilder.Append(string.Concat(new string[]
						{
							"{\"Path\":\"",
							this.modelRoom.ImgUrl,
							"\",\"Name\":\"",
							Regex.Split(this.modelRoom.ImgUrl, "//", RegexOptions.IgnoreCase)[0],
							"\"},"
						}));
						this.ImgName = this.ImgName + Regex.Split(this.modelRoom.ImgUrl, "//", RegexOptions.IgnoreCase)[0].ToString() + "|";
					}
				}
				bool flag4 = this.ImgName.Length > 0;
				if (flag4)
				{
					this.ImgName.Substring(0, this.ImgName.Length - 1);
					stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
				}
				stringBuilder.Append("]");
				base.ClientScript.RegisterStartupScript(base.GetType(), "uploadFile_List", "<script>$.uploadFile_List=JSON.parse('" + stringBuilder.ToString() + "');</script>");
				this.trlx.Style.Add("display", "none");
			}
			else
			{
				DataTable dataSource = new ECB.PC.BLL.ecb_place().GetList(" ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "' and CategoryCode='02' order by Name").Tables[0];
				this.ddlPlace.DataSource = dataSource;
				this.ddlPlace.DataValueField = "Id";
				this.ddlPlace.DataTextField = "Name";
				this.ddlPlace.DataBind();
				this.ddlPlace.Items.Insert(0, new ListItem("自定义", "-1"));
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000F1CC File Offset: 0x0000D3CC
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			ECB.PC.BLL.ecb_FunctionRoom ecb_FunctionRoom = this.bllRoom;
			string[] array = new string[7];
			array[0] = "ID !='";
			int num = 1;
			Guid id = this.Id;
			array[num] = id.ToString();
			array[2] = "' AND RoomName='";
			array[3] = this.txtRoomName.Text;
			array[4] = "' AND ColumnId='";
			array[5] = base.modelAreaUser.ColumnID.ToString();
			array[6] = "'";
			bool flag = ecb_FunctionRoom.GetRecordCount(string.Concat(array)) <= 0;
			if (flag)
			{
				string text = "";
				List<FileName> list = new JavaScriptSerializer().Deserialize<List<FileName>>(this.hidUploadFile.Value);
				bool flag2 = list != null && list.Count > 0;
				if (flag2)
				{
					foreach (FileName fileName in list)
					{
						text = text + fileName.Path + "|";
					}
					bool flag3 = text.Length > 0;
					if (flag3)
					{
						text = text.Substring(0, text.Length - 1);
					}
				}
				this.modelRoom = this.bllRoom.GetModel(this.Id);
				bool flag4 = this.modelRoom != null;
				if (flag4)
				{
					this.modelRoom.RoomName = StringHelper.FilterIllegalWords(this.txtRoomName.Text);
					this.modelRoom.RoomAddress = StringHelper.FilterIllegalWords(this.txtRoomAddress.Text);
					this.modelRoom.ImgUrl = text;
					bool flag5 = this.bllRoom.Update(this.modelRoom);
					if (flag5)
					{
						MessageBox.ResponseScript(this, "showMessage('true','编辑成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','编辑失败！',0)");
					}
				}
				else
				{
					bool isAddPlace = false;
					this.modelRoom = new ECB.PC.Model.ecb_FunctionRoom();
					bool flag6 = this.ddlPlace.SelectedValue != "-1";
					if (flag6)
					{
						ECB.PC.Model.ecb_place model = new ECB.PC.BLL.ecb_place().GetModel(new Guid(this.ddlPlace.SelectedValue));
						bool flag7 = model != null;
						if (flag7)
						{
							this.modelRoom.RoomName = model.Name;
							this.modelRoom.RoomAddress = model.Location;
							this.modelRoom.PlaceId = model.Id;
						}
					}
					else
					{
						this.modelRoom.RoomName = StringHelper.FilterIllegalWords(this.txtRoomName.Text);
						this.modelRoom.RoomAddress = StringHelper.FilterIllegalWords(this.txtRoomAddress.Text);
						this.modelRoom.PlaceId = Guid.NewGuid();
						isAddPlace = true;
					}
					this.modelRoom.ImgUrl = text;
					this.modelRoom.ColumnId = base.modelAreaUser.ColumnID;
					this.modelRoom.ColumnPath = base.modelAreaUser.ColumnPath;
					bool flag8 = this.bllRoom.Add(this.modelRoom, isAddPlace);
					if (flag8)
					{
						MessageBox.ResponseScript(this, "showMessage('true','新增成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','新增失败！',0)");
					}
				}
			}
			else
			{
				MessageBox.ResponseScript(this, "showMessage('false','" + this.txtRoomName.Text + "已经存在！',0)");
			}
		}

		// Token: 0x040001C1 RID: 449
		private ECB.PC.BLL.ecb_FunctionRoom bllRoom = new ECB.PC.BLL.ecb_FunctionRoom();

		// Token: 0x040001C2 RID: 450
		private ECB.PC.Model.ecb_FunctionRoom modelRoom = new ECB.PC.Model.ecb_FunctionRoom();

		// Token: 0x040001C3 RID: 451
		public Guid Id = Guid.Empty;

		// Token: 0x040001C4 RID: 452
		public string ImgName = "";

		// Token: 0x040001C5 RID: 453
		protected HtmlForm form1;

		// Token: 0x040001C6 RID: 454
		protected HtmlTableRow trlx;

		// Token: 0x040001C7 RID: 455
		protected DropDownList ddlPlace;

		// Token: 0x040001C8 RID: 456
		protected TextBox txtRoomName;

		// Token: 0x040001C9 RID: 457
		protected TextBox txtRoomAddress;

		// Token: 0x040001CA RID: 458
		protected HiddenField hidUploadFile;

		// Token: 0x040001CB RID: 459
		protected Button btnSubmit;
	}
}
