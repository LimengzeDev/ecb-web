using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WXZB.Model;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x02000009 RID: 9
	public class ZB_DivisionGroup
	{
		// Token: 0x06000071 RID: 113 RVA: 0x00009EC4 File Offset: 0x000080C4
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_DivisionGroup");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00009F2C File Offset: 0x0000812C
		public bool Add(ZB_DivisionGroup model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ZB_DivisionGroup(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,GroupName,UserId,CreateDate)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GroupName,@UserId,@CreateDate)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GroupName", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.DateTime)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GroupName;
			array[4].Value = model.UserId;
			array[5].Value = model.CreateDate;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000A078 File Offset: 0x00008278
		public bool Update(ZB_DivisionGroup model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_DivisionGroup set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GroupName=@GroupName,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("CreateDate=@CreateDate");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GroupName", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GroupName;
			array[3].Value = model.UserId;
			array[4].Value = model.CreateDate;
			array[5].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000A1E8 File Offset: 0x000083E8
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_DivisionGroup ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000A268 File Offset: 0x00008468
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_DivisionGroup ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000A2C4 File Offset: 0x000084C4
		public ZB_DivisionGroup GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GroupName,UserId,CreateDate from ZB_DivisionGroup ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ZB_DivisionGroup zb_DivisionGroup = new ZB_DivisionGroup();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_DivisionGroup result;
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

		// Token: 0x06000077 RID: 119 RVA: 0x0000A37C File Offset: 0x0000857C
		public ZB_DivisionGroup DataRowToModel(DataRow row)
		{
			ZB_DivisionGroup zb_DivisionGroup = new ZB_DivisionGroup();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					zb_DivisionGroup.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					zb_DivisionGroup.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					zb_DivisionGroup.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GroupName"] != null)
				{
					zb_DivisionGroup.GroupName = row["GroupName"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					zb_DivisionGroup.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					zb_DivisionGroup.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
			}
			return zb_DivisionGroup;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x0000A544 File Offset: 0x00008744
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ROW_NUMBER() OVER (ORDER BY createDate) No,Id,ColumnId,ColumnPath,GroupName,UserId,CreateDate ");
			stringBuilder.Append(" FROM ZB_DivisionGroup ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x0000A5AC File Offset: 0x000087AC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,GroupName,UserId,CreateDate ");
			stringBuilder.Append(" FROM ZB_DivisionGroup ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000A658 File Offset: 0x00008858
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_DivisionGroup ");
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

		// Token: 0x0600007B RID: 123 RVA: 0x0000A6CC File Offset: 0x000088CC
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
			stringBuilder.Append(")AS Row, T.*  from ZB_DivisionGroup T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000A790 File Offset: 0x00008990
		public bool DeleteAll(Guid GroupId)
		{
			return DbHelperSQL.ExecuteSqlTran(new ArrayList
			{
				string.Format("delete from ZB_DivisionGroup where Id='{0}'", GroupId),
				string.Format("delete from ZB_DivisionDetail where GroupId='{0}'", GroupId)
			}, null) > 0;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0000A7F0 File Offset: 0x000089F0
		public bool ExecuteSqlTran(ArrayList list)
		{
			return DbHelperSQL.ExecuteSqlTran(list, null) > 0;
		}
	}
}
