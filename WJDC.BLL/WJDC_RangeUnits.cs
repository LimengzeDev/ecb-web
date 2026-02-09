using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WJDC.Model;
using YunEdu.DBUtility;

namespace WJDC.BLL
{
	// Token: 0x02000004 RID: 4
	public class WJDC_RangeUnits
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00003F2C File Offset: 0x0000212C
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_WJDC_RangeUnits_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00003F90 File Offset: 0x00002190
		public bool Add(WJDC_RangeUnits model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SuerveryId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RangeColumnId", SqlDbType.Int, 4),
				new SqlParameter("@RangeColumnPath", SqlDbType.NVarChar, 100)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SuerveryId;
			array[2].Value = model.RangeColumnId;
			array[3].Value = model.RangeColumnPath;
			int num;
			DbHelperSQL.RunProcedure("UP_WJDC_RangeUnits_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x0000405C File Offset: 0x0000225C
		public bool Update(WJDC_RangeUnits model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SuerveryId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RangeColumnId", SqlDbType.Int, 4),
				new SqlParameter("@RangeColumnPath", SqlDbType.NVarChar, 100)
			};
			array[0].Value = model.Id;
			array[1].Value = model.SuerveryId;
			array[2].Value = model.RangeColumnId;
			array[3].Value = model.RangeColumnPath;
			DbHelperSQL.RunProcedure("UP_WJDC_RangeUnits_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x0000412C File Offset: 0x0000232C
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_WJDC_RangeUnits_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x0000418C File Offset: 0x0000238C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from WJDC_RangeUnits ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000041E8 File Offset: 0x000023E8
		public WJDC_RangeUnits GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			WJDC_RangeUnits wjdc_RangeUnits = new WJDC_RangeUnits();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_WJDC_RangeUnits_GetModel", array, "ds", null);
			WJDC_RangeUnits result;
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

		// Token: 0x06000025 RID: 37 RVA: 0x00004284 File Offset: 0x00002484
		public WJDC_RangeUnits DataRowToModel(DataRow row)
		{
			WJDC_RangeUnits wjdc_RangeUnits = new WJDC_RangeUnits();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					wjdc_RangeUnits.Id = new Guid(row["Id"].ToString());
				}
				if (row["SuerveryId"] != null && row["SuerveryId"].ToString() != "")
				{
					wjdc_RangeUnits.SuerveryId = new Guid(row["SuerveryId"].ToString());
				}
				if (row["RangeColumnId"] != null && row["RangeColumnId"].ToString() != "")
				{
					wjdc_RangeUnits.RangeColumnId = new int?(int.Parse(row["RangeColumnId"].ToString()));
				}
				if (row["RangeColumnPath"] != null)
				{
					wjdc_RangeUnits.RangeColumnPath = row["RangeColumnPath"].ToString();
				}
			}
			return wjdc_RangeUnits;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000043CC File Offset: 0x000025CC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM WJDC_RangeUnits ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00004434 File Offset: 0x00002634
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM WJDC_RangeUnits ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000044E0 File Offset: 0x000026E0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM WJDC_RangeUnits ");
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

		// Token: 0x06000029 RID: 41 RVA: 0x00004554 File Offset: 0x00002754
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
			stringBuilder.Append(")AS Row, T.*  from WJDC_RangeUnits T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00004618 File Offset: 0x00002818
		public bool Exists(Guid SuerveryId, int ColumnId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SuerveryId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 32)
			};
			array[0].Value = SuerveryId;
			array[1].Value = ColumnId;
			DataSet dataSet = DbHelperSQL.Query("select * from WJDC_RangeUnits where SuerveryId=@SuerveryId and RangeColumnId=@ColumnId", array, null);
			return dataSet.Tables[0].Rows.Count > 0;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000046A8 File Offset: 0x000028A8
		public bool DeleteBySuerveryId(Guid SuerveryId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SuerveryId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = SuerveryId;
			int num = DbHelperSQL.ExecuteSql("DELETE WJDC_RangeUnits WHERE SuerveryId=@SuerveryId", array, null);
			return num > 0;
		}
	}
}
