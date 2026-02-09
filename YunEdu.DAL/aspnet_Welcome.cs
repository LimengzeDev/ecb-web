using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000007 RID: 7
	public class aspnet_Welcome
	{
		// Token: 0x06000042 RID: 66 RVA: 0x00006338 File Offset: 0x00005338
		public bool Exists(string ModuleId, int ColumnId, int ModuleType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4)
			};
			array[0].Value = ModuleId;
			array[1].Value = ColumnId;
			array[2].Value = ModuleType;
			stringBuilder.Append("SELECT count(1) FROM aspnet_Welcome WHERE ModuleId=@ModuleId and  ColumnId=@ColumnId and ModuleType=@ModuleType ");
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x000063DC File Offset: 0x000053DC
		public bool Add(aspnet_Welcome model)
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
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsShow", SqlDbType.Bit, 1),
				new SqlParameter("@HelpContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@HelpImg", SqlDbType.NVarChar, 100),
				new SqlParameter("@HelpUrl", SqlDbType.NVarChar, 500),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@IsMessage", SqlDbType.Bit, 1),
				new SqlParameter("@MessageType", SqlDbType.NVarChar, 50)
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
			array[15].Value = model.IsShow;
			array[16].Value = model.HelpContent;
			array[17].Value = model.HelpImg;
			array[18].Value = model.HelpUrl;
			array[19].Value = model.ColumnId;
			array[20].Value = model.ColumnPath;
			array[21].Value = model.IsMessage;
			array[22].Value = model.MessageType;
			int num;
			DbHelperSQL.RunProcedure("UP_aspnet_Welcome_ADD", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00006748 File Offset: 0x00005748
		public bool Update(aspnet_Welcome model)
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
				new SqlParameter("@ModuleDescripion", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsShow", SqlDbType.Bit, 1),
				new SqlParameter("@HelpContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@HelpImg", SqlDbType.NVarChar, 100),
				new SqlParameter("@HelpUrl", SqlDbType.NVarChar, 500),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@IsMessage", SqlDbType.Bit, 1),
				new SqlParameter("@MessageType", SqlDbType.NVarChar, 50)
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
			array[16].Value = model.IsShow;
			array[17].Value = model.HelpContent;
			array[18].Value = model.HelpImg;
			array[19].Value = model.HelpUrl;
			array[20].Value = model.ColumnId;
			array[21].Value = model.ColumnPath;
			array[22].Value = model.IsMessage;
			array[23].Value = model.MessageType;
			DbHelperSQL.RunProcedure("UP_aspnet_Welcome_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00006ADC File Offset: 0x00005ADC
		public bool Delete(string ModuleId, int ColumnId, int ModuleType)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4)
			};
			array[0].Value = ModuleId;
			array[1].Value = ColumnId;
			array[2].Value = ModuleType;
			DbHelperSQL.RunProcedure("UP_aspnet_Welcome_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00006B78 File Offset: 0x00005B78
		public bool DeleteList(string ModuleIdlist, int ColumnId, int ModuleType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("delete from aspnet_Welcome where AppId='{0}' and ColumnId={2} and ModuleType={3}  and ModuleId in ({1})", ModuleIdlist, ColumnId, ModuleType);
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00006BCC File Offset: 0x00005BCC
		public aspnet_Welcome GetModel(string ModuleId, int ColumnId, int ModuleType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4)
			};
			array[0].Value = ModuleId;
			array[1].Value = ColumnId;
			array[2].Value = ModuleType;
			stringBuilder.Append("SELECT IsMessage,MessageType,ColumnId,ColumnPath,IsShow,ModuleDescripion,ModuleColor, ModuleType,AppId,ModuleId,ModuleName,ModuleUrl,ParentModuleId,ModulePath,ModuleDepth,IsButton,ButtonID,SortId,ModuleImg,LastEditDate,LastEditBy,HelpUrl,HelpImg,HelpContent\r\n\t FROM [aspnet_Welcome] WHERE ModuleId=@ModuleId and ColumnId=@ColumnId and ModuleType=@ModuleType ");
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			aspnet_Welcome result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00006CAC File Offset: 0x00005CAC
		public aspnet_Welcome DataRowToModel(DataRow row)
		{
			aspnet_Welcome aspnet_Welcome = new aspnet_Welcome();
			if (row != null)
			{
				if (row["AppId"] != null && row["AppId"].ToString() != "")
				{
					aspnet_Welcome.AppId = new Guid(row["AppId"].ToString());
				}
				if (row["ModuleId"] != null)
				{
					aspnet_Welcome.ModuleId = row["ModuleId"].ToString();
				}
				if (row["ModuleName"] != null)
				{
					aspnet_Welcome.ModuleName = row["ModuleName"].ToString();
				}
				if (row["ModuleUrl"] != null)
				{
					aspnet_Welcome.ModuleUrl = row["ModuleUrl"].ToString();
				}
				if (row["ParentModuleId"] != null)
				{
					aspnet_Welcome.ParentModuleId = row["ParentModuleId"].ToString();
				}
				if (row["ModulePath"] != null)
				{
					aspnet_Welcome.ModulePath = row["ModulePath"].ToString();
				}
				if (row["ModuleDepth"] != null && row["ModuleDepth"].ToString() != "")
				{
					aspnet_Welcome.ModuleDepth = new int?(int.Parse(row["ModuleDepth"].ToString()));
				}
				if (row["IsButton"] != null && row["IsButton"].ToString() != "")
				{
					if (row["IsButton"].ToString() == "1" || row["IsButton"].ToString().ToLower() == "true")
					{
						aspnet_Welcome.IsButton = true;
					}
					else
					{
						aspnet_Welcome.IsButton = false;
					}
				}
				if (row["ButtonID"] != null)
				{
					aspnet_Welcome.ButtonID = row["ButtonID"].ToString();
				}
				if (row["SortId"] != null && row["SortId"].ToString() != "")
				{
					aspnet_Welcome.SortId = new int?(int.Parse(row["SortId"].ToString()));
				}
				if (row["ModuleImg"] != null)
				{
					aspnet_Welcome.ModuleImg = row["ModuleImg"].ToString();
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					aspnet_Welcome.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["LastEditBy"] != null && row["LastEditBy"].ToString() != "")
				{
					aspnet_Welcome.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
				if (row["ModuleType"] != null && row["ModuleType"].ToString() != "")
				{
					aspnet_Welcome.ModuleType = int.Parse(row["ModuleType"].ToString());
				}
				if (row["ModuleColor"] != null)
				{
					aspnet_Welcome.ModuleColor = row["ModuleColor"].ToString();
				}
				if (row["ModuleDescripion"] != null)
				{
					aspnet_Welcome.ModuleDescripion = row["ModuleDescripion"].ToString();
				}
				if (row["IsShow"] != null && row["IsShow"].ToString() != "")
				{
					if (row["IsShow"].ToString() == "1" || row["IsShow"].ToString().ToLower() == "true")
					{
						aspnet_Welcome.IsShow = true;
					}
					else
					{
						aspnet_Welcome.IsShow = false;
					}
				}
				if (row["HelpImg"] != null)
				{
					aspnet_Welcome.HelpImg = row["HelpImg"].ToString();
				}
				if (row["HelpUrl"] != null)
				{
					aspnet_Welcome.HelpUrl = row["HelpUrl"].ToString();
				}
				if (row["HelpContent"] != null)
				{
					aspnet_Welcome.HelpContent = row["HelpContent"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					aspnet_Welcome.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					aspnet_Welcome.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["IsMessage"] != null && row["IsMessage"].ToString() != "")
				{
					if (row["IsMessage"].ToString() == "1" || row["IsMessage"].ToString().ToLower() == "true")
					{
						aspnet_Welcome.IsMessage = true;
					}
					else
					{
						aspnet_Welcome.IsMessage = false;
					}
				}
				if (row["MessageType"] != null)
				{
					aspnet_Welcome.MessageType = row["MessageType"].ToString();
				}
			}
			return aspnet_Welcome;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000731C File Offset: 0x0000631C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select IsMessage,MessageType,ColumnId,ColumnPath,IsShow,ModuleDescripion,ModuleColor, ModuleType,AppId,ModuleId,ModuleName,ModuleUrl,ParentModuleId,ModulePath,ModuleDepth,IsButton,ButtonID,SortId,ModuleImg,LastEditDate,LastEditBy,HelpUrl,HelpImg,HelpContent ");
			stringBuilder.Append(" FROM aspnet_Welcome ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00007388 File Offset: 0x00006388
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" IsMessage,MessageType,ColumnId,ColumnPath,IsShow,ModuleDescripion,ModuleColor, ModuleType,AppId,ModuleId,ModuleName,ModuleUrl,ParentModuleId,ModulePath,ModuleDepth,IsButton,ButtonID,SortId,ModuleImg,LastEditDate,LastEditBy,HelpUrl,HelpContent ");
			stringBuilder.Append(" ,case when isnull(HelpImg,'')='' then '/Admin/images/icons/Helps/default.png' else HelpImg end HelpImg ");
			stringBuilder.Append(" ,case when charindex('?',ModuleUrl)>0 then ModuleUrl+'&MenuId=' else ModuleUrl+'?MenuId=' end murl ");
			stringBuilder.Append(" FROM aspnet_Welcome ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00007450 File Offset: 0x00006450
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM aspnet_Welcome ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000074C8 File Offset: 0x000064C8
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
			stringBuilder.Append(")AS Row, T.*  from aspnet_Welcome T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00007590 File Offset: 0x00006590
		public DataSet GetModuleTree(string strWhere, int Top = 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ModuleType,IsMessage,MessageType,ColumnId,ColumnPath,ModuleId as id,ParentModuleId as pId,ModuleUrl,ModuleImg,IsButton,ButtonID,case when isnull(ModuleColor,'')='' then '#00a9ec' else ModuleColor end ModuleColor,ModuleName,ModuleName+(case when isnull(ModuleDescripion,'')<>'' then '【'+ModuleDescripion+'】' else '' end) as name,'false' as 'open' ");
			stringBuilder.Append(" FROM aspnet_Welcome ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by  sortId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00007638 File Offset: 0x00006638
		public DataSet GetModuleTreeNew(string strWhere, int Top = 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append("   t.id,t.name, t.pId, t.IsSystem, t.IsButton, t.ModuleType, t.ModuleId, t.IsEnable,t.IsShow,t.SortId,iconSkin from (\r\n                                                select convert(nvarchar(100),ApplicationId) as id,[Description] as name, convert(nvarchar(100),ParentId) as pId, IsSystem,0 as IsButton\r\n                                                ,0 as ModuleType,case when isnull(AppCode,'')='' then '0' else AppCode end as ModuleId,IsEnable,1 as IsShow,SortId\r\n                                                ,case when IsSystem=1 then 'ZTreeIcon01' else 'ZTreeIcon02' end as iconSkin from aspnet_Applications\r\n                                                union ALL\r\n                                                select ModuleId as id,ModuleName as name,case when ParentModuleId='0' then convert(nvarchar(100),AppId) else ParentModuleId end as pId\r\n                                                ,2 as IsSystem,IsButton, ModuleType,ModuleId as ModuleId,1 as IsEnable,IsShow,SortId \r\n                                                ,case when IsButton=1 then 'ZTreeIcon04' else case when isnull(ModuleUrl,'')='' then 'ZTreeIcon02' else 'ZTreeIcon03' end end as iconSkin from aspnet_Welcome \r\n                                                ) t ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by t.ModuleType,t.SortId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000076D4 File Offset: 0x000066D4
		public void MoveUp(string ModuleId, int ColumnId, int ModuleType)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4)
			};
			array[0].Value = ModuleId;
			array[1].Value = ColumnId;
			array[2].Value = ModuleType;
			int num;
			DbHelperSQL.RunProcedure("UP_aspnet_Welcome_moveup", array, out num, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00007758 File Offset: 0x00006758
		public void MoveDown(string ModuleId, int ColumnId, int ModuleType)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4)
			};
			array[0].Value = ModuleId;
			array[1].Value = ColumnId;
			array[2].Value = ModuleType;
			int num;
			DbHelperSQL.RunProcedure("UP_aspnet_Welcome_movedown", array, out num, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000077DC File Offset: 0x000067DC
		public string GetMaxModuleId(string parentModuleId, int ColumnId, int ModuleType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ParentModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4)
			};
			array[0].Value = parentModuleId;
			array[1].Value = ColumnId;
			array[2].Value = ModuleType;
			stringBuilder.Append("select MAX(ModuleId) FROM aspnet_Welcome where ColumnId=@ColumnId and ModuleType=@ModuleType and ParentModuleId=@ParentModuleId");
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			string result;
			if (single == null)
			{
				result = "";
			}
			else
			{
				result = single.ToString();
			}
			return result;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00007894 File Offset: 0x00006894
		public string GetMaxModuleId(string parentModuleId, int ModuleType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ParentModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4)
			};
			array[0].Value = parentModuleId;
			array[1].Value = ModuleType;
			stringBuilder.Append("select MAX(ModuleId) FROM aspnet_Welcome where  ModuleType=@ModuleType and ParentModuleId=@ParentModuleId");
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			string result;
			if (single == null)
			{
				result = "";
			}
			else
			{
				result = single.ToString();
			}
			return result;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00007930 File Offset: 0x00006930
		public bool IsHasChild(string parentModuleId, int ColumnId, int ModuleType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ParentModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4)
			};
			array[0].Value = parentModuleId;
			array[1].Value = ColumnId;
			array[2].Value = ModuleType;
			stringBuilder.Append("select count(0) FROM aspnet_Welcome where  ColumnId=@ColumnId and ModuleType=@ModuleType and ParentModuleId=@ParentModuleId");
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000079C8 File Offset: 0x000069C8
		public bool ExistsWelcome(int ModuleType, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleType", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = ModuleType;
			array[1].Value = ColumnId;
			stringBuilder.Append("select count(0) FROM aspnet_Welcome where ColumnId=@ColumnId and ModuleType=@ModuleType and  ParentModuleId=0 and IsShow=1");
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}
	}
}
