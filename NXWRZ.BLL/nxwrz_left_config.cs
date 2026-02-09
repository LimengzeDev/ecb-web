using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using NXWRZ.Model;
using YunEdu.DBUtility;

namespace NXWRZ.BLL
{
	// Token: 0x0200000A RID: 10
	public class nxwrz_left_config
	{
		// Token: 0x06000084 RID: 132 RVA: 0x00008A18 File Offset: 0x00006C18
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_left_config");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00008A80 File Offset: 0x00006C80
		public bool Add(nxwrz_left_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into nxwrz_left_config(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,DutyMonthId,GradeId,ClassId,Counts,CreateTime,CreateUserId,Total,Leader,StuRadio,StuUnion,IsEnable,Other)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@DutyMonthId,@GradeId,@ClassId,@Counts,@CreateTime,@CreateUserId,@Total,@Leader,@StuRadio,@StuUnion,@IsEnable,@Other)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@DutyMonthId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Counts", SqlDbType.Int, 4),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Total", SqlDbType.Int, 4),
				new SqlParameter("@Leader", SqlDbType.Int, 4),
				new SqlParameter("@StuRadio", SqlDbType.Int, 4),
				new SqlParameter("@StuUnion", SqlDbType.Int, 4),
				new SqlParameter("@Other", SqlDbType.Int, 4),
				new SqlParameter("@IsEnable", SqlDbType.Bit)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.DutyMonthId;
			array[4].Value = model.GradeId;
			array[5].Value = model.ClassId;
			array[6].Value = model.Counts;
			array[7].Value = model.CreateTime;
			array[8].Value = model.CreateUserId;
			array[9].Value = model.Total;
			array[10].Value = model.Leader;
			array[11].Value = model.StuRadio;
			array[12].Value = model.StuUnion;
			array[13].Value = model.Other;
			array[14].Value = model.IsEnable;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00008D24 File Offset: 0x00006F24
		public bool Update(nxwrz_left_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update nxwrz_left_config set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("DutyMonthId=@DutyMonthId,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("Counts=@Counts,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("CreateUserId=@CreateUserId,");
			stringBuilder.Append("Total=@Total,");
			stringBuilder.Append("Leader=@Leader,");
			stringBuilder.Append("StuRadio=@StuRadio,");
			stringBuilder.Append("StuUnion=@StuUnion,");
			stringBuilder.Append("Other=@Other,");
			stringBuilder.Append("IsEnable=@IsEnable");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@DutyMonthId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Counts", SqlDbType.Int, 4),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Total", SqlDbType.Int, 4),
				new SqlParameter("@Leader", SqlDbType.Int, 4),
				new SqlParameter("@StuRadio", SqlDbType.Int, 4),
				new SqlParameter("@StuUnion", SqlDbType.Int, 4),
				new SqlParameter("@IsEnable", SqlDbType.Bit),
				new SqlParameter("@Other", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.DutyMonthId;
			array[3].Value = model.GradeId;
			array[4].Value = model.ClassId;
			array[5].Value = model.Counts;
			array[6].Value = model.CreateTime;
			array[7].Value = model.CreateUserId;
			array[8].Value = model.Total;
			array[9].Value = model.Leader;
			array[10].Value = model.StuRadio;
			array[11].Value = model.StuUnion;
			array[12].Value = model.IsEnable;
			array[13].Value = model.Other;
			array[14].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00009058 File Offset: 0x00007258
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_left_config ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000090D8 File Offset: 0x000072D8
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_left_config ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00009134 File Offset: 0x00007334
		public nxwrz_left_config GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from nxwrz_left_config ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			nxwrz_left_config nxwrz_left_config = new nxwrz_left_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			nxwrz_left_config result;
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

		// Token: 0x0600008A RID: 138 RVA: 0x000091EC File Offset: 0x000073EC
		public nxwrz_left_config DataRowToModel(DataRow row)
		{
			nxwrz_left_config nxwrz_left_config = new nxwrz_left_config();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					nxwrz_left_config.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					nxwrz_left_config.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					nxwrz_left_config.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["DutyMonthId"] != null && row["DutyMonthId"].ToString() != "")
				{
					nxwrz_left_config.DutyMonthId = new Guid(row["DutyMonthId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					nxwrz_left_config.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					nxwrz_left_config.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["Counts"] != null && row["Counts"].ToString() != "")
				{
					nxwrz_left_config.Counts = new int?(int.Parse(row["Counts"].ToString()));
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					nxwrz_left_config.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					nxwrz_left_config.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				if (row["Total"] != null && row["Total"].ToString() != "")
				{
					nxwrz_left_config.Total = new int?(int.Parse(row["Total"].ToString()));
				}
				if (row["Leader"] != null && row["Leader"].ToString() != "")
				{
					nxwrz_left_config.Leader = new int?(int.Parse(row["Leader"].ToString()));
				}
				if (row["StuRadio"] != null && row["StuRadio"].ToString() != "")
				{
					nxwrz_left_config.StuRadio = new int?(int.Parse(row["StuRadio"].ToString()));
				}
				if (row["StuUnion"] != null && row["StuUnion"].ToString() != "")
				{
					nxwrz_left_config.StuUnion = new int?(int.Parse(row["StuUnion"].ToString()));
				}
				if (row["IsEnable"] != null && row["IsEnable"].ToString() != "")
				{
					nxwrz_left_config.IsEnable = new bool?(bool.Parse(row["IsEnable"].ToString()));
				}
				if (row["Other"] != null && row["Other"].ToString() != "")
				{
					nxwrz_left_config.Other = new int?(int.Parse(row["Other"].ToString()));
				}
			}
			return nxwrz_left_config;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000096CC File Offset: 0x000078CC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM nxwrz_left_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00009734 File Offset: 0x00007934
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" *");
			stringBuilder.Append(" FROM nxwrz_left_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000097E0 File Offset: 0x000079E0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM nxwrz_left_config ");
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

		// Token: 0x0600008E RID: 142 RVA: 0x00009854 File Offset: 0x00007A54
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
			stringBuilder.Append(")AS Row, T.*  from nxwrz_left_config T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00009918 File Offset: 0x00007B18
		public DataSet GetListByClass(string strWhere, string _table, string _orderId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM " + _table);
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			if (_orderId.Trim() != "")
			{
				stringBuilder.Append("  ORDER  BY  " + _orderId);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000099B0 File Offset: 0x00007BB0
		public bool ExistsByClass(Guid DutyMonthId, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_left_config");
			stringBuilder.Append(" where DutyMonthId=@DutyMonthId and ClassId=@ClassId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DutyMonthId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = DutyMonthId;
			array[1].Value = ClassId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00009A38 File Offset: 0x00007C38
		public nxwrz_left_config GetModel(Guid DutyMonthId, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from nxwrz_left_config ");
			stringBuilder.Append(" where DutyMonthId=@DutyMonthId and ClassId=@ClassId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DutyMonthId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = DutyMonthId;
			array[1].Value = ClassId;
			nxwrz_left_config nxwrz_left_config = new nxwrz_left_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			nxwrz_left_config result;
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

		// Token: 0x06000092 RID: 146 RVA: 0x00009B14 File Offset: 0x00007D14
		public nxwrz_left_config GetModelByWeek(Guid DutyWeekId, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from nxwrz_left_config ");
			stringBuilder.Append(" where ClassId=@ClassId and DutyMonthId IN (SELECT b.Id\r\n                       FROM   nxwrz_dutys a,\r\n                              nxwrz_months b\r\n                       WHERE  a.id = @DutyWeekId\r\n                              AND a.StartTime >= b.StartTime\r\n                              AND a.EndTime <= b.EndTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DutyWeekId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = DutyWeekId;
			array[1].Value = ClassId;
			nxwrz_left_config nxwrz_left_config = new nxwrz_left_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			nxwrz_left_config result;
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

		// Token: 0x06000093 RID: 147 RVA: 0x00009BF0 File Offset: 0x00007DF0
		public bool Delete(Guid DutyMonthId, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_left_config ");
			stringBuilder.Append(" where DutyMonthId=@DutyMonthId and ClassId=@ClassId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DutyMonthId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = DutyMonthId;
			array[1].Value = ClassId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
