using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WeiXin.Model;
using YunEdu.DBUtility;

namespace WeiXin.BLL
{
	// Token: 0x02000007 RID: 7
	public class wx_module_config
	{
		// Token: 0x0600004F RID: 79 RVA: 0x00005E4C File Offset: 0x0000404C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wx_module_config");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00005EAC File Offset: 0x000040AC
		public bool Add(wx_module_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into wx_module_config(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,ModuleId,AppId,IsFree)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@ModuleId,@AppId,@IsFree)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsFree", SqlDbType.Bit, 1)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.ModuleId;
			array[4].Value = model.AppId;
			array[5].Value = model.IsFree;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00005FDC File Offset: 0x000041DC
		public bool Update(wx_module_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update wx_module_config set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ModuleId=@ModuleId,");
			stringBuilder.Append("AppId=@AppId,");
			stringBuilder.Append("IsFree=@IsFree");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsFree", SqlDbType.Bit, 1),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.ModuleId;
			array[3].Value = model.AppId;
			array[4].Value = model.IsFree;
			array[5].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00006130 File Offset: 0x00004330
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wx_module_config ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00006198 File Offset: 0x00004398
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wx_module_config ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000061E4 File Offset: 0x000043E4
		public wx_module_config GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,ModuleId,AppId,IsFree from wx_module_config ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new wx_module_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00006284 File Offset: 0x00004484
		public wx_module_config DataRowToModel(DataRow row)
		{
			wx_module_config wx_module_config = new wx_module_config();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					wx_module_config.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wx_module_config.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					wx_module_config.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ModuleId"] != null)
				{
					wx_module_config.ModuleId = row["ModuleId"].ToString();
				}
				if (row["AppId"] != null && row["AppId"].ToString() != "")
				{
					wx_module_config.AppId = new Guid(row["AppId"].ToString());
				}
				if (row["IsFree"] != null && row["IsFree"].ToString() != "")
				{
					if (row["IsFree"].ToString() == "1" || row["IsFree"].ToString().ToLower() == "true")
					{
						wx_module_config.IsFree = true;
					}
					else
					{
						wx_module_config.IsFree = false;
					}
				}
			}
			return wx_module_config;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00006428 File Offset: 0x00004628
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,ModuleId,AppId,IsFree ");
			stringBuilder.Append(" FROM wx_module_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00006484 File Offset: 0x00004684
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,ModuleId,AppId,IsFree ");
			stringBuilder.Append(" FROM wx_module_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x0000651C File Offset: 0x0000471C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wx_module_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00006578 File Offset: 0x00004778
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from wx_module_config T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000662C File Offset: 0x0000482C
		public DataSet GetList(Guid appId, int columnId, string ModulePath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			List<SqlParameter> list = new List<SqlParameter>();
			stringBuilder.Append("SELECT a.*,b.IsFree FROM aspnet_Modules_m a left JOIN wx_module_config b ON a.ModuleId=b.ModuleId AND a.AppId=b.AppId AND b.ColumnId=@ColumnId");
			list.Add(new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			{
				Value = columnId
			});
			stringBuilder.Append(" where ");
			stringBuilder.Append(" a.AppId=@AppId ");
			list.Add(new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16)
			{
				Value = appId
			});
			if (!string.IsNullOrEmpty(ModulePath))
			{
				stringBuilder.Append(" and a.ModulePath like @ModulePath+'%'");
				list.Add(new SqlParameter("@ModulePath", SqlDbType.NVarChar, 255)
				{
					Value = ModulePath
				});
			}
			stringBuilder.Append(" order by a.SortId");
			return DbHelperSQL.Query(stringBuilder.ToString(), list.ToArray(), null);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00006700 File Offset: 0x00004900
		public wx_module_config GetModel(Guid appId, int columnId, string ModuleId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,ModuleId,AppId,IsFree from wx_module_config ");
			stringBuilder.Append(" where ModuleId=@ModuleId and AppId=@AppId and ColumnId=@ColumnId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = ModuleId;
			array[1].Value = appId;
			array[2].Value = columnId;
			new wx_module_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}
	}
}
