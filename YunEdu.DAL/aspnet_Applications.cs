using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.Common;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000017 RID: 23
	public class aspnet_Applications
	{
		// Token: 0x06000121 RID: 289 RVA: 0x000180A4 File Offset: 0x000170A4
		public bool Exists(Guid ApplicationId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ApplicationId;
			int num2;
			int num = DbHelperSQL.RunProcedure("aspnet_Applications_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x0001810C File Offset: 0x0001710C
		public bool Exists(string ApplicationName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationName", SqlDbType.NVarChar, 256)
			};
			array[0].Value = ApplicationName;
			stringBuilder.Append("select count(0) FROM aspnet_Applications where ApplicationName=@ApplicationName");
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00018168 File Offset: 0x00017168
		public bool Exists(string oldAppCode, string newAppCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@oldAppCode", SqlDbType.NVarChar, 4),
				new SqlParameter("@newAppCode", SqlDbType.NVarChar, 4)
			};
			array[0].Value = oldAppCode;
			array[1].Value = newAppCode;
			stringBuilder.Append("select count(0) FROM aspnet_Applications where AppCode=@newAppCode and AppCode<>@oldAppCode");
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000181DC File Offset: 0x000171DC
		public bool Add(aspnet_Applications model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationName", SqlDbType.NVarChar, 256),
				new SqlParameter("@LoweredApplicationName", SqlDbType.NVarChar, 256),
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Description", SqlDbType.NVarChar, 256),
				new SqlParameter("@SortId", SqlDbType.Int, 4),
				new SqlParameter("@ParentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Depth", SqlDbType.Int, 4),
				new SqlParameter("@AppCode", SqlDbType.NVarChar, 4),
				new SqlParameter("@IsSystem", SqlDbType.Bit, 1),
				new SqlParameter("@IsEnable", SqlDbType.Bit, 1),
				new SqlParameter("@AppIcon", SqlDbType.NVarChar, 255),
				new SqlParameter("@AppUrl", SqlDbType.NVarChar, 255)
			};
			array[0].Value = model.ApplicationName;
			array[1].Value = model.LoweredApplicationName;
			array[2].Value = Guid.NewGuid();
			array[3].Value = model.Description;
			array[4].Value = model.SortId;
			if (model.ParentId == Guid.Empty)
			{
				array[5].Value = DBNull.Value;
			}
			else
			{
				array[5].Value = model.ParentId;
			}
			array[6].Value = model.Depth;
			array[7].Value = model.AppCode;
			array[8].Value = model.IsSystem;
			array[9].Value = model.IsEnable;
			array[10].Value = model.AppIcon;
			array[11].Value = model.AppUrl;
			DbHelperSQL.RunProcedure("aspnet_Applications_ADD", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x000183F8 File Offset: 0x000173F8
		public bool Update(aspnet_Applications model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationName", SqlDbType.NVarChar, 256),
				new SqlParameter("@LoweredApplicationName", SqlDbType.NVarChar, 256),
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Description", SqlDbType.NVarChar, 256),
				new SqlParameter("@SortId", SqlDbType.Int, 4),
				new SqlParameter("@ParentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Depth", SqlDbType.Int, 4),
				new SqlParameter("@AppCode", SqlDbType.NVarChar, 4),
				new SqlParameter("@IsSystem", SqlDbType.Bit, 1),
				new SqlParameter("@IsEnable", SqlDbType.Bit, 1),
				new SqlParameter("@AppIcon", SqlDbType.NVarChar, 255),
				new SqlParameter("@AppUrl", SqlDbType.NVarChar, 255)
			};
			array[0].Value = model.ApplicationName;
			array[1].Value = model.LoweredApplicationName;
			array[2].Value = model.ApplicationId;
			array[3].Value = model.Description;
			array[4].Value = model.SortId;
			if (model.ParentId == Guid.Empty)
			{
				array[5].Value = DBNull.Value;
			}
			else
			{
				array[5].Value = model.ParentId;
			}
			array[6].Value = model.Depth;
			array[7].Value = model.AppCode;
			array[8].Value = model.IsSystem;
			array[9].Value = model.IsEnable;
			array[10].Value = model.AppIcon;
			array[11].Value = model.AppUrl;
			DbHelperSQL.RunProcedure("aspnet_Applications_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00018614 File Offset: 0x00017614
		public bool Delete(Guid ApplicationId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ApplicationId;
			DbHelperSQL.RunProcedure("aspnet_Applications_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00018678 File Offset: 0x00017678
		public bool DeleteList(string ApplicationIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from aspnet_Applications ");
			stringBuilder.Append(" where ApplicationId in (" + ApplicationIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x000186D8 File Offset: 0x000176D8
		public aspnet_Applications GetModel(Guid ApplicationId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ApplicationId;
			aspnet_Applications aspnet_Applications = new aspnet_Applications();
			DataSet dataSet = DbHelperSQL.RunProcedure("aspnet_Applications_GetModel", array, "ds", DbHelperSQL.CommonConnection);
			aspnet_Applications result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				aspnet_Applications.ApplicationName = dataSet.Tables[0].Rows[0]["ApplicationName"].ToString();
				aspnet_Applications.LoweredApplicationName = dataSet.Tables[0].Rows[0]["LoweredApplicationName"].ToString();
				if (dataSet.Tables[0].Rows[0]["ApplicationId"].ToString() != "")
				{
					aspnet_Applications.ApplicationId = new Guid(dataSet.Tables[0].Rows[0]["ApplicationId"].ToString());
				}
				aspnet_Applications.Description = dataSet.Tables[0].Rows[0]["Description"].ToString();
				if (dataSet.Tables[0].Rows[0]["SortId"] != null && dataSet.Tables[0].Rows[0]["SortId"].ToString() != "")
				{
					aspnet_Applications.SortId = int.Parse(dataSet.Tables[0].Rows[0]["SortId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ParentId"].ToString() != "")
				{
					aspnet_Applications.ParentId = new Guid(dataSet.Tables[0].Rows[0]["ParentId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["Depth"] != null && dataSet.Tables[0].Rows[0]["Depth"].ToString() != "")
				{
					aspnet_Applications.Depth = int.Parse(dataSet.Tables[0].Rows[0]["Depth"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["AppCode"] != null)
				{
					aspnet_Applications.AppCode = dataSet.Tables[0].Rows[0]["AppCode"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["IsSystem"] != null && dataSet.Tables[0].Rows[0]["IsSystem"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsSystem"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsSystem"].ToString().ToLower() == "true")
					{
						aspnet_Applications.IsSystem = true;
					}
					else
					{
						aspnet_Applications.IsSystem = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsEnable"] != null && dataSet.Tables[0].Rows[0]["IsEnable"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsEnable"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsEnable"].ToString().ToLower() == "true")
					{
						aspnet_Applications.IsEnable = true;
					}
					else
					{
						aspnet_Applications.IsEnable = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["AppIcon"] != null)
				{
					aspnet_Applications.AppIcon = dataSet.Tables[0].Rows[0]["AppIcon"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["AppUrl"] != null)
				{
					aspnet_Applications.AppUrl = dataSet.Tables[0].Rows[0]["AppUrl"].ToString();
				}
				result = aspnet_Applications;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00018CD0 File Offset: 0x00017CD0
		public aspnet_Applications GetModel(string ApplicationName)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationName", SqlDbType.NVarChar, 256)
			};
			array[0].Value = ApplicationName;
			string sqlstring = "select SortId,ApplicationName,LoweredApplicationName,ApplicationId,Description,ParentId,Depth,AppCode,IsSystem,IsEnable,AppIcon,AppUrl from aspnet_Applications where ApplicationName=@ApplicationName";
			aspnet_Applications aspnet_Applications = new aspnet_Applications();
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, DbHelperSQL.CommonConnection);
			aspnet_Applications result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				aspnet_Applications.ApplicationName = dataSet.Tables[0].Rows[0]["ApplicationName"].ToString();
				aspnet_Applications.LoweredApplicationName = dataSet.Tables[0].Rows[0]["LoweredApplicationName"].ToString();
				if (dataSet.Tables[0].Rows[0]["ApplicationId"].ToString() != "")
				{
					aspnet_Applications.ApplicationId = new Guid(dataSet.Tables[0].Rows[0]["ApplicationId"].ToString());
				}
				aspnet_Applications.Description = dataSet.Tables[0].Rows[0]["Description"].ToString();
				if (dataSet.Tables[0].Rows[0]["SortId"] != null && dataSet.Tables[0].Rows[0]["SortId"].ToString() != "")
				{
					aspnet_Applications.SortId = int.Parse(dataSet.Tables[0].Rows[0]["SortId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ParentId"].ToString() != "")
				{
					aspnet_Applications.ParentId = new Guid(dataSet.Tables[0].Rows[0]["ParentId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["Depth"] != null && dataSet.Tables[0].Rows[0]["Depth"].ToString() != "")
				{
					aspnet_Applications.Depth = int.Parse(dataSet.Tables[0].Rows[0]["Depth"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["AppCode"] != null)
				{
					aspnet_Applications.AppCode = dataSet.Tables[0].Rows[0]["AppCode"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["IsSystem"] != null && dataSet.Tables[0].Rows[0]["IsSystem"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsSystem"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsSystem"].ToString().ToLower() == "true")
					{
						aspnet_Applications.IsSystem = true;
					}
					else
					{
						aspnet_Applications.IsSystem = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsEnable"] != null && dataSet.Tables[0].Rows[0]["IsEnable"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsEnable"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsEnable"].ToString().ToLower() == "true")
					{
						aspnet_Applications.IsEnable = true;
					}
					else
					{
						aspnet_Applications.IsEnable = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["AppIcon"] != null)
				{
					aspnet_Applications.AppIcon = dataSet.Tables[0].Rows[0]["AppIcon"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["AppUrl"] != null)
				{
					aspnet_Applications.AppUrl = dataSet.Tables[0].Rows[0]["AppUrl"].ToString();
				}
				result = aspnet_Applications;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000192C8 File Offset: 0x000182C8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select SortId,ApplicationName,LoweredApplicationName,ApplicationId,Description,ParentId,Depth,AppCode,IsSystem,IsEnable,AppIcon,AppUrl ");
			stringBuilder.Append(" FROM aspnet_Applications ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by  sortid  ");
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			return new DataSet
			{
				Tables = 
				{
					this.ProcessData(dataSet.Tables[0])
				}
			};
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00019368 File Offset: 0x00018368
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" SortId,ApplicationName,LoweredApplicationName,ApplicationId,Description,ParentId,Depth,AppCode,IsSystem,IsEnable,AppIcon,AppUrl ");
			stringBuilder.Append(" FROM aspnet_Applications ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00019418 File Offset: 0x00018418
		public DataSet GetListNew(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append("   0 IsMessage,'' MessageType,0 ColumnId,'' ColumnPath,1 IsShow,Description ModuleDescripion,'' ModuleColor, 1 ModuleType,ApplicationId AppId,AppCode ModuleId,Description ModuleName\r\n                                             ,AppUrl ModuleUrl,'0' ParentModuleId,AppCode ModulePath,1 ModuleDepth,0 IsButton,'' ButtonID,SortId,AppIcon ModuleImg,'' LastEditDate,null LastEditBy,'' HelpUrl,'' HelpContent\r\n                                             ,'' HelpImg,case when charindex('?',AppUrl)>0 then AppUrl+'&MenuId=' else AppUrl+'?MenuId=' end murl ,IsSystem,IsEnable\r\n                                            FROM aspnet_Applications  ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x000194BC File Offset: 0x000184BC
		public Guid GetApplicationId()
		{
			Guid applicationId;
			try
			{
				string text = "cache_aspnet_Applications";
				aspnet_Applications aspnet_Applications = DataCache.Get<aspnet_Applications>(text);
				if (aspnet_Applications == null)
				{
					string applicationName = ConfigurationManager.AppSettings["ApplicationName"];
					aspnet_Applications = this.GetModel(applicationName);
					DataCache.SetCache(text, aspnet_Applications);
				}
				applicationId = aspnet_Applications.ApplicationId;
			}
			catch (Exception ex)
			{
				throw new Exception("发生错误：" + ex.Message);
			}
			return applicationId;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0001953C File Offset: 0x0001853C
		public Guid GetApplicationId(string appName)
		{
			Guid applicationId;
			try
			{
				string text = "cache_aspnet_Applications_" + appName;
				aspnet_Applications aspnet_Applications = DataCache.Get<aspnet_Applications>(text);
				if (aspnet_Applications == null)
				{
					aspnet_Applications = this.GetModel(appName);
					DataCache.SetCache(text, aspnet_Applications);
				}
				applicationId = aspnet_Applications.ApplicationId;
			}
			catch (Exception ex)
			{
				throw new Exception("发生错误：" + ex.Message);
			}
			return applicationId;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x000195B0 File Offset: 0x000185B0
		public string GetApplicationName()
		{
			string result;
			try
			{
				result = ConfigurationManager.AppSettings["ApplicationName"];
			}
			catch (Exception ex)
			{
				throw new Exception("发生错误：" + ex.Message);
			}
			return result;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x000195FC File Offset: 0x000185FC
		private DataTable ProcessData(DataTable data)
		{
			DataTable dataTable = data.Clone();
			if (data != null && data.Rows.Count > 0)
			{
				this.GetChilds(data, dataTable, "");
			}
			return dataTable;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00019644 File Offset: 0x00018644
		private void GetChilds(DataTable data, DataTable newData, string parentId)
		{
			DataRow[] array;
			if (string.IsNullOrEmpty(parentId))
			{
				array = data.Select("ParentId is null", "SortId,ApplicationName");
			}
			else
			{
				array = data.Select("ParentId='" + parentId + "'", "SortId,ApplicationName");
			}
			if (array != null && array.Length > 0)
			{
				foreach (DataRow dataRow in array)
				{
					newData.Rows.Add(dataRow.ItemArray);
					this.GetChilds(data, newData, dataRow["ApplicationId"].ToString());
				}
			}
		}

		// Token: 0x06000132 RID: 306 RVA: 0x000196F8 File Offset: 0x000186F8
		public DataSet GetTreeList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select SortId,ApplicationName,LoweredApplicationName,ApplicationId as id,Description as name,ParentId as pId,Depth,AppCode,IsSystem,IsEnable,AppIcon,AppUrl ");
			stringBuilder.Append(" FROM aspnet_Applications ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by  IsSystem,  sortid  ");
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00019770 File Offset: 0x00018770
		public string GetNewAppCode()
		{
			string sqlstring = "SELECT MAX(AppCode) from aspnet_Applications";
			object single = DbHelperSQL.GetSingle(sqlstring, null);
			string result;
			if (single == null)
			{
				result = "10";
			}
			else
			{
				result = (int.Parse(single.ToString()) + 1).ToString();
			}
			return result;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x000197BC File Offset: 0x000187BC
		public bool IsHasChild(string ParentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ParentId", SqlDbType.NVarChar, 50)
			};
			array[0].Value = ParentId;
			stringBuilder.Append("select count(0) FROM aspnet_Applications where  IsSystem=1 and ParentId=@ParentId");
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}
	}
}
