using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ClassBrand.Model;
using YunEdu.DBUtility;

namespace ClassBrand.BLL
{
	// Token: 0x02000010 RID: 16
	public class ecb_reboot_config
	{
		// Token: 0x0600009E RID: 158 RVA: 0x00009860 File Offset: 0x00007A60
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

		// Token: 0x0600009F RID: 159 RVA: 0x000098C8 File Offset: 0x00007AC8
		public bool Add(ecb_reboot_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_reboot_config(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,GradeId,ClassId,BootTime,OffTime,WeekId,IsEnable)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GradeId,@ClassId,@BootTime,@OffTime,@WeekId,@IsEnable)");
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
				new SqlParameter("@IsEnable", SqlDbType.Int, 4)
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
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00009A88 File Offset: 0x00007C88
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
			stringBuilder.Append("IsEnable=@IsEnable");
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
			array[8].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00009C90 File Offset: 0x00007E90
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

		// Token: 0x060000A2 RID: 162 RVA: 0x00009D10 File Offset: 0x00007F10
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_reboot_config ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00009D6C File Offset: 0x00007F6C
		public ecb_reboot_config GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GradeId,ClassId,BootTime,OffTime,WeekId,IsEnable from ecb_reboot_config ");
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

		// Token: 0x060000A4 RID: 164 RVA: 0x00009E24 File Offset: 0x00008024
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
			}
			return ecb_reboot_config;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000A104 File Offset: 0x00008304
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,GradeId,ClassId,BootTime,OffTime,WeekId,IsEnable ");
			stringBuilder.Append(" FROM ecb_reboot_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000A16C File Offset: 0x0000836C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,GradeId,ClassId,BootTime,OffTime,WeekId,IsEnable ");
			stringBuilder.Append(" FROM ecb_reboot_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000A218 File Offset: 0x00008418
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

		// Token: 0x060000A8 RID: 168 RVA: 0x0000A28C File Offset: 0x0000848C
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

		// Token: 0x060000A9 RID: 169 RVA: 0x0000A350 File Offset: 0x00008550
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
	}
}
