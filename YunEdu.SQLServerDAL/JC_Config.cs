using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200000E RID: 14
	public class JC_Config : IJC_Config
	{
		// Token: 0x060000B4 RID: 180 RVA: 0x0000C9D8 File Offset: 0x0000ABD8
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("AreaId", "JC_Config");
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000C9FC File Offset: 0x0000ABFC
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

		// Token: 0x060000B6 RID: 182 RVA: 0x0000CA7C File Offset: 0x0000AC7C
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

		// Token: 0x060000B7 RID: 183 RVA: 0x0000CD08 File Offset: 0x0000AF08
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

		// Token: 0x060000B8 RID: 184 RVA: 0x0000CF98 File Offset: 0x0000B198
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

		// Token: 0x060000B9 RID: 185 RVA: 0x0000D014 File Offset: 0x0000B214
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

		// Token: 0x060000BA RID: 186 RVA: 0x0000D0CC File Offset: 0x0000B2CC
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

		// Token: 0x060000BB RID: 187 RVA: 0x0000D56C File Offset: 0x0000B76C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,AreaId,DomainName,IsEnabled,RegisterCode,Indate,IsEnabledModifyPwd,AreaPath,SystemName,IsEnableWelcome,UseVersion,AuthResult,SchoolIds,FaceModule,HKFace,BaiduFace ");
			stringBuilder.Append(" FROM JC_Config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000D5D4 File Offset: 0x0000B7D4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,AreaId,DomainName,IsEnabled,RegisterCode,Indate,IsEnabledModifyPwd,AreaPath,SystemName,IsEnableWelcome,UseVersion,AuthResult,SchoolIds,FaceModule,HKFace,BaiduFace ");
			stringBuilder.Append(" FROM JC_Config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000D680 File Offset: 0x0000B880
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

		// Token: 0x060000BE RID: 190 RVA: 0x0000D6F4 File Offset: 0x0000B8F4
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

		// Token: 0x060000BF RID: 191 RVA: 0x0000D7B8 File Offset: 0x0000B9B8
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

		// Token: 0x060000C0 RID: 192 RVA: 0x0000D81C File Offset: 0x0000BA1C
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

		// Token: 0x060000C1 RID: 193 RVA: 0x0000D8B0 File Offset: 0x0000BAB0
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

		// Token: 0x060000C2 RID: 194 RVA: 0x0000D8F8 File Offset: 0x0000BAF8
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

		// Token: 0x060000C3 RID: 195 RVA: 0x0000D988 File Offset: 0x0000BB88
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

		// Token: 0x060000C4 RID: 196 RVA: 0x0000DA18 File Offset: 0x0000BC18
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
	}
}
