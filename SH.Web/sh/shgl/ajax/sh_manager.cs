using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using SH.BLL;
using SH.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace SH.Web.sh.shgl.ajax
{
	// Token: 0x02000008 RID: 8
	public class sh_manager : IHttpHandler
	{
		// Token: 0x0600002A RID: 42 RVA: 0x00008758 File Offset: 0x00006958
		public void ProcessRequest(HttpContext context)
		{
			this._ac.CheckIsHistory(false);
			context.Response.ContentType = "application/json";
			string text = context.Request.QueryString["action"];
			string text2 = text;
			switch (text2)
			{
			case "GetBuildings":
				this.GetBuildings(context);
				break;
			case "GetBuilding":
				this.GetBuilding(context);
				break;
			case "SaveBuildings":
				this.SaveBuildings(context);
				break;
			case "DeleteBuildings":
				this.DeleteBuildings(context);
				break;
			case "GetFloorInfo":
				this.GetFloorInfo(context);
				break;
			case "SaveFloors":
				this.SaveFloors(context);
				break;
			case "DeleteFloor":
				this.DeleteFloor(context);
				break;
			case "GetFloorAndRooms":
				this.GetFloorAndRooms(context);
				break;
			case "GetRooms":
				this.GetRooms(context);
				break;
			case "GetRoomInfo":
				this.GetRoomInfo(context);
				break;
			case "SaveRooms":
				this.SaveRooms(context);
				break;
			case "DeleteRoom":
				this.DeleteRoom(context);
				break;
			case "import":
				this.ImportRoomUsers(context);
				break;
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00008934 File Offset: 0x00006B34
		private void GetBuildings(HttpContext context)
		{
			SH.BLL.sh_building sh_building = new SH.BLL.sh_building();
			DataSet treeData = sh_building.GetTreeData(this._ac.modelAreaUser.ColumnID);
			string s = string.Empty;
			if (treeData != null)
			{
				object[] values = new object[]
				{
					this._ac.modelAreaUser.ColumnID.ToString(),
					this._ac.modelAreaUser.AreaName,
					"0",
					"true",
					"Area"
				};
				treeData.Tables[0].Rows.Add(values);
			}
			s = JsonConvert.SerializeObject(treeData.Tables[0]);
			context.Response.Write(s);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00008A00 File Offset: 0x00006C00
		private void GetBuilding(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			SH.BLL.sh_building sh_building = new SH.BLL.sh_building();
			SH.Model.sh_building sh_building2 = null;
			string text = context.Request.QueryString["id"];
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				sh_building2 = sh_building.GetModel(id);
			}
			actionResult.data = sh_building2;
			if (sh_building2 != null)
			{
				actionResult.code = "true";
			}
			else
			{
				actionResult.code = "false";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00008AA0 File Offset: 0x00006CA0
		private void SaveBuildings(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string detail_code = string.Empty;
			SH.BLL.sh_building sh_building = new SH.BLL.sh_building();
			string text = context.Request.Form["id"];
			string text2 = context.Request.Form["name"];
			string character = context.Request.Form["character"];
			int value = 0;
			int.TryParse(context.Request.Form["order"], out value);
			int recordCount = sh_building.GetRecordCount(this._ac.modelAreaUser.ColumnID, text2);
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				detail_code = "edit";
				SH.Model.sh_building sh_building2 = sh_building.GetModel(id);
				if (sh_building2 != null)
				{
					if (recordCount > 0 && !sh_building2.Name.Equals(text2))
					{
						actionResult.code = "-1";
						actionResult.msg = "楼栋名称已存在！";
					}
					else
					{
						id = sh_building2.Id;
						sh_building2.Name = text2;
						sh_building2.Character = character;
						sh_building2.OrderId = new int?(value);
						bool flag = sh_building.Update(sh_building2);
						actionResult.code = flag.ToString().ToLower();
						actionResult.detail_code = detail_code;
						actionResult.data = sh_building2;
						if (flag)
						{
							actionResult.msg = "修改成功！";
						}
						else
						{
							actionResult.msg = "修改失败！";
						}
					}
				}
				else
				{
					actionResult.code = "false";
					actionResult.msg = "修改失败！";
				}
			}
			else if (recordCount > 0)
			{
				actionResult.code = "-1";
				actionResult.msg = "楼栋名称已存在！";
			}
			else
			{
				detail_code = "add";
				id = Guid.NewGuid();
				SH.Model.sh_building sh_building2 = new SH.Model.sh_building();
				sh_building2.Id = id;
				sh_building2.ColumnId = this._ac.modelAreaUser.ColumnID;
				sh_building2.ColumnPath = this._ac.modelAreaUser.ColumnPath;
				sh_building2.Name = text2;
				sh_building2.Character = character;
				sh_building2.OrderId = new int?(value);
				bool flag = sh_building.Add(sh_building2);
				actionResult.code = flag.ToString().ToLower();
				actionResult.detail_code = detail_code;
				actionResult.data = sh_building2;
				if (flag)
				{
					actionResult.msg = "添加成功！";
				}
				else
				{
					actionResult.msg = "添加失败！";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00008D74 File Offset: 0x00006F74
		private void DeleteBuildings(HttpContext context)
		{
			bool flag = false;
			ActionResult actionResult = new ActionResult();
			SH.BLL.sh_building sh_building = new SH.BLL.sh_building();
			SH.BLL.sh_floor sh_floor = new SH.BLL.sh_floor();
			string text = context.Request.Form["id"];
			string text2 = string.Empty;
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				int recordCount = sh_floor.GetRecordCount(string.Concat(new object[]
				{
					"ColumnId=",
					this._ac.modelAreaUser.ColumnID,
					" and BuildingId='",
					guid,
					"'"
				}));
				if (recordCount > 0)
				{
					text2 = "当前楼栋下存在楼层信息，不能删除！";
				}
				else
				{
					flag = sh_building.Delete(guid);
				}
			}
			actionResult.code = flag.ToString().ToLower();
			if (!string.IsNullOrEmpty(text2))
			{
				actionResult.msg = text2;
			}
			else if (flag)
			{
				actionResult.msg = "删除成功！";
			}
			else
			{
				actionResult.msg = "删除失败！";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00008EB8 File Offset: 0x000070B8
		private void GetFloorInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			SH.BLL.sh_floor sh_floor = new SH.BLL.sh_floor();
			SH.Model.sh_floor sh_floor2 = null;
			string text = context.Request.QueryString["id"];
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				sh_floor2 = sh_floor.GetModel(id);
			}
			actionResult.data = sh_floor2;
			if (sh_floor2 != null)
			{
				actionResult.code = "true";
			}
			else
			{
				actionResult.code = "false";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00008F58 File Offset: 0x00007158
		private void SaveFloors(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string detail_code = string.Empty;
			SH.BLL.sh_floor sh_floor = new SH.BLL.sh_floor();
			SH.BLL.sh_building sh_building = new SH.BLL.sh_building();
			string text = context.Request.Form["id"];
			string text2 = context.Request.Form["name"];
			string text3 = context.Request.Form["buildingId"];
			bool flag = bool.Parse(context.Request.Form["isAddRoom"]);
			int orderId = 0;
			int studentRoomNum = 0;
			int teacherRoomNum = 0;
			int roomStart = 0;
			int roomBed = 0;
			int.TryParse(context.Request.Form["order"], out orderId);
			int.TryParse(context.Request.Form["studentRoomNum"], out studentRoomNum);
			int.TryParse(context.Request.Form["teacherRoomNum"], out teacherRoomNum);
			int.TryParse(context.Request.Form["roomStart"], out roomStart);
			int.TryParse(context.Request.Form["roomBed"], out roomBed);
			Guid id;
			if (!string.IsNullOrEmpty(text3) && Guid.TryParse(text3, out id))
			{
				SH.Model.sh_building model = sh_building.GetModel(id);
				if (model != null)
				{
					int recordCount = sh_floor.GetRecordCount(model.Id, text2);
					Guid id2;
					if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id2))
					{
						detail_code = "edit";
						SH.Model.sh_floor sh_floor2 = sh_floor.GetModel(id2);
						if (sh_floor2 != null)
						{
							if (recordCount > 0 && !sh_floor2.Name.Equals(text2))
							{
								actionResult.code = "-1";
								actionResult.msg = "楼层名称已存在！";
							}
							else
							{
								id2 = sh_floor2.Id;
								sh_floor2.Name = text2;
								sh_floor2.BuildingId = model.Id;
								sh_floor2.OrderId = orderId;
								bool flag2 = sh_floor.Update(sh_floor2);
								actionResult.code = flag2.ToString().ToLower();
								actionResult.detail_code = detail_code;
								actionResult.data = sh_floor2;
								if (flag2)
								{
									actionResult.msg = "修改成功！";
								}
								else
								{
									actionResult.msg = "修改失败！";
								}
							}
						}
						else
						{
							actionResult.code = "false";
							actionResult.msg = "修改失败！";
						}
					}
					else if (recordCount > 0)
					{
						actionResult.code = "-1";
						actionResult.msg = "楼层名称已存在！";
					}
					else
					{
						detail_code = "add";
						id2 = Guid.NewGuid();
						SH.Model.sh_floor sh_floor2 = new SH.Model.sh_floor();
						sh_floor2.Id = id2;
						sh_floor2.ColumnId = this._ac.modelAreaUser.ColumnID;
						sh_floor2.ColumnPath = this._ac.modelAreaUser.ColumnPath;
						sh_floor2.Name = text2;
						sh_floor2.BuildingId = model.Id;
						sh_floor2.OrderId = orderId;
						bool flag2 = sh_floor.Add(sh_floor2, studentRoomNum, teacherRoomNum, roomStart, roomBed);
						actionResult.code = flag2.ToString().ToLower();
						actionResult.detail_code = detail_code;
						actionResult.data = sh_floor2;
						if (flag2)
						{
							actionResult.msg = "添加成功！";
						}
						else
						{
							actionResult.msg = "添加失败！";
						}
					}
				}
				else
				{
					actionResult.code = "false";
					actionResult.msg = "所选宿舍楼不存在，请刷新页面！";
				}
			}
			else
			{
				actionResult.code = "false";
				actionResult.msg = "请选择宿舍楼再添加！";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00009344 File Offset: 0x00007544
		private void DeleteFloor(HttpContext context)
		{
			bool flag = false;
			ActionResult actionResult = new ActionResult();
			SH.BLL.sh_floor sh_floor = new SH.BLL.sh_floor();
			SH.BLL.sh_room sh_room = new SH.BLL.sh_room();
			string text = context.Request.Form["id"];
			string text2 = string.Empty;
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				int num = sh_room.HasLived(guid);
				if (num > 0)
				{
					text2 = "当前楼层存在寝室已分配居住人员，不能删除！";
				}
				else
				{
					flag = sh_floor.Delete(guid);
				}
			}
			actionResult.code = flag.ToString().ToLower();
			if (!string.IsNullOrEmpty(text2))
			{
				actionResult.msg = text2;
			}
			else if (flag)
			{
				actionResult.msg = "删除成功！";
			}
			else
			{
				actionResult.msg = "删除失败！";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000943C File Offset: 0x0000763C
		private void GetFloorAndRooms(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			List<SH.Model.sh_floor> list = new List<SH.Model.sh_floor>();
			string text = context.Request.QueryString["id"];
			Guid buildingId;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out buildingId))
			{
				SH.BLL.sh_floor sh_floor = new SH.BLL.sh_floor();
				SH.BLL.sh_room sh_room = new SH.BLL.sh_room();
				DataSet listByBuildingId = sh_floor.GetListByBuildingId(buildingId);
				if (listByBuildingId != null && listByBuildingId.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in listByBuildingId.Tables[0].Rows)
					{
						DataRow row = (DataRow)obj;
						SH.Model.sh_floor sh_floor2 = sh_floor.DataRowToModel(row);
						DataTable dt = sh_room.GetListByFloorId(sh_floor2.Id).Tables[0];
						List<SH.Model.sh_room> roomList = sh_room.DataTableToList(dt);
						sh_floor2.RoomList = roomList;
						list.Add(sh_floor2);
					}
					actionResult.code = "true";
					actionResult.data = list;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000095AC File Offset: 0x000077AC
		private void GetRooms(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["floorId"];
			Guid floorId;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out floorId))
			{
				SH.BLL.sh_room sh_room = new SH.BLL.sh_room();
				DataTable dt = sh_room.GetListByFloorId(floorId).Tables[0];
				List<SH.Model.sh_room> data = sh_room.DataTableToList(dt);
				actionResult.data = data;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00009634 File Offset: 0x00007834
		private void GetRoomInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			SH.BLL.sh_room sh_room = new SH.BLL.sh_room();
			Dictionary<string, object> dictionary = null;
			string text = context.Request.QueryString["id"];
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				dictionary = sh_room.GetRoomList(id);
			}
			actionResult.data = dictionary;
			if (dictionary != null && dictionary.Count > 0)
			{
				actionResult.code = "true";
			}
			else
			{
				actionResult.code = "false";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000096E4 File Offset: 0x000078E4
		private void SaveRooms(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string detail_code = string.Empty;
			SH.BLL.sh_floor sh_floor = new SH.BLL.sh_floor();
			SH.BLL.sh_room sh_room = new SH.BLL.sh_room();
			SH.BLL.sh_users sh_users = new SH.BLL.sh_users();
			YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
			string text = context.Request.Form["id"];
			string text2 = context.Request.Form["floorId"];
			string text3 = context.Request.Form["name"];
			string chatacter = context.Request.Form["character"];
			List<string> list = context.Request.Form["userlist"].Split(new char[]
			{
				','
			}, StringSplitOptions.RemoveEmptyEntries).ToList<string>();
			List<string> list2 = new List<string>();
			string text4 = context.Request.Form["leader"];
			text4 = (string.IsNullOrEmpty(text4) ? "" : text4);
			int num = 0;
			int value = 0;
			int.TryParse(context.Request.Form["bedCount"], out num);
			int.TryParse(context.Request.Form["order"], out value);
			Guid id;
			if (!string.IsNullOrEmpty(text2) && Guid.TryParse(text2, out id))
			{
				SH.Model.sh_floor model = sh_floor.GetModel(id);
				if (model != null)
				{
					int recordCount = sh_room.GetRecordCount(model.BuildingId, text3);
					Guid id2;
					if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id2))
					{
						detail_code = "edit";
						SH.Model.sh_room sh_room2 = sh_room.GetModel(id2);
						if (sh_room2 != null)
						{
							if (recordCount > 0 && !sh_room2.Name.Equals(text3))
							{
								actionResult.code = "-1";
								actionResult.msg = "寝室名称已存在！";
							}
							else if (num < sh_room2.HaveLivedCount)
							{
								actionResult.code = "false";
								actionResult.msg = "当前宿舍已入住" + sh_room2.HaveLivedCount.ToString() + "人，设置的床位数不应小于这个数！";
							}
							else
							{
								id2 = sh_room2.Id;
								sh_room2.Name = text3;
								sh_room2.Chatacter = chatacter;
								sh_room2.BedCount = num;
								sh_room2.OrderId = new int?(value);
								List<SH.Model.sh_users> list3 = new List<SH.Model.sh_users>();
								if (list.Count > 0)
								{
									foreach (string text5 in list)
									{
										Guid userId = new Guid(text5);
										if (!sh_users.UserExists(userId, sh_room2.Id))
										{
											list3.Add(new SH.Model.sh_users
											{
												ColumnId = sh_room2.ColumnId,
												ColumnPath = sh_room2.ColumnPath,
												RoomId = sh_room2.Id,
												UserId = new Guid(text5),
												IsLeader = text4.ToLower().Equals(text5.ToLower())
											});
										}
										else
										{
											list2.Add(aspnet_Users.GetCName(userId));
										}
									}
								}
								if (list2.Count > 0)
								{
									actionResult.code = "-1";
									actionResult.msg = string.Join(",", list2) + "已分配寝室！";
								}
								else
								{
									sh_room2.HaveLivedCount = list3.Count;
									bool flag = sh_room.Update(sh_room2, list3);
									actionResult.code = flag.ToString().ToLower();
									actionResult.data = sh_room2;
									if (flag)
									{
										actionResult.msg = "修改成功！";
									}
									else
									{
										actionResult.msg = "修改失败！";
									}
								}
							}
						}
						else
						{
							actionResult.code = "false";
							actionResult.msg = "修改失败！";
						}
					}
					else if (recordCount > 0)
					{
						actionResult.code = "-1";
						actionResult.msg = "寝室名称已存在！";
					}
					else
					{
						detail_code = "add";
						id2 = Guid.NewGuid();
						SH.Model.sh_room sh_room2 = new SH.Model.sh_room();
						sh_room2.Id = id2;
						sh_room2.ColumnId = this._ac.modelAreaUser.ColumnID;
						sh_room2.ColumnPath = this._ac.modelAreaUser.ColumnPath;
						sh_room2.Name = text3;
						sh_room2.Chatacter = chatacter;
						sh_room2.BedCount = num;
						sh_room2.BuildingId = model.BuildingId;
						sh_room2.FloorId = model.Id;
						sh_room2.OrderId = new int?(value);
						List<SH.Model.sh_users> list3 = new List<SH.Model.sh_users>();
						if (list.Count > 0)
						{
							foreach (string text5 in list)
							{
								Guid userId = new Guid(text5);
								if (!sh_users.UserExists(userId, sh_room2.Id))
								{
									list3.Add(new SH.Model.sh_users
									{
										ColumnId = sh_room2.ColumnId,
										ColumnPath = sh_room2.ColumnPath,
										RoomId = sh_room2.Id,
										UserId = new Guid(text5),
										IsLeader = text4.ToLower().Equals(text5.ToLower())
									});
								}
								else
								{
									list2.Add(aspnet_Users.GetCName(userId));
								}
							}
						}
						if (list2.Count > 0)
						{
							actionResult.code = "-1";
							actionResult.msg = string.Join(",", list2) + "已分配寝室！";
						}
						else
						{
							sh_room2.HaveLivedCount = list3.Count;
							bool flag = sh_room.Add(sh_room2, list3);
							actionResult.code = flag.ToString().ToLower();
							actionResult.data = sh_room2;
							if (flag)
							{
								actionResult.msg = "添加成功！";
							}
							else
							{
								actionResult.msg = "添加失败！";
							}
						}
					}
				}
				else
				{
					actionResult.code = "false";
					actionResult.msg = "楼层信息不存在，请刷新页面！";
				}
			}
			else
			{
				actionResult.code = "false";
				actionResult.msg = "楼层信息不存在，请刷新页面！";
			}
			actionResult.detail_code = detail_code;
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00009E04 File Offset: 0x00008004
		private void DeleteRoom(HttpContext context)
		{
			bool flag = false;
			ActionResult actionResult = new ActionResult();
			SH.BLL.sh_room sh_room = new SH.BLL.sh_room();
			string text = context.Request.Form["id"];
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				flag = sh_room.Delete(id);
			}
			actionResult.code = flag.ToString().ToLower();
			if (flag)
			{
				actionResult.msg = "删除成功！";
			}
			else
			{
				actionResult.msg = "删除失败！";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00009EB0 File Offset: 0x000080B0
		private void ImportRoomUsers(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			if (context.Request.Files.Count > 0)
			{
				HttpPostedFile httpPostedFile = context.Request.Files[0];
				UpLoad upLoad = new UpLoad();
				UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(httpPostedFile, this._ac.modelAreaUser.ColumnPath, this._ac.UserName, CodeTable.FileType.files);
				string a = httpPostedFile.FileName.Substring(httpPostedFile.FileName.LastIndexOf(".")).ToLower();
				if (httpPostedFile.ContentLength > 0 && a == ".xls" && UpLoad.IsAllowedExtension(uploadFileInfo.AbsolutePath, "208207"))
				{
					DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
					if (excelData != null && excelData.Rows.Count > 0)
					{
						string text = "身份证件号*";
						string text2 = "楼栋编号*";
						string text3 = "寝室编号*";
						string columnName = "姓名";
						string columnName2 = "是否寝室长";
						if (!excelData.Columns.Contains(text))
						{
							actionResult.code = "-3";
							actionResult.msg = "文件不包含【身份证件号*】列！";
						}
						else if (!excelData.Columns.Contains(text2))
						{
							actionResult.code = "-4";
							actionResult.msg = "文件不包含【楼栋编号*】列！";
						}
						else if (!excelData.Columns.Contains(text3))
						{
							actionResult.code = "-5";
							actionResult.msg = "文件不包含【寝室编号*】列！";
						}
						else
						{
							int count = excelData.Rows.Count;
							int num = 0;
							int num2 = 1;
							StringBuilder stringBuilder = new StringBuilder();
							SH.BLL.sh_building sh_building = new SH.BLL.sh_building();
							SH.BLL.sh_room sh_room = new SH.BLL.sh_room();
							SH.BLL.sh_users sh_users = new SH.BLL.sh_users();
							YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
							YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
							foreach (object obj in excelData.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								num2++;
								string text4 = dataRow[columnName].ToString();
								string text5 = dataRow[text].ToString();
								string name = dataRow[text2].ToString();
								string name2 = dataRow[text3].ToString();
								string text6 = dataRow[columnName2].ToString();
								if (string.IsNullOrEmpty(text5))
								{
									stringBuilder.Append(string.Concat(new object[]
									{
										"<li>第",
										num2,
										"行，姓名：",
										text4,
										",导入失败。原因：身份证号为空！</li>"
									}));
								}
								else
								{
									string userNameByIdCardNo = aspnet_Users.GetUserNameByIdCardNo(text5);
									string userId = aspnet_Users.GetUserId(userNameByIdCardNo);
									YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(userId));
									if (model == null)
									{
										stringBuilder.Append(string.Concat(new object[]
										{
											"<li>第",
											num2,
											"行，姓名：",
											text4,
											",导入失败。原因：用户不存在！</li>"
										}));
									}
									else if (model.ColumnID != this._ac.modelAreaUser.ColumnID)
									{
										stringBuilder.Append(string.Concat(new object[]
										{
											"<li>第",
											num2,
											"行，姓名：",
											text4,
											",导入失败。原因：不正确的用户，不在指定区域内！</li>"
										}));
									}
									else if (sh_users.UserExists(model.UserId))
									{
										stringBuilder.Append(string.Concat(new object[]
										{
											"<li>第",
											num2,
											"行，姓名：",
											text4,
											",导入失败。原因：用户已经分配寝室，不能重复分配！</li>"
										}));
									}
									else
									{
										SH.Model.sh_building model2 = sh_building.GetModel(this._ac.modelAreaUser.ColumnID, name);
										if (model2 == null)
										{
											stringBuilder.Append(string.Concat(new object[]
											{
												"<li>第",
												num2,
												"行，姓名：",
												text4,
												",导入失败。原因：所属楼栋不存在！</li>"
											}));
										}
										else
										{
											SH.Model.sh_room model3 = sh_room.GetModel(model2.Id, name2);
											if (model3 == null)
											{
												stringBuilder.Append(string.Concat(new object[]
												{
													"<li>第",
													num2,
													"行，姓名：",
													text4,
													",导入失败。原因：所属寝室不存在！</li>"
												}));
											}
											else if (model3.HaveLivedCount + 1 > model3.BedCount)
											{
												stringBuilder.Append(string.Concat(new object[]
												{
													"<li>第",
													num2,
													"行，姓名：",
													text4,
													",导入失败。原因：所属寝室人员已满！</li>"
												}));
											}
											else
											{
												sh_users.Add(new SH.Model.sh_users
												{
													ColumnId = model3.ColumnId,
													ColumnPath = model3.ColumnPath,
													RoomId = model3.Id,
													UserId = model.UserId,
													IsLeader = text6.Equals("是")
												});
												model3.HaveLivedCount++;
												sh_room.Update(model3);
												num++;
											}
										}
									}
								}
							}
							stringBuilder.Insert(0, string.Concat(new object[]
							{
								"<li>总计：",
								count,
								"条数据，成功导入",
								num,
								"条数据，失败",
								(count - num).ToString(),
								"条。</li>"
							}));
							actionResult.code = "0";
							actionResult.msg = stringBuilder.ToString();
						}
					}
					else
					{
						actionResult.code = "-2";
						actionResult.msg = "Excel文件内容为空！";
					}
				}
				else
				{
					actionResult.code = "-1";
					actionResult.msg = "请选择Excel文件！";
					upLoad.DeleteFile(uploadFileInfo.RelativePath);
				}
			}
			else
			{
				actionResult.code = "-1";
				actionResult.msg = "请选择Excel文件！";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000038 RID: 56 RVA: 0x0000A5C0 File Offset: 0x000087C0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000027 RID: 39
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
