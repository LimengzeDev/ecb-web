using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000044 RID: 68
	public class face_logs
	{
		// Token: 0x06000477 RID: 1143 RVA: 0x00043174 File Offset: 0x00041374
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from face_logs");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x000431DC File Offset: 0x000413DC
		public bool Add(face_logs model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into face_logs(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,CreateDate,TotalNum,SucessNum,FailedNum,Comment,SeriaNo)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@CreateDate,@TotalNum,@SucessNum,@FailedNum,@Comment,@SeriaNo)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@TotalNum", SqlDbType.Int, 4),
				new SqlParameter("@SucessNum", SqlDbType.Int, 4),
				new SqlParameter("@FailedNum", SqlDbType.Int, 4),
				new SqlParameter("@Comment", SqlDbType.NVarChar, -1),
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 200)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.CreateDate;
			array[4].Value = model.TotalNum;
			array[5].Value = model.SucessNum;
			array[6].Value = model.FailedNum;
			array[7].Value = model.Comment;
			array[8].Value = model.SeriaNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00043394 File Offset: 0x00041594
		public bool Update(face_logs model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update face_logs set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("CreateDate=@CreateDate,");
			stringBuilder.Append("TotalNum=@TotalNum,");
			stringBuilder.Append("SucessNum=@SucessNum,");
			stringBuilder.Append("FailedNum=@FailedNum,");
			stringBuilder.Append("Comment=@Comment,");
			stringBuilder.Append("SeriaNo=@SeriaNo");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@TotalNum", SqlDbType.Int, 4),
				new SqlParameter("@SucessNum", SqlDbType.Int, 4),
				new SqlParameter("@FailedNum", SqlDbType.Int, 4),
				new SqlParameter("@Comment", SqlDbType.NVarChar, -1),
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 200),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.CreateDate;
			array[3].Value = model.TotalNum;
			array[4].Value = model.SucessNum;
			array[5].Value = model.FailedNum;
			array[6].Value = model.Comment;
			array[7].Value = model.SeriaNo;
			array[8].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00043594 File Offset: 0x00041794
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from face_logs ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00043614 File Offset: 0x00041814
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from face_logs ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00043670 File Offset: 0x00041870
		public face_logs GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,CreateDate,TotalNum,SucessNum,FailedNum,Comment,SeriaNo from face_logs ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			face_logs face_logs = new face_logs();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			face_logs result;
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

		// Token: 0x0600047D RID: 1149 RVA: 0x00043728 File Offset: 0x00041928
		public face_logs DataRowToModel(DataRow row)
		{
			face_logs face_logs = new face_logs();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					face_logs.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					face_logs.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					face_logs.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					face_logs.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				if (row["TotalNum"] != null && row["TotalNum"].ToString() != "")
				{
					face_logs.TotalNum = new int?(int.Parse(row["TotalNum"].ToString()));
				}
				if (row["SucessNum"] != null && row["SucessNum"].ToString() != "")
				{
					face_logs.SucessNum = new int?(int.Parse(row["SucessNum"].ToString()));
				}
				if (row["FailedNum"] != null && row["FailedNum"].ToString() != "")
				{
					face_logs.FailedNum = new int?(int.Parse(row["FailedNum"].ToString()));
				}
				if (row["Comment"] != null)
				{
					face_logs.Comment = row["Comment"].ToString();
				}
				if (row["SeriaNo"] != null)
				{
					face_logs.SeriaNo = row["SeriaNo"].ToString();
				}
			}
			return face_logs;
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x000439C8 File Offset: 0x00041BC8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,CreateDate,TotalNum,SucessNum,FailedNum,Comment,SeriaNo ");
			stringBuilder.Append(" FROM face_logs ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00043A30 File Offset: 0x00041C30
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,CreateDate,TotalNum,SucessNum,FailedNum,Comment,SeriaNo ");
			stringBuilder.Append(" FROM face_logs ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00043ADC File Offset: 0x00041CDC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM face_logs ");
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

		// Token: 0x06000481 RID: 1153 RVA: 0x00043B50 File Offset: 0x00041D50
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
			stringBuilder.Append(")AS Row, T.*  from face_logs T ");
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
