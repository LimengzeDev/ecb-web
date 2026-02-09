using System;
using System.Collections;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NPOI.HSSF.UserModel;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.Admin.pkc_manage
{
	// Token: 0x020000B6 RID: 182
	public class pkc_roomsselect_list : AdminCommonJC
	{
		// Token: 0x060004ED RID: 1261 RVA: 0x0006F228 File Offset: 0x0006D428
		protected void Page_Load(object sender, EventArgs e)
		{
			this.strid = "00000000-0000-0000-0000-000000000000";
			bool flag = base.Request.QueryString["id"] != null;
			if (flag)
			{
				this.tp = base.Request.QueryString["tp"].ToString();
				this.id = base.Request.QueryString["id"].ToString();
				this.testid = this.id;
			}
			else
			{
				this.tp = "all";
				this.id = "00000000-0000-0000-0000-000000000000";
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				bool flag3 = base.Request.QueryString["id"] != null;
				if (flag3)
				{
					string text = this.tp;
					string a = text;
					if (!(a == "test"))
					{
						if (a == "select")
						{
							this.testid = this.id;
							this.BindData();
						}
					}
					else
					{
						this.strid = this.id;
						this.InitControls();
						this.BindData();
					}
				}
				else
				{
					this.tp = "all";
					this.id = "00000000-0000-0000-0000-000000000000";
					this.strid = this.id;
					this.InitControls();
					this.BindData();
				}
			}
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x0006F384 File Offset: 0x0006D584
		private void InitControls()
		{
			GetRecordByPageOrder.BindColumnList("PKC_Rooms", "RoomId,RoomNum", "RoomNum", "RoomId", "TestId='" + this.strid + "'", "RoomNum asc", this.ddlRoomNum, "0", true, "考场号");
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0006F3D8 File Offset: 0x0006D5D8
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = string.Empty;
			string text2 = string.Empty;
			text = base.modelAreaUser.ColumnID.ToString();
			text2 = base.modelAreaUser.ColumnPath;
			stringBuilder.Append(string.Concat(new string[]
			{
				"(SchoolId=",
				text,
				" or SchoolPath like '",
				text2,
				"|%')"
			}));
			bool flag = !string.IsNullOrEmpty(this.ddlRoomNum.SelectedValue) && !this.ddlRoomNum.SelectedValue.ToString().Equals("0");
			if (flag)
			{
				bool flag2 = stringBuilder.Length > 0;
				if (flag2)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append(" a.RoomId='" + this.ddlRoomNum.SelectedValue.ToString() + "'");
			}
			bool flag3 = !string.IsNullOrEmpty(this.ddltype.SelectedValue) && !this.ddltype.SelectedValue.ToString().Equals("0");
			if (flag3)
			{
				bool flag4 = stringBuilder.Length > 0;
				if (flag4)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append(" a.Roomtype='" + this.ddltype.SelectedValue.ToString() + "'");
			}
			stringBuilder.Append(" and a.TestId='" + this.strid + "'");
			bool flag5 = !string.IsNullOrEmpty(this.dorpShowSize.SelectedValue) && !this.dorpShowSize.SelectedValue.ToString().Equals("0");
			if (flag5)
			{
				this.AspNetPager1.PageSize = int.Parse(this.dorpShowSize.SelectedValue);
			}
			bool flag6 = !string.IsNullOrEmpty(this.dropType.SelectedValue) && !this.dropType.SelectedValue.ToString().Equals("0");
			if (flag6)
			{
				bool flag7 = stringBuilder.Length > 0;
				if (flag7)
				{
					stringBuilder.Append(" and ");
				}
				string text3 = StringPlus.Filter(this.inputName.Text, "html");
				string selectedValue = this.dropType.SelectedValue;
				string a = selectedValue;
				if (!(a == "1"))
				{
					if (a == "2")
					{
						stringBuilder.Append("RoomLocation like '%" + this.inputName.Text + "%'");
					}
				}
				else
				{
					stringBuilder.Append("RoomTitle like '%" + this.inputName.Text + "%'");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0006F6AC File Offset: 0x0006D8AC
		private void BindData()
		{
			this.AspNetPager1.CustomInfoHTML = string.Concat(new string[]
			{
				"共有<font color=red>",
				this.AspNetPager1.RecordCount.ToString(),
				"</font>条记录,当前第<font color=red>",
				this.AspNetPager1.CurrentPageIndex.ToString(),
				"/",
				this.AspNetPager1.PageCount.ToString(),
				"</font>页,每页<font color=red>",
				this.AspNetPager1.PageSize.ToString(),
				"</font>条记录"
			});
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("PKC_Rooms a left join PKC_Tests b on a.TestId=b.TestId", where, null);
			DataSet list = GetRecordByPageOrder.GetList("PKC_Rooms a left join PKC_Tests b on a.TestId=b.TestId left join BM_Areas c on a.SchoolId=c.ColumnID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.TestTitle,c.AreaName", where, "RoomNum asc", null);
			string text = this.tp;
			string a = text;
			if (a == "select")
			{
				this.pnlSet.Visible = false;
				this.btnConfirm.Visible = true;
				this.pnlRoomLayout.Visible = false;
				this.gvRoomList.Columns[7].Visible = false;
				this.gvRoomList.Columns[8].Visible = false;
			}
			this.gvRoomList.DataSource = list;
			this.gvRoomList.DataBind();
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0006F82A File Offset: 0x0006DA2A
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0006F834 File Offset: 0x0006DA34
		protected void btnConfirm_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			foreach (object obj in this.gvRoomList.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				bool flag = checkBox != null;
				if (flag)
				{
					bool @checked = checkBox.Checked;
					if (@checked)
					{
						num2++;
						this.modelrooms2 = new YunEdu.Model.PKC_Rooms();
						this.modelrooms = this.bllrooms.GetModel(new Guid(this.gvRoomList.DataKeys[gridViewRow.RowIndex][0].ToString()));
						this.modelrooms2.RoomTitle = this.modelrooms.RoomTitle;
						this.modelrooms2.RoomNum = this.modelrooms.RoomNum;
						this.modelrooms2.RoomLocation = this.modelrooms.RoomLocation;
						this.modelrooms2.RoomType = this.modelrooms.RoomType;
						this.modelrooms2.RoomLayout = this.modelrooms.RoomLayout;
						this.modelrooms2.IsEnabled = this.modelrooms.IsEnabled;
						this.modelrooms2.RoomCapacity = this.modelrooms.RoomCapacity;
						this.modelrooms2.RoomInstruction = this.modelrooms.RoomInstruction;
						this.modelrooms2.TestId = new Guid(this.testid);
						this.modelrooms2.CreateDate = new DateTime?(DateTime.Now);
						this.modelrooms2.SchoolId = new int?(base.modelAreaUser.ColumnID);
						this.modelrooms2.SchoolPath = base.modelAreaUser.ColumnPath;
						this.bllrooms2.Add(this.modelrooms2);
					}
				}
			}
			bool flag2 = num2 == 0;
			if (flag2)
			{
				MessageBox.Show(this, "请选择要添加的记录！");
			}
			else
			{
				bool flag3 = num == 0;
				if (flag3)
				{
					MessageBox.Show(this, "添加成功！请为添加的考场设置考场号，考场号必须唯一！");
				}
				else
				{
					MessageBox.Show(this, "添加失败！");
				}
				this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>Reload();</script>");
			}
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0006F82A File Offset: 0x0006DA2A
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x0006FAB0 File Offset: 0x0006DCB0
		protected void btnRoomLayout_Click(object sender, EventArgs e)
		{
			string value = this.txtRoomLayout.Value;
			string value2 = this.sltRoomType.Value;
			string[] array = value.Split(new char[]
			{
				'|'
			});
			int i = 0;
			while (i < array.Length)
			{
				int num;
				bool flag = int.TryParse(array[i], out num);
				if (flag)
				{
					bool flag2 = int.Parse(array[i]) <= 10;
					if (flag2)
					{
						i++;
						continue;
					}
					MessageBox.Show(this, "每列长度不可以超过10个人！请重新输入");
				}
				else
				{
					MessageBox.Show(this, "请输入正确的格式和数字！");
				}
				return;
			}
			bool flag3 = value2.Equals("1");
			if (flag3)
			{
				for (int j = 0; j < array.Length; j++)
				{
					bool flag4 = array[0].Equals(array[j]);
					if (!flag4)
					{
						MessageBox.Show(this, "考场类型要与考场布局相匹配，考场类型为S的必须列数相等！");
						return;
					}
				}
			}
			int num2 = 0;
			int num3 = 0;
			foreach (object obj in this.gvRoomList.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				bool flag5 = checkBox != null;
				if (flag5)
				{
					bool @checked = checkBox.Checked;
					if (@checked)
					{
						num3++;
						this.modelrooms = this.bllrooms.GetModel(new Guid(this.gvRoomList.DataKeys[gridViewRow.RowIndex][0].ToString()));
						this.modelrooms.RoomType = new int?(int.Parse(value2));
						this.modelrooms.RoomLayout = this.txtRoomLayout.Value;
						this.bllrooms.Update(this.modelrooms);
					}
				}
			}
			bool flag6 = num3 == 0;
			if (flag6)
			{
				MessageBox.Show(this, "请选择要修改的记录！");
				return;
			}
			bool flag7 = num2 == 0;
			if (flag7)
			{
				MessageBox.Show(this, "修改成功！");
			}
			else
			{
				MessageBox.Show(this, "修改失败！");
			}
			this.BindData();
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0006FD0C File Offset: 0x0006DF0C
		protected void btnDelete_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			foreach (object obj in this.gvRoomList.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				bool flag = checkBox != null;
				if (flag)
				{
					bool @checked = checkBox.Checked;
					if (@checked)
					{
						num2++;
						bool flag2 = !this.bllrooms.Delete(new Guid(this.gvRoomList.DataKeys[gridViewRow.RowIndex][0].ToString()));
						if (flag2)
						{
							num++;
						}
					}
				}
			}
			bool flag3 = num2 == 0;
			if (flag3)
			{
				MessageBox.Show(this, "请选择要删除的记录！");
			}
			else
			{
				bool flag4 = num == 0;
				if (flag4)
				{
					MessageBox.Show(this, "删除成功！");
				}
				else
				{
					MessageBox.Show(this, "删除失败！");
				}
				this.BindData();
			}
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0006FE30 File Offset: 0x0006E030
		protected void btnImpotRooms_Click(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.fupScore.FileName.Length == 0;
				if (flag)
				{
					this.lblMessage.Text = "你没有选择导入的Excel文件！";
					return;
				}
				bool flag2 = Path.GetExtension(this.fupScore.FileName) != ".xls" && Path.GetExtension(this.fupScore.FileName) != ".xlsx";
				if (flag2)
				{
					this.lblMessage.Text = "请选择Excel格式“*.xls,*.xlsx”的文件！";
					return;
				}
				UpLoad upLoad = new UpLoad();
				UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fupScore, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
				DataTable excelData = this.GetExcelData(uploadFileInfo.RelativePath);
				this.ImportData(excelData);
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, "出现错误：" + ex.Message);
			}
			this.BindData();
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0006FF34 File Offset: 0x0006E134
		private DataTable GetExcelData(string fileName)
		{
			string path = base.Server.MapPath(fileName);
			HSSFWorkbook hssfworkbook;
			using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read))
			{
				hssfworkbook = new HSSFWorkbook(fileStream);
			}
			HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.GetSheetAt(0);
			IEnumerator rowEnumerator = hssfsheet.GetRowEnumerator();
			DataTable dataTable = new DataTable();
			bool flag = rowEnumerator.MoveNext();
			if (flag)
			{
				HSSFRow hssfrow = (HSSFRow)rowEnumerator.Current;
				for (int i = 0; i < (int)hssfrow.LastCellNum; i++)
				{
					HSSFCell hssfcell = (HSSFCell)hssfrow.GetCell(i);
					bool flag2 = hssfcell != null;
					if (flag2)
					{
						dataTable.Columns.Add(hssfcell.ToString().Trim());
					}
				}
				while (rowEnumerator.MoveNext())
				{
					object obj = rowEnumerator.Current;
					HSSFRow hssfrow2 = (HSSFRow)obj;
					DataRow dataRow = dataTable.NewRow();
					for (int j = 0; j < (int)hssfrow2.LastCellNum; j++)
					{
						HSSFCell hssfcell2 = (HSSFCell)hssfrow2.GetCell(j);
						bool flag3 = hssfcell2 != null;
						if (flag3)
						{
							dataRow[j] = hssfcell2.ToString().Trim();
						}
						else
						{
							dataRow[j] = null;
						}
					}
					dataTable.Rows.Add(dataRow);
				}
				return dataTable;
			}
			throw new Exception("无效格式");
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x000700B8 File Offset: 0x0006E2B8
		private void ImportData(DataTable dt)
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				bool flag = !this.CheckExcel(dt);
				if (flag)
				{
					MessageBox.Show(this, "导入失败！");
				}
				else
				{
					int num = 0;
					for (int i = 0; i < dt.Rows.Count; i++)
					{
						bool flag2 = !string.IsNullOrEmpty(dt.Rows[i]["考场名称"].ToString());
						if (flag2)
						{
							int num2 = 0;
							string[] array = dt.Rows[i]["考场布局"].ToString().Split(new char[]
							{
								'|'
							});
							int[] array2 = new int[array.Length];
							for (int j = 0; j < array.Length; j++)
							{
								array2[j] = Convert.ToInt32(array[j]);
							}
							for (int k = 0; k < array2.Length; k++)
							{
								num2 += array2[k];
							}
							bool flag3 = num2 <= int.Parse(dt.Rows[i]["考场容量"].ToString());
							if (flag3)
							{
								int count = GetRecordByPageOrder.GetCount("PKC_Rooms", string.Concat(new string[]
								{
									"TestId='",
									this.id,
									"' and RoomNum='",
									dt.Rows[i]["考场号"].ToString(),
									"'"
								}), null);
								bool flag4 = count == 0;
								if (flag4)
								{
									YunEdu.Model.PKC_Rooms pkc_Rooms = new YunEdu.Model.PKC_Rooms();
									pkc_Rooms.TestId = new Guid(this.id);
									pkc_Rooms.SchoolId = new int?(base.modelAreaUser.ColumnID);
									pkc_Rooms.SchoolPath = base.modelAreaUser.ColumnPath;
									pkc_Rooms.CreateDate = new DateTime?(DateTime.Now);
									pkc_Rooms.RoomTitle = dt.Rows[i]["考场名称"].ToString();
									pkc_Rooms.RoomLocation = dt.Rows[i]["考场所在位置"].ToString();
									pkc_Rooms.RoomLayout = dt.Rows[i]["考场布局"].ToString();
									pkc_Rooms.RoomInstruction = dt.Rows[i]["考场说明"].ToString();
									pkc_Rooms.RoomCapacity = new int?(int.Parse(dt.Rows[i]["考场容量"].ToString()));
									pkc_Rooms.IsEnabled = true;
									bool flag5 = dt.Rows[i]["考场类型"].ToString().Equals("川型");
									if (flag5)
									{
										pkc_Rooms.RoomType = new int?(2);
									}
									else
									{
										pkc_Rooms.RoomType = new int?(1);
									}
									new YunEdu.BLL.PKC_Rooms().Add(pkc_Rooms);
									num++;
								}
							}
						}
					}
					stringBuilder.Append("<li style=\"color: Black;display:inline;\">成功导入 " + num.ToString() + "个 考场！</li>");
					Label label = this.lblMessage;
					label.Text += stringBuilder.ToString();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x0007043C File Offset: 0x0006E63C
		private bool CheckExcel(DataTable dt)
		{
			bool result = false;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = false;
			bool flag7 = false;
			bool flag8 = false;
			string text = string.Empty;
			bool flag9 = dt.Columns.Contains("考场名称");
			if (flag9)
			{
				flag = true;
			}
			bool flag10 = dt.Columns.Contains("是否可用");
			if (flag10)
			{
				flag5 = true;
			}
			bool flag11 = dt.Columns.Contains("考场布局");
			if (flag11)
			{
				flag6 = true;
			}
			bool flag12 = dt.Columns.Contains("考场容量");
			if (flag12)
			{
				flag7 = true;
			}
			bool flag13 = dt.Columns.Contains("考场说明");
			if (flag13)
			{
				flag8 = true;
			}
			bool flag14 = dt.Columns.Contains("考场号");
			if (flag14)
			{
				flag2 = true;
			}
			bool flag15 = dt.Columns.Contains("考场所在位置");
			if (flag15)
			{
				flag3 = true;
			}
			bool flag16 = dt.Columns.Contains("考场类型");
			if (flag16)
			{
				flag4 = true;
			}
			bool flag17 = !flag;
			if (flag17)
			{
				text += "<li>“考场名称”标题未找到</li>";
			}
			bool flag18 = !flag5;
			if (flag18)
			{
				text += "<li>“是否可用”标题未找到</li>";
			}
			bool flag19 = !flag6;
			if (flag19)
			{
				text += "<li>“考场布局”标题未找到</li>";
			}
			bool flag20 = !flag7;
			if (flag20)
			{
				text += "<li>“考场容量”标题未找到</li>";
			}
			bool flag21 = !flag8;
			if (flag21)
			{
				text += "<li>“考场说明”标题未找到</li>";
			}
			bool flag22 = !flag2;
			if (flag22)
			{
				text += "<li>“考场号”标题未找到</li>";
			}
			bool flag23 = !flag3;
			if (flag23)
			{
				text += "<li>“考场所在位置”标题未找到</li>";
			}
			bool flag24 = !flag4;
			if (flag24)
			{
				text += "<li>“考场类型”标题未找到</li>";
			}
			bool flag25 = flag && flag2 && flag3 && flag4 && flag5 && flag6 && flag7 && flag8;
			if (flag25)
			{
				result = true;
			}
			else
			{
				text += "<li>导入文件的标题内容格式不正确！</li>";
			}
			this.lblMessage.Text = text;
			return result;
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00070644 File Offset: 0x0006E844
		protected void btnDownloadRooms_Click(object sender, EventArgs e)
		{
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("考场模板.xls", Encoding.UTF8));
			string filename = base.Server.MapPath("/Admin/pkc_manage/userfiles/考场模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x040009EC RID: 2540
		private string id;

		// Token: 0x040009ED RID: 2541
		private string tp;

		// Token: 0x040009EE RID: 2542
		private string testid;

		// Token: 0x040009EF RID: 2543
		private string strid;

		// Token: 0x040009F0 RID: 2544
		private YunEdu.BLL.PKC_Rooms bllrooms = new YunEdu.BLL.PKC_Rooms();

		// Token: 0x040009F1 RID: 2545
		private YunEdu.Model.PKC_Rooms modelrooms = new YunEdu.Model.PKC_Rooms();

		// Token: 0x040009F2 RID: 2546
		private YunEdu.BLL.PKC_Rooms bllrooms2 = new YunEdu.BLL.PKC_Rooms();

		// Token: 0x040009F3 RID: 2547
		private YunEdu.Model.PKC_Rooms modelrooms2 = new YunEdu.Model.PKC_Rooms();

		// Token: 0x040009F4 RID: 2548
		private YunEdu.BLL.PKC_Tests blltests = new YunEdu.BLL.PKC_Tests();

		// Token: 0x040009F5 RID: 2549
		private YunEdu.Model.PKC_Tests modeltests = new YunEdu.Model.PKC_Tests();

		// Token: 0x040009F6 RID: 2550
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040009F7 RID: 2551
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040009F8 RID: 2552
		protected HtmlForm form1;

		// Token: 0x040009F9 RID: 2553
		protected Panel pnlAdminTop;

		// Token: 0x040009FA RID: 2554
		protected Panel pnlArea;

		// Token: 0x040009FB RID: 2555
		protected DropDownList dorpShowSize;

		// Token: 0x040009FC RID: 2556
		protected DropDownList ddlRoomNum;

		// Token: 0x040009FD RID: 2557
		protected DropDownList ddltype;

		// Token: 0x040009FE RID: 2558
		protected DropDownList dropType;

		// Token: 0x040009FF RID: 2559
		protected TextBox inputName;

		// Token: 0x04000A00 RID: 2560
		protected Button btnSearch;

		// Token: 0x04000A01 RID: 2561
		protected GridView gvRoomList;

		// Token: 0x04000A02 RID: 2562
		protected AspNetPager AspNetPager1;

		// Token: 0x04000A03 RID: 2563
		protected Panel pnlButtons;

		// Token: 0x04000A04 RID: 2564
		protected Panel pnlSet;

		// Token: 0x04000A05 RID: 2565
		protected Button btnAdd;

		// Token: 0x04000A06 RID: 2566
		protected Button btnDel;

		// Token: 0x04000A07 RID: 2567
		protected Panel pnlImpotRooms;

		// Token: 0x04000A08 RID: 2568
		protected FileUpload fupScore;

		// Token: 0x04000A09 RID: 2569
		protected Button btnImpotRooms;

		// Token: 0x04000A0A RID: 2570
		protected Button btnDownloadRooms;

		// Token: 0x04000A0B RID: 2571
		protected Label lblMessage;

		// Token: 0x04000A0C RID: 2572
		protected Button btnConfirm;

		// Token: 0x04000A0D RID: 2573
		protected Panel pnlRoomLayout;

		// Token: 0x04000A0E RID: 2574
		protected Button btnRoomLayout;

		// Token: 0x04000A0F RID: 2575
		protected HtmlSelect sltRoomType;

		// Token: 0x04000A10 RID: 2576
		protected HtmlInputText txtRoomLayout;
	}
}
