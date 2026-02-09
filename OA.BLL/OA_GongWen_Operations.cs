using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200001C RID: 28
	public class OA_GongWen_Operations
	{
		// Token: 0x0600014C RID: 332 RVA: 0x00019640 File Offset: 0x00017840
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_GongWen_Operations");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x000196A0 File Offset: 0x000178A0
		public bool Add(OA_GongWen_Operations model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_GongWen_Operations(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,KeyId,OperationCode,CreateTime,Creator,Issued)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@KeyId,@OperationCode,@CreateTime,@Creator,@Issued)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@KeyId", SqlDbType.NVarChar, 256),
				new SqlParameter("@OperationCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Issued", SqlDbType.Bit, 1)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GongWenId;
			array[4].Value = model.KeyId;
			array[5].Value = model.OperationCode;
			array[6].Value = model.CreateTime;
			array[7].Value = model.Creator;
			array[8].Value = model.Issued;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00019838 File Offset: 0x00017A38
		public bool Update(OA_GongWen_Operations model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_GongWen_Operations set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GongWenId=@GongWenId,");
			stringBuilder.Append("KeyId=@KeyId,");
			stringBuilder.Append("OperationCode=@OperationCode,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("Issued=@Issued");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@KeyId", SqlDbType.NVarChar, 256),
				new SqlParameter("@OperationCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Issued", SqlDbType.Bit, 1),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GongWenId;
			array[3].Value = model.KeyId;
			array[4].Value = model.OperationCode;
			array[5].Value = model.CreateTime;
			array[6].Value = model.Creator;
			array[7].Value = model.Issued;
			array[8].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00019A18 File Offset: 0x00017C18
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_GongWen_Operations ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00019A80 File Offset: 0x00017C80
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_GongWen_Operations ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00019ACC File Offset: 0x00017CCC
		public OA_GongWen_Operations GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GongWenId,KeyId,OperationCode,CreateTime,Creator,Issued from OA_GongWen_Operations ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new OA_GongWen_Operations();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00019B6C File Offset: 0x00017D6C
		public OA_GongWen_Operations DataRowToModel(DataRow row)
		{
			OA_GongWen_Operations oa_GongWen_Operations = new OA_GongWen_Operations();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					oa_GongWen_Operations.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					oa_GongWen_Operations.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					oa_GongWen_Operations.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GongWenId"] != null && row["GongWenId"].ToString() != "")
				{
					oa_GongWen_Operations.GongWenId = new Guid(row["GongWenId"].ToString());
				}
				if (row["KeyId"] != null)
				{
					oa_GongWen_Operations.KeyId = row["KeyId"].ToString();
				}
				if (row["OperationCode"] != null)
				{
					oa_GongWen_Operations.OperationCode = row["OperationCode"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_GongWen_Operations.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					oa_GongWen_Operations.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["Issued"] != null && row["Issued"].ToString() != "")
				{
					if (row["Issued"].ToString() == "1" || row["Issued"].ToString().ToLower() == "true")
					{
						oa_GongWen_Operations.Issued = true;
					}
					else
					{
						oa_GongWen_Operations.Issued = false;
					}
				}
			}
			return oa_GongWen_Operations;
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00019DBC File Offset: 0x00017FBC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,GongWenId,KeyId,OperationCode,CreateTime,Creator,Issued ");
			stringBuilder.Append(" FROM OA_GongWen_Operations ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00019E18 File Offset: 0x00018018
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,GongWenId,KeyId,OperationCode,CreateTime,Creator,Issued ");
			stringBuilder.Append(" FROM OA_GongWen_Operations ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00019EB0 File Offset: 0x000180B0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_GongWen_Operations ");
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

		// Token: 0x06000156 RID: 342 RVA: 0x00019F0C File Offset: 0x0001810C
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
			stringBuilder.Append(")AS Row, T.*  from OA_GongWen_Operations T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00019FC0 File Offset: 0x000181C0
		public bool Exists(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_GongWen_Operations");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Exists(stringBuilder.ToString(), null);
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0001A010 File Offset: 0x00018210
		public OA_GongWen_Operations GetLastOperation(Guid gongwenId, bool issued)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GongWenId,KeyId,OperationCode,CreateTime,Creator,Issued from OA_GongWen_Operations ");
			stringBuilder.Append(" where GongWenId=@GongWenId and issued=@issued order by CreateTime desc ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@issued", SqlDbType.Bit, 1)
			};
			array[0].Value = gongwenId;
			array[1].Value = issued;
			new OA_GongWen_Operations();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}
	}
}
