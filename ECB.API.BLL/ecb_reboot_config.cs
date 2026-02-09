using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000031 RID: 49
	public class ecb_reboot_config
	{
		// Token: 0x06000364 RID: 868 RVA: 0x00034C80 File Offset: 0x00032E80
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_reboot_config");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00034CE8 File Offset: 0x00032EE8
		public bool Add(ecb_reboot_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_reboot_config(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,GradeId,ClassId,BootTime,OffTime,WeekId,IsEnable,SeriaNo)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GradeId,@ClassId,@BootTime,@OffTime,@WeekId,@IsEnable,@SeriaNo)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@BootTime", SqlDbType.DateTime),
				new SqlParameter("@OffTime", SqlDbType.DateTime),
				new SqlParameter("@WeekId", SqlDbType.Int, 4),
				new SqlParameter("@IsEnable", SqlDbType.Int, 4),
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GradeId;
			array[4].Value = model.ClassId;
			array[5].Value = model.BootTime;
			array[6].Value = model.OffTime;
			array[7].Value = model.WeekId;
			array[8].Value = model.IsEnable;
			array[9].Value = model.SeriaNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00034EC8 File Offset: 0x000330C8
		public bool Update(ecb_reboot_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_reboot_config set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("BootTime=@BootTime,");
			stringBuilder.Append("OffTime=@OffTime,");
			stringBuilder.Append("WeekId=@WeekId,");
			stringBuilder.Append("IsEnable=@IsEnable,");
			stringBuilder.Append("SeriaNo=@SeriaNo");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@BootTime", SqlDbType.DateTime),
				new SqlParameter("@OffTime", SqlDbType.DateTime),
				new SqlParameter("@WeekId", SqlDbType.Int, 4),
				new SqlParameter("@IsEnable", SqlDbType.Int, 4),
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GradeId;
			array[3].Value = model.ClassId;
			array[4].Value = model.BootTime;
			array[5].Value = model.OffTime;
			array[6].Value = model.WeekId;
			array[7].Value = model.IsEnable;
			array[8].Value = model.SeriaNo;
			array[9].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00035100 File Offset: 0x00033300
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_reboot_config ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00035180 File Offset: 0x00033380
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_reboot_config ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000369 RID: 873 RVA: 0x000351DC File Offset: 0x000333DC
		public ecb_reboot_config GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GradeId,ClassId,BootTime,OffTime,WeekId,IsEnable,SeriaNo from ecb_reboot_config ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_reboot_config ecb_reboot_config = new ecb_reboot_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_reboot_config result;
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

		// Token: 0x0600036A RID: 874 RVA: 0x00035294 File Offset: 0x00033494
		public ecb_reboot_config DataRowToModel(DataRow row)
		{
			ecb_reboot_config ecb_reboot_config = new ecb_reboot_config();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_reboot_config.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_reboot_config.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					ecb_reboot_config.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					ecb_reboot_config.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					ecb_reboot_config.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["BootTime"] != null && row["BootTime"].ToString() != "")
				{
					ecb_reboot_config.BootTime = new DateTime?(DateTime.Parse(row["BootTime"].ToString()));
				}
				if (row["OffTime"] != null && row["OffTime"].ToString() != "")
				{
					ecb_reboot_config.OffTime = new DateTime?(DateTime.Parse(row["OffTime"].ToString()));
				}
				if (row["WeekId"] != null && row["WeekId"].ToString() != "")
				{
					ecb_reboot_config.WeekId = int.Parse(row["WeekId"].ToString());
				}
				if (row["IsEnable"] != null && row["IsEnable"].ToString() != "")
				{
					ecb_reboot_config.IsEnable = int.Parse(row["IsEnable"].ToString());
				}
				if (row["SeriaNo"] != null)
				{
					ecb_reboot_config.SeriaNo = row["SeriaNo"].ToString();
				}
			}
			return ecb_reboot_config;
		}

		// Token: 0x0600036B RID: 875 RVA: 0x000355A0 File Offset: 0x000337A0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,GradeId,ClassId,BootTime,OffTime,WeekId,IsEnable,SeriaNo ");
			stringBuilder.Append(" FROM ecb_reboot_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00035608 File Offset: 0x00033808
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,GradeId,ClassId,BootTime,OffTime,WeekId,IsEnable,SeriaNo ");
			stringBuilder.Append(" FROM ecb_reboot_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600036D RID: 877 RVA: 0x000356B4 File Offset: 0x000338B4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_reboot_config ");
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

		// Token: 0x0600036E RID: 878 RVA: 0x00035728 File Offset: 0x00033928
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
			stringBuilder.Append(")AS Row, T.*  from ecb_reboot_config T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600036F RID: 879 RVA: 0x000357EC File Offset: 0x000339EC
		public bool Exists(int ColumnId, int WeekId, Guid GradeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_reboot_config");
			stringBuilder.Append(" where ColumnId=@ColumnId and WeekId=@WeekId and GradeId=@GradeId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@WeekId", SqlDbType.Int),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ColumnId;
			array[1].Value = WeekId;
			array[2].Value = GradeId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0003588C File Offset: 0x00033A8C
		public bool DeleteBySeriaNo(string SeriaNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_reboot_config ");
			stringBuilder.Append(" where SeriaNo=@SeriaNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = SeriaNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00035908 File Offset: 0x00033B08
		public bool DeleteByClassId(string ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_reboot_config ");
			stringBuilder.Append(" where ClassId=@ClassId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = new Guid(ClassId);
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0003598C File Offset: 0x00033B8C
		public DataSet GetList(string fileName, string tabName, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  " + fileName);
			stringBuilder.Append(" FROM  " + tabName);
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
