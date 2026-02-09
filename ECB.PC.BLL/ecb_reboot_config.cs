using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200002A RID: 42
	public class ecb_reboot_config
	{
		// Token: 0x06000229 RID: 553 RVA: 0x0001F8B8 File Offset: 0x0001DAB8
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

		// Token: 0x0600022A RID: 554 RVA: 0x0001F91C File Offset: 0x0001DB1C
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

		// Token: 0x0600022B RID: 555 RVA: 0x0001FAEC File Offset: 0x0001DCEC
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

		// Token: 0x0600022C RID: 556 RVA: 0x0001FD14 File Offset: 0x0001DF14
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

		// Token: 0x0600022D RID: 557 RVA: 0x0001FD8C File Offset: 0x0001DF8C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_reboot_config ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0001FDE4 File Offset: 0x0001DFE4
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
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_reboot_config result;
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

		// Token: 0x0600022F RID: 559 RVA: 0x0001FE94 File Offset: 0x0001E094
		public ecb_reboot_config DataRowToModel(DataRow row)
		{
			ecb_reboot_config ecb_reboot_config = new ecb_reboot_config();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_reboot_config.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_reboot_config.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_reboot_config.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["GradeId"] != null && row["GradeId"].ToString() != "";
				if (flag5)
				{
					ecb_reboot_config.GradeId = new Guid(row["GradeId"].ToString());
				}
				bool flag6 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag6)
				{
					ecb_reboot_config.ClassId = new Guid(row["ClassId"].ToString());
				}
				bool flag7 = row["BootTime"] != null && row["BootTime"].ToString() != "";
				if (flag7)
				{
					ecb_reboot_config.BootTime = new DateTime?(DateTime.Parse(row["BootTime"].ToString()));
				}
				bool flag8 = row["OffTime"] != null && row["OffTime"].ToString() != "";
				if (flag8)
				{
					ecb_reboot_config.OffTime = new DateTime?(DateTime.Parse(row["OffTime"].ToString()));
				}
				bool flag9 = row["WeekId"] != null && row["WeekId"].ToString() != "";
				if (flag9)
				{
					ecb_reboot_config.WeekId = int.Parse(row["WeekId"].ToString());
				}
				bool flag10 = row["IsEnable"] != null && row["IsEnable"].ToString() != "";
				if (flag10)
				{
					ecb_reboot_config.IsEnable = int.Parse(row["IsEnable"].ToString());
				}
				bool flag11 = row["SeriaNo"] != null;
				if (flag11)
				{
					ecb_reboot_config.SeriaNo = row["SeriaNo"].ToString();
				}
			}
			return ecb_reboot_config;
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00020194 File Offset: 0x0001E394
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,GradeId,ClassId,BootTime,OffTime,WeekId,IsEnable,SeriaNo ");
			stringBuilder.Append(" FROM ecb_reboot_config ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000231 RID: 561 RVA: 0x000201F8 File Offset: 0x0001E3F8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,GradeId,ClassId,BootTime,OffTime,WeekId,IsEnable,SeriaNo ");
			stringBuilder.Append(" FROM ecb_reboot_config ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0002029C File Offset: 0x0001E49C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_reboot_config ");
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

		// Token: 0x06000233 RID: 563 RVA: 0x0002030C File Offset: 0x0001E50C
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_reboot_config T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x000203D8 File Offset: 0x0001E5D8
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

		// Token: 0x06000235 RID: 565 RVA: 0x00020478 File Offset: 0x0001E678
		public ecb_reboot_config GetModel(string SeriaNo, int weekId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GradeId,ClassId,BootTime,OffTime,WeekId,IsEnable,SeriaNo from ecb_reboot_config ");
			stringBuilder.Append(" where SeriaNo=@SeriaNo AND  WeekId=@WeekId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@WeekId", SqlDbType.Int, 4)
			};
			array[0].Value = SeriaNo;
			array[1].Value = weekId;
			ecb_reboot_config ecb_reboot_config = new ecb_reboot_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_reboot_config result;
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

		// Token: 0x06000236 RID: 566 RVA: 0x00020544 File Offset: 0x0001E744
		public bool Delete(string SeriaNo)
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

		// Token: 0x06000237 RID: 567 RVA: 0x000205B8 File Offset: 0x0001E7B8
		public bool DeleteClass(Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_reboot_config ");
			stringBuilder.Append(" where ClassId=@ClassId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ClassId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00020630 File Offset: 0x0001E830
		public DataSet GetList(string fileName, string tabName, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  " + fileName);
			stringBuilder.Append(" FROM  " + tabName);
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
