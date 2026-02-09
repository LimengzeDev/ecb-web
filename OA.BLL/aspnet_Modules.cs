using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000004 RID: 4
	public class aspnet_Modules
	{
		// Token: 0x0600001D RID: 29 RVA: 0x00004110 File Offset: 0x00002310
		public bool Exists(Guid AppId, string ModuleId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ModuleId;
			array[1].Value = AppId;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_aspnet_Modules_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x0000417C File Offset: 0x0000237C
		public bool Add(aspnet_Modules model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@ParentModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModulePath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ModuleDepth", SqlDbType.Int, 4),
				new SqlParameter("@IsButton", SqlDbType.Bit, 1),
				new SqlParameter("@ButtonID", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleImg", SqlDbType.NVarChar, 100),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleType", SqlDbType.Int),
				new SqlParameter("@ModuleColor", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleDescripion", SqlDbType.NVarChar, 255),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ModuleId;
			array[1].Value = model.ModuleName;
			array[2].Value = model.ModuleUrl;
			array[3].Value = model.ParentModuleId;
			array[4].Value = model.ModulePath;
			array[5].Value = model.ModuleDepth;
			array[6].Value = model.IsButton;
			array[7].Value = model.ButtonID;
			array[8].Value = model.ModuleImg;
			array[9].Value = model.LastEditDate;
			array[10].Value = model.LastEditBy;
			array[11].Value = model.ModuleType;
			array[12].Value = model.ModuleColor;
			array[13].Value = model.ModuleDescripion;
			array[14].Value = model.AppId;
			int num;
			DbHelperSQL.RunProcedure("UP_aspnet_Modules_ADD", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000043A8 File Offset: 0x000025A8
		public bool Update(aspnet_Modules model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@ParentModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModulePath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ModuleDepth", SqlDbType.Int, 4),
				new SqlParameter("@IsButton", SqlDbType.Bit, 1),
				new SqlParameter("@ButtonID", SqlDbType.NVarChar, 50),
				new SqlParameter("@SortId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleImg", SqlDbType.NVarChar, 100),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleType", SqlDbType.Int),
				new SqlParameter("@ModuleColor", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleDescripion", SqlDbType.NVarChar, 255)
			};
			array[0].Value = model.AppId;
			array[1].Value = model.ModuleId;
			array[2].Value = model.ModuleName;
			array[3].Value = model.ModuleUrl;
			array[4].Value = model.ParentModuleId;
			array[5].Value = model.ModulePath;
			array[6].Value = model.ModuleDepth;
			array[7].Value = model.IsButton;
			array[8].Value = model.ButtonID;
			array[9].Value = model.SortId;
			array[10].Value = model.ModuleImg;
			array[11].Value = model.LastEditDate;
			array[12].Value = model.LastEditBy;
			array[13].Value = model.ModuleType;
			array[14].Value = model.ModuleColor;
			array[15].Value = model.ModuleDescripion;
			DbHelperSQL.RunProcedure("UP_aspnet_Modules_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000045FC File Offset: 0x000027FC
		public bool Delete(Guid AppId, string ModuleId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ModuleId;
			array[1].Value = AppId;
			DbHelperSQL.RunProcedure("UP_aspnet_Modules_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00004668 File Offset: 0x00002868
		public bool DeleteList(Guid AppId, string ModuleIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("delete from aspnet_Modules where AppId='{0}' and ModuleId in ({1})", AppId, ModuleIdlist);
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000046A8 File Offset: 0x000028A8
		public aspnet_Modules GetModel(Guid AppId, string ModuleId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ModuleId;
			array[1].Value = AppId;
			new aspnet_Modules();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_aspnet_Modules_GetModel", array, "ds", DbHelperSQL.CommonConnection);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x0000474C File Offset: 0x0000294C
		public List<aspnet_Modules> GetModelList(string strWhere)
		{
			DataSet list = this.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00004774 File Offset: 0x00002974
		public List<aspnet_Modules> DataTableToList(DataTable dt)
		{
			List<aspnet_Modules> list = new List<aspnet_Modules>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					aspnet_Modules aspnet_Modules = this.DataRowToModel(dt.Rows[i]);
					if (aspnet_Modules != null)
					{
						list.Add(aspnet_Modules);
					}
				}
			}
			return list;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000047C4 File Offset: 0x000029C4
		public aspnet_Modules DataRowToModel(DataRow row)
		{
			aspnet_Modules aspnet_Modules = new aspnet_Modules();
			if (row != null)
			{
				if (row["AppId"] != null && row["AppId"].ToString() != "")
				{
					aspnet_Modules.AppId = new Guid(row["AppId"].ToString());
				}
				if (row["ModuleId"] != null)
				{
					aspnet_Modules.ModuleId = row["ModuleId"].ToString();
				}
				if (row["ModuleName"] != null)
				{
					aspnet_Modules.ModuleName = row["ModuleName"].ToString();
				}
				if (row["ModuleUrl"] != null)
				{
					aspnet_Modules.ModuleUrl = row["ModuleUrl"].ToString();
				}
				if (row["ParentModuleId"] != null)
				{
					aspnet_Modules.ParentModuleId = row["ParentModuleId"].ToString();
				}
				if (row["ModulePath"] != null)
				{
					aspnet_Modules.ModulePath = row["ModulePath"].ToString();
				}
				if (row["ModuleDepth"] != null && row["ModuleDepth"].ToString() != "")
				{
					aspnet_Modules.ModuleDepth = new int?(int.Parse(row["ModuleDepth"].ToString()));
				}
				if (row["IsButton"] != null && row["IsButton"].ToString() != "")
				{
					if (row["IsButton"].ToString() == "1" || row["IsButton"].ToString().ToLower() == "true")
					{
						aspnet_Modules.IsButton = true;
					}
					else
					{
						aspnet_Modules.IsButton = false;
					}
				}
				if (row["ButtonID"] != null)
				{
					aspnet_Modules.ButtonID = row["ButtonID"].ToString();
				}
				if (row["SortId"] != null && row["SortId"].ToString() != "")
				{
					aspnet_Modules.SortId = new int?(int.Parse(row["SortId"].ToString()));
				}
				if (row["ModuleImg"] != null)
				{
					aspnet_Modules.ModuleImg = row["ModuleImg"].ToString();
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					aspnet_Modules.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["LastEditBy"] != null && row["LastEditBy"].ToString() != "")
				{
					aspnet_Modules.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
				if (row["ModuleType"] != null && row["ModuleType"].ToString() != "")
				{
					aspnet_Modules.ModuleType = int.Parse(row["ModuleType"].ToString());
				}
				if (row["ModuleColor"] != null)
				{
					aspnet_Modules.ModuleColor = row["ModuleColor"].ToString();
				}
				if (row["ModuleDescripion"] != null)
				{
					aspnet_Modules.ModuleDescripion = row["ModuleDescripion"].ToString();
				}
			}
			return aspnet_Modules;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00004B38 File Offset: 0x00002D38
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ModuleDescripion,ModuleColor, ModuleType,AppId,ModuleId,ModuleName,ModuleUrl,ParentModuleId,ModulePath,ModuleDepth,IsButton,ButtonID,SortId,ModuleImg,LastEditDate,LastEditBy ");
			stringBuilder.Append(" FROM aspnet_Modules ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00004B98 File Offset: 0x00002D98
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ModuleDescripion,ModuleColor, ModuleType,AppId,ModuleId,ModuleName,ModuleUrl,ParentModuleId,ModulePath,ModuleDepth,IsButton,ButtonID,SortId,ModuleImg,LastEditDate,LastEditBy ");
			stringBuilder.Append(" FROM aspnet_Modules ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00004C34 File Offset: 0x00002E34
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM aspnet_Modules ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00004C94 File Offset: 0x00002E94
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.ModuleId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from aspnet_Modules T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00004D4C File Offset: 0x00002F4C
		public DataSet GetModuleTree(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ModuleId as id,ParentModuleId as pId,ModuleUrl,ModuleImg,ModuleColor,ModuleName,ModuleName+(case when isnull(ModuleDescripion,'')<>'' then '【'+ModuleDescripion+'】' else '' end) as name,'true' as 'open' ");
			stringBuilder.Append(" FROM aspnet_Modules ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by  sortId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00004DB8 File Offset: 0x00002FB8
		public void MoveUp(Guid AppId, string ModuleId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ModuleId;
			array[1].Value = AppId;
			int num;
			DbHelperSQL.RunProcedure("UP_aspnet_Modules_moveup", array, out num, DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00004E1C File Offset: 0x0000301C
		public void MoveDown(Guid AppId, string ModuleId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ModuleId;
			array[1].Value = AppId;
			int num;
			DbHelperSQL.RunProcedure("UP_aspnet_Modules_movedown", array, out num, DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00004E80 File Offset: 0x00003080
		public string GetMaxModuleId(Guid AppId, string parentModuleId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ParentModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = parentModuleId;
			array[1].Value = AppId;
			stringBuilder.Append("select MAX(ModuleId) FROM aspnet_Modules where AppId=@AppId and ParentModuleId=@ParentModuleId");
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			if (single == null)
			{
				return "";
			}
			return single.ToString();
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00004F04 File Offset: 0x00003104
		public bool IsHasChild(Guid AppId, string parentModuleId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ParentModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = parentModuleId;
			array[1].Value = AppId;
			stringBuilder.Append("select count(0) FROM aspnet_Modules where AppId=@AppId and ParentModuleId=@ParentModuleId");
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}
	}
}
