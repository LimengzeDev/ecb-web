using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000046 RID: 70
	public class KQ_Records : IKQ_Records
	{
		// Token: 0x060003EC RID: 1004 RVA: 0x0004586C File Offset: 0x00043A6C
		public bool Exists(Guid KQ_ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@KQ_ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = KQ_ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_KQ_Records_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x000458D0 File Offset: 0x00043AD0
		public bool Add(KQ_Records model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@KQ_ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@KQ_Time", SqlDbType.DateTime),
				new SqlParameter("@KQ_Status", SqlDbType.NVarChar, 10),
				new SqlParameter("@KQ_TypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@DeptId", SqlDbType.Int, 4),
				new SqlParameter("@DeptPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.UserId;
			array[2].Value = model.KQ_Time;
			array[3].Value = model.KQ_Status;
			array[4].Value = model.KQ_TypeCode;
			array[5].Value = model.ColumnId;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.DeptId;
			array[8].Value = model.DeptPath;
			array[9].Value = model.SchoolYear;
			if (model.TermID == Guid.Empty)
			{
				array[10].Value = DBNull.Value;
			}
			else
			{
				array[10].Value = model.TermID;
			}
			int num;
			DbHelperSQL.RunProcedure("UP_KQ_Records_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00045AB8 File Offset: 0x00043CB8
		public bool Update(KQ_Records model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@KQ_ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@KQ_Time", SqlDbType.DateTime),
				new SqlParameter("@KQ_Status", SqlDbType.NVarChar, 10),
				new SqlParameter("@KQ_TypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@DeptId", SqlDbType.Int, 4),
				new SqlParameter("@DeptPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.KQ_ID;
			array[1].Value = model.UserId;
			array[2].Value = model.KQ_Time;
			array[3].Value = model.KQ_Status;
			array[4].Value = model.KQ_TypeCode;
			array[5].Value = model.ColumnId;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.DeptId;
			array[8].Value = model.DeptPath;
			array[9].Value = model.SchoolYear;
			if (model.TermID == Guid.Empty)
			{
				array[10].Value = DBNull.Value;
			}
			else
			{
				array[10].Value = model.TermID;
			}
			DbHelperSQL.RunProcedure("UP_KQ_Records_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00045CA4 File Offset: 0x00043EA4
		public bool Delete(Guid KQ_ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@KQ_ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = KQ_ID;
			DbHelperSQL.RunProcedure("UP_KQ_Records_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00045D04 File Offset: 0x00043F04
		public bool DeleteList(string KQ_IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from KQ_Records ");
			stringBuilder.Append(" where KQ_ID in (" + KQ_IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00045D60 File Offset: 0x00043F60
		public KQ_Records GetModel(Guid KQ_ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@KQ_ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = KQ_ID;
			KQ_Records kq_Records = new KQ_Records();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_KQ_Records_GetModel", array, "ds", null);
			KQ_Records result;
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

		// Token: 0x060003F2 RID: 1010 RVA: 0x00045DFC File Offset: 0x00043FFC
		public KQ_Records DataRowToModel(DataRow row)
		{
			KQ_Records kq_Records = new KQ_Records();
			if (row != null)
			{
				if (row["KQ_ID"] != null && row["KQ_ID"].ToString() != "")
				{
					kq_Records.KQ_ID = new Guid(row["KQ_ID"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					kq_Records.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["KQ_Time"] != null && row["KQ_Time"].ToString() != "")
				{
					kq_Records.KQ_Time = new DateTime?(DateTime.Parse(row["KQ_Time"].ToString()));
				}
				if (row["KQ_Status"] != null)
				{
					kq_Records.KQ_Status = row["KQ_Status"].ToString();
				}
				if (row["KQ_TypeCode"] != null)
				{
					kq_Records.KQ_TypeCode = row["KQ_TypeCode"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					kq_Records.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					kq_Records.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["DeptId"] != null && row["DeptId"].ToString() != "")
				{
					kq_Records.DeptId = new int?(int.Parse(row["DeptId"].ToString()));
				}
				if (row["DeptPath"] != null)
				{
					kq_Records.DeptPath = row["DeptPath"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					kq_Records.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["TermID"] != null && row["TermID"].ToString() != "")
				{
					kq_Records.TermID = new Guid(row["TermID"].ToString());
				}
			}
			return kq_Records;
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x000460E8 File Offset: 0x000442E8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select KQ_ID,UserId,KQ_Time,KQ_Status,KQ_TypeCode,ColumnId,ColumnPath,DeptId,DeptPath,SchoolYear,TermID ");
			stringBuilder.Append(" FROM KQ_Records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00046150 File Offset: 0x00044350
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" KQ_ID,UserId,KQ_Time,KQ_Status,KQ_TypeCode,ColumnId,ColumnPath,DeptId,DeptPath,SchoolYear,TermID ");
			stringBuilder.Append(" FROM KQ_Records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x000461FC File Offset: 0x000443FC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM KQ_Records ");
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

		// Token: 0x060003F6 RID: 1014 RVA: 0x00046270 File Offset: 0x00044470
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
				stringBuilder.Append("order by T.KQ_ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from KQ_Records T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
