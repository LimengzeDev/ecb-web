using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NXWRZ.BLL;
using NXWRZ.Model;
using SH.BLL;
using SH.Model;
using SH.Web.sh.shrz.ajax;
using YunEdu.Authority;
using YunEdu.Common;

namespace SH.Web.sh.shrz
{
	// Token: 0x0200000D RID: 13
	public class shrz_records_list : AdminCommonJC
	{
		// Token: 0x0600003E RID: 62 RVA: 0x0000A64C File Offset: 0x0000884C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000A668 File Offset: 0x00008868
		protected void btnImport_Click(object sender, EventArgs e)
		{
			if (this.fileScore.PostedFile.FileName.Length == 0 || this.fileScore.PostedFile.ContentLength == 0)
			{
				MessageBox.ResponseScript(this, "layer.alert(\"请选择Excel文件上传！\",{icon:5});");
			}
			else if (!this.fileScore.PostedFile.ContentType.Contains("application/vnd.ms-excel"))
			{
				MessageBox.ResponseScript(this, "layer.alert(\"上传文件格式不正确！请使用正确的模板\",{icon:5});");
			}
			else
			{
				Guid empty = Guid.Empty;
				if (string.IsNullOrEmpty(this.hidBuilding.Value) || !Guid.TryParse(this.hidBuilding.Value, out empty))
				{
					MessageBox.ResponseScript(this, "layer.alert(\"请选择楼栋！\",{icon:5});");
				}
				else
				{
					DateTime dateTime = default(DateTime);
					DateTime.TryParse(this.hidDate.Value, out dateTime);
					dateTime = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second, DateTime.Now.Millisecond);
					if (!(dateTime >= new GetDutyWeek().MinDutyDay()))
					{
						MessageBox.ResponseScript(this, "layer.alert('请选择日期！',{icon:5});");
					}
					else
					{
						UpLoad.UploadFileInfo uploadFileInfo = new UpLoad().UpLoadFileTemp(this.fileScore, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
						DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
						if (excelData.Rows.Count == 0)
						{
							MessageBox.ResponseScript(this, "layer.msg('导入失败：没有导入数据！');");
						}
						else if (!excelData.Columns.Contains("室号"))
						{
							MessageBox.ResponseScript(this, "layer.alert('excel未找到列标题【室号】！',{icon:5});");
						}
						else
						{
							DataTable dataTable = new NXWRZ.BLL.nxwrz_items().GetList(string.Concat(new object[]
							{
								"Category='",
								1,
								"'AND GradeCode=''AND ColumnId=",
								base.modelAreaUser.ColumnID,
								" ORDER BY OrderId"
							})).Tables[0];
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								if (!excelData.Columns.Contains(dataRow["Description"].ToString()))
								{
									dataRow.Delete();
								}
							}
							if (dataTable.Rows.Count == 0)
							{
								MessageBox.ResponseScript(this, "layer.msg('导入失败：未找到能打分项目！');");
							}
							else
							{
								string str = string.Format("Chatacter='{1}'AND BuildingId='{0}'AND sh_room.Id IN(SELECT sh_users.RoomId FROM sh_users WHERE sh_users.ColumnId=sh_room.ColumnId)", empty, 1);
								if (base.RoleLevel.Contains(6.ToString()) && !base.RoleLevel.Contains(4.ToString()))
								{
									str = string.Format("Chatacter='{3}'AND BuildingId='{2}'AND sh_room.Id IN(SELECT RoomId FROM shrz_duty_users\r\n                    INNER JOIN JC_GradeInfos ON JC_GradeInfos.SchoolColumnId=shrz_duty_users.ColumnId AND JC_GradeInfos.GradeCode=shrz_duty_users.GradeCode\r\n                    INNER JOIN JC_StudentInfos ON JC_StudentInfos.GradeID=JC_GradeInfos.ID \r\n                    INNER JOIN sh_users ON sh_users.UserId=JC_StudentInfos.ID WHERE shrz_duty_users.UserId='{0}'AND shrz_duty_users.ColumnId={1})", new object[]
									{
										base.UserId,
										base.modelAreaUser.ColumnID,
										empty,
										1
									});
								}
								DataTable dataTable2 = new SH.BLL.sh_room().GetList(str + " ORDER BY OrderId").Tables[0];
								if (dataTable2.Rows.Count == 0)
								{
									MessageBox.ResponseScript(this, "layer.msg('导入失败：未找到能打分的宿舍！');");
								}
								else
								{
									foreach (object obj2 in excelData.Rows)
									{
										DataRow dataRow2 = (DataRow)obj2;
										dataTable2.DefaultView.RowFilter = "Name='" + dataRow2["室号"] + "'";
										if (dataTable2.DefaultView.Count != 0)
										{
											SH.Model.sh_room sh_room = this.bllRoom.DataRowToModel(dataTable2.DefaultView.ToTable().Rows[0]);
											DataTable dataTable3 = GetRecordByPageOrder.GetModel("JC_StudentInfos", "GradeID,ClassID,COUNT(0)PeopleNum", "ID IN(SELECT UserId FROM sh_users WHERE RoomId='" + sh_room.Id + "')GROUP BY GradeID,ClassID", null).Tables[0];
											foreach (object obj3 in dataTable.Rows)
											{
												DataRow dataRow = (DataRow)obj3;
												NXWRZ.Model.nxwrz_items nxwrz_items = new NXWRZ.BLL.nxwrz_items().DataRowToModel(dataRow);
												this.bllRecords.Delete(sh_room.Id, nxwrz_items.Id, dateTime);
												foreach (object obj4 in dataTable3.Rows)
												{
													DataRow dataRow3 = (DataRow)obj4;
													NXWRZ.Model.nxwrz_dutys model = new NXWRZ.BLL.nxwrz_dutys().GetModel(new Guid(dataRow3["GradeId"].ToString()), dateTime);
													if (model != null)
													{
														string itemValue = "";
														decimal num = 0m;
														if (dataRow["ItemType"].ToString() == 2.ToString())
														{
															itemValue = dataRow2[nxwrz_items.Description].ToString();
														}
														else if (decimal.TryParse(dataRow2[nxwrz_items.Description].ToString(), out num))
														{
															num = (num = decimal.Parse((double.Parse(dataRow3["PeopleNum"].ToString()) / (double)sh_room.HaveLivedCount * decimal.ToDouble(num)).ToString()));
														}
														SH.Model.shrz_records shrz_records = new SH.Model.shrz_records();
														shrz_records.Id = Guid.NewGuid();
														shrz_records.ColumnId = new int?(sh_room.ColumnId);
														shrz_records.ColumnPath = sh_room.ColumnPath;
														shrz_records.GradeId = model.GradeId;
														shrz_records.ItemId = nxwrz_items.Id;
														shrz_records.RoomId = sh_room.Id;
														shrz_records.ItemValue = itemValue;
														shrz_records.ItemScore = num;
														shrz_records.Week = new int?((int)dateTime.DayOfWeek);
														shrz_records.DutyId = model.Id;
														shrz_records.UserId = new Guid(base.UserId);
														shrz_records.CreateTime = new DateTime?(dateTime);
														shrz_records.ClassId = new Guid(dataRow3["ClassId"].ToString());
														shrz_records.StuNum = int.Parse(dataRow3["PeopleNum"].ToString());
														this.bllRecords.Add(shrz_records);
													}
												}
											}
										}
									}
									MessageBox.ResponseScript(this, "layer.msg('导入成功!');");
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0400003D RID: 61
		private SH.BLL.sh_building bllBuilding = new SH.BLL.sh_building();

		// Token: 0x0400003E RID: 62
		private SH.BLL.sh_room bllRoom = new SH.BLL.sh_room();

		// Token: 0x0400003F RID: 63
		private SH.BLL.shrz_records bllRecords = new SH.BLL.shrz_records();

		// Token: 0x04000040 RID: 64
		protected HtmlForm form1;

		// Token: 0x04000041 RID: 65
		protected HtmlInputButton btnTemplate;

		// Token: 0x04000042 RID: 66
		protected FileUpload fileScore;

		// Token: 0x04000043 RID: 67
		protected Button btnImport;

		// Token: 0x04000044 RID: 68
		protected HtmlAnchor aload;

		// Token: 0x04000045 RID: 69
		protected HiddenField hidBuilding;

		// Token: 0x04000046 RID: 70
		protected HiddenField hidDate;
	}
}
