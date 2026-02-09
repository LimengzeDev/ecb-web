using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000003 RID: 3
	public class aspnet_Welcome
	{
		// Token: 0x06000013 RID: 19 RVA: 0x00003C5C File Offset: 0x00001E5C
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("ModuleType", "aspnet_Welcome");
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00003C80 File Offset: 0x00001E80
		public bool Exists(string ModuleId, int ModuleType, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from aspnet_Welcome");
			stringBuilder.Append(" where ModuleId=@ModuleId and ModuleType=@ModuleType and ColumnId=@ColumnId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = ModuleId;
			array[1].Value = ModuleType;
			array[2].Value = ColumnId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00003D1C File Offset: 0x00001F1C
		public bool Delete(string ModuleId, int ModuleType, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from aspnet_Welcome ");
			stringBuilder.Append(" where ModuleId=@ModuleId and ModuleType=@ModuleType and ColumnId=@ColumnId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = ModuleId;
			array[1].Value = ModuleType;
			array[2].Value = ColumnId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00003DCC File Offset: 0x00001FCC
		public aspnet_Welcome GetModel(string ModuleId, int ModuleType, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 AppId,ModuleId,ModuleName,ModuleUrl,ParentModuleId,ModulePath,ModuleDepth,IsButton,ButtonID,SortId,ModuleImg,LastEditDate,LastEditBy,ModuleType,ModuleColor,ModuleDescripion,IsShow,HelpUrl,HelpImg,HelpContent,ColumnId,ColumnPath,IsMessage,MessageType,oldModuleId from aspnet_Welcome ");
			stringBuilder.Append(" where ModuleId=@ModuleId and ModuleType=@ModuleType and ColumnId=@ColumnId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = ModuleId;
			array[1].Value = ModuleType;
			array[2].Value = ColumnId;
			aspnet_Welcome aspnet_Welcome = new aspnet_Welcome();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			aspnet_Welcome result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00003EB4 File Offset: 0x000020B4
		public aspnet_Welcome DataRowToModel(DataRow row)
		{
			aspnet_Welcome aspnet_Welcome = new aspnet_Welcome();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["AppId"] != null && row["AppId"].ToString() != "";
				if (flag2)
				{
					aspnet_Welcome.AppId = new Guid(row["AppId"].ToString());
				}
				bool flag3 = row["ModuleId"] != null;
				if (flag3)
				{
					aspnet_Welcome.ModuleId = row["ModuleId"].ToString();
				}
				bool flag4 = row["ModuleName"] != null;
				if (flag4)
				{
					aspnet_Welcome.ModuleName = row["ModuleName"].ToString();
				}
				bool flag5 = row["ModuleUrl"] != null;
				if (flag5)
				{
					aspnet_Welcome.ModuleUrl = row["ModuleUrl"].ToString();
				}
				bool flag6 = row["ParentModuleId"] != null;
				if (flag6)
				{
					aspnet_Welcome.ParentModuleId = row["ParentModuleId"].ToString();
				}
				bool flag7 = row["ModulePath"] != null;
				if (flag7)
				{
					aspnet_Welcome.ModulePath = row["ModulePath"].ToString();
				}
				bool flag8 = row["ModuleDepth"] != null && row["ModuleDepth"].ToString() != "";
				if (flag8)
				{
					aspnet_Welcome.ModuleDepth = new int?(int.Parse(row["ModuleDepth"].ToString()));
				}
				bool flag9 = row["IsButton"] != null && row["IsButton"].ToString() != "";
				if (flag9)
				{
					bool flag10 = row["IsButton"].ToString() == "1" || row["IsButton"].ToString().ToLower() == "true";
					if (flag10)
					{
						aspnet_Welcome.IsButton = true;
					}
					else
					{
						aspnet_Welcome.IsButton = false;
					}
				}
				bool flag11 = row["ButtonID"] != null;
				if (flag11)
				{
					aspnet_Welcome.ButtonID = row["ButtonID"].ToString();
				}
				bool flag12 = row["SortId"] != null && row["SortId"].ToString() != "";
				if (flag12)
				{
					aspnet_Welcome.SortId = new int?(int.Parse(row["SortId"].ToString()));
				}
				bool flag13 = row["ModuleImg"] != null;
				if (flag13)
				{
					aspnet_Welcome.ModuleImg = row["ModuleImg"].ToString();
				}
				bool flag14 = row["LastEditDate"] != null && row["LastEditDate"].ToString() != "";
				if (flag14)
				{
					aspnet_Welcome.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				bool flag15 = row["LastEditBy"] != null && row["LastEditBy"].ToString() != "";
				if (flag15)
				{
					aspnet_Welcome.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
				bool flag16 = row["ModuleType"] != null && row["ModuleType"].ToString() != "";
				if (flag16)
				{
					aspnet_Welcome.ModuleType = int.Parse(row["ModuleType"].ToString());
				}
				bool flag17 = row["ModuleColor"] != null;
				if (flag17)
				{
					aspnet_Welcome.ModuleColor = row["ModuleColor"].ToString();
				}
				bool flag18 = row["ModuleDescripion"] != null;
				if (flag18)
				{
					aspnet_Welcome.ModuleDescripion = row["ModuleDescripion"].ToString();
				}
				bool flag19 = row["IsShow"] != null && row["IsShow"].ToString() != "";
				if (flag19)
				{
					bool flag20 = row["IsShow"].ToString() == "1" || row["IsShow"].ToString().ToLower() == "true";
					if (flag20)
					{
						aspnet_Welcome.IsShow = true;
					}
					else
					{
						aspnet_Welcome.IsShow = false;
					}
				}
				bool flag21 = row["HelpUrl"] != null;
				if (flag21)
				{
					aspnet_Welcome.HelpUrl = row["HelpUrl"].ToString();
				}
				bool flag22 = row["HelpImg"] != null;
				if (flag22)
				{
					aspnet_Welcome.HelpImg = row["HelpImg"].ToString();
				}
				bool flag23 = row["HelpContent"] != null;
				if (flag23)
				{
					aspnet_Welcome.HelpContent = row["HelpContent"].ToString();
				}
				bool flag24 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag24)
				{
					aspnet_Welcome.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag25 = row["ColumnPath"] != null;
				if (flag25)
				{
					aspnet_Welcome.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag26 = row["IsMessage"] != null && row["IsMessage"].ToString() != "";
				if (flag26)
				{
					bool flag27 = row["IsMessage"].ToString() == "1" || row["IsMessage"].ToString().ToLower() == "true";
					if (flag27)
					{
						aspnet_Welcome.IsMessage = true;
					}
					else
					{
						aspnet_Welcome.IsMessage = false;
					}
				}
				bool flag28 = row["MessageType"] != null;
				if (flag28)
				{
					aspnet_Welcome.MessageType = row["MessageType"].ToString();
				}
				bool flag29 = row["oldModuleId"] != null;
				if (flag29)
				{
					aspnet_Welcome.oldModuleId = row["oldModuleId"].ToString();
				}
			}
			return aspnet_Welcome;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00004550 File Offset: 0x00002750
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select AppId,ModuleId,ModuleName,ModuleUrl,ParentModuleId,ModulePath,ModuleDepth,IsButton,ButtonID,SortId,ModuleImg,LastEditDate,LastEditBy,ModuleType,ModuleColor,ModuleDescripion,IsShow,HelpUrl,HelpImg,HelpContent,ColumnId,ColumnPath,IsMessage,MessageType,oldModuleId ");
			stringBuilder.Append(" FROM aspnet_Welcome ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000045B4 File Offset: 0x000027B4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" AppId,ModuleId,ModuleName,ModuleUrl,ParentModuleId,ModulePath,ModuleDepth,IsButton,ButtonID,SortId,ModuleImg,LastEditDate,LastEditBy,ModuleType,ModuleColor,ModuleDescripion,IsShow,HelpUrl,HelpImg,HelpContent,ColumnId,ColumnPath,IsMessage,MessageType,oldModuleId ");
			stringBuilder.Append(" FROM aspnet_Welcome ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00004658 File Offset: 0x00002858
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM aspnet_Welcome ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000046C8 File Offset: 0x000028C8
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.ColumnId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from aspnet_Welcome T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00004794 File Offset: 0x00002994
		public object MoveUp(string ModuleId, int ColumnId, int ModuleType)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.VarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4)
			};
			string storedProcName = "UP_aspnet_Welcome_moveup";
			IDataParameter[] parameters = array;
			return DbHelperSQL.RunProcedure(storedProcName, parameters, null);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000047EC File Offset: 0x000029EC
		public object MoveDown(string ModuleId, int ColumnId, int ModuleType)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.VarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4)
			};
			string storedProcName = "UP_aspnet_Welcome_movedown";
			IDataParameter[] parameters = array;
			return DbHelperSQL.RunProcedure(storedProcName, parameters, null);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00004844 File Offset: 0x00002A44
		public object Del(string ModuleId, int ColumnId, int ModuleType)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.VarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4)
			};
			string storedProcName = "UP_aspnet_Welcome_Delete";
			IDataParameter[] parameters = array;
			return DbHelperSQL.RunProcedure(storedProcName, parameters, null);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x0000489C File Offset: 0x00002A9C
		public bool Add(aspnet_Welcome model)
		{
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
				new SqlParameter("@ModuleType", SqlDbType.Int, 4),
				new SqlParameter("@ModuleColor", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleDescripion", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsShow", SqlDbType.Bit, 1),
				new SqlParameter("@HelpUrl", SqlDbType.NVarChar, 500),
				new SqlParameter("@HelpImg", SqlDbType.NVarChar, 100),
				new SqlParameter("@HelpContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@IsMessage", SqlDbType.Bit, 1),
				new SqlParameter("@MessageType", SqlDbType.NVarChar, 50),
				new SqlParameter("@oldModuleId", SqlDbType.NVarChar, 50)
			};
			array[0].Value = Guid.NewGuid();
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
			array[16].Value = model.IsShow;
			array[17].Value = model.HelpUrl;
			array[18].Value = model.HelpImg;
			array[19].Value = model.HelpContent;
			array[20].Value = model.ColumnId;
			array[21].Value = model.ColumnPath;
			array[22].Value = model.IsMessage;
			array[23].Value = model.MessageType;
			array[24].Value = model.oldModuleId;
			int num = DbHelperSQL.ExecuteSql("UP_aspnet_Welcome_ADD", array, null);
			return num > 0;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00004C40 File Offset: 0x00002E40
		public bool Update(aspnet_Welcome model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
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
				new SqlParameter("@ModuleColor", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleDescripion", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsShow", SqlDbType.Bit, 1),
				new SqlParameter("@HelpUrl", SqlDbType.NVarChar, 500),
				new SqlParameter("@HelpImg", SqlDbType.NVarChar, 100),
				new SqlParameter("@HelpContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@IsMessage", SqlDbType.Bit, 1),
				new SqlParameter("@MessageType", SqlDbType.NVarChar, 50),
				new SqlParameter("@oldModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = model.AppId;
			array[1].Value = model.ModuleName;
			array[2].Value = model.ModuleUrl;
			array[3].Value = model.ParentModuleId;
			array[4].Value = model.ModulePath;
			array[5].Value = model.ModuleDepth;
			array[6].Value = model.IsButton;
			array[7].Value = model.ButtonID;
			array[8].Value = model.SortId;
			array[9].Value = model.ModuleImg;
			array[10].Value = model.LastEditDate;
			array[11].Value = model.LastEditBy;
			array[12].Value = model.ModuleColor;
			array[13].Value = model.ModuleDescripion;
			array[14].Value = model.IsShow;
			array[15].Value = model.HelpUrl;
			array[16].Value = model.HelpImg;
			array[17].Value = model.HelpContent;
			array[18].Value = model.ColumnPath;
			array[19].Value = model.IsMessage;
			array[20].Value = model.MessageType;
			array[21].Value = model.oldModuleId;
			array[22].Value = model.ModuleId;
			array[23].Value = model.ModuleType;
			array[24].Value = model.ColumnId;
			int num = DbHelperSQL.ExecuteSql("UP_aspnet_Welcome_Update", array, null);
			return num > 0;
		}
	}
}
