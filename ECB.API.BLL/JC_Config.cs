using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000049 RID: 73
	public class JC_Config
	{
		// Token: 0x060004C7 RID: 1223 RVA: 0x00047008 File Offset: 0x00045208
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("AreaId", "JC_Config");
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0004702C File Offset: 0x0004522C
		public bool Exists(int AreaId, string DomainName)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@DomainName", SqlDbType.NVarChar, 256)
			};
			array[0].Value = AreaId;
			array[1].Value = DomainName;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_Config_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x000470AC File Offset: 0x000452AC
		public bool Add(JC_Config model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@DomainName", SqlDbType.NVarChar, 256),
				new SqlParameter("@IsEnabled", SqlDbType.Bit, 1),
				new SqlParameter("@RegisterCode", SqlDbType.NVarChar, 500),
				new SqlParameter("@Indate", SqlDbType.NVarChar, 256),
				new SqlParameter("@IsEnabledModifyPwd", SqlDbType.Bit, 1),
				new SqlParameter("@AreaPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SystemName", SqlDbType.NVarChar, 256),
				new SqlParameter("@IsEnableWelcome", SqlDbType.Bit, 1),
				new SqlParameter("@UseVersion", SqlDbType.NVarChar, 50),
				new SqlParameter("@AuthResult", SqlDbType.NVarChar, -1),
				new SqlParameter("@ApiUrl", SqlDbType.NVarChar, 256),
				new SqlParameter("@SchoolIds", SqlDbType.NVarChar),
				new SqlParameter("@FaceModule", SqlDbType.Int, 4),
				new SqlParameter("@HKFace", SqlDbType.NVarChar, -1),
				new SqlParameter("@BaiduFace", SqlDbType.NVarChar, -1)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.AreaId;
			array[2].Value = model.DomainName;
			array[3].Value = model.IsEnabled;
			array[4].Value = model.RegisterCode;
			array[5].Value = model.Indate;
			array[6].Value = model.IsEnabledModifyPwd;
			array[7].Value = model.AreaPath;
			array[8].Value = model.SystemName;
			array[9].Value = model.IsEnableWelcome;
			array[10].Value = model.UseVersion;
			array[11].Value = model.AuthResult;
			array[12].Value = model.ApiUrl;
			array[13].Value = model.SchoolIds;
			array[14].Value = model.FaceModule;
			array[15].Value = model.HKFace;
			array[16].Value = model.BaiduFace;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_Config_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00047338 File Offset: 0x00045538
		public bool Update(JC_Config model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@DomainName", SqlDbType.NVarChar, 256),
				new SqlParameter("@IsEnabled", SqlDbType.Bit, 1),
				new SqlParameter("@RegisterCode", SqlDbType.NVarChar, 500),
				new SqlParameter("@Indate", SqlDbType.NVarChar, 256),
				new SqlParameter("@IsEnabledModifyPwd", SqlDbType.Bit, 1),
				new SqlParameter("@AreaPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SystemName", SqlDbType.NVarChar, 256),
				new SqlParameter("@IsEnableWelcome", SqlDbType.Bit, 1),
				new SqlParameter("@UseVersion", SqlDbType.NVarChar, 50),
				new SqlParameter("@AuthResult", SqlDbType.NVarChar, -1),
				new SqlParameter("@ApiUrl", SqlDbType.NVarChar, 256),
				new SqlParameter("@SchoolIds", SqlDbType.NVarChar),
				new SqlParameter("@FaceModule", SqlDbType.Int, 4),
				new SqlParameter("@HKFace", SqlDbType.NVarChar, -1),
				new SqlParameter("@BaiduFace", SqlDbType.NVarChar, -1)
			};
			array[0].Value = model.ID;
			array[1].Value = model.AreaId;
			array[2].Value = model.DomainName;
			array[3].Value = model.IsEnabled;
			array[4].Value = model.RegisterCode;
			array[5].Value = model.Indate;
			array[6].Value = model.IsEnabledModifyPwd;
			array[7].Value = model.AreaPath;
			array[8].Value = model.SystemName;
			array[9].Value = model.IsEnableWelcome;
			array[10].Value = model.UseVersion;
			array[11].Value = model.AuthResult;
			array[12].Value = model.ApiUrl;
			array[13].Value = model.SchoolIds;
			array[14].Value = model.FaceModule;
			array[15].Value = model.HKFace;
			array[16].Value = model.BaiduFace;
			DbHelperSQL.RunProcedure("UP_JC_Config_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x000475C8 File Offset: 0x000457C8
		public bool Delete(int AreaId, string DomainName)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@DomainName", SqlDbType.NVarChar, 256)
			};
			array[0].Value = AreaId;
			array[1].Value = DomainName;
			DbHelperSQL.RunProcedure("UP_JC_Config_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00047644 File Offset: 0x00045844
		public JC_Config GetModel(int AreaId, string DomainName)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@DomainName", SqlDbType.NVarChar, 256)
			};
			array[0].Value = AreaId;
			array[1].Value = DomainName;
			JC_Config jc_Config = new JC_Config();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_Config_GetModel", array, "ds", null);
			JC_Config result;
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

		// Token: 0x060004CD RID: 1229 RVA: 0x000476FC File Offset: 0x000458FC
		public JC_Config DataRowToModel(DataRow row)
		{
			JC_Config jc_Config = new JC_Config();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_Config.ID = new Guid(row["ID"].ToString());
				}
				if (row["AreaId"] != null && row["AreaId"].ToString() != "")
				{
					jc_Config.AreaId = int.Parse(row["AreaId"].ToString());
				}
				if (row["DomainName"] != null)
				{
					jc_Config.DomainName = row["DomainName"].ToString();
				}
				if (row["IsEnabled"] != null && row["IsEnabled"].ToString() != "")
				{
					if (row["IsEnabled"].ToString() == "1" || row["IsEnabled"].ToString().ToLower() == "true")
					{
						jc_Config.IsEnabled = true;
					}
					else
					{
						jc_Config.IsEnabled = false;
					}
				}
				if (row["RegisterCode"] != null)
				{
					jc_Config.RegisterCode = row["RegisterCode"].ToString();
				}
				if (row["Indate"] != null)
				{
					jc_Config.Indate = row["Indate"].ToString();
				}
				if (row["IsEnabledModifyPwd"] != null && row["IsEnabledModifyPwd"].ToString() != "")
				{
					if (row["IsEnabledModifyPwd"].ToString() == "1" || row["IsEnabledModifyPwd"].ToString().ToLower() == "true")
					{
						jc_Config.IsEnabledModifyPwd = true;
					}
					else
					{
						jc_Config.IsEnabledModifyPwd = false;
					}
				}
				if (row["AreaPath"] != null)
				{
					jc_Config.AreaPath = row["AreaPath"].ToString();
				}
				if (row["SystemName"] != null)
				{
					jc_Config.SystemName = row["SystemName"].ToString();
				}
				if (row["IsEnableWelcome"] != null && row["IsEnableWelcome"].ToString() != "")
				{
					if (row["IsEnableWelcome"].ToString() == "1" || row["IsEnableWelcome"].ToString().ToLower() == "true")
					{
						jc_Config.IsEnableWelcome = true;
					}
					else
					{
						jc_Config.IsEnableWelcome = false;
					}
				}
				if (row["UseVersion"] != null)
				{
					jc_Config.UseVersion = row["UseVersion"].ToString();
				}
				if (row["AuthResult"] != null)
				{
					jc_Config.AuthResult = row["AuthResult"].ToString();
				}
				if (row["ApiUrl"] != null)
				{
					jc_Config.ApiUrl = row["ApiUrl"].ToString();
				}
				if (row["SchoolIds"] != null)
				{
					jc_Config.SchoolIds = row["SchoolIds"].ToString();
				}
				if (row["FaceModule"] != null && row["FaceModule"].ToString() != "")
				{
					jc_Config.FaceModule = int.Parse(row["FaceModule"].ToString());
				}
				if (row["HKFace"] != null)
				{
					jc_Config.HKFace = row["HKFace"].ToString();
				}
				if (row["BaiduFace"] != null)
				{
					jc_Config.BaiduFace = row["BaiduFace"].ToString();
				}
			}
			return jc_Config;
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00047B9C File Offset: 0x00045D9C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,AreaId,DomainName,IsEnabled,RegisterCode,Indate,IsEnabledModifyPwd,AreaPath,SystemName,IsEnableWelcome,UseVersion,AuthResult,ApiUrl,SchoolIds,FaceModule,HKFace,BaiduFace ");
			stringBuilder.Append(" FROM JC_Config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00047C04 File Offset: 0x00045E04
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,AreaId,DomainName,IsEnabled,RegisterCode,Indate,IsEnabledModifyPwd,AreaPath,SystemName,IsEnableWelcome,UseVersion,AuthResult,ApiUrl,SchoolIds,FaceModule,HKFace,BaiduFace ");
			stringBuilder.Append(" FROM JC_Config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00047CB0 File Offset: 0x00045EB0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_Config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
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

		// Token: 0x060004D1 RID: 1233 RVA: 0x00047D24 File Offset: 0x00045F24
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
				stringBuilder.Append("order by T.DomainName desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JC_Config T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00047DE8 File Offset: 0x00045FE8
		public bool Delete(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			string sqlstring = "delete from JC_Config where Id=@Id";
			int num = DbHelperSQL.ExecuteSql(sqlstring, array, null);
			return num == 1;
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00047E4C File Offset: 0x0004604C
		public JC_Config GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			string sqlstring = "select * from JC_Config where Id=@Id";
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
			JC_Config result;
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

		// Token: 0x060004D4 RID: 1236 RVA: 0x00047EE0 File Offset: 0x000460E0
		public bool Exists(string DomainName)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DomainName", SqlDbType.NVarChar, 256)
			};
			array[0].Value = DomainName;
			string strSql = "select ID from JC_Config where DomainName=@DomainName";
			return DbHelperSQL.Exists(strSql, array, null);
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00047F28 File Offset: 0x00046128
		public JC_Config GetModel(int AreaId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AreaId", SqlDbType.Int, 4)
			};
			array[0].Value = AreaId;
			string sqlstring = "select * from JC_Config where AreaId=@AreaId";
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
			JC_Config result;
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

		// Token: 0x060004D6 RID: 1238 RVA: 0x00047FB8 File Offset: 0x000461B8
		public JC_Config GetModel(string AreaPath)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AreaPath", SqlDbType.NVarChar, 100)
			};
			array[0].Value = AreaPath;
			string sqlstring = "select top 1 * from JC_Config where @AreaPath+'|' like AreaPath+'|%' order by AreaPath desc";
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
			JC_Config result;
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

		// Token: 0x060004D7 RID: 1239 RVA: 0x00048048 File Offset: 0x00046248
		public JC_Config GetModel(string AreaPath, string DomainName)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AreaPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@DomainName", SqlDbType.NVarChar, 256)
			};
			array[0].Value = AreaPath;
			array[1].Value = DomainName;
			string sqlstring = "select top 1 * from JC_Config where DomainName=@DomainName and @AreaPath+'|' like AreaPath+'|%' order by AreaPath ";
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
			JC_Config result;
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

		// Token: 0x060004D8 RID: 1240 RVA: 0x000480F4 File Offset: 0x000462F4
		public JC_Config GetModelByDomainName(string DomainName)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DomainName", SqlDbType.NVarChar, 256)
			};
			array[0].Value = DomainName;
			string sqlstring = "select top 1 * from JC_Config where DomainName=@DomainName";
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
			JC_Config result;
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

		// Token: 0x060004D9 RID: 1241 RVA: 0x00048184 File Offset: 0x00046384
		public DataSet GetProjects(string AreaPath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,AreaId,DomainName,RegisterCode,AreaPath,SystemName,ApiUrl,SchoolIds FROM JC_Config where AreaPath+'|' like @AreaPath+'|%' and len(isnull(ApiUrl,''))>0 and IsEnabled=1");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AreaPath", SqlDbType.NVarChar, 500)
			};
			array[0].Value = AreaPath;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}
	}
}
