using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000072 RID: 114
	public class ecb_ToDayInHistory_list : AdminCommonJC
	{
		// Token: 0x060002C5 RID: 709 RVA: 0x00033DFC File Offset: 0x00031FFC
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.InitData();
			}
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00033E20 File Offset: 0x00032020
		private void InitData()
		{
			this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("ecb_ToDayInHistory", this._strWhere, null);
			DataSet list = GetRecordByPageOrder.GetList("ecb_ToDayInHistory", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this._strWhere, "ToDay DESC ", null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00033EA0 File Offset: 0x000320A0
		public string GetCName(string strUserId)
		{
			string result = string.Empty;
			bool flag = !string.IsNullOrEmpty(strUserId);
			if (flag)
			{
				Guid userId = new Guid(strUserId);
				result = this.bllUser.GetCName(userId);
			}
			return result;
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00033EDD File Offset: 0x000320DD
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00033EDD File Offset: 0x000320DD
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00033EE8 File Offset: 0x000320E8
		public string getImageUrl(string Value)
		{
			string result = "false";
			bool flag = !string.IsNullOrEmpty(Value);
			if (flag)
			{
				result = "true";
			}
			return result;
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00033F18 File Offset: 0x00032118
		private void GetWhere()
		{
			this._strWhere = string.Format(" ColumnID='{0}'", base.modelAreaUser.ColumnID);
			bool flag = !string.IsNullOrEmpty(this.txtSearch.Text.Trim());
			if (flag)
			{
				this._strWhere += string.Format(" and CHARINDEX('{0}',Title)>0 or CHARINDEX('{0}',Content)>0 or CHARINDEX('{0}',ZhaiYao)>0", this.txtSearch.Text);
			}
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00033F8C File Offset: 0x0003218C
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				bool flag = checkBox != null;
				if (flag)
				{
					bool @checked = checkBox.Checked;
					if (@checked)
					{
						bool flag2 = this.bllToDayInHistory.GetRecordCount("ID='" + this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString() + "'") != 0;
						if (flag2)
						{
							bool flag3 = this.bllToDayInHistory.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
							if (flag3)
							{
								MessageBox.ResponseScript(this, "showMessage('true','删除成功！',1)");
							}
							else
							{
								MessageBox.ResponseScript(this, "showMessage('false','删除失败！',0)");
							}
						}
					}
				}
			}
			this.InitData();
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00033EDD File Offset: 0x000320DD
		protected void btnOpen_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060002CE RID: 718 RVA: 0x000340C4 File Offset: 0x000322C4
		protected void btnImport_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				bool flag = this.fuProfessor.PostedFile != null && this.fuProfessor.PostedFile.FileName.Length > 0;
				if (flag)
				{
					bool flag2 = string.IsNullOrEmpty(base.UserName);
					if (flag2)
					{
						MessageBox.Show(this, "登录超时请重新登录！");
						return;
					}
					bool flag3 = Path.GetExtension(this.fuProfessor.PostedFile.FileName) != ".xls";
					if (flag3)
					{
						MessageBox.ResponseScript(this, "showMessage('false','请选择Execl文件！',0)");
						return;
					}
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fuProfessor, base.modelAreaUser.ColumnPath, base.modelAreaUser.UserName, CodeTable.FileType.files);
					DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
					stringBuilder.Append(this.ImportData(excelData));
					this.InitData();
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','请选择Execl文件！',0)");
				}
			}
			catch (Exception ex)
			{
				stringBuilder.Append("<li>" + ex.ToString() + ex.StackTrace + "</li>");
			}
			this.lblMsg.Text = stringBuilder.ToString();
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00034210 File Offset: 0x00032410
		public string ImportData(DataTable dt)
		{
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				for (int i = 0; i < dt.Rows.Count; i++)
				{
					int num2 = i + 2;
					string text = dt.Rows[i]["标题"].ToString().Trim();
					string text2 = dt.Rows[i]["摘要"].ToString();
					string text3 = dt.Rows[i]["内容"].ToString();
					string text4 = dt.Rows[i]["时间"].ToString();
					bool flag = string.IsNullOrEmpty(text);
					if (flag)
					{
						stringBuilder.Append("<li>excel:第" + num2.ToString() + "行,标题不能为空！</li>");
					}
					else
					{
						bool flag2 = this.bllToDayInHistory.GetRecordCount(string.Concat(new string[]
						{
							" ColumnId=",
							base.modelAreaUser.ColumnID.ToString(),
							"  and Title='",
							text,
							"' and Id!='",
							Guid.Empty.ToString(),
							"' "
						})) > 0;
						if (flag2)
						{
							stringBuilder.Append("<li>excel:第" + num2.ToString() + "行,文摘标题存在重复！</li>");
						}
						else
						{
							bool flag3 = string.IsNullOrEmpty(text3);
							if (flag3)
							{
								stringBuilder.Append("<li>excel:第" + num2.ToString() + "行,内容不能为空！</li>");
							}
							else
							{
								bool flag4 = string.IsNullOrEmpty(text4);
								if (flag4)
								{
									stringBuilder.Append("<li>excel:第" + num2.ToString() + "行,时间不能为空！</li>");
								}
								else
								{
									DateTime dateTime;
									bool flag5 = !DateTime.TryParse(text4, out dateTime);
									if (flag5)
									{
										stringBuilder.Append("<li>excel:第" + num2.ToString() + "行,时间格式不正确！</li>");
									}
									else
									{
										ECB.PC.Model.ecb_ToDayInHistory ecb_ToDayInHistory = new ECB.PC.Model.ecb_ToDayInHistory();
										ecb_ToDayInHistory.ColumnId = base.modelAreaUser.ColumnID;
										ecb_ToDayInHistory.ColumnPath = base.modelAreaUser.ColumnPath;
										ecb_ToDayInHistory.Title = text;
										ecb_ToDayInHistory.Content = text3;
										bool flag6 = text2.Length > 0;
										if (flag6)
										{
											ecb_ToDayInHistory.ZhaiYao = text2;
										}
										else
										{
											bool flag7 = text3.Length > 255;
											if (flag7)
											{
												ecb_ToDayInHistory.ZhaiYao = text3.Substring(0, 255);
											}
											else
											{
												ecb_ToDayInHistory.ZhaiYao = text3;
											}
										}
										ecb_ToDayInHistory.ToDay = Convert.ToDateTime(text4);
										ecb_ToDayInHistory.RecordUserId = new Guid(base.UserId);
										ecb_ToDayInHistory.RecordDate = DateTime.Now;
										bool flag8 = this.bllToDayInHistory.Add(ecb_ToDayInHistory);
										if (flag8)
										{
											num++;
										}
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				stringBuilder.Append(ex.Message + ex.StackTrace);
			}
			stringBuilder.Append("<li>成功导入历史文摘" + num.ToString() + "条</li>");
			return stringBuilder.ToString();
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00034570 File Offset: 0x00032770
		protected void btnSave_Click(object sender, EventArgs e)
		{
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			List<FileName> list = new JavaScriptSerializer().Deserialize<List<FileName>>(this.hidUploadFile.Value);
			bool flag = list != null && list.Count > 0;
			if (flag)
			{
				foreach (FileName fileName in list)
				{
					string text = fileName.Name.Substring(0, fileName.Name.LastIndexOf("."));
					ECB.PC.Model.ecb_ToDayInHistory model = this.bllToDayInHistory.GetModel(text, base.modelAreaUser.ColumnID);
					bool flag2 = model != null;
					if (flag2)
					{
						model.ImgUrl = fileName.Path;
						bool flag3 = this.bllToDayInHistory.Update(model);
						if (flag3)
						{
							num++;
						}
					}
					else
					{
						stringBuilder.Append("<li>没有与（" + text + "）封面图片相符的文摘标题！</li>");
					}
				}
				this.InitData();
				stringBuilder.Append("<li>成功上传封面图片" + num.ToString() + "张</li>");
				this.lblMsg.Text = stringBuilder.ToString();
			}
		}

		// Token: 0x040005D4 RID: 1492
		private aspnet_Users bllUser = new aspnet_Users();

		// Token: 0x040005D5 RID: 1493
		private ECB.PC.BLL.ecb_ToDayInHistory bllToDayInHistory = new ECB.PC.BLL.ecb_ToDayInHistory();

		// Token: 0x040005D6 RID: 1494
		private string _strWhere = string.Empty;

		// Token: 0x040005D7 RID: 1495
		public string ImgName = "";

		// Token: 0x040005D8 RID: 1496
		protected HtmlForm form1;

		// Token: 0x040005D9 RID: 1497
		protected Panel pnlButtons;

		// Token: 0x040005DA RID: 1498
		protected TextBox txtSearch;

		// Token: 0x040005DB RID: 1499
		protected Button btnSearch;

		// Token: 0x040005DC RID: 1500
		protected Button btnDel;

		// Token: 0x040005DD RID: 1501
		protected Label btnAdd;

		// Token: 0x040005DE RID: 1502
		protected Panel pnlImportStudent;

		// Token: 0x040005DF RID: 1503
		protected FileUpload fuProfessor;

		// Token: 0x040005E0 RID: 1504
		protected Button btnImport;

		// Token: 0x040005E1 RID: 1505
		protected GridView gvInfo;

		// Token: 0x040005E2 RID: 1506
		protected HiddenField hidSchoolId;

		// Token: 0x040005E3 RID: 1507
		protected Panel pnlPage;

		// Token: 0x040005E4 RID: 1508
		protected AspNetPager AspNetPager1;

		// Token: 0x040005E5 RID: 1509
		protected HiddenField hidNewsId;

		// Token: 0x040005E6 RID: 1510
		protected Panel pnlSaveImg;

		// Token: 0x040005E7 RID: 1511
		protected HiddenField hidUploadFile;

		// Token: 0x040005E8 RID: 1512
		protected Button btnSave;

		// Token: 0x040005E9 RID: 1513
		protected Button btncancel;

		// Token: 0x040005EA RID: 1514
		protected Label lblMsg;
	}
}
