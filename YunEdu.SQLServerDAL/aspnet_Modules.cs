using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000002 RID: 2
	public class aspnet_Modules : Iaspnet_Modules
	{
		// Token: 0x06000002 RID: 2 RVA: 0x0000205C File Offset: 0x0000025C
		public bool Exists(Guid AppId, string ModuleId, int ColumnId, int ModuleType)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4)
			};
			array[0].Value = ModuleId;
			array[1].Value = AppId;
			array[2].Value = ColumnId;
			array[3].Value = ModuleType;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_aspnet_Modules_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x0000211C File Offset: 0x0000031C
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
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsShow", SqlDbType.Bit, 1),
				new SqlParameter("@HelpContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@HelpImg", SqlDbType.NVarChar, 100),
				new SqlParameter("@HelpUrl", SqlDbType.NVarChar, 500),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@IsMessage", SqlDbType.Bit, 1),
				new SqlParameter("@MessageType", SqlDbType.NVarChar, 50),
				new SqlParameter("@HelpMemo", SqlDbType.NVarChar, -1),
				new SqlParameter("@HelpVideo", SqlDbType.NVarChar, 1000)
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
			array[23].Value = model.HelpMemo;
			array[24].Value = model.HelpVideo;
			int num;
			DbHelperSQL.RunProcedure("UP_aspnet_Modules_ADD", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000024CC File Offset: 0x000006CC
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
				new SqlParameter("@ModuleDescripion", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsShow", SqlDbType.Bit, 1),
				new SqlParameter("@HelpContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@HelpImg", SqlDbType.NVarChar, 100),
				new SqlParameter("@HelpUrl", SqlDbType.NVarChar, 500),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@IsMessage", SqlDbType.Bit, 1),
				new SqlParameter("@MessageType", SqlDbType.NVarChar, 50),
				new SqlParameter("@HelpMemo", SqlDbType.NVarChar, -1),
				new SqlParameter("@HelpVideo", SqlDbType.NVarChar, 1000)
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
			array[24].Value = model.HelpMemo;
			array[25].Value = model.HelpVideo;
			DbHelperSQL.RunProcedure("UP_aspnet_Modules_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000028A4 File Offset: 0x00000AA4
		public bool Delete(Guid AppId, string ModuleId, int ColumnId, int ModuleType)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4)
			};
			array[0].Value = ModuleId;
			array[1].Value = AppId;
			array[2].Value = ColumnId;
			array[3].Value = ModuleType;
			DbHelperSQL.RunProcedure("UP_aspnet_Modules_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002960 File Offset: 0x00000B60
		public bool DeleteList(Guid AppId, string ModuleIdlist, int ColumnId, int ModuleType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("delete from aspnet_Modules where AppId='{0}' and ColumnId={2} and ModuleType={3}  and ModuleId in ({1})", new object[]
			{
				AppId,
				ModuleIdlist,
				ColumnId,
				ModuleType
			});
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000029D4 File Offset: 0x00000BD4
		public aspnet_Modules GetModel(Guid AppId, string ModuleId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select *  FROM aspnet_Modules where AppId=@AppId and ModuleId=@ModuleId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50)
			};
			array[0].Value = AppId;
			array[1].Value = ModuleId;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			aspnet_Modules result;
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

		// Token: 0x06000008 RID: 8 RVA: 0x00002A94 File Offset: 0x00000C94
		public aspnet_Modules GetModel(Guid AppId, string ModuleId, int ColumnId, int ModuleType)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4)
			};
			array[0].Value = ModuleId;
			array[1].Value = AppId;
			array[2].Value = ColumnId;
			array[3].Value = ModuleType;
			aspnet_Modules aspnet_Modules = new aspnet_Modules();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_aspnet_Modules_GetModel", array, "ds", DbHelperSQL.CommonConnection);
			aspnet_Modules result;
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

		// Token: 0x06000009 RID: 9 RVA: 0x00002B90 File Offset: 0x00000D90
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
				if (row["IsShow"] != null && row["IsShow"].ToString() != "")
				{
					if (row["IsShow"].ToString() == "1" || row["IsShow"].ToString().ToLower() == "true")
					{
						aspnet_Modules.IsShow = true;
					}
					else
					{
						aspnet_Modules.IsShow = false;
					}
				}
				if (row["HelpImg"] != null)
				{
					aspnet_Modules.HelpImg = row["HelpImg"].ToString();
				}
				if (row["HelpUrl"] != null)
				{
					aspnet_Modules.HelpUrl = row["HelpUrl"].ToString();
				}
				if (row["HelpContent"] != null)
				{
					aspnet_Modules.HelpContent = row["HelpContent"].ToString();
				}
				if (row["HelpVideo"] != null)
				{
					aspnet_Modules.HelpVideo = row["HelpVideo"].ToString();
				}
				if (row["HelpMemo"] != null)
				{
					aspnet_Modules.HelpMemo = row["HelpMemo"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					aspnet_Modules.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					aspnet_Modules.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["IsMessage"] != null && row["IsMessage"].ToString() != "")
				{
					if (row["IsMessage"].ToString() == "1" || row["IsMessage"].ToString().ToLower() == "true")
					{
						aspnet_Modules.IsMessage = true;
					}
					else
					{
						aspnet_Modules.IsMessage = false;
					}
				}
				if (row["MessageType"] != null)
				{
					aspnet_Modules.MessageType = row["MessageType"].ToString();
				}
			}
			return aspnet_Modules;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00003258 File Offset: 0x00001458
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select IsMessage,MessageType,ColumnId,ColumnPath,IsShow,ModuleDescripion,ModuleColor, ModuleType,AppId,ModuleId,ModuleName,ModuleUrl,ParentModuleId,ModulePath,ModuleDepth,IsButton,ButtonID,SortId,ModuleImg,LastEditDate,LastEditBy,HelpUrl,HelpImg,HelpContent,HelpMemo,HelpVideo ");
			stringBuilder.Append(" FROM aspnet_Modules ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000032C4 File Offset: 0x000014C4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append("ModuleId as id,ModuleName as name,ParentModuleId as pId,'true' as [open], IsMessage,MessageType,ColumnId,ColumnPath,IsShow,ModuleDescripion,ModuleColor, ModuleType,AppId,ModuleId,ModuleName,ModuleUrl,ParentModuleId,ModulePath,ModuleDepth,IsButton,ButtonID,SortId,ModuleImg,LastEditDate,LastEditBy,HelpUrl,HelpContent,HelpMemo,HelpVideo ");
			stringBuilder.Append(" ,case when isnull(HelpImg,'')='' then '/Admin/images/icons/Helps/default.png' else HelpImg end HelpImg ");
			stringBuilder.Append(" ,case when charindex('?',ModuleUrl)>0 then ModuleUrl+'&MenuId=' else ModuleUrl+'?MenuId=' end murl ");
			stringBuilder.Append(" FROM aspnet_Modules ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000338C File Offset: 0x0000158C
		public DataSet GetListNew(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" IsMessage,MessageType,ColumnId,ColumnPath,IsShow,ModuleDescripion,ModuleColor, ModuleType,AppId,ModuleId,ModuleName,ModuleUrl,ParentModuleId,ModulePath,ModuleDepth,IsButton,ButtonID,SortId,ModuleImg,LastEditDate,LastEditBy,HelpUrl,HelpContent, HelpImg,murl,IsSystem,IsEnable ");
			stringBuilder.Append("  from (");
			stringBuilder.Append("select 0 IsMessage,'' MessageType,0 ColumnId,'' ColumnPath,1 IsShow,Description ModuleDescripion,'' ModuleColor, 1 ModuleType,ApplicationId AppId,AppCode ModuleId,Description ModuleName\r\n                                             ,AppUrl ModuleUrl,'0' ParentModuleId,AppCode ModulePath,1 ModuleDepth,0 IsButton,'' ButtonID,SortId,AppIcon ModuleImg,'' LastEditDate,null LastEditBy,'' HelpUrl,'' HelpContent\r\n                                             ,'' HelpImg,case when charindex('?',AppUrl)>0 then AppUrl+'&MenuId=' else AppUrl+'?MenuId=' end murl ,IsSystem,IsEnable\r\n                                            FROM aspnet_Applications where  IsSystem=1 and IsEnable=1 and isnull(AppUrl,'')=''\r\n                                            union all\r\n                                            select IsMessage,MessageType,ColumnId,ColumnPath,IsShow,ModuleDescripion,ModuleColor, ModuleType,AppId,ModuleId,ModuleName\r\n                                             ,ModuleUrl,left(ModuleId,len(ModuleId)-2) ParentModuleId,ModulePath,ModuleDepth+1 ModuleDepth,IsButton,ButtonID,SortId,ModuleImg,LastEditDate,LastEditBy,HelpUrl,HelpContent\r\n                                             ,case when isnull(HelpImg,'')='' then '/Admin/images/icons/Helps/default.png' else HelpImg end HelpImg\r\n                                             ,case when charindex('?',ModuleUrl)>0 then ModuleUrl+'&MenuId=' else ModuleUrl+'?MenuId=' end murl \r\n                                            ,0 IsSystem,0 IsEnable\r\n                                            FROM aspnet_Modules ) t");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00003448 File Offset: 0x00001648
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM aspnet_Modules ");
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

		// Token: 0x0600000E RID: 14 RVA: 0x000034C0 File Offset: 0x000016C0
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

		// Token: 0x0600000F RID: 15 RVA: 0x00003588 File Offset: 0x00001788
		public DataSet GetModuleTree(string strWhere, int Top = 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ModuleType,IsMessage,MessageType,ColumnId,ColumnPath,ModuleId as id,ParentModuleId as pId,ModuleUrl,ModuleImg,IsButton,ButtonID,case when isnull(ModuleColor,'')='' then '#00a9ec' else ModuleColor end ModuleColor,ModuleName,ModuleName+(case when isnull(ModuleDescripion,'')<>'' then '【'+ModuleDescripion+'】' else '' end) as name,'false' as 'open' ");
			stringBuilder.Append(" FROM aspnet_Modules ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by  sortId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00003630 File Offset: 0x00001830
		public DataSet GetModuleTreeNew(string strWhere, int Top = 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append("   t.id,t.name, t.pId, t.IsSystem, t.IsButton, t.ModuleType, t.ModuleId, t.IsEnable,t.IsShow,t.SortId,iconSkin from (\r\n                                                select convert(nvarchar(100),ApplicationId) as id,[Description] as name, convert(nvarchar(100),ParentId) as pId, IsSystem,0 as IsButton\r\n                                                ,0 as ModuleType,case when isnull(AppCode,'')='' then '0' else AppCode end as ModuleId,IsEnable,1 as IsShow,SortId\r\n                                                ,case when IsSystem=1 then 'ZTreeIcon01' else 'ZTreeIcon02' end as iconSkin from aspnet_Applications\r\n                                                union ALL\r\n                                                select ModuleId as id,ModuleName+(case when isnull(ModuleDescripion,'')<>'' then '【'+ModuleDescripion+'】' else '' end) as name,case when ModuleDepth=1 then convert(nvarchar(100),AppId) else ParentModuleId end as pId\r\n                                                ,2 as IsSystem,IsButton, ModuleType,ModuleId as ModuleId,1 as IsEnable,IsShow,SortId \r\n                                                ,case when IsButton=1 then 'ZTreeIcon04' else case when isnull(ModuleUrl,'')='' then 'ZTreeIcon02' else 'ZTreeIcon03' end end as iconSkin from aspnet_Modules \r\n                                                ) t ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by t.ModuleType,t.IsSystem,t.SortId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000036CC File Offset: 0x000018CC
		public void MoveUp(Guid AppId, string ModuleId, int ColumnId, int ModuleType)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4)
			};
			array[0].Value = ModuleId;
			array[1].Value = AppId;
			array[2].Value = ColumnId;
			array[3].Value = ModuleType;
			int num;
			DbHelperSQL.RunProcedure("UP_aspnet_Modules_moveup", array, out num, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00003770 File Offset: 0x00001970
		public void MoveDown(Guid AppId, string ModuleId, int ColumnId, int ModuleType)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4)
			};
			array[0].Value = ModuleId;
			array[1].Value = AppId;
			array[2].Value = ColumnId;
			array[3].Value = ModuleType;
			int num;
			DbHelperSQL.RunProcedure("UP_aspnet_Modules_movedown", array, out num, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00003814 File Offset: 0x00001A14
		public string GetMaxModuleId(Guid AppId, string parentModuleId, int ColumnId, int ModuleType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ParentModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4)
			};
			array[0].Value = parentModuleId;
			array[1].Value = AppId;
			array[2].Value = ColumnId;
			array[3].Value = ModuleType;
			stringBuilder.Append("select MAX(ModuleId) FROM aspnet_Modules where AppId=@AppId and ColumnId=@ColumnId and ModuleType=@ModuleType and ParentModuleId=@ParentModuleId");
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

		// Token: 0x06000014 RID: 20 RVA: 0x000038F0 File Offset: 0x00001AF0
		public bool IsHasChild(Guid AppId, string parentModuleId, int ColumnId, int ModuleType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ParentModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4)
			};
			array[0].Value = parentModuleId;
			array[1].Value = AppId;
			array[2].Value = ColumnId;
			array[3].Value = ModuleType;
			stringBuilder.Append("select count(0) FROM aspnet_Modules where AppId=@AppId and ColumnId=@ColumnId and ModuleType=@ModuleType and ParentModuleId=@ParentModuleId");
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000039A8 File Offset: 0x00001BA8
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
			stringBuilder.Append("select count(0) FROM aspnet_Modules where  ColumnId=@ColumnId and ModuleType=@ModuleType and ParentModuleId=@ParentModuleId");
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00003A40 File Offset: 0x00001C40
		public bool ExistsWelcome(Guid AppId, int ModuleType, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleType", SqlDbType.Int, 4),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = ModuleType;
			array[1].Value = AppId;
			array[2].Value = ColumnId;
			stringBuilder.Append("select count(0) FROM aspnet_Modules where AppId=@AppId and ColumnId=@ColumnId and ModuleType=@ModuleType and  ParentModuleId=0 and IsShow=1");
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00003ADC File Offset: 0x00001CDC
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
			stringBuilder.Append("select count(0) FROM aspnet_Modules where  ColumnId=@ColumnId and ModuleType=@ModuleType and  ParentModuleId=0 and IsShow=1");
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}
	}
}
