using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using NXWRZ.Model;
using YunEdu.DBUtility;

namespace NXWRZ.BLL
{
	// Token: 0x02000005 RID: 5
	public class nxwrz_bracket_item
	{
		// Token: 0x0600002E RID: 46 RVA: 0x00004290 File Offset: 0x00002490
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_bracket_item");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000042F8 File Offset: 0x000024F8
		public bool Add(nxwrz_bracket_item model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into nxwrz_bracket_item(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,BracketId,ItemId,Rate,Score,Creator,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@BracketId,@ItemId,@Rate,@Score,@Creator,@CreateTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@BracketId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Rate", SqlDbType.Int, 4),
				new SqlParameter("@Score", SqlDbType.Int, 4),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.BracketId;
			array[4].Value = model.ItemId;
			array[5].Value = model.Rate;
			array[6].Value = model.Score;
			array[7].Value = model.Creator;
			array[8].Value = model.CreateTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000044B8 File Offset: 0x000026B8
		public bool Update(nxwrz_bracket_item model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update nxwrz_bracket_item set ");
			stringBuilder.Append("Id=@Id,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("BracketId=@BracketId,");
			stringBuilder.Append("ItemId=@ItemId,");
			stringBuilder.Append("Rate=@Rate,");
			stringBuilder.Append("Score=@Score,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@BracketId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Rate", SqlDbType.Int, 4),
				new SqlParameter("@Score", SqlDbType.Int, 4),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.BracketId;
			array[4].Value = model.ItemId;
			array[5].Value = model.Rate;
			array[6].Value = model.Score;
			array[7].Value = model.Creator;
			array[8].Value = model.CreateTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000046CC File Offset: 0x000028CC
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_bracket_item ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000474C File Offset: 0x0000294C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_bracket_item ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000047A8 File Offset: 0x000029A8
		public nxwrz_bracket_item GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,BracketId,ItemId,Rate,Score,Creator,CreateTime from nxwrz_bracket_item ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			nxwrz_attendance_config nxwrz_attendance_config = new nxwrz_attendance_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			nxwrz_bracket_item result;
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

		// Token: 0x06000034 RID: 52 RVA: 0x00004860 File Offset: 0x00002A60
		public nxwrz_bracket_item DataRowToModel(DataRow row)
		{
			nxwrz_bracket_item nxwrz_bracket_item = new nxwrz_bracket_item();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					nxwrz_bracket_item.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					nxwrz_bracket_item.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					nxwrz_bracket_item.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["BracketId"] != null && row["BracketId"].ToString() != "")
				{
					nxwrz_bracket_item.BracketId = new Guid(row["BracketId"].ToString());
				}
				if (row["ItemId"] != null && row["ItemId"].ToString() != "")
				{
					nxwrz_bracket_item.ItemId = new Guid(row["ItemId"].ToString());
				}
				if (row["Rate"] != null && row["Rate"].ToString() != "")
				{
					nxwrz_bracket_item.Rate = new int?(int.Parse(row["Rate"].ToString()));
				}
				if (row["Score"] != null && row["Score"].ToString() != "")
				{
					nxwrz_bracket_item.Score = new int?(int.Parse(row["Score"].ToString()));
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					nxwrz_bracket_item.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					nxwrz_bracket_item.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
			}
			return nxwrz_bracket_item;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00004B48 File Offset: 0x00002D48
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,BracketId,ItemId,Rate,Score,Creator,CreateTime ");
			stringBuilder.Append(" FROM nxwrz_bracket_item ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00004BB0 File Offset: 0x00002DB0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,BracketId,ItemId,Rate,Score,Creator,CreateTime ");
			stringBuilder.Append(" FROM nxwrz_bracket_item ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00004C5C File Offset: 0x00002E5C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM nxwrz_bracket_item ");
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

		// Token: 0x06000038 RID: 56 RVA: 0x00004CD0 File Offset: 0x00002ED0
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
			stringBuilder.Append(")AS Row, T.*  from nxwrz_bracket_item T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00004D94 File Offset: 0x00002F94
		public bool ExistsByItem(Guid ItemId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_bracket_item");
			stringBuilder.Append(" where ItemId=@ItemId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ItemId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00004DFC File Offset: 0x00002FFC
		public nxwrz_bracket_item GetModelByItem(Guid ItemId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,BracketId,ItemId,Rate,Score,Creator,CreateTime from nxwrz_bracket_item ");
			stringBuilder.Append(" where ItemId=@ItemId ORDER BY BracketId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ItemId;
			nxwrz_attendance_config nxwrz_attendance_config = new nxwrz_attendance_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			nxwrz_bracket_item result;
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

		// Token: 0x0600003B RID: 59 RVA: 0x00004EB4 File Offset: 0x000030B4
		public bool DeleteByItem(Guid ItemId, Guid BracketId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_bracket_item ");
			stringBuilder.Append(" where ItemId=@ItemId and BracketId=@BracketId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@BracketId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ItemId;
			array[1].Value = BracketId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00004F54 File Offset: 0x00003154
		public bool DeleteByBrackEd(Guid BracketId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_bracket_item ");
			stringBuilder.Append(" where BracketId=@BracketId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@BracketId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = BracketId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
